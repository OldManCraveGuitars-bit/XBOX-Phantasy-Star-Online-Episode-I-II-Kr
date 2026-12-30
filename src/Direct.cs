// v0.94 ISO and HDD output, including upgrades from verified v0.93 game data.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace PSOKR {
    static class Direct {
        public const string Version = "v0.94";
        public const string Folder = "PSO_KR094";
        public const string DiscName = "PSO_KR-v0.94.iso";
        public const string Output = "PSO-KR-v0.94";
        internal const string DirectSha = "1c8a943e9cbf366d123e21c5ba2413dafd6a35d01633c61f638601db3ee51c66";
        const string GameSha = "488c76b22d6a521bd479f061b7aef500f7131bbd420103f8b9f05bc2c77b1572";
        const int Sector = 2048, Count = 2244;
        static readonly byte[] Zeros = new byte[Sector];
        sealed class Record {
            internal string Key;
            internal int Start, Size;
            internal byte[] Hash;
        }
        sealed class Layout {
            internal readonly byte[] Header, Template;
            internal readonly List<Record> Items = new List<Record>();
            internal Layout() {
                var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using(var raw=Assembly.GetExecutingAssembly().GetManifestResourceStream("layout.gz"))
                using(var data=new GZipStream(raw,CompressionMode.Decompress))
                using(var r=new BinaryReader(data)) {
                    Header=Patch.ReadExactly(data,74*Sector);
                    int next=74;
                    for(int i=0;i<Count;i++){
                        var key=Encoding.ASCII.GetString(Patch.ReadExactly(data,r.ReadByte()));
                        if(key.Split('/').Any(part=>part.Length==0 || part.StartsWith(".") ||
                            part.IndexOfAny(Path.GetInvalidFileNameChars())>=0) || !names.Add(key))
                            throw new InvalidDataException("파일 목록 오류");
                        var item=new Record { Key=key, Start=r.ReadInt32(), Size=r.ReadInt32(), Hash=Patch.ReadExactly(data,32) };
                        if(item.Start!=next || item.Size<0 || item.Size>256*1024*1024)throw new InvalidDataException("디스크 구성 오류");
                        next+=(item.Size+Sector-1)/Sector;
                        item.Hash=NpcMaps.OutputHash(key,item.Hash);
                        Items.Add(item);
                    }
                    Template=Patch.ReadExactly(data,DashboardIcon.TemplateSize);
                    if(next!=936874 || data.ReadByte()!=-1 || !names.Contains("pso_kr.xbe") ||
                       Items[Count-1].Key!="default.xbe" || Items[Count-1].Start!=936864 || Items[Count-1].Size!=Template.Length)throw new InvalidDataException("파일 목록 길이 오류");
                    DashboardIcon.UpdateDirectory(Header);
                    DataPriority.UpdateDirectory(Header);
                    var main=Items.Single(item=>item.Key=="pso_kr.xbe");
                    if(main.Size!=DataPriority.InputSize || Hex(main.Hash)!=DataPriority.Original)throw new InvalidDataException("게임 목록 오류");
                    main.Size=DataPriority.Size;
                    for(int j=0;j<main.Hash.Length;j++)
                        main.Hash[j]=Convert.ToByte(DataPriority.Result.Substring(2*j,2),16);
                    var updated=Items[Count-1];
                    updated.Size=DashboardIcon.FileSize;
                    for(int j=0;j<updated.Hash.Length;j++)
                        updated.Hash[j]=Convert.ToByte(DashboardIcon.FileHash.Substring(2*j,2),16);
                }
            }
        }
        static string Hex(byte[] digest){ return BitConverter.ToString(digest).Replace("-","").ToLowerInvariant(); }
        static bool Digest(string file,string want){
            using(var sha=new SHA256CryptoServiceProvider())
            using(var input=File.OpenRead(file)) return Hex(sha.ComputeHash(input))==want;
        }
        static string ResolveGame(string source){
            foreach(string name in new[]{"pso_kr.xbe","default.xbe"}){
                var path=Path.Combine(source,name);
                if(!File.Exists(path))continue;
                long size=new FileInfo(path).Length;
                if((size==DataPriority.InputSize && Digest(path,GameSha)) ||
                   (size==DataPriority.PreviousSize && Digest(path,DataPriority.Previous)))return name;
            }
            throw new InvalidDataException("v0.93 계열 한글 게임 본체를 찾지 못했습니다.\n게임 폴더의 pso_kr.xbe 또는 default.xbe가 필요합니다.\n일본판 원본 ISO나 v0.93·v0.931·v0.932 ISO로 다시 시도하세요.");
        }
        static byte[] FromFolder(string directory,string key,Record item){
            string input=Path.Combine(directory,key);
            if(!File.Exists(input) || new FileInfo(input).Length!=item.Size)
                throw new InvalidDataException("파일이 없거나 크기가 다릅니다.\n"+key+"\n일본판 원본 ISO 또는 v0.93·v0.931·v0.932 ISO로 시도하세요.");
            using(var f=File.OpenRead(input)) return Patch.ReadExactly(f,item.Size);
        }
        static void Verify(byte[] data,Record r,SHA256 sha){
            if(data.Length!=r.Size || !sha.ComputeHash(data).SequenceEqual(r.Hash))
                throw new InvalidDataException("한글판 기준과 다른 파일이 있습니다.\n"+r.Key+"\n원본 ISO 또는 v0.93·v0.931·v0.932 ISO에서 다시 만드세요.");
        }
        static void Progress(Action<int,string> report,int i,int lo,int hi,string step){
            if(i%32==0 || i==Count-1)report(lo+(i+1)*(hi-lo)/Count,step+"     "+(i+1).ToString("N0")+" / 2,244");
        }
        // Only manifest paths are used for output. The input folder is never written to.
        static void MakeIso(string source,string iso,bool folder,Layout layout,Action<int,string> report) {
            string main=folder ? ResolveGame(source) : null;
            using(var from=folder?null:File.OpenRead(source))
            using(var sha=new SHA256CryptoServiceProvider())
            using(var output=new FileStream(iso,FileMode.CreateNew,FileAccess.Write,FileShare.None,1<<20)) {
                var disc=folder?null:new Disc(from);
                if(!folder)main=from.Length==1918763008L ? "pso_kr.xbe":"default.xbe";
                bool previous=folder ? new FileInfo(Path.Combine(source,main)).Length==DataPriority.PreviousSize : disc.IsPrevious(main);
                int mainSize=previous ? DataPriority.PreviousSize : DataPriority.InputSize;
                byte[] launcher=null;
                output.Write(layout.Header,0,layout.Header.Length);
                for(int i=0;i<Count;i++){
                    var r=layout.Items[i];
                    string key=r.Key=="pso_kr.xbe"?main:r.Key;
                    var input=r.Key=="pso_kr.xbe" ? new Record { Size=mainSize } : r;
                    var bytes=r.Key=="default.xbe" ? launcher : (folder ? FromFolder(source,key,input) : disc.Get(key,input.Size));
                    if(bytes==null)throw new InvalidDataException("시작 파일 생성 순서 오류");
                    if(r.Key=="pso_kr.xbe"){
                        var original=bytes;
                        bytes=DataPriority.Apply(original);
                        launcher=DashboardIcon.Attach(layout.Template,original);
                    }
                    bytes=NpcMaps.Update(r.Key,bytes,sha);
                    Verify(bytes,r,sha);
                    if(output.Position!=r.Start*(long)Sector)throw new InvalidDataException("파일 위치 오류");
                    output.Write(bytes,0,bytes.Length);
                    output.Write(Zeros,0,(-bytes.Length)&2047);
                    Progress(report,i,0,48,"게임 파일 확인 및 ISO 생성");
                }
                output.SetLength(1918763008L);
                output.Flush(true);
            }
        }
        static void FromOriginal(string source,string iso,Action<int,string> report) {
            // Patch.Run only writes the newly reserved staging directory.
            Patch.Run(source,iso,delegate(int n,string s){report(n*48/100,"일본판 원본 확인 및 한글판 생성");});
        }
        static void Expand(string iso,string directory,Layout layout,Action<int,string> report){
            Directory.CreateDirectory(directory);
            using(var sha=new SHA256CryptoServiceProvider())
            using(var input=File.OpenRead(iso)){
                for(int i=0;i<Count;i++){
                    var r=layout.Items[i];
                    input.Position=r.Start*(long)Sector;
                    var bytes=Patch.ReadExactly(input,r.Size);
                    Verify(bytes,r,sha);
                    string target=Path.Combine(directory,r.Key);
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    using(var f=new FileStream(target,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                        f.Write(bytes,0,bytes.Length);
                    }
                    Progress(report,i,64,86,"하드디스크용 게임 폴더 생성");
                }
            }
        }
        static void CheckFolder(string directory,Layout layout,Action<int,string> report){
            using(var sha=new SHA256CryptoServiceProvider()){
                for(int i=0;i<Count;i++){
                    var r=layout.Items[i];
                    Verify(FromFolder(directory,r.Key,r),r,sha);
                    Progress(report,i,86,99,"저장한 파일 재검사");
                }
            }
        }
        public static void Check(string directory,Action<int,string> report){
            if(!Directory.Exists(directory))throw new DirectoryNotFoundException("게임 폴더를 지정하세요.");
            if(!DigestIfPresent(Path.Combine(directory,"pso_kr.xbe"),DataPriority.Result))
                throw new InvalidDataException("이 폴더에서 v0.94 한글 본체를 찾지 못했습니다. 게임 폴더를 입력으로 지정해 새로 만드세요.");
            CheckFolder(directory,new Layout(),report);
            report(100,"한글 게임 본체와 데이터 2,244개를 확인했습니다.");
        }
        static bool DigestIfPresent(string path,string hash){return File.Exists(path) && Digest(path,hash);}
        public static void Build(string source,string destination,Action<int,string> report){
            if(string.IsNullOrWhiteSpace(source)||string.IsNullOrWhiteSpace(destination))
                throw new IOException("입력과 저장 위치를 모두 선택하세요.");
            source=Path.GetFullPath(source);
            destination=Path.GetFullPath(destination).TrimEnd(Path.DirectorySeparatorChar);
            var parent=Path.GetDirectoryName(destination);
            bool folder=Directory.Exists(source);
            if(!folder && (!File.Exists(source) || !source.EndsWith(".iso",StringComparison.OrdinalIgnoreCase)))
                throw new IOException("일본판 원본 ISO, v0.93·v0.931·v0.932 한글 ISO나 게임 폴더를 선택하세요.");
            if(!Directory.Exists(parent) || Directory.Exists(destination) || File.Exists(destination))
                throw new IOException("새 폴더를 만들 수 없습니다. 다른 저장 위치를 선택하세요.\n"+destination);
            if(folder && (destination+"\\").StartsWith(source.TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase))
                throw new IOException("입력 게임 폴더 밖에 저장하세요.");
            if(destination.Length>185)throw new IOException("더 짧은 저장 경로를 선택하세요.");
            var root=Path.GetPathRoot(parent);
            if(root.Length==3 && new DriveInfo(root).AvailableFreeSpace<4000000000L)
                throw new IOException("저장할 드라이브에 여유 공간이 4GB 이상 필요합니다.");
            var stage=Path.Combine(parent,"PSO-"+Guid.NewGuid().ToString("N")+".tmp");
            if(Directory.Exists(stage)||File.Exists(stage))throw new IOException("임시 폴더 이름이 겹칩니다.");
            Directory.CreateDirectory(stage);
            bool committed=false;
            try {
                report(0,"입력 확인 중");
                var layout=new Layout();
                var iso=Path.Combine(stage,DiscName);
                var hdd=Path.Combine(stage,Folder);
                long length=folder?0:new FileInfo(source).Length;
                if(folder||length==1918763008L||length==1918697472L)MakeIso(source,iso,folder,layout,report);
                else FromOriginal(source,iso,report);
                report(49,"완성한 ISO의 SHA-256 검사 중");
                if(!Digest(iso,DirectSha))throw new InvalidDataException("ISO 검증 실패. 원본은 변경되지 않았습니다.");
                Expand(iso,hdd,layout,report);
                CheckFolder(hdd,layout,report);
                Directory.Move(stage,destination);
                committed=true;
                report(100,"ISO와 하드디스크용 폴더를 만들고 검증했습니다.");
            } finally {
                if(!committed && Directory.Exists(stage) && Path.GetDirectoryName(stage)==parent &&
                    (File.GetAttributes(stage)&FileAttributes.ReparsePoint)==0)Directory.Delete(stage,true);
            }
        }
    }
}
