using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly:AssemblyTitle("판타시스타 온라인 에피소드 I & II 한글패치")]
[assembly:AssemblyProduct("PSO Xbox 한글패치")]
[assembly:AssemblyVersion("0.85.0.0")]
[assembly:AssemblyFileVersion("0.85.0.0")]
[assembly:AssemblyInformationalVersion("0.85")]

namespace PSOKR {
    sealed class Patcher : Form {
        static readonly Color Ink=Color.FromArgb(13,34,63), Blue=Color.FromArgb(0,88,155),
            Muted=Color.FromArgb(66,88,112), Sky=Color.FromArgb(100,232,246),
            Paper=Color.FromArgb(245,249,253);
        readonly TextBox source, update, dest;
        readonly Label status;
        readonly ProgressBar progress;
        readonly Button go;
        bool busy;
        const string FileName="PSO_KR-v0.85.iso";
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
        TextBox Field(int y,string title,string note,int index) {
            Caption(title,32,y,232,26,15,Ink,true);
            Caption(note,263,y,435,26,13,Muted,false);
            var box=new TextBox{Bounds=new Rectangle(32,y+35,index==1?460:538,30),ForeColor=Ink,BorderStyle=BorderStyle.FixedSingle,
                Font=new Font("Malgun Gothic",16,FontStyle.Regular,GraphicsUnit.Pixel),ReadOnly=true,BackColor=Color.White};
            Controls.Add(box);
            Btn(index==2?"저장 위치":"파일 선택",582,y+31,106,34,Color.FromArgb(215,232,246),Blue,delegate{
                if(index==2){
                    using(var d=new SaveFileDialog{Filter="Xbox ISO (*.iso)|*.iso",FileName=FileName,Title="새 한글판 파일 경로",OverwritePrompt=false}){
                        if(source.Text.Length>0) d.InitialDirectory=Path.GetDirectoryName(source.Text);
                        if(d.ShowDialog(this)==DialogResult.OK) box.Text=d.FileName;
                    }
                } else using(var d=new OpenFileDialog{Title=title, CheckFileExists=true,
                    Filter=index==0?"Xbox ISO (*.iso)|*.iso":"기존 업데이트 또는 백업 (*.zip, *.xbe)|*.zip;*.xbe"}){
                    if(d.ShowDialog(this)==DialogResult.OK) {
                        box.Text=d.FileName;
                        if(index==0 && dest.Text.Length==0) dest.Text=Path.Combine(Path.GetDirectoryName(d.FileName),FileName);
                    }
                }
            });
            if(index==1) Btn("비우기",502,y+31,70,34,Color.FromArgb(230,237,244),Muted,delegate{box.Clear();});
            return box;
        }
        Patcher(){
            Text="판타시스타 온라인 에피소드 I & II  |  한글패치 v0.85";
            AutoScaleMode=AutoScaleMode.None;
            ClientSize=new Size(720,540);BackColor=Paper;
            StartPosition=FormStartPosition.CenterScreen;MaximizeBox=false;FormBorderStyle=FormBorderStyle.FixedSingle;
            Font=new Font("Malgun Gothic",14,FontStyle.Regular,GraphicsUnit.Pixel);
            var head=new Panel {Bounds=new Rectangle(0,0,720,106),BackColor=Ink};
            Controls.Add(head);
            head.Controls.Add(Caption("XBOX     /     EPISODE  I  &  II                                    ",30,13,445,25,13,Sky,true));
            head.Controls.Add(Caption("판타시스타 온라인",28,37,445,52,32,Color.White,true));
            head.Controls.Add(Caption("한글패치  v0.85",544,40,155,43,19,Sky,true));
            var strip=Caption("       필수    Xbox 시스템 언어를 반드시 일본어(日本語 / Japanese)로 설정하세요.",0,106,720,43,15,Ink,true);
            strip.BackColor=Color.FromArgb(198,245,247);
            source=Field(161,"01   일본판 원본 ISO","패치하지 않은 일본판 디스크 이미지를 선택하세요.",0);
            update=Field(240,"02   기존 Live 업데이트  (선택)","설치한 적이 없다면 비워 두세요.  ZIP 또는 XBE 지원",1);
            dest=Field(319,"03   새 한글판 ISO","업데이트를 지정하면 같은 이름의 ZIP도 생성합니다.",2);
            progress=new ProgressBar{Bounds=new Rectangle(32,410,656,10),Minimum=0,Maximum=100,Style=ProgressBarStyle.Continuous};
            Controls.Add(progress);
            status=Caption("원본은 그대로 보관됩니다. 빈 공간을 2GB 이상 확보하세요.",32,436,459,65,14,Muted,false);
            go=Btn("한글판 만들기",504,443,184,52,Blue,Color.White,Start);
            AcceptButton=go;
            FormClosing+=delegate(object sender,FormClosingEventArgs e){ if(busy && e.CloseReason==CloseReason.UserClosing) e.Cancel=true; };
        }
        void Report(int value,string message){
            if(InvokeRequired){ Invoke(new Action<int,string>(Report),value,message);return; }
            progress.Value=value; status.Text=message;
        }
        async void Start(){
            if(busy)return;
            string path=source.Text, target=dest.Text, tu=update.Text;
            busy=true;
            foreach(Control c in Controls) if(c is Button)c.Enabled=false;
            go.Text="작업 중…";
            try {
                await Task.Run(()=>Patch.Run(path,target,tu,Report));
                string message="저장 완료\n"+target+(tu.Length>0?"\n"+Path.ChangeExtension(target,".zip")+
                    "\n\n게임 종료 후 hakuX의 Import saves에서 새 ZIP을 한 번 적용하세요.":"");
                MessageBox.Show(this,message+"\n\nXbox 언어를 일본어로 설정하고 새 ISO로 시작하세요.","한글패치 v0.85",MessageBoxButtons.OK,MessageBoxIcon.Information);
            } catch(Exception ex){
                Report(0,"작업을 중단했습니다. 선택한 파일과 저장 위치를 확인하세요.");
                MessageBox.Show(this,ex.Message,"한글패치 v0.85",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            } finally {
                busy=false;
                foreach(Control c in Controls) if(c is Button)c.Enabled=true;
                go.Text="한글판 만들기";
            }
        }
        [STAThread]
        static int Main(string[] args) {
            if(args.Length>0 && args[0]=="--patch"){
                if(args.Length!=3 && args.Length!=4) return 2;
                try {
                    Patch.Run(args[1],args[2],args.Length==4?args[3]:"", delegate(int value,string s){ if(value%10==0)Console.WriteLine(s); });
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

