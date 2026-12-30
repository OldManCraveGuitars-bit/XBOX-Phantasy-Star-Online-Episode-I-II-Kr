using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace PSOKR {
    // Changes to the companion XBE only. The generated delta contains the
    // resource names, selector and the updated section sizes and checksums.
    static class DataPriority {
        internal const int InputSize=8223120, PreviousSize=8224495, Size=8224672;
        internal const string Original="488c76b22d6a521bd479f061b7aef500f7131bbd420103f8b9f05bc2c77b1572";
        internal const string Previous="fb7f77b7cea0adb996fea122f5267635f5d084f9c6026e80d375f6155c0281e9";
        internal const string Result="6aed725120f59e175d6e55ade8636653992cf4ed5466a2682fd6ea58c11d9dbf";
        const string Invalid="한글 게임 본체 또는 번역 파일 목록이 올바르지 않습니다.";
        internal static void UpdateDirectory(byte[] header) {
            const int pos=33*2048+100;
            if(header.Length!=74*2048 || BitConverter.ToInt32(header,pos+4)!=931912 ||
               BitConverter.ToInt32(header,pos+8)!=InputSize || header[pos+13]!=10 ||
               Encoding.ASCII.GetString(header,pos+14,10)!="pso_kr.xbe" ||
               (InputSize+2047)/2048!=(Size+2047)/2048)throw new InvalidDataException(Invalid);
            Buffer.BlockCopy(BitConverter.GetBytes(Size),0,header,pos+8,4);
        }
        static string Hash(byte[] data) {
            using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
        }
        internal static byte[] Apply(byte[] input) {
            if(!((input.Length==InputSize && Hash(input)==Original) ||
                 (input.Length==PreviousSize && Hash(input)==Previous)))throw new InvalidDataException(Invalid);
            Array.Resize(ref input,Size);
            using(var data=Assembly.GetExecutingAssembly().GetManifestResourceStream("priority.bin"))
            using(var reader=new BinaryReader(data)) {
                if(reader.ReadInt32()!=Size || reader.ReadInt32()!=8)throw new InvalidDataException(Invalid);
                for(int i=0;i<8;i++) {
                    int offset=reader.ReadInt32(), length=reader.ReadInt32();
                    if(offset<0 || length<=0 || length>Size-offset)throw new InvalidDataException(Invalid);
                    Buffer.BlockCopy(Patch.ReadExactly(data,length),0,input,offset,length);
                }
                if(data.ReadByte()!=-1 || Hash(input)!=Result)throw new InvalidDataException(Invalid);
            }
            return input;
        }
    }
}
