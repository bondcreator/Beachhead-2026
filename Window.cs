using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Media;
using System.Reflection;
[assembly:AssemblyTitle("Beachhead 2026")]
[assembly:AssemblyProduct("Beachhead 2026")]
partial class Coast : Form {
    [DllImport("opengl32.dll")] static extern void glEnable(int v);
    [DllImport("opengl32.dll")] static extern void glDisable(int v);
    [DllImport("opengl32.dll")] static extern void glBlendFunc(int a,int b);
    [DllImport("opengl32.dll")] static extern void glClear(int mask);
    [DllImport("opengl32.dll")] static extern void glViewport(int x,int y,int w,int h);
    [DllImport("opengl32.dll")] static extern void glMatrixMode(int m);
    [DllImport("opengl32.dll")] static extern void glLoadIdentity();
    [DllImport("opengl32.dll")] static extern void glPushMatrix();
    [DllImport("opengl32.dll")] static extern void glPopMatrix();
    [DllImport("opengl32.dll")] static extern void glTranslated(double x,double y,double z);
    [DllImport("opengl32.dll")] static extern void glRotated(double a,double x,double y,double z);
    [DllImport("opengl32.dll")] static extern void glScaled(double x,double y,double z);
    [DllImport("opengl32.dll")] static extern void glOrtho(double x,double w,double y,double h,double n,double f);
    [DllImport("opengl32.dll")] static extern void glFrustum(double x,double w,double y,double h,double n,double f);
    [DllImport("opengl32.dll")] static extern void glBegin(int mode);
    [DllImport("opengl32.dll")] static extern void glEnd();
    [DllImport("opengl32.dll")] static extern void glColor4ub(byte r,byte g,byte b,byte a);
    [DllImport("opengl32.dll")] static extern void glVertex2d(double x,double y);
    [DllImport("opengl32.dll")] static extern void glTexCoord2d(double x,double y);
    [DllImport("opengl32.dll")] static extern void glBindTexture(int target,int id);
    [DllImport("opengl32.dll")] static extern void glTexParameteri(int t,int k,int v);
    [DllImport("opengl32.dll")] static extern void glTexImage2D(int t,int l,int c,int w,int h,int b,int f,int type,IntPtr data);
    [DllImport("opengl32.dll")] static extern void glInterleavedArrays(int fmt,int stride,IntPtr p);
    [DllImport("opengl32.dll")] static extern void glDrawArrays(int m,int start,int count);
    [DllImport("opengl32.dll")] static extern void glNewList(int id,int mode);
    [DllImport("opengl32.dll")] static extern void glEndList();
    [DllImport("opengl32.dll")] static extern void glCallList(int id);
    [DllImport("opengl32.dll")] static extern void glReadPixels(int x,int y,int w,int h,int fmt,int type,IntPtr p);
    [DllImport("opengl32.dll")] static extern IntPtr wglCreateContext(IntPtr dc);
    [DllImport("opengl32.dll")] static extern bool wglMakeCurrent(IntPtr dc,IntPtr rc);
    [DllImport("opengl32.dll")] static extern bool wglDeleteContext(IntPtr rc);
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr w);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr w,IntPtr d);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("gdi32.dll")] static extern int ChoosePixelFormat(IntPtr d,byte[] fmt);
    [DllImport("gdi32.dll")] static extern bool SetPixelFormat(IntPtr d,int n,byte[] fmt);
    [DllImport("gdi32.dll")] static extern bool SwapBuffers(IntPtr d);
    [DllImport("opengl32.dll", CharSet=CharSet.Ansi,ExactSpelling=true)] static extern IntPtr wglGetProcAddress(string name);
    delegate bool SwapInterval(int interval);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool EnumDisplaySettings(string name,int mode,[In,Out] byte[] config);
    [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
    [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint ms);
    [StructLayout(LayoutKind.Sequential)]
    struct RawDevice {public ushort page,usage;public uint flags;public IntPtr window;}
    [DllImport("user32.dll")] static extern bool RegisterRawInputDevices(RawDevice[] devices,uint count,uint size);
    [DllImport("user32.dll")] static extern uint GetRawInputData(IntPtr packet,uint command,[Out] byte[] buffer,ref uint size,uint header);
    readonly byte[] packet=new byte[64];
    bool rawInput,refreshDirty=true,vsync;
    int fps,hz=60;
    void RefreshRate(){
        // Unicode DEVMODEW: dmSize at 68, dmDisplayFrequency at 184.
        byte[] mode=new byte[220];mode[68]=220;
        int rate=EnumDisplaySettings(Screen.FromHandle(Handle).DeviceName,-1,mode)?BitConverter.ToInt32(mode,184):0;
        if(rate>1)hz=rate;
        refreshDirty=false;
    }
    void Aim(int x,int y){
        double gain=scope?.00065:.00265;
        yaw=(yaw+x*gain)%(2*Math.PI);
        pitch=Clamp(pitch-y*gain,-.79,1.25);
    }
    protected override void WndProc(ref Message m){
        if(m.Msg==0x007E||m.Msg==0x0232)refreshDirty=true;
        if(m.Msg==0x00FF&&locked&&rawInput){
            uint size=(uint)packet.Length;
            int offset=8+2*IntPtr.Size;
            // Relative RAWMOUSE packets preserve sub-frame movement without cursor warping.
            uint n=GetRawInputData(m.LParam,0x10000003,packet,ref size,(uint)offset);
            if(n>=offset+24&&n<=packet.Length&&BitConverter.ToInt32(packet,0)==0){
                if((packet[offset]&1)==0)Aim(BitConverter.ToInt32(packet,offset+12),BitConverter.ToInt32(packet,offset+16));
                else{rawInput=false;Cursor.Position=pivot;}
            }
        }
        base.WndProc(ref m);
    }
    protected override CreateParams CreateParams {get{var p=base.CreateParams;p.ClassStyle|=32;return p;}}
    IntPtr dc,rc;
    Dictionary<string,int> meshes=new Dictionary<string,int>();
    Dictionary<string,SoundPlayer> audio=new Dictionary<string,SoundPlayer>();
    void LoadPack(bool graphics){
        using(var r=new BinaryReader(new GZipStream(Assembly.GetExecutingAssembly().GetManifestResourceStream("data.gz"),CompressionMode.Decompress))){
            for(int i=1;i<=5;i++){
                var w=weapons[i]=new Weapon();
                w.name=r.ReadString();w.kind=r.ReadString();w.mag=r.ReadInt32();w.delay=r.ReadSingle();w.damage=r.ReadInt32();
                w.tips=new V[r.ReadInt32()];
                for(int j=0;j<w.tips.Length;j++)w.tips[j]=new V(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            }
            if(!graphics)return;
            int n=r.ReadInt32();
            for(int i=0;i<n;i++){
                string k=r.ReadString();var s=new SoundPlayer(new MemoryStream(r.ReadBytes(r.ReadInt32())));
                s.Load();audio[k]=s;
            }
            n=r.ReadInt32();
            for(int i=1;i<=n;i++){
                string k=r.ReadString();int count=r.ReadInt32();
                var pin=GCHandle.Alloc(r.ReadBytes(count*16),GCHandleType.Pinned);
                glInterleavedArrays(0x2a23,16,pin.AddrOfPinnedObject());
                glNewList(i,0x1300);glDrawArrays(4,0,count);glEndList();
                pin.Free();meshes[k]=i;
            }
        }
    }
    readonly Dictionary<string,long> lastCue=new Dictionary<string,long>();
    void Sound(string k){
        if(test||!audio.ContainsKey(k))return;
        long now=Stopwatch.GetTimestamp(),last;
        if(lastCue.TryGetValue(k,out last)&&now-last<Stopwatch.Frequency/(k=="enemy"?9:25))return;
        lastCue[k]=now;
        try{audio[k].Play();}catch(InvalidOperationException){}
    }
    bool test,locked;
    Point pivot;
    double mx,my,W;
    bool playing {get{return state=="play"||state=="ready";}}
    void FocusMouse(){
        if(locked==playing)return;
        locked=playing;
        if(locked){
            Cursor.Hide();pivot=PointToScreen(new Point(ClientSize.Width/2,ClientSize.Height/2));
            Cursor.Position=pivot;
            Cursor.Clip=RectangleToScreen(ClientRectangle);
        }else{Cursor.Clip=Rectangle.Empty;Cursor.Show();}
    }
    void Pause(){
        if(playing){saved=state;state="pause";fire=scope=false;}
        else if(state=="pause")state=saved;
        else if(state=="dev")state=prior;
        FocusMouse();
    }
    Coast(){
        Text="Beachhead 2026";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ClientSize=new Size(1280,720);MinimumSize=new Size(850,540);
        StartPosition=FormStartPosition.CenterScreen;
        SetStyle(ControlStyles.Opaque|ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint,true);
        Deactivate+=(o,e)=>{if(playing&&!test)Pause();};
        LocationChanged+=(o,e)=>{refreshDirty=true;};
        Resize+=(o,e)=>{if(locked&&WindowState!=FormWindowState.Minimized){
            pivot=PointToScreen(new Point(ClientSize.Width/2,ClientSize.Height/2));
            Cursor.Clip=RectangleToScreen(ClientRectangle);
        }};
        KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Escape)Pause();};
        MouseMove+=(o,e)=>{
            if(locked){
                if(rawInput)return;
                Point p=Cursor.Position;
                if(p!=pivot){
                    Aim(p.X-pivot.X,p.Y-pivot.Y);
                    Cursor.Position=pivot;
                }
            }else{mx=e.X*W/ClientSize.Width;my=e.Y*900.0/ClientSize.Height;}
        };
        MouseDown+=(o,e)=>{
            if(e.Button==MouseButtons.Middle){Pause();return;}
            if(playing){
                if(e.Button==MouseButtons.Left){fire=true;if(state=="play"&&cool<=0&&reload<=0)Shoot();}
            }else if(e.Button==MouseButtons.Left){
                foreach(var b in buttons)if(b.Item1.Contains((float)(e.X*W/ClientSize.Width),(float)(e.Y*900.0/ClientSize.Height))){ActionKey(b.Item2);break;}
            }
            FocusMouse();
        };
        MouseUp+=(o,e)=>{if(e.Button==MouseButtons.Left)fire=false;if(e.Button==MouseButtons.Right)scope=false;};
    }
    void Init(){
        dc=GetDC(Handle);
        byte[] f=new byte[40];f[0]=40;f[2]=1;f[4]=37;f[9]=32;f[23]=24;
        int id=ChoosePixelFormat(dc,f);
        if(id==0||!SetPixelFormat(dc,id,f)||!wglMakeCurrent(dc,rc=wglCreateContext(dc)))throw new Exception("OpenGL graphics are unavailable.");
        RefreshRate();
        IntPtr set=wglGetProcAddress("wglSwapIntervalEXT");
        if(set.ToInt64()>3)vsync=((SwapInterval)Marshal.GetDelegateForFunctionPointer(set,typeof(SwapInterval)))(1);
        rawInput=RegisterRawInputDevices(new[]{new RawDevice{page=1,usage=2,window=Handle}},1,(uint)Marshal.SizeOf(typeof(RawDevice)));
        glBlendFunc(770,771);LoadPack(true);Equip(1);
    }
    bool running=true;
    protected override void OnFormClosing(FormClosingEventArgs e){running=false;base.OnFormClosing(e);}
    void Run(bool preview,bool bench){
        test=preview||bench;
        if(!preview)WindowState=FormWindowState.Maximized;
        Show();Init();
        if(bench){
            random=new Random(314);god=true;StartWave(5);state="play";
            for(int i=0;i<500;i++)Tick(.01);
        }
        Stopwatch sw=Stopwatch.StartNew();
        double last=0,deadline=0,sample=0,start=0;
        int frame=0,frames=0,total=0;
        bool timer=timeBeginPeriod(1)==0;
        try{
            while(running){
                Application.DoEvents();if(!running)break;
                if(WindowState==FormWindowState.Minimized&&!test){System.Threading.Thread.Sleep(80);continue;}
                if(refreshDirty){RefreshRate();deadline=0;}
                // A blocking swap normally paces the loop. Bound the lead to one frame
                // if a driver overrides VSync, without waiting twice on synchronized drivers.
                double now=sw.Elapsed.TotalSeconds;
                double period=1.0/hz;
                if(!preview&&deadline>now){
                    if(deadline-now>.0017)System.Threading.Thread.Sleep(1);
                    else System.Threading.Thread.SpinWait(40);
                    continue;
                }
                deadline=Math.Max(deadline+period,now-(vsync?period:0));
                double dt=Math.Min(.1,now-last);last=now;
                if(preview){Preview(frame);if(frame==7)break;}
                else{
                    if(bench){yaw=now*1.32;fire=true;}
                    while(dt>0){double h=Math.Min(dt,1.0/120);Tick(h);dt-=h;}
                    if(!bench)FocusMouse();
                }
                Render();
                if(preview)CaptureFrame(frame++);
                SwapBuffers(dc);
                double end=sw.Elapsed.TotalSeconds;
                frames++;
                if(end-sample>=.5){fps=(int)Math.Round(frames/(end-sample));frames=0;sample=end;}
                if(bench&&end>.6){
                    if(start==0)start=end;else total++;
                    if(end-start>=5){
                        File.WriteAllText("bench.txt",String.Format("Wave 5, {0}x{1}, {2} Hz, VSync request accepted={3}, {4:F1} FPS ({5} swaps in {6:F3} s)",ClientSize.Width,ClientSize.Height,hz,vsync,total/(end-start),total,end-start));
                        break;
                    }
                }
            }
        }finally{
            if(timer)timeEndPeriod(1);
            if(locked){Cursor.Clip=Rectangle.Empty;Cursor.Show();}
            wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);wglDeleteContext(rc);
            if(!IsDisposed)ReleaseDC(Handle,dc);
        }
    }
    void CaptureFrame(int i){
        using(var img=new Bitmap(ClientSize.Width,ClientSize.Height)){
            var p=img.LockBits(ClientRectangle,ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
            glReadPixels(0,0,img.Width,img.Height,0x80e1,5121,p.Scan0);img.UnlockBits(p);
            img.RotateFlip(RotateFlipType.RotateNoneFlipY);img.Save("native"+i+".png",ImageFormat.Png);
        }
    }
    [STAThread] static int Main(string[] args){
        SetProcessDPIAware();
        bool check=args.Length>0;
        try{using(var g=new Coast()){
            if(check&&args[0]=="--verify"){g.LoadPack(false);g.Verify();}
            else g.Run(check&&args[0]=="--preview",check&&args[0]=="--bench");
        }return 0;}
        catch(Exception e){if(check)File.WriteAllText("test-error.txt",e.ToString());else MessageBox.Show(e.Message,"Beachhead 2026");return 1;}
    }
}

