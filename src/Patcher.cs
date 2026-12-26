using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly:AssemblyTitle("판타시스타 온라인 에피소드 I & II 한글패치")]
[assembly:AssemblyProduct("PSO Xbox 한글패치")]
[assembly:AssemblyVersion("0.9.1.0")]
[assembly:AssemblyFileVersion("0.9.1.0")]
[assembly:AssemblyInformationalVersion("0.9.1")]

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
        const string FileName="PSO_KR-v0.9.1.iso";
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
            Text="판타시스타 온라인 에피소드 I & II  |  한글패치 v0.9.1";
            AutoScaleMode=AutoScaleMode.None;
            ClientSize=new Size(720,566);BackColor=Paper;
            StartPosition=FormStartPosition.CenterScreen;MaximizeBox=false;FormBorderStyle=FormBorderStyle.FixedSingle;
            Font=new Font("Malgun Gothic",14,FontStyle.Regular,GraphicsUnit.Pixel);
            var head=new Panel {Bounds=new Rectangle(0,0,720,106),BackColor=Ink};
            Controls.Add(head);
            head.Controls.Add(Caption("XBOX     /     EPISODE  I  &  II                                    ",30,13,445,25,13,Sky,true));
            head.Controls.Add(Caption("판타시스타 온라인",28,37,445,52,32,Color.White,true));
            head.Controls.Add(Caption("한글패치  v0.9.1",541,40,155,43,19,Sky,true));
            var strip=Caption("       필수    Xbox 시스템 언어를 반드시 일본어(日本語 / Japanese)로 설정하세요.",0,106,720,43,15,Ink,true);
            strip.BackColor=Color.FromArgb(198,245,247);
            source=Field(161,"01   일본판 원본 ISO","패치 전 일본판 디스크 이미지 한 개만 선택하세요.",false);
            dest=Field(241,"02   한글판 저장 위치","ISO와 업데이트 ZIP이 같은 폴더에 함께 만들어집니다.",true);
            var guide=new Panel {Bounds=new Rectangle(32,325,656,102),BackColor=Color.FromArgb(229,241,251)};
            Controls.Add(guide);
            guide.Controls.Add(Caption("Live 업데이트가 없는 경우",16,8,205,27,14,Blue,true));
            guide.Controls.Add(Caption("새 한글판 ISO만 실행하세요.",230,8,416,27,14,Ink,false));
            guide.Controls.Add(Caption("이미 설치한 경우",16,36,205,27,14,Blue,true));
            guide.Controls.Add(Caption("hakuX에서 새 ZIP을 가져온 뒤 ISO를 실행하세요.",230,36,416,27,14,Ink,false));
            guide.Controls.Add(Caption("Settings  →  Console  →  Xbox hard disk  →  Game saves  →  Import saves",16,65,630,29,14,Muted,false));
            progress=new ProgressBar{Bounds=new Rectangle(32,438,656,10),Minimum=0,Maximum=100,Style=ProgressBarStyle.Continuous};
            Controls.Add(progress);
            status=Caption("오른쪽 스틱 카메라와 기존 자동 추적을 함께 지원합니다.\n저장 공간을 2GB 이상 확보하세요.",32,465,459,65,14,Muted,false);
            go=Btn("한글판 만들기",504,472,184,52,Blue,Color.White,Start);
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
                string message="한글판 ISO와 업데이트 ZIP을 만들었습니다.\n\n"+target+"\n"+Path.ChangeExtension(target,".zip")+
                    "\n\n판스온 Live 업데이트가 없다면 ISO만 실행하세요."+
                    "\n이미 설치되어 있다면 게임을 종료하고 위 ZIP을 압축을 풀지 않은 채 가져오세요."+
                    "\nhakuX  ·  Settings → Console → Xbox hard disk → Game saves → Import saves"+
                    "\n\nXbox 언어를 일본어로 설정한 뒤 이전 실행 상태를 복원하지 말고 새 ISO로 시작하세요.";
                MessageBox.Show(this,message,"한글패치 v0.9.1",MessageBoxButtons.OK,MessageBoxIcon.Information);
            } catch(Exception ex){
                Report(0,"작업을 중단했습니다. 선택한 파일과 저장 위치를 확인하세요.");
                MessageBox.Show(this,ex.Message,"한글패치 v0.9.1",MessageBoxButtons.OK,MessageBoxIcon.Warning);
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

