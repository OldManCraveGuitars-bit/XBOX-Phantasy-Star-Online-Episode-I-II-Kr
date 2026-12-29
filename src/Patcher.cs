using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly:AssemblyTitle("판타시스타 온라인 에피소드 I & II 한글패치")]
[assembly:AssemblyProduct("PSO Xbox 한글패치")]
[assembly:AssemblyVersion("0.93.0.0")]
[assembly:AssemblyFileVersion("0.93.0.2")]
[assembly:AssemblyInformationalVersion("0.93")]

namespace PSOKR {
    sealed class Patcher : Form {
        static readonly Color Ink=Color.FromArgb(13,34,63), Blue=Color.FromArgb(0,88,155),
            Muted=Color.FromArgb(66,88,112), Sky=Color.FromArgb(100,232,246),
            Paper=Color.FromArgb(245,249,253);
        readonly TextBox source, dest;
        readonly Label status;
        readonly ProgressBar progress;
        readonly Button go;
        bool busy;
        const string FileName="PSO_KR-v0.93.iso";
        Label Caption(string text,int x,int y,int w,int h,float size,Color c,bool bold) {
            var l=new Label {Text=text,Bounds=new Rectangle(x,y,w,h),BackColor=Color.Transparent,
                Font=new Font("Malgun Gothic",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),
                ForeColor=c,TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false};
            Controls.Add(l);return l;
        }
        Button Btn(string text,int x,int y,int w,int h,Color bg,Color fg,Action action){
            var b=new Button{Text=text,Bounds=new Rectangle(x,y,w,h),ForeColor=fg,BackColor=bg,
                Font=new Font("Malgun Gothic",14,FontStyle.Bold,GraphicsUnit.Pixel),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
            b.FlatAppearance.BorderSize=0; b.Click+=delegate { action(); }; Controls.Add(b);return b;
        }
        TextBox Field(int y,string title,string note,bool output) {
            Caption(title,32,y,232,26,15,Ink,true);
            Caption(note,263,y,435,26,13,Muted,false);
            var box=new TextBox{Bounds=new Rectangle(32,y+35,538,30),ForeColor=Ink,BorderStyle=BorderStyle.FixedSingle,
                Font=new Font("Malgun Gothic",16,FontStyle.Regular,GraphicsUnit.Pixel),ReadOnly=true,BackColor=Color.White};
            Controls.Add(box);
            Btn(output?"저장 위치":"파일 선택",582,y+31,106,34,Color.FromArgb(215,232,246),Blue,delegate{
                if(output){
                    using(var d=new SaveFileDialog{Filter="Xbox ISO (*.iso)|*.iso",FileName=FileName,Title="새 한글판 파일 경로",OverwritePrompt=false}){
                        if(source.Text.Length>0) d.InitialDirectory=Path.GetDirectoryName(source.Text);
                        if(d.ShowDialog(this)==DialogResult.OK) box.Text=d.FileName;
                    }
                } else using(var d=new OpenFileDialog{Title=title, CheckFileExists=true,
                    Filter="Xbox ISO (*.iso)|*.iso"}){
                    if(d.ShowDialog(this)==DialogResult.OK) {
                        box.Text=d.FileName;
                        if(dest.Text.Length==0) dest.Text=Path.Combine(Path.GetDirectoryName(d.FileName),FileName);
                    }
                }
            });
            return box;
        }
        Patcher(){
            Text="판타시스타 온라인 에피소드 I & II  |  한글패치 v0.93";
            AutoScaleMode=AutoScaleMode.None;
            ClientSize=new Size(720,486);BackColor=Paper;
            StartPosition=FormStartPosition.CenterScreen;MaximizeBox=false;FormBorderStyle=FormBorderStyle.FixedSingle;
            Font=new Font("Malgun Gothic",14,FontStyle.Regular,GraphicsUnit.Pixel);
            var head=new Panel {Bounds=new Rectangle(0,0,720,106),BackColor=Ink};
            Controls.Add(head);
            head.Controls.Add(Caption("XBOX     /     EPISODE  I  &  II                                    ",30,13,445,25,13,Sky,true));
            head.Controls.Add(Caption("판타시스타 온라인",28,37,445,52,32,Color.White,true));
            head.Controls.Add(Caption("한글패치  v0.93",541,40,155,43,19,Sky,true));
            var strip=new Panel {Bounds=new Rectangle(0,106,720,75),BackColor=Color.FromArgb(198,245,247),TabIndex=20};
            Controls.Add(strip);
            strip.Controls.Add(Caption("플레이 필수",30,8,94,28,14,Blue,true));
            strip.Controls.Add(Caption("Xbox Live 가입 및 로그인",130,8,262,28,16,Ink,true));
            strip.Controls.Add(Caption("한글 표시",30,37,94,28,14,Blue,true));
            strip.Controls.Add(Caption("Xbox 시스템과 게임 언어를 일본어(日本語 / Japanese)로 설정하세요.",130,37,560,28,14,Ink,false));
            const string guideUrl="https://github.com/OldManCraveGuitars-bit/Insignia-One";
            var guide=new LinkLabel {
                Text="안드로이드 권장 · Insignia 원클릭 링크 복사",
                Bounds=new Rectangle(348,8,340,28),TextAlign=ContentAlignment.MiddleRight,
                Font=new Font("Malgun Gothic",14,FontStyle.Bold,GraphicsUnit.Pixel),
                LinkColor=Blue,ActiveLinkColor=Ink,VisitedLinkColor=Blue,
                AccessibleDescription="안드로이드 가입 및 로그인 안내 주소를 복사합니다."
            };
            guide.LinkClicked+=delegate {
                try {
                    Clipboard.SetText(guideUrl);
                    guide.Text="Insignia 원클릭 안내 링크 복사 완료";
                } catch(System.Runtime.InteropServices.ExternalException) {
                    MessageBox.Show(this,"브라우저에서 아래 주소를 열어 주세요.\n\n"+guideUrl,
                        "Insignia 원클릭 안내",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            };
            strip.Controls.Add(guide);
            source=Field(193,"01   일본판 원본 ISO","패치 전 일본판 디스크 이미지 한 개만 선택하세요.",false);
            dest=Field(273,"02   한글판 저장 위치","저장할 드라이브에 여유 공간이 2GB 이상 필요합니다.",true);
            progress=new ProgressBar{Bounds=new Rectangle(32,358,656,10),Minimum=0,Maximum=100,Style=ProgressBarStyle.Continuous};
            Controls.Add(progress);
            status=Caption("원본은 그대로 보존됩니다.\n완료 후 새 ISO만 게임 폴더에 복사해 실행하세요.",32,385,459,65,14,Muted,false);
            go=Btn("한글판 만들기",504,392,184,52,Blue,Color.White,Start);
            AcceptButton=go;
            FormClosing+=delegate(object sender,FormClosingEventArgs e){ if(busy && e.CloseReason==CloseReason.UserClosing) e.Cancel=true; };
        }
        void Report(int value,string message){
            if(InvokeRequired){ Invoke(new Action<int,string>(Report),value,message);return; }
            progress.Value=value; status.Text=message;
        }
        async void Start(){
            if(busy)return;
            string path=source.Text, target=dest.Text;
            busy=true;
            foreach(Control c in Controls) if(c is Button)c.Enabled=false;
            go.Text="작업 중…";
            try {
                await Task.Run(()=>Patch.Run(path,target,Report));
                string message="한글판 ISO를 만들고 검증했습니다.\n\n"+target+
                    "\n\n이 ISO만 게임 폴더에 복사하세요."+
                    "\nXbox 언어를 일본어로 설정하고 새 ISO로 시작하세요."+
                    "\n기존 캐릭터는 게임 안에서 불러오세요.";
                MessageBox.Show(this,message,"한글패치 v0.93",MessageBoxButtons.OK,MessageBoxIcon.Information);
            } catch(Exception ex){
                Report(0,"작업을 중단했습니다. 선택한 파일과 저장 위치를 확인하세요.");
                MessageBox.Show(this,ex.Message,"한글패치 v0.93",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            } finally {
                busy=false;
                foreach(Control c in Controls) if(c is Button)c.Enabled=true;
                go.Text="한글판 만들기";
            }
        }
        [STAThread]
        static int Main(string[] args) {
            if(args.Length>0 && args[0]=="--patch"){
                if(args.Length!=3) return 2;
                try {
                    Patch.Run(args[1],args[2],delegate(int value,string s){ if(value%10==0)Console.WriteLine(s); });
                    return 0;
                } catch(Exception ex) { Console.Error.WriteLine(ex.Message);return 1; }
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using(var form=new Patcher()){
                if(args.Length==2 && args[0]=="--preview"){
                    using(var img=new Bitmap(form.ClientSize.Width,form.ClientSize.Height)){
                        form.FormBorderStyle=FormBorderStyle.None;
                        form.ClientSize=img.Size;
                        form.ShowInTaskbar=false; form.Opacity=0; form.Show(); form.Refresh();
                        form.DrawToBitmap(img,new Rectangle(Point.Empty,img.Size));
                        using(var stream=new FileStream(args[1],FileMode.CreateNew)) img.Save(stream,System.Drawing.Imaging.ImageFormat.Png);
                    }
                    return 0;
                }
                if(args.Length!=0) return 2;
                Application.Run(form);
            }
            return 0;
        }
    }
}

