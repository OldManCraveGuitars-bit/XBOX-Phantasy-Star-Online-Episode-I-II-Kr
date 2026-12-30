using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace PSOKR {
    // Disc paths serve as lookup keys only. No entries are extracted to the host.
    sealed class Disc {
        struct Entry { public long Offset; public uint Length; }
        readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
        readonly HashSet<uint> directories = new HashSet<uint>();
        readonly FileStream input;
        readonly long start;
        int nodeCount;
        const string Error = "일본판 원본 또는 v0.93·v0.931·v0.932 한글판 Xbox ISO를 선택하세요.";
        byte[] Read(uint sector,int count) {
            long off = start + sector*2048L;
            if(count<0 || off+count>input.Length) throw new InvalidDataException(Error);
            input.Position=off;
            return Patch.ReadExactly(input,count);
        }
        public Disc(FileStream f) {
            input=f;
            foreach(long pos in new long[]{0x18300000L,0L}) {
                start=pos;
                if(input.Length < start + 33*2048L) continue;
                byte[] h=Read(32,2048);
                if(Encoding.ASCII.GetString(h,0,20)!="MICROSOFT*XBOX*MEDIA") continue;
                Walk("",BitConverter.ToUInt32(h,20),BitConverter.ToUInt32(h,24),0);
                return;
            }
            throw new InvalidDataException(Error);
        }
        void Walk(string prefix,uint sector,uint length,int depth) {
            if(length==0) return;
            if(length>1024*1024 || depth>24 || directories.Count>=512 || !directories.Add(sector))
                throw new InvalidDataException(Error);
            byte[] dir=Read(sector,(int)length);
            var todo=new Stack<int>(); todo.Push(0);
            var seen=new HashSet<int>();
            while(todo.Count!=0){
                int i=todo.Pop();
                if(i+14>dir.Length || !seen.Add(i) || ++nodeCount>12000) throw new InvalidDataException(Error);
                int left=BitConverter.ToUInt16(dir,i)*4, right=BitConverter.ToUInt16(dir,i+2)*4;
                if(left!=0) todo.Push(left);
                if(right!=0) todo.Push(right);
                uint s=BitConverter.ToUInt32(dir,i+4), n=BitConverter.ToUInt32(dir,i+8);
                int m=dir[i+13];
                if(m==0 || i+14+m>dir.Length) throw new InvalidDataException(Error);
                string k=prefix+Encoding.ASCII.GetString(dir,i+14,m);
                if((dir[i+12]&16)!=0) Walk(k+"/",s,n,depth+1);
                else {
                    if(entries.ContainsKey(k)) throw new InvalidDataException(Error);
                    entries.Add(k,new Entry { Offset=start+s*2048L,Length=n });
                }
            }
        }
        public bool IsPrevious(string key) {
            Entry e;
            return entries.TryGetValue(key,out e) && e.Length==DataPriority.PreviousSize;
        }
        public byte[] Get(string key,int len) {
            Entry e;
            if(!entries.TryGetValue(key,out e) || e.Length!=len || e.Offset+len>input.Length)
                throw new InvalidDataException("원본 파일 구성이 다릅니다. 일본판 원본 ISO를 확인하세요.\n"+key);
            input.Position=e.Offset;
            return Patch.ReadExactly(input,len);
        }
    }

    static class Patch {
        const string BadData="패치 데이터가 손상되었습니다. 배포 파일을 다시 받아 주세요.";
        static readonly byte[] Zero=new byte[65536];
        internal static byte[] ReadExactly(Stream s,int count){
            if(count<0 || count>256*1024*1024) throw new InvalidDataException(BadData);
            byte[] result=new byte[count];
            for(int pos=0;pos<count;){
                int n=s.Read(result,pos,count-pos);
                if(n==0) throw new EndOfStreamException("파일 끝에 도달했습니다. 원본과 패처를 확인하세요.");
                pos+=n;
            }
            return result;
        }
        static byte[] Blob(BinaryReader reader){
            int n=reader.ReadInt32();
            if(n<0 || n>64*1024*1024) throw new InvalidDataException(BadData);
            return ReadExactly(reader.BaseStream,n);
        }
        internal static byte[] Apply(byte[] data,byte[] delta) {
            if(delta.Length==0) return data;
            using(var r=new BinaryReader(new MemoryStream(delta,false))) {
                int n=r.ReadInt32();
                if(n<0 || n>256*1024*1024) throw new InvalidDataException(BadData);
                Array.Resize(ref data,n);
                while(true) {
                    int offset=r.ReadInt32();
                    if(offset==-1) break;
                    int length=r.ReadInt32();
                    if(offset<0 || length<0 || length>n-offset || length>delta.Length-r.BaseStream.Position)
                        throw new InvalidDataException(BadData);
                    int pos=(int)r.BaseStream.Position;
                    for(int j=0;j<length;j++) data[offset+j]^=delta[pos+j];
                    r.BaseStream.Position+=length;
                }
                if(r.BaseStream.Position!=delta.Length) throw new InvalidDataException(BadData);
                return data;
            }
        }
        static void Build(FileStream original, FileStream output, Action<int,string> report) {
            var disc=new Disc(original);
            using(var sha=new SHA256CryptoServiceProvider())
            using(var resource=Assembly.GetExecutingAssembly().GetManifestResourceStream("patch.gz"))
            using(var r=new BinaryReader(new GZipStream(resource,CompressionMode.Decompress))) {
                if(Encoding.ASCII.GetString(r.ReadBytes(8))!="PSOKR931") throw new InvalidDataException(BadData);
                // The base resource describes v0.931 before the icon is attached.
                var baseHash=BitConverter.ToString(r.ReadBytes(32)).Replace("-","").ToLowerInvariant();
                if(baseHash!="28a71dd79d33eec2ea9e8ef7cee11d2e9c2d314655626a01136e9bdb6c595120")
                    throw new InvalidDataException(BadData);
                var expectedXbe=r.ReadBytes(32);
                byte[] targetXbe=null;
                var header=Blob(r);
                DashboardIcon.UpdateDirectory(header);
                DataPriority.UpdateDirectory(header);
                output.Write(header,0,header.Length);
                int count=r.ReadInt32();
                if(count!=2243) throw new InvalidDataException(BadData);
                int last=-1;
                for(int i=0;i<count;i++){
                    int percent=(int)(output.Position*89L/1918763008);
                    if(percent!=last) {
                        report(percent,"원본 확인 및 한글판 제작 중    "+(i+1).ToString("N0")+" / "+count.ToString("N0"));
                        last=percent;
                    }
                    string name=Encoding.ASCII.GetString(Blob(r));
                    int length=r.ReadInt32(); byte[] expected=r.ReadBytes(32);
                    var data=disc.Get(name,length);
                    if(!expected.SequenceEqual(sha.ComputeHash(data)))
                        throw new InvalidDataException("일본판 원본과 내용이 다릅니다. 원본 ISO의 해시를 확인하세요.\n"+name);
                    // Both outputs share the same executable derived from the verified disc.
                    data=NpcMaps.Update(name,Apply(data,Blob(r)),sha);
                    if(name=="default.xbe") {
                        if(targetXbe!=null || !expectedXbe.SequenceEqual(sha.ComputeHash(data)))
                            throw new InvalidDataException(BadData);
                        targetXbe=data;
                        data=DataPriority.Apply(data);
                    }
                    output.Write(data,0,data.Length);
                    output.Write(Zero,0,(-data.Length)&2047);
                }
                // The last record contains our stand-alone disc launcher.
                var launcher=DashboardIcon.Attach(Blob(r),targetXbe);
                if(launcher.Length!=DashboardIcon.FileSize || r.BaseStream.ReadByte()!=-1) throw new InvalidDataException(BadData);
                output.Write(launcher,0,launcher.Length);
                output.Write(Zero,0,(-launcher.Length)&2047);
                output.Write(Zero,0,(int)(-output.Position&65535L));
                output.Flush(true); output.Position=0;
                report(91,"완성된 ISO의 SHA-256을 확인하고 있습니다.");
                if(targetXbe==null || BitConverter.ToString(sha.ComputeHash(output)).Replace("-","").ToLowerInvariant()!=Direct.DirectSha)
                    throw new InvalidDataException("결과 해시가 일치하지 않아 저장을 중단했습니다.");

            }
        }
        public static void Run(string source,string dest,Action<int,string> report) {
            if(!File.Exists(source)) throw new IOException("일본판 원본 ISO 파일을 선택하세요.");
            if(!dest.EndsWith(".iso",StringComparison.OrdinalIgnoreCase))
                throw new IOException("출력 파일 이름은 .iso로 끝나야 합니다.");
            dest=Path.GetFullPath(dest);
            if(File.Exists(dest) || Directory.Exists(dest))
                throw new IOException("출력 경로가 이미 존재합니다. 다른 이름이나 폴더를 선택하세요.");
            var tmp=dest+"."+Guid.NewGuid().ToString("N")+".part";
            bool made=false;
            try {
                using(var original=File.OpenRead(source))
                using(var output=new FileStream(tmp,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None,1<<20)) {
                    made=true;
                    Build(original,output,report);
                }
                File.Move(tmp,dest);
                made=false;
                report(100,"ISO를 만들고 검증했습니다.");
            } finally {
                if(made)File.Delete(tmp);
            }
        }
    }
}
