using System;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
[assembly:AssemblyTitle("판타시스타 온라인 에피소드 I & II 한글패치")]
[assembly:AssemblyProduct("PSO Xbox KR")]
[assembly:AssemblyVersion("0.931.2.0")]
[assembly:AssemblyFileVersion("0.931.2.0")]
namespace PSOKR {
    sealed class Window : Form {
        static readonly Color Ink=Color.FromArgb(16,36,59), Muted=Color.FromArgb(61,85,109),
            Blue=Color.FromArgb(0,86,151), Pale=Color.FromArgb(221,235,247), Mint=Color.FromArgb(193,246,241);
        static Font Face(int px,bool bold=false){return new Font("Malgun Gothic",px,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);}
        readonly TextBox source, target;
        readonly ProgressBar progress;
        readonly Label status;
        readonly Button go;
        bool busy;
        Label LabelAt(string s,int x,int y,int w,int h,int size,Color color,bool bold=false){
            var lab=new Label{Text=s,Bounds=new Rectangle(x,y,w,h),Font=Face(size,bold),UseMnemonic=false,
                ForeColor=color,TextAlign=ContentAlignment.MiddleLeft,BackColor=Color.Transparent};
            Controls.Add(lab);return lab;
        }
        Button ButtonAt(string s,int x,int y,int w,int h,Action action,bool primary=false){
            var b=new Button{Text=s,Bounds=new Rectangle(x,y,w,h),Font=Face(primary?16:14,true),BackColor=primary?Blue:Pale,
                ForeColor=primary?Color.White:Blue,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
            b.FlatAppearance.BorderSize=0;b.Click+=delegate{action();};Controls.Add(b);return b;
        }
        TextBox Field(int y,int w){
            var t=new TextBox{Bounds=new Rectangle(30,y,w,28),Font=Face(15),ReadOnly=true,BackColor=Color.White,
                ForeColor=Ink,BorderStyle=BorderStyle.FixedSingle};
            Controls.Add(t);return t;
        }
        static string FolderPicker(string title){
            using(var d=new FolderBrowserDialog{Description=title,ShowNewFolderButton=true}){
                return d.ShowDialog()==DialogResult.OK?d.SelectedPath:null;
            }
        }
        void SelectSource(string path){
            if(string.IsNullOrWhiteSpace(path))return;
            source.Text=path;
            var parent=Path.GetDirectoryName(path);
            if(!string.IsNullOrEmpty(parent))target.Text=Path.Combine(parent,Direct.Output);
        }
        Window(){
            Text="판타시스타 온라인 에피소드 I & II  |  "+Direct.Version;
            ClientSize=new Size(736,535);BackColor=Color.FromArgb(248,251,254);
            FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
            AutoScaleMode=AutoScaleMode.None;Font=Face(14);
            var head=new Panel{Bounds=new Rectangle(0,0,736,95),BackColor=Ink};Controls.Add(head);
            head.Controls.Add(LabelAt("XBOX     /     EPISODE  I  &  II",29,10,430,24,13,Mint,true));
            head.Controls.Add(LabelAt("판타시스타 온라인 한글패치 · 시험판",26,32,540,49,30,Color.White,true));
            head.Controls.Add(LabelAt(Direct.Version,581,37,148,39,18,Mint,true));
            var notice=LabelAt("      Xbox 시스템과 게임 언어를 일본어로 설정하세요.   기존 세이브와 업데이트는 보존하세요.",0,95,736,44,15,Ink,true);
            notice.BackColor=Mint;
            LabelAt("01   입력",29,155,130,25,15,Ink,true);
            LabelAt("일본판 원본 ISO 또는 v0.93·v0.931 한글 ISO 및 게임 폴더 (Direct 1 포함)",154,155,560,25,14,Muted);
            source=Field(189,454);
            ButtonAt("ISO 선택",495,185,100,35,delegate{
                using(var d=new OpenFileDialog{Filter="Xbox ISO (*.iso)|*.iso",Title="일본판 원본 또는 v0.93 한글판 ISO"}){
                    if(d.ShowDialog(this)==DialogResult.OK)SelectSource(d.FileName);
                }
            });
            ButtonAt("폴더 선택",604,185,102,35,delegate{SelectSource(FolderPicker("dvd 폴더와 pso_kr.xbe가 있는 게임 폴더를 선택하세요."));});
            LabelAt("02   저장 위치",29,237,130,25,15,Ink,true);
            LabelAt("여유 공간 4GB 이상  ·  원본은 보존하고 새 폴더에 두 가지 결과를 만듭니다.",154,237,560,25,14,Muted);
            target=Field(272,550);
            ButtonAt("위치 변경",592,268,114,35,delegate{
                string parent=FolderPicker("결과물을 저장할 상위 폴더를 선택하세요.");
                if(parent!=null)target.Text=Path.Combine(parent,Direct.Output);
            });
            var help=new Panel{Bounds=new Rectangle(30,321,676,83),BackColor=Color.FromArgb(232,241,250)};
            Controls.Add(help);
            help.Controls.Add(LabelAt("HDD 실행",16,9,112,28,14,Blue,true));
            help.Controls.Add(LabelAt("PSO_KR0931_Data 폴더 전체를 복사하고 default.xbe를 실행하세요.",132,9,535,28,14,Ink));
            help.Controls.Add(LabelAt("ISO 실행",16,43,112,28,14,Blue,true));
            help.Controls.Add(LabelAt("PSO_KR-v0.931-Data.iso를 선택하세요. 기존 업데이트는 그대로 두세요.",132,43,535,28,14,Ink));
            progress=new ProgressBar{Bounds=new Rectangle(30,422,676,9)};Controls.Add(progress);
            status=LabelAt("기존 업데이트와 DLC를 유지하는 한글 데이터 우선 시험판입니다.\n게임을 플레이하려면 Xbox Live 가입 및 로그인이 필요합니다.",30,445,470,65,14,Muted);
            go=ButtonAt("두 가지 모두 만들기",518,452,188,52,Start,true);
            FormClosing+=delegate(object s,FormClosingEventArgs e){if(busy&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
        }
        void Report(int value,string s){
            if(InvokeRequired){Invoke(new Action<int,string>(Report),value,s);return;}
            progress.Value=value;status.Text=s;
        }
        async void Start(){
            if(busy)return;
            string input=source.Text, output=target.Text;
            busy=true;go.Text="작업 중…";
            foreach(Control c in Controls)if(c is Button)c.Enabled=false;
            try {
                await Task.Run(()=>Direct.Build(input,output,Report));
                MessageBox.Show(this,"두 가지 결과를 검증했습니다.\n\n"+output+
                    "\n\n실행 방식에 맞는 한 가지만 새 위치에 복사하세요.\n기존 게임이나 세이브에 덮어쓰지 마세요.",
                    Direct.Version,MessageBoxButtons.OK,MessageBoxIcon.Information);
            } catch(Exception e){
                Report(0,"작업을 중단했습니다. 원본과 저장 위치를 확인하세요.");
                MessageBox.Show(this,e.Message,Direct.Version,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            } finally {
                busy=false;go.Text="두 가지 모두 만들기";
                foreach(Control c in Controls)if(c is Button)c.Enabled=true;
            }
        }
        static void Log(int n,string msg){if(n%10==0)Console.WriteLine(msg);}
        [STAThread] static int Main(string[] args){
            try {
                if(args.Length==3&&args[0]=="--patch"){Patch.Run(args[1],args[2],Log);return 0;}
                if(args.Length==3&&args[0]=="--build"){Direct.Build(args[1],args[2],Log);return 0;}
                if(args.Length==2&&args[0]=="--check"){Direct.Check(args[1],Log);return 0;}
                Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
                using(var form=new Window()){
                    if(args.Length==2&&args[0]=="--preview"){
                        using(var bmp=new Bitmap(form.ClientSize.Width,form.ClientSize.Height)){
                            form.FormBorderStyle=FormBorderStyle.None;form.ClientSize=bmp.Size;
                            form.Opacity=0;form.ShowInTaskbar=false;form.Show();form.Refresh();
                            form.DrawToBitmap(bmp,new Rectangle(Point.Empty,bmp.Size));
                            using(var f=new FileStream(args[1],FileMode.CreateNew))bmp.Save(f,System.Drawing.Imaging.ImageFormat.Png);
                        }
                    } else if(args.Length==0)Application.Run(form);else return 2;
                }
                return 0;
            }catch(Exception e){Console.Error.WriteLine(e.Message);return 1;}
        }
    }
}
