using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace PSOKR {
    // Thirty-three alternate Japanese map scripts in 32 archives. File sizes
    // and sector positions stay the same. Only verified source ranges change.
    static class NpcMaps {
        sealed class Entry {
            internal byte[] Before, Result, Delta;
        }
        const string Bad="NPC 대사 패치 파일을 확인하세요.";
        static readonly Dictionary<string,Entry> Maps=Read();
        static Dictionary<string,Entry> Read(){
            var map=new Dictionary<string,Entry>(StringComparer.Ordinal);
            using(var raw=Assembly.GetExecutingAssembly().GetManifestResourceStream("npc.gz"))
            using(var file=new GZipStream(raw,CompressionMode.Decompress))
            using(var r=new BinaryReader(file)){
                if(r.ReadInt32()!=32)throw new InvalidDataException(Bad);
                for(int i=0;i<32;i++){
                    string key=Encoding.ASCII.GetString(Patch.ReadExactly(file,r.ReadByte()));
                    if(!key.StartsWith("dvd/gsl_")||!key.EndsWith(".gsl"))throw new InvalidDataException(Bad);
                    var item=new Entry { Before=Patch.ReadExactly(file,32), Result=Patch.ReadExactly(file,32) };
                    int n=r.ReadInt32();
                    if(n<8||n>1048576)throw new InvalidDataException(Bad);
                    item.Delta=Patch.ReadExactly(file,n);
                    map.Add(key,item);
                }
                if(file.ReadByte()!=-1)throw new InvalidDataException(Bad);
            }
            return map;
        }
        internal static byte[] OutputHash(string key,byte[] hash){
            Entry item;
            if(!Maps.TryGetValue(key,out item))return hash;
            if(!item.Before.SequenceEqual(hash))throw new InvalidDataException(Bad);
            return (byte[])item.Result.Clone();
        }
        internal static byte[] Update(string key,byte[] data,SHA256 sha){
            Entry item;
            if(!Maps.TryGetValue(key,out item))return data;
            if(!sha.ComputeHash(data).SequenceEqual(item.Before))
                throw new InvalidDataException("기존 한글판의 맵 파일과 다릅니다.\n"+key);
            int size=data.Length;
            data=Patch.Apply(data,item.Delta);
            if(data.Length!=size||!sha.ComputeHash(data).SequenceEqual(item.Result))
                throw new InvalidDataException(Bad);
            return data;
        }
    }
}
