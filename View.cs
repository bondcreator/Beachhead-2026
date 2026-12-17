using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
partial class Coast {
    const int gold=0xffba36,paper=0xfff4d8,ink=0x10181b,red=0xff6043,muted=0xc4cfbc;
    double focal;
    V frontAxis,horizontalAxis,verticalAxis;
    bool InView(V p,double radius){
        V rel=p-eye;
        double z=rel.Dot(frontAxis);
        return z+radius>0 && Math.Abs(rel.Dot(horizontalAxis))<Math.Max(0,z)*W*.5/focal+radius*1.5
            && Math.Abs(rel.Dot(verticalAxis))<Math.Max(0,z)*450/focal+radius*1.5;
    }
    Dictionary<string,int[]> labels=new Dictionary<string,int[]>();
    void Colorize(int c,int a=255){glColor4ub((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)a);}
    void Rect(double x,double y,double w,double h,int c,int a=255){
        Colorize(c,a);glBegin(7);glVertex2d(x,y);glVertex2d(x+w,y);glVertex2d(x+w,y+h);glVertex2d(x,y+h);glEnd();
    }
    void Ring(double x,double y,double r,double inner,int c,int a=255){
        Colorize(c,a);glBegin(5);
        int n=r>60?100:18;
        for(int i=0;i<=n;i++){
            double u=Math.Cos(i*2*pi/n),v=Math.Sin(i*2*pi/n);
            glVertex2d(x+u*r,y+v*r);glVertex2d(x+u*inner,y+v*inner);
        }glEnd();
    }
    void Line(double x,double y,double u,double v,double width,int c,int alpha=255){
        glPushMatrix();glTranslated(x,y,0);glRotated(Math.Atan2(v-y,u-x)*deg,0,0,1);
        Rect(0,-width/2,Math.Sqrt((u-x)*(u-x)+(v-y)*(v-y)),width,c,alpha);glPopMatrix();
    }
    void Label(double x,double y,string msg,int size,int c=paper,int align=0,bool big=false){
        string key=size+"|"+big+msg;int[] data;
        if(!labels.TryGetValue(key,out data)){
            int id=labels.Count+1,w=1,h=1;
            using(var font=new Font(big?"Impact":"Consolas",size,big?FontStyle.Regular:FontStyle.Bold,GraphicsUnit.Pixel))
            using(var temp=new Bitmap(1,1))
            using(var m=Graphics.FromImage(temp)){
                var dim=m.MeasureString(msg,font,4096,StringFormat.GenericTypographic);
                while(w<dim.Width+8)w*=2;while(h<dim.Height+8)h*=2;
                using(var image=new Bitmap(w,h,PixelFormat.Format32bppArgb)){
                    using(var g=Graphics.FromImage(image)){
                        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                        g.DrawString(msg,font,Brushes.White,2,2,StringFormat.GenericTypographic);
                    }
                    var ptr=image.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
                    glBindTexture(3553,id);
                    glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
                    glTexImage2D(3553,0,4,w,h,0,0x80e1,5121,ptr.Scan0);image.UnlockBits(ptr);
                }
                data=new[]{id,w,h,(int)dim.Width,(int)dim.Height};labels[key]=data;
            }
        }
        x=Math.Round(x-2-data[3]*align*.5);y=Math.Round(y-2-data[4]*.5);
        glEnable(3553);glBindTexture(3553,data[0]);Colorize(c);glBegin(7);
        glTexCoord2d(0,0);glVertex2d(x,y);glTexCoord2d(1,0);glVertex2d(x+data[1],y);
        glTexCoord2d(1,1);glVertex2d(x+data[1],y+data[2]);glTexCoord2d(0,1);glVertex2d(x,y+data[2]);
        glEnd();glDisable(3553);
    }
    void Ortho(){
        glDisable(2929);glEnable(3042);glMatrixMode(5889);glLoadIdentity();glOrtho(0,W,900,0,-1,1);
        glMatrixMode(5888);glLoadIdentity();
    }
    void Mesh(string k,V p,double a=0,double s=1,double rx=0,double sy=0,double sz=0){
        glPushMatrix();glTranslated(p.x,p.y,p.z);glRotated(a*deg,0,0,1);glRotated(rx*deg,1,0,0);
        glScaled(s,sy==0?s:sy,sz==0?s:sz);glCallList(meshes[k]);glPopMatrix();
    }
    void World(bool home){
        glBegin(7);Colorize(0x4279b5);glVertex2d(0,0);glVertex2d(W,0);
        Colorize(0xfff3ce);glVertex2d(W,900);glVertex2d(0,900);glEnd();
        glDisable(3042);glEnable(2929);
        focal=Math.Max(W*.596,630)*(scope&&!home?3.5:1);
        double dx=.045*W*.5/focal,dy=.045*450/focal;
        glMatrixMode(5889);glLoadIdentity();glFrustum(-dx,dx,-dy,dy,.045,1450);
        glMatrixMode(5888);glLoadIdentity();glRotated(-90,1,0,0);glPushMatrix();
        glRotated(-(home?.034:pitch)*deg,1,0,0);glRotated((home?.22:yaw)*deg,0,0,1);glTranslated(0,0,home?-2.08:-3.4);
        glCallList(meshes["sky"]);glCallList(meshes["backdrop"]);glCallList(meshes["terrain"]);glCallList(meshes["details"]);
        if(home){
            Mesh("tank",new V(7,9),2.69);Aircraft("heli",new V(17,32,11),2.25,1);
            Mesh("jeep",new V(2.2,14),3.6);Mesh("rifle0",new V(2.8,5.3),3.38,1.06);
            Mesh("smg2",new V(5,5.7),2.52);Mesh("heavy1",new V(8,7),2.8);
            Aircraft("plane",new V(34,39,14),2.8,.68);Aircraft("plane",new V(48,44,21),2.8,.55);
            Mesh("shade",new V(2.8,5.3,.08),0,1.6,0,2,.07);
            Mesh("shade",new V(5,5.7,.08),0,1.6,0,2,.07);
            Mesh("shade",new V(7,9,.08),0,4,0,5,.07);
        }else{
            foreach(var e in units){
                if(!InView(e.center,e.air?10:e.k=="man"&&e.p.z==0?2:5))continue;
                double a=pi-e.a;
                if(e.fall<=0){
                    Mesh("shade",new V(e.p.x,e.p.y,.08),a,e.rad*2,0,e.rad*2.4,.06);
                    if(e.k=="man"&&e.p.z>0)Mesh("chute",e.p,a);
                }
                if(e.air)Aircraft(e.k,e.p,a,e.fall>0?e.fall:1);
                else Mesh(e.k=="man"?e.kit+((int)e.step%4):e.k,e.p,a,e.fall>0?e.fall:1);
            }
            foreach(var f in effects){
                if(!InView(f.p,f.k=="hole"?6:2))continue;
                if(f.k=="body"){
                    double a=.77-f.life;
                    Mesh(f.mesh,f.p-up*(Math.Max(0,a-.47)*4),pi-f.a,1,Math.Min(pi/2,a*3.65));
                }else if(f.k=="hole"){
                    double d=Math.Sin(pi*f.life/1.24)*6;
                    Mesh("void",f.p,0,d);Mesh("violet",f.p,t*6,d*1.7,.35,d*1.15,.19);
                }else Mesh(f.k,f.p,f.life*22,f.size);
            }
        }
        glPopMatrix();
        if(!home&&!scope){
            Mesh("gun"+index,new V(0,-recoil*.38,-Math.Sin(reload*pi/1.16)*.17),0,1,recoil*.28);
            if(recoil>.06)Mesh(gun.kind=="orb"?"violet":"spark",tip,0,.12);
        }
        Ortho();
    }
    V Project(V p){
        V v=p-eye;double d=v.Dot(frontAxis);
        return new V(W/2+focal*v.Dot(horizontalAxis)/Math.Max(.01,d),450-focal*v.Dot(verticalAxis)/Math.Max(.01,d),d);
    }
    void Hud(){
        double h=W/2;
        foreach(var b in shots){
            V p=Project(b.p),o=Project(b.tail);if(p.z<.08||p.x< -50||p.x>W+50||p.y< -50||p.y>950)continue;
            double r=Clamp(focal*.079/p.z,2.8,7)*(b.k=="rocket"||b.k=="orb"?2.3:1);
            int col=b.k=="orb"?0x9950ff:b.k=="enemy"?0xff3612:0xffa817;
            if(o.z>.08){Line(o.x,o.y,p.x,p.y,r*2,col,112);Line(o.x,o.y,p.x,p.y,r,col);Line(o.x,o.y,p.x,p.y,r*.38,paper);}
            Ring(p.x,p.y,r*1.7,0,col,94);Ring(p.x,p.y,r,0,b.k=="orb"?0x30214b:paper);
        }
        foreach(var e in units){
            if(e.fall>0)continue;
            V p=Project(e.center+up*(e.k=="man"?1.55:e.rad+1));
            if(p.z>0&&p.x>30&&p.x<W-30&&p.y>100&&p.y<796){
                Colorize(red);glBegin(4);glVertex2d(p.x-6,p.y-6);glVertex2d(p.x+6,p.y-6);glVertex2d(p.x,p.y+1);glEnd();
                if(e.hp<e.max){Rect(p.x-21,p.y-15,42,5,ink);Rect(p.x-20,p.y-14,40*e.hp/e.max,3,red);}
            }else{
                double x=p.z>0?p.x-h:Math.Sin(e.a-yaw),y=p.z>0?p.y-450:-Math.Cos(e.a-yaw);
                double f=Math.Min((h-40)/Math.Max(.001,Math.Abs(x)),327/Math.Max(.001,Math.Abs(y)));
                glPushMatrix();glTranslated(h+x*f,450+y*f,0);glRotated(Math.Atan2(y,x)*deg,0,0,1);
                Colorize(red);glBegin(4);glVertex2d(16,0);glVertex2d(-8,-10);glVertex2d(-8,10);glEnd();glPopMatrix();
            }
        }
        if(scope){
            Ring(h,450,W+900,370,ink,242);Rect(h-370,449,740,2,ink);Rect(h-1,80,2,740,ink);
            for(int i=-6;i<=6;i++)Rect(h+45*i,441,2,18,ink);
        }else for(int i=-1;i<=1;i+=2){
            Rect(h+16*i-7,448,14,4,ink);Rect(h-2,450+16*i-7,4,14,ink);
            Rect(h+16*i-6,449,12,2,paper);Rect(h-1,450+16*i-6,2,12,paper);
        }
        Rect(h-2,448,4,4,hit>0||scope?red:gold);
        if(hit>0)for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)Line(h+9*i,450+9*j,h+15*i,450+15*j,3,red);
        if(hurt>0){Rect(0,0,38,900,red,(int)(hurt*800));Rect(W-38,0,38,900,red,(int)(hurt*800));}
        for(int i=0;i<2;i++){
            double x=i==0?28:W-277;
            Rect(x,28,249,63,ink,234);Label(x+14,51,i==0?"SHIELD":"KILLS",22);
            Label(x+235,51,i==0?(god?"INF":health.ToString()):kills.ToString("00")+" / "+Goal,22,i==0?gold:red,2);
            Rect(x+14,71,221,8,0x474c43);Rect(x+14,71,221*(i==0?health/100.0:(double)kills/Goal),8,i==0?gold:red);
        }
        Rect(h-102,28,204,49,ink);Label(h,52,"WAVE  "+wave.ToString("00")+" / 05",22,gold,1);
        if(wave==5){
            int sec=Math.Max(0,(int)Math.Ceiling(60-(state=="ready"?0:t)));
            Rect(h-102,77,204,44,ink,234);
            Label(h,99,(sec/60)+":"+(sec%60).ToString("00"),29,sec<=10?red:paper,1);
            Rect(h-102,119,204*sec/60,3,sec<=10?red:gold);
            if(healFlash>0){
                Rect(28,94,249,34,0x146144,236);Label(152,111,"SHIELD RESTORED",18,paper,1);
            }
        }
        Rect(28,795,266,77,ink);Rect(28,795,5,77,gold);Label(46,817,gun.name.ToUpperInvariant(),19,gold);
        Label(46,847,"AMMO  "+ammo.ToString("000")+" / "+gun.mag.ToString("000"),24);
        int n=Math.Min(30,gun.mag);Rect(h-139,827,278,45,ink,220);
        double w=Math.Min(10,252.0/n-3);
        for(int j=0;j<n;j++)Rect(h-126+(j+.5)*252/n-w/2,837,w,25,j*gun.mag<ammo*n?gold:0x555549);
        if(reload>0)Label(h,810,"RELOADING",21,paper,1);
        Rect(W-227,797,199,36,ink,212);
        Label(W-127,815,(fps>0?fps.ToString():"--")+" FPS  /  "+(hz>0?hz.ToString():"--")+" Hz",17,muted,1);
        Rect(W-227,833,199,39,ink);Label(W-127,852,"MMB   /   MENU",18,paper,1);
    }
    void Render(){
        W=Math.Max(1080,ClientSize.Width*900.0/ClientSize.Height);
        glViewport(0,0,ClientSize.Width,ClientSize.Height);glClear(0x4100);Ortho();
        bool home=state=="home"||state=="dev"||state=="win"||state=="credits";
        frontAxis=forward;horizontalAxis=right;verticalAxis=vertical;
        World(home);if(!home)Hud();Menus();
    }
}
