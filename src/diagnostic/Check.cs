using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

class Check : Form {
    const string TitleId = "4D53004A";
    static bool Is(string a, string b) {
        return String.Equals(a,b,StringComparison.OrdinalIgnoreCase);
    }
    static bool Regular(string path, bool directory) {
        FileAttributes a;
        try { a = File.GetAttributes(path); }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }
        if ((a & FileAttributes.ReparsePoint)!=0 || ((a & FileAttributes.Directory)!=0)!=directory)
            throw new IOException("연결된 경로나 파일 형식 때문에 검사할 수 없습니다.");
        return true;
    }
    static string Inspect(string input) {
        DirectoryInfo d = new DirectoryInfo(input);
        if (!Regular(d.FullName,true)) throw new IOException("선택한 폴더를 열 수 없습니다.");
        if (!Is(d.Name,"dvd")) {
            if (Is(d.Name,"TDATA")) {
                d = new DirectoryInfo(Path.Combine(d.FullName,TitleId));
                if (!Regular(d.FullName,true)) throw new IOException("TDATA 안에 판스온 폴더(4D53004A)가 없습니다.");
            }
            if (Regular(Path.Combine(d.FullName,"$u"),true))
                d = new DirectoryInfo(Path.Combine(d.FullName,"$u"));
            else if (!Is(d.Name,"$u"))
                throw new IOException(@"판스온 백업에서 $u 또는 그 안의 dvd 폴더를 선택하세요.");
            d = new DirectoryInfo(Path.Combine(d.FullName,"dvd"));
            if (!Regular(d.FullName,true)) throw new IOException(@"$u 안에 dvd 폴더가 없습니다. 파일 대조를 하지 못했습니다.");
        }
        var listed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var rows = new StringBuilder();
        int jp=0,ko=0,other=0,errors=0;
        bool quest=Regular(Path.Combine(d.FullName,"quest"),true);
        using(var r=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("refs.txt")))
        using(var sha=SHA256.Create()) {
            string line;
            while((line=r.ReadLine())!=null) {
                var parts=line.Split(' ');
                string rel=parts[0], part=rel.Substring(4);
                listed.Add(part);
                if (!quest && part.Contains(@"\")) continue;
                string filename=Path.Combine(d.FullName,part), label;
                try {
                    if (!Regular(filename,false)) continue;
                    string hash;
                    using(var f=File.OpenRead(filename))
                        hash=BitConverter.ToString(sha.ComputeHash(f)).Replace("-","").ToLowerInvariant();
                    if (hash==parts[1]) { jp++; label="일본판 일치"; }
                    else if (hash==parts[2]) { ko++; label="한글판 일치"; }
                    else { other++; label="두 기준과 다름"; }
                } catch(IOException) { errors++; label="검사 실패"; }
                  catch(UnauthorizedAccessException) { errors++; label="접근 거부"; }
                rows.AppendLine("["+label+"] "+rel);
            }
        }
        var report=new StringBuilder("판스온  |  v0.94 업데이트 파일 대조\r\n");
        if (d.Parent==null || !Is(d.Parent.Name,"$u"))
            report.AppendLine(@"※ 개별 dvd 폴더입니다. 원래 $u\dvd에서 복사한 폴더인지 확인하세요.");
        report.AppendFormat("우선 적용 대상 {0}개 중 {1}개 대조 완료   |   검사 실패 {2}개\r\n",listed.Count,jp+ko+other,errors);
        report.AppendFormat("일본판 일치 {0}개   |   한글판 일치 {1}개   |   두 기준과 다름 {2}개\r\n\r\n",jp,ko,other);
        if(rows.Length==0) report.AppendLine("우선 적용 대상과 경로가 겹치는 파일이 없습니다.");
        report.Append(rows);
        var extra=new List<string>();
        foreach(string sub in quest ? new []{"","quest"} : new []{""}) {
            foreach (var path in Directory.GetFiles(Path.Combine(d.FullName,sub))) {
                string part=Path.Combine(sub,Path.GetFileName(path));
                if (!listed.Contains(part) && Array.IndexOf(new[]{".bin",".dat",".pr2",".ps2",".rel",".gsl",".prs",".xvm",".fon"},Path.GetExtension(path).ToLowerInvariant())>=0)
                    extra.Add(@"dvd\"+part);
            }
        }
        if (extra.Count>0) {
            extra.Sort(StringComparer.OrdinalIgnoreCase);
            report.AppendLine("\r\n목록 밖의 관련 확장자 파일 (이름만 확인)");
            foreach (var name in extra) report.AppendLine(name);
        }
        report.AppendLine("\r\n대조만으로는 실제로 읽힌 파일이나 일본어가 나온 원인을 확정할 수 없습니다.");
        report.AppendLine(@"검사 범위는 dvd 및 dvd\quest입니다. 실행 파일, $c, 세이브는 검사하지 않습니다.");
        return report.ToString();
    }
    TextBox result = new TextBox();
    Button copy = new Button();
    Label state = new Label();
    static Color Navy=Color.FromArgb(19,42,69);
    static Color Blue=Color.FromArgb(12,91,175);
    void AddText(string s,int x,int y,int w,int h,float pt,Color fg,Color bg,bool bold) {
        var l=new Label {Text=s,Bounds=new Rectangle(x,y,w,h),BackColor=bg,ForeColor=fg,
            Font=new Font("Malgun Gothic",pt,bold ? FontStyle.Bold:FontStyle.Regular),
            TextAlign=ContentAlignment.MiddleLeft};
        Controls.Add(l);
    }
    void Style(Button b,string text,int x,int y,Color bg) {
        b.Text=text; b.Bounds=new Rectangle(x,y,152,38); b.BackColor=bg; b.ForeColor=Color.White;
        b.FlatStyle=FlatStyle.Flat; b.FlatAppearance.BorderSize=0; b.Cursor=Cursors.Hand; Controls.Add(b);
    }
    Check() {
        Text="판스온  |  업데이트 파일 대조"; Font=new Font("Malgun Gothic",10F);
        BackColor=Color.FromArgb(243,247,251); ForeColor=Navy; AutoScaleMode=AutoScaleMode.None;
        ClientSize=new Size(780,556); FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;
        AddText("     판스온    /    업데이트 파일 대조",0,0,552,68,15,Color.White,Navy,true);
        AddText("v0.94    ·    읽기 전용",552,0,228,68,11,Color.FromArgb(168,242,230),Navy,true);
        AddText(@"PC에 백업한 4D53004A, $u 또는 $u\dvd 폴더를 선택하거나 이 창에 끌어 놓으세요.",22,79,738,35,10,Navy,BackColor,false);
        Button choose=new Button(); Style(choose,"백업 폴더 선택",24,122,Blue);
        choose.Click+=delegate {
            using(var f=new FolderBrowserDialog {ShowNewFolderButton=false,Description=@"판스온 업데이트 백업 폴더를 선택하세요. (4D53004A, $u, dvd)"})
                if (f.ShowDialog(this)==DialogResult.OK) ShowReport(f.SelectedPath);
        };
        state.Bounds=new Rectangle(192,122,564,38); state.TextAlign=ContentAlignment.MiddleLeft;
        state.Text="파일을 변경하거나 전송하지 않습니다."; Controls.Add(state);
        result.Bounds=new Rectangle(24,178,732,293); result.Multiline=true; result.ReadOnly=true;
        result.BackColor=Color.White; result.ForeColor=Navy; result.ScrollBars=ScrollBars.Vertical;
        result.BorderStyle=BorderStyle.FixedSingle;
        result.Text="\r\n  경로가 같은 파일을 일본판 원본과 v0.94 한글판에 대조합니다.\r\n\r\n  검사 후 ‘결과 복사’를 누르면 결과를 공유할 수 있습니다.";
        Controls.Add(result);
        AddText("일본어가 나온 화면과 퀘스트 이름을 함께 알려 주시면 도움이 됩니다.",22,489,572,40,9.5F,Navy,BackColor,false);
        Style(copy,"결과 복사",604,490,Navy); copy.Enabled=false;
        copy.Click+=delegate {
            try { Clipboard.SetText(result.Text); state.Text="결과를 복사했습니다."; }
            catch (System.Runtime.InteropServices.ExternalException) { state.Text="복사할 수 없습니다. 결과를 선택하고 Ctrl+C를 눌러 주세요."; }
        };
        AllowDrop=true;
        DragEnter+=delegate(object sender, DragEventArgs e) { if(e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect=DragDropEffects.Copy; };
        DragDrop+=delegate(object sender, DragEventArgs e) {
            string[] paths=e.Data.GetData(DataFormats.FileDrop) as string[];
            if(paths!=null && paths.Length==1) ShowReport(paths[0]);
        };
    }
    void ShowReport(string dir) {
        copy.Enabled=false; UseWaitCursor=true;
        try { result.Text=Inspect(dir); state.Text="검사를 마쳤습니다. 아래에서 결과를 확인하세요."; copy.Enabled=true; }
        catch(Exception ex) { state.Text="검사를 마치지 못했습니다."; result.Text=ex.Message; }
        finally { UseWaitCursor=false; }
    }
    [STAThread] static int Main(string[] args) {
        if(args.Length==2 && args[0]=="--check") {
            using(var w=new StreamWriter(Console.OpenStandardOutput(),new UTF8Encoding(false))) {
                try { w.Write(Inspect(args[1])); return 0; }
                catch(Exception e) { w.WriteLine(e.Message); return 1; }
            }
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using(var app=new Check()) {
#if PREVIEW
            if (args.Length==3 && args[0]=="--preview") {
                app.Opacity=0; app.ShowInTaskbar=false; app.Show(); app.ShowReport(args[1]); app.Refresh();
                using(var b=new Bitmap(app.Width,app.Height)) {
                    app.DrawToBitmap(b,new Rectangle(Point.Empty,b.Size)); b.Save(args[2],System.Drawing.Imaging.ImageFormat.Png);
                }
                return 0;
            }
#endif
            if(args.Length==1) app.ShowReport(args[0]);
            Application.Run(app);
        }
        return 0;
    }
}
