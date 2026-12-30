using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PSOKR {
    // Both patch paths first verify the user's pso_kr.xbe. The icon is
    // sourced from that image, never shipped as a separate game asset.
    static class DashboardIcon {
        internal const int TemplateSize = 0x5000, FileSize = 0x8000;
        internal const string FileHash = "d32ae7c07d60cd8f57746f55744bcd77d7ea85df5c9f1a02683ccbd23c653b76";
        const string TemplateHash = "fbb1f9f39007b6c13f41736607eddd23bd3501ad7b47ce04d2806a55e2fb348a";
        const int Table = 0x348, EntrySize = 56, Extra = Table + 4 * EntrySize;
        const int Shift = 0x48, IconSize = 0x2800;
        const string Invalid = "시작 파일 또는 게임의 타이틀 아이콘 정보가 올바르지 않습니다.";
        static int Get(byte[] b,int offset) { return BitConverter.ToInt32(b,offset); }
        static void Set(byte[] b,int offset,int value) {
            Buffer.BlockCopy(BitConverter.GetBytes(value),0,b,offset,4);
        }
        // The last XISO file grows within the same 64 KiB padding area.
        internal static void UpdateDirectory(byte[] header) {
            const int root=33*2048;
            if(header.Length!=74*2048 || Get(header,root+4)!=936864 ||
               Get(header,root+8)!=TemplateSize || header[root+13]!=11 ||
               Encoding.ASCII.GetString(header,root+14,11)!="default.xbe")
                throw new InvalidDataException(Invalid);
            Set(header,root+8,FileSize);
        }
        internal static byte[] Attach(byte[] template,byte[] game) {
            using(var sha=SHA256.Create()){
                if(template.Length!=TemplateSize || BitConverter.ToString(sha.ComputeHash(template))
                    .Replace("-","").ToLowerInvariant()!=TemplateHash)
                    throw new InvalidDataException(Invalid);
                // Fixed layout of the verified 0x101 companion, including
                // the original section flags, digest and XPR0 texture.
                const int title=0xf10, image=0x57f000;
                if(game==null || (game.Length!=DataPriority.InputSize && game.Length!=DataPriority.PreviousSize) ||
                   Encoding.ASCII.GetString(game,Get(game,title+20)-Get(game,0x104),10)!="$$XTIMAGE\0" ||
                   Get(game,title+12)!=image || Get(game,title+16)!=IconSize ||
                   Get(game,image)!=0x30525058 || Get(game,image+4)!=IconSize)
                    throw new InvalidDataException(Invalid);

                // Grow the section table in place. Only header-local data
                // moves. Entry point, certificate and code stay untouched.
                var b=new byte[FileSize];
                Buffer.BlockCopy(template,0,b,0,TemplateSize);
                Buffer.BlockCopy(template,Extra,b,Extra+Shift,Get(template,0x108)-Extra);
                Array.Clear(b,Extra,Shift);
                foreach(int p in new[]{0x14c,0x150,0x154,0x164,0x170})
                    Set(b,p,Get(template,p)+Shift);
                for(int s=Table;s<Extra;s+=EntrySize)
                    foreach(int p in new[]{s+20,s+28,s+32})Set(b,p,Get(template,p)+Shift);
                Set(b,0x108,(Get(template,0x108)+Shift+3)&~3);
                Set(b,0x10c,TemplateSize+IconSize);
                Set(b,0x11c,5);

                int baseVA=Get(template,0x104);
                Buffer.BlockCopy(game,title,b,Extra,EntrySize);
                Set(b,Extra+4,baseVA+TemplateSize);
                Set(b,Extra+12,TemplateSize);
                Set(b,Extra+20,baseVA+Extra+EntrySize);
                Set(b,Extra+24,0);
                Set(b,Extra+28,baseVA+Extra+Shift-4);
                Set(b,Extra+32,baseVA+Extra+Shift-2);
                Encoding.ASCII.GetBytes("$$XTIMAGE",0,9,b,Extra+EntrySize);
                Buffer.BlockCopy(game,image,b,TemplateSize,IconSize);
                if(BitConverter.ToString(sha.ComputeHash(b)).Replace("-","").ToLowerInvariant()!=FileHash)
                    throw new InvalidDataException(Invalid);
                return b;
            }
        }
    }
}
