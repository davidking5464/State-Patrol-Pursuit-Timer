
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Media;
using System.IO;
using System.Globalization;
[assembly: System.Reflection.AssemblyTitle("State Patrol Pursuit Timer")]
[assembly: System.Reflection.AssemblyDescription("State Patrol Pursuit Timing Overlay")]
[assembly: System.Reflection.AssemblyCompany("DavidKingTN | State Patrol Command")]
[assembly: System.Reflection.AssemblyProduct("State Patrol Pursuit Timer")]
[assembly: System.Reflection.AssemblyCopyright("Copyright \u00A9 2026 DavidKingTN. All rights reserved.")]
[assembly: System.Reflection.AssemblyTrademark("")]
[assembly: System.Reflection.AssemblyVersion("2.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("2.0.0.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("2.0.0")]

public class PursuitTimer : Form {
    [DllImport("user32.dll", SetLastError=true)] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    const int WM_HOTKEY=0x0312;
    readonly Stopwatch clock = new Stopwatch();
    readonly Timer refresh = new Timer();
    readonly NotifyIcon tray = new NotifyIcon();
    readonly Font heading = new Font("Segoe UI", 10, FontStyle.Bold);
    readonly Font small = new Font("Segoe UI", 8, FontStyle.Bold);
    readonly Font digits = new Font("Consolas", 35, FontStyle.Bold);
    readonly Color purple = Color.FromArgb(183,143,239);
    readonly Color green = Color.FromArgb(110,231,157);
    readonly Color red = Color.FromArgb(255,121,130);
    bool started=false, done=false, sound=true, dragging=false, resizing=false, locked=false;
    int initialWidth;
    const int BaseWidth=228, BaseHeight=132;
    Point dragStart, windowStart;
    string settings = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StatePatrolPursuitTimer", "settings-v2.txt");
    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams { get { var p=base.CreateParams; p.ExStyle |= 0x08000000 | 0x00000080; return p; } }
    public PursuitTimer() {
        Text="State Patrol Pursuit Timer v2.0"; FormBorderStyle=FormBorderStyle.None; ShowInTaskbar=false; TopMost=true;
        StartPosition=FormStartPosition.Manual; ClientSize=new Size(228,132); BackColor=Color.Magenta; TransparencyKey=Color.Magenta;
        DoubleBuffered=true; AutoScaleMode=AutoScaleMode.None;
        Rectangle area=Screen.PrimaryScreen.WorkingArea; Location=new Point(area.Right-Width-25,area.Top+35);
        try {
            string[] s=File.ReadAllText(settings).Split(',');
            SetWidth(int.Parse(s[2])); Opacity=Math.Max(0.30,Math.Min(1.0,int.Parse(s[3])/100.0));
            sound=bool.Parse(s[4]); locked=bool.Parse(s[5]);
            Point pos=new Point(int.Parse(s[0]),int.Parse(s[1]));
            if(Screen.GetWorkingArea(pos).Contains(new Rectangle(pos,Size))) Location=pos;
        } catch {}
        EnsureVisible();
        var menu=new ContextMenuStrip();
        menu.Items.Add("Start pursuit (F9)",null,delegate { StartPursuit(); });
        menu.Items.Add("Reset (F10)",null,delegate { ResetPursuit(); });
        menu.Items.Add("Hide / show (F11)",null,delegate { Toggle(); });
        menu.Items.Add(new ToolStripSeparator());
        var sizes=new ToolStripMenuItem("Overlay size");
        foreach(int percent in new int[]{60,75,100,125,150,200}) {
            int v=percent; var item=new ToolStripMenuItem(v+"%");
            item.Click+=delegate { SetWidth(BaseWidth*v/100); EnsureVisible(); SavePosition(); }; sizes.DropDownItems.Add(item);
        }
        sizes.DropDownOpening+=delegate { foreach(ToolStripMenuItem i in sizes.DropDownItems) i.Checked=(Math.Abs(Width-BaseWidth*int.Parse(i.Text.TrimEnd('%'))/100)<2); };
        menu.Items.Add(sizes);
        var opacityMenu=new ToolStripMenuItem("Opacity");
        foreach(int percent in new int[]{30,40,50,60,70,75,80,85,90,100}) {
            int v=percent; var item=new ToolStripMenuItem(v+"%");
            item.Click+=delegate { Opacity=v/100.0; SavePosition(); }; opacityMenu.DropDownItems.Add(item);
        }
        opacityMenu.DropDownOpening+=delegate { foreach(ToolStripMenuItem i in opacityMenu.DropDownItems) i.Checked=(Math.Abs(Opacity-int.Parse(i.Text.TrimEnd('%'))/100.0)<0.005); };
        menu.Items.Add(opacityMenu);
        var audio=new ToolStripMenuItem("Completion sound"); audio.Checked=sound; audio.CheckOnClick=true; audio.CheckedChanged+=delegate { sound=audio.Checked; SavePosition(); }; menu.Items.Add(audio);
        var lockItem=new ToolStripMenuItem("Lock position and size"); lockItem.Checked=locked; lockItem.CheckOnClick=true; lockItem.CheckedChanged+=delegate { locked=lockItem.Checked; Invalidate(); SavePosition(); }; menu.Items.Add(lockItem);
        menu.Items.Add("Restore default appearance",null,delegate { SetWidth(BaseWidth); Opacity=1; locked=false; lockItem.Checked=false; sound=true; audio.Checked=true; Rectangle r=Screen.PrimaryScreen.WorkingArea; Location=new Point(r.Right-Width-25,r.Top+35); EnsureVisible(); SavePosition(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("About v2.0",null,delegate { MessageBox.Show("State Patrol Pursuit Timer v2.0\n\nCreated by DavidKingTN\nState Patrol Command\n\nTwo-minute pursuit timing aid. Other PIT policy requirements still apply.","About",MessageBoxButtons.OK,MessageBoxIcon.Information); });
        menu.Items.Add("Exit",null,delegate { Close(); });
        ContextMenuStrip=menu; tray.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
this.Icon=tray.Icon; tray.Text="State Patrol Pursuit Timer v2.0"; tray.ContextMenuStrip=menu; tray.Visible=true; tray.DoubleClick+=delegate { Toggle(); };
        refresh.Interval=80; refresh.Tick+=delegate { if(started && !done && clock.Elapsed.TotalSeconds>=120) { done=true; clock.Stop(); if(sound) {
    Console.Beep(1500, 100);
    System.Threading.Thread.Sleep(75);
    Console.Beep(1500, 100);
    System.Threading.Thread.Sleep(75);
    Console.Beep(1500, 100);
    } } Invalidate(); }; refresh.Start();
        MouseDown+=delegate(object sender, MouseEventArgs e) { if(e.Button==MouseButtons.Left && !locked) { resizing=InGrip(e.Location); dragging=!resizing; dragStart=Cursor.Position; windowStart=Location; initialWidth=Width; Capture=true; } };
        MouseMove+=delegate(object sender, MouseEventArgs e) { Point p=Cursor.Position; if(resizing) { SetWidth(initialWidth+p.X-dragStart.X); } else if(dragging) { Location=new Point(windowStart.X+p.X-dragStart.X,windowStart.Y+p.Y-dragStart.Y); } else Cursor=(!locked && InGrip(e.Location))?Cursors.SizeNWSE:Cursors.Default; };
        MouseUp+=delegate { if(dragging || resizing) { dragging=false; resizing=false; Capture=false; EnsureVisible(); SavePosition(); } };
        MouseCaptureChanged+=delegate { if(!Capture && (dragging || resizing)) { dragging=false; resizing=false; EnsureVisible(); SavePosition(); } };
    }
    bool InGrip(Point p) { return p.X>=Width-24 && p.Y>=Height-24; }
    void SetWidth(int w) { w=Math.Max(136,Math.Min(456,w)); ClientSize=new Size(w,(int)Math.Round(w*(double)BaseHeight/BaseWidth)); Invalidate(); }
    void EnsureVisible() { Rectangle r=Screen.GetWorkingArea(this); Location=new Point(Math.Max(r.Left,Math.Min(Left,r.Right-Width)),Math.Max(r.Top,Math.Min(Top,r.Bottom-Height))); }
    void SavePosition() { try { Directory.CreateDirectory(Path.GetDirectoryName(settings)); File.WriteAllText(settings,Left+","+Top+","+Width+","+(int)Math.Round(Opacity*100)+","+sound+","+locked); } catch {} }
    protected override void OnShown(EventArgs e) { base.OnShown(e); string failed=""; if(!RegisterHotKey(Handle,1,0x4000,0x78)) failed+="F9 "; if(!RegisterHotKey(Handle,2,0x4000,0x79)) failed+="F10 "; if(!RegisterHotKey(Handle,3,0x4000,0x7A)) failed+="F11 "; if(failed!="") { tray.BalloonTipTitle="Hotkey unavailable"; tray.BalloonTipText=failed+"already in use. Use the tray menu instead."; tray.ShowBalloonTip(5000); } }
    protected override void WndProc(ref Message m) { if(m.Msg==WM_HOTKEY) { switch(m.WParam.ToInt32()) { case 1: StartPursuit(); break; case 2: ResetPursuit(); break; case 3: Toggle(); break; } } base.WndProc(ref m); }
    void StartPursuit() { if(started) return; started=true; done=false; clock.Restart(); Invalidate(); }
    void ResetPursuit() { clock.Reset(); started=false; done=false; Invalidate(); }
    void Toggle() { if(Visible) Hide(); else { Show(); Invalidate(); } }
    GraphicsPath Rounded(Rectangle r,int radius) { var p=new GraphicsPath(); int d=radius*2; p.AddArc(r.X,r.Y,d,d,180,90); p.AddArc(r.Right-d,r.Y,d,d,270,90); p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90); p.AddArc(r.X,r.Bottom-d,d,d,90,90); p.CloseFigure(); return p; }
    void Center(Graphics g,string s,Font f,Color c,Rectangle r) { using(var b=new SolidBrush(c)) using(var fmt=new StringFormat()) { fmt.Alignment=StringAlignment.Center; fmt.LineAlignment=StringAlignment.Center; fmt.FormatFlags=StringFormatFlags.NoWrap; g.DrawString(s,f,b,r,fmt); } }
    protected override void OnPaint(PaintEventArgs e) {
        var g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias; g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit; g.ScaleTransform(Width/(float)BaseWidth,Height/(float)BaseHeight);
        using(var p=Rounded(new Rectangle(1,1,225,129),12)) using(var b=new SolidBrush(Color.FromArgb(22,18,30))) using(var pen=new Pen(Color.FromArgb(97,63,140),1.5f)) { g.FillPath(b,p); g.DrawPath(pen,p); }
        Center(g,"STATE PATROL",heading,purple,new Rectangle(0,7,228,18));
        Center(g,"PURSUIT TIMER",small,Color.FromArgb(202,195,215),new Rectangle(0,25,228,14));
        int remaining=started ? Math.Max(0,(int)Math.Ceiling(120-clock.Elapsed.TotalSeconds)) : 120;
        if(done) remaining=0;
        Color status=done?green:started?red:purple;
        Center(g,String.Format("{0:00}:{1:00}",remaining/60,remaining%60),digits,done?green:Color.White,new Rectangle(0,39,228,51));
        double fraction=done?1:started?Math.Min(1,clock.Elapsed.TotalSeconds/120):0;
        using(var b=new SolidBrush(Color.FromArgb(54,44,68))) g.FillRectangle(b,16,94,196,5);
        using(var b=new SolidBrush(done?green:purple)) g.FillRectangle(b,16,94,(int)(196*fraction),5);
        Center(g,done?"PIT TIME MET":started?"PIT RESTRICTED":"READY  |  F9 TO START",small,status,new Rectangle(0,104,228,19));
        if(!locked) using(var pen=new Pen(Color.FromArgb(140,110,175),1.2f)) { g.DrawLine(pen,214,123,221,116); g.DrawLine(pen,218,124,222,120); }
    }
    protected override void OnFormClosed(FormClosedEventArgs e) { for(int i=1;i<=3;i++) UnregisterHotKey(Handle,i); refresh.Stop(); refresh.Dispose(); tray.Visible=false; tray.Dispose(); heading.Dispose(); small.Dispose(); digits.Dispose(); SavePosition(); base.OnFormClosed(e); }
    [STAThread] public static void Main() { Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new PursuitTimer()); }
}

