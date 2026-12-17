using System;
using System.Collections.Generic;
using System.IO;
partial class Coast {
    const double pi=Math.PI,deg=180/pi;
    struct V {
        public double x,y,z;
        public V(double X,double Y,double Z=0){x=X;y=Y;z=Z;}
        public static V operator +(V a,V b){return new V(a.x+b.x,a.y+b.y,a.z+b.z);}
        public static V operator -(V a,V b){return new V(a.x-b.x,a.y-b.y,a.z-b.z);}
        public static V operator *(V a,double s){return new V(a.x*s,a.y*s,a.z*s);}
        public double Dot(V b){return x*b.x+y*b.y+z*b.z;}
        public double len{get{return Math.Sqrt(Dot(this));}}
        public V unit{get{return this*(1/Math.Max(len,.0001));}}
    }
    static V Dir(double a){return new V(Math.Sin(a),Math.Cos(a));}
    static double Clamp(double x,double a,double b){return Math.Max(a,Math.Min(x,b));}
    V eye=new V(0,0,3.4),up=new V(0,0,1),tip;
    V forward{get{return Dir(yaw)*Math.Cos(pitch)+up*Math.Sin(pitch);}}
    V right{get{return Dir(yaw+pi/2);}}
    V vertical{get{return up*Math.Cos(pitch)-Dir(yaw)*Math.Sin(pitch);}}
    class Weapon{
        public string name,kind;
        public int mag,damage;
        public double delay;
        public V[] tips;
        public string[] plan=new string[100];
    }
    class Unit{
        public string k,kit;
        public V p,pull;
        public double a,d,mid,hp,max,rad,speed,step,shoot,fall;
        public int burst,damage;
        public bool air{get{return k=="plane"||k=="heli"||k=="drone";}}
        public V center{get{return p+new V(0,0,mid);}}
    }
    class Shot{public V p,v,origin,tail;public double age;public int damage;public string k;}
    class FX{public V p,v;public double life,size,a;public string k,mesh;}
    List<Unit> units=new List<Unit>();
    List<Shot> shots=new List<Shot>();
    List<FX> effects=new List<FX>();
    Random random=new Random();
    double Rand(double a,double b){return a+(b-a)*random.NextDouble();}
    Weapon[] weapons=new Weapon[6];Weapon gun;
    static readonly int[] objectives={0,10,25,35,50,100};
    static readonly int[] squadSize={0,2,5,5,5,20};
    static readonly double[] squadInterval={0,2.5,4.6,4.1,3.5,9};
    static readonly double[] stagger={0,.67,.52,.42,.11,0};
    static readonly string[] kits={"pistol","dual","smg","rifle","heavy","rocket","orb"};
    static readonly int[] tiers={0,0,1,2,5,6};
    int Goal{get{return objectives[wave];}}
    int restores;
    bool timedOut;
    double healFlash;
    void Plan(int w){
        var p=weapons[w].plan;
        for(int i=0;i<Goal;i++)p[i]="man";
        if(w==3){
            p[4]="jeep";p[9]="drone";p[13]="heli";p[14]="drop";
            p[19]="apc";p[24]="plane";p[29]="truck";p[34]="tank";
        }else if(w==4){
            p[1]="tank";p[5]="jeep";p[9]="drone";p[13]="heli";p[14]="drop";
            p[16]="heavy";p[24]="plane";p[25]="truck";p[30]="apc";
            p[34]="drone";p[38]="heli";p[39]="drop";p[41]="tank";p[49]="heavy";
        }else if(w==5){
            for(int i=0;i<100;i+=20){
                p[i+3]="heli";p[i+4]="drop";p[i+7]="drone";
                p[i+12]=i%40==0?"tank":"heavy";p[i+15]="jeep";p[i+18]="plane";
            }
        }
    }
    int wave=1,index=1,ammo,side,health=100,count,kills,selection=1,pick=1,fixedGun;
    double yaw,pitch=-.05,initial,t,next,cool,reload,hit,hurt,recoil;
    bool scope,fire,god,keep;
    string state="home",saved,prior;
    void Equip(int i){index=i;gun=weapons[i];ammo=gun.mag;side=0;cool=reload=recoil=0;scope=false;}
    void StartWave(int w){
        wave=w;initial=yaw;pitch=-.05;t=next=hurt=hit=0;count=kills=0;health=100;fire=false;
        Plan(w);restores=0;timedOut=false;healFlash=0;
        units.Clear();shots.Clear();effects.Clear();Equip(fixedGun==0?w:fixedGun);state="ready";Sound("wave");
    }
    void Spawn(){
        int i=count++;int w=wave;
        var e=new Unit();e.k=weapons[w].plan[i];
        int squad=i/squadSize[w],slot=i%5;
        // Keep each rocket salvo together. Four evenly spaced sectors in the
        // finale make every pulse attack from the whole compass at once.
        double spread=w==1?.21:w<=3?.14:w==4?.064:.118;
        int lane=w==1?i%2:slot%2==0?slot/2:-(slot+1)/2;
        double bearing=w==5?squad*.73+(i%20/5)*pi/2:squad*(w==1?.46:w==2?.70:w==3?.9:1.2);
        e.a=initial+bearing+lane*spread+(slot==0?0:Rand(-.018,.018));
        e.d=i==0?44:w==4?Rand(40,46):w==5?Rand(40,54):Rand(37,57);double z=0;
        // Every slot contributes one infantry objective. Vehicle slots add
        // support units that never displace or count as infantry.
        if(e.k!="man"&&e.k!="drop"){
            AddUnit(new Unit{k=e.k,a=e.a,d=e.d+6},i,0);
            e.k="man";
        }
        if(e.k=="drop"){
            var h=units.FindLast(u=>u.k=="heli"&&u.fall<=0);
            if(h!=null&&weapons[w].plan[i-1]=="heli"){e.a=h.a;e.d=h.d;z=h.p.z-2;}else z=24;
            e.k="man";
        }
        AddUnit(e,i,z);
        next=(count/squadSize[w])*squadInterval[w]+(count%squadSize[w])*stagger[w];
    }
    void AddUnit(Unit e,int i,double z){
        int w=wave;
        if(e.k=="man"){
            int tier=tiers[w];
            e.kit=kits[i%2==0?tier:Math.Max(0,tier-random.Next(1,3))];
            e.hp=28+w*1.5;e.mid=1.12;e.rad=.72;e.speed=3.25+w*.19;
        }else{
            e.kit=e.k;e.speed=4.3;
            switch(e.k){
                case "tank":e.mid=1.35;e.rad=2.35;break;
                case "jeep":e.mid=1.04;e.rad=1.64;break;
                case "truck":e.mid=1.49;e.rad=2;break;
                case "apc":e.mid=1.31;e.rad=2.2;break;
                case "heavy":e.mid=1.67;e.rad=2.8;break;
                case "heli":z=15;e.rad=2.8;break;
                case "drone":z=8;e.rad=1.24;break;
                case "plane":z=19;e.rad=2.6;break;
            }
            e.hp=32+e.rad*19+w*4;
        }
        e.p=Dir(e.a)*e.d+up*z;e.max=e.hp;e.shoot=Rand(2.6,5.2);e.step=i;units.Add(e);
    }
    void Shoot(){
        tip=scope?new V(.015,.8,-.045):gun.tips[side++%gun.tips.Length];
        V ray=forward,start=eye+right*tip.x+ray*tip.y+vertical*tip.z,aim=eye+ray*68;
        double best=1;
        foreach(var e in units){
            if(e.fall>0)continue;
            V v=e.center-eye;double along=v.Dot(ray);if(along<=0)continue;
            V diff=v-ray*along;if(e.k=="man")diff.z*=.63;
            double score=diff.len/(e.rad+.009*along);
            if(score<best){best=score;aim=e.center;if(e.k=="man")aim.z-=Math.Min(e.p.z,along*.026);}
        }
        string k=gun.kind;double speed=k=="rocket"?43:k=="orb"?36:72;
        shots.Add(new Shot{p=start,tail=start,origin=start,v=(aim-start).unit*speed,k=k,damage=gun.damage});
        ammo--;cool=gun.delay;recoil=.115;Sound(k=="rocket"||k=="orb"?k:"shot");
        if(ammo==0)reload=k=="rocket"?1.16:.95;
    }
    void Burst(V p,int n){
        for(int i=0;i<n;i++)effects.Add(new FX{p=p,v=new V(Rand(-5,5),Rand(-5,5),Rand(1,8)),
            life=Rand(.35,1.12),size=n>8?Rand(.18,.76):.12,k=i%3==0?"coal":i%3==1?"ember":"spark"});
    }
    void Kill(Unit e){
        if(!units.Remove(e))return;
        if(e.k=="man")kills++;
        if(e.k=="man"&&wave==5&&kills%25==0){
            health=100;restores++;healFlash=1.25;Sound("wave");
        }
        if(e.fall!=0)return;
        if(e.k=="man")effects.Add(new FX{k="body",mesh=e.kit+"0",p=e.p,a=e.a,life=.77});
        else{Burst(e.center,29);Sound("blast");}
    }
    void Impact(Shot b,Unit target){
        Burst(b.p,5);if(target!=null){hit=.18;Sound("hit");}
        if(b.k=="orb"&&target!=null){
            Sound("blast");effects.Add(new FX{k="hole",p=b.p,life=1.24});
            foreach(var e in units)if(e.fall<=0&&(e.center-b.p).len<32){e.pull=b.p;e.fall=.95;}
        }else if(b.k=="rocket"){
            Burst(b.p,24);Sound("blast");
            foreach(var e in units.ToArray())if((e.center-b.p).len<14)Kill(e);
        }else if(target!=null){target.hp-=b.damage;if(target.hp<=0)Kill(target);}
    }
    double Travel(double a){return .075*a+1.32*(a-.34*(1-Math.Exp(-a/.34)));}
    void Fly(double dt){
        for(int j=shots.Count-1;j>=0;j--){
            var b=shots[j];b.age+=dt;
            if(b.k=="enemy"){
                b.tail=b.p-b.v*Math.Min(.04,b.age);b.p+=b.v*dt;
                if((b.p-eye).len<1.1){
                    if(!god)health=Math.Max(0,health-b.damage);
                    hurt=.24;Sound("damage");shots.RemoveAt(j);
                    if(health==0){state="lost";fire=scope=false;return;}
                }else if(b.age>5)shots.RemoveAt(j);
                continue;
            }
            b.tail=b.origin+b.v*Travel(Math.Max(0,b.age-.058));
            V delta=b.origin+b.v*Travel(b.age)-b.p;
            Unit target=null;double first=2;
            foreach(var e in units){
                if(e.fall>0)continue;
                V v=e.center-b.p;double u=Clamp(v.Dot(delta)/Math.Max(.00000001,delta.Dot(delta)),0,1);
                V diff=v-delta*u;if(e.k=="man")diff.z*=.62;
                double padding=b.k=="orb"?.97:b.k=="rocket"?.5:.13;
                if(u<first&&diff.len<e.rad+padding){target=e;first=u;}
            }
            b.p+=delta*Math.Min(first,1);
            if(target!=null||b.p.z<0||b.age>3.8){
                shots.RemoveAt(j);if(target!=null||b.p.z<0)Impact(b,target);
            }
        }
    }
    void Tick(double dt){
        if(!playing&&state!="win")return;
        t+=dt;
        if(state=="win"){if(t>=4)state="credits";return;}
        for(int i=effects.Count-1;i>=0;i--){
            var f=effects[i];f.life-=dt;
            if(f.k=="body")f.p.z=Math.Max(0,f.p.z-32*dt);
            else if(f.k!="hole"){f.v.z-=22*dt;f.p+=f.v*dt;}
            if(f.life<=0||f.p.z<-.6)effects.RemoveAt(i);
        }
        if(state=="ready"){if(t<2.3)return;state="play";t=0;}
        if(wave==5&&t>=60-1e-9){t=60;timedOut=true;state="lost";fire=scope=false;return;}
        while(count<Goal&&t>=next)Spawn();
        healFlash=Math.Max(0,healFlash-dt);
        cool-=dt;hurt-=dt;hit-=dt;recoil=Math.Max(0,recoil-dt);
        if(reload>0){reload=Math.Max(0,reload-dt);if(reload==0){ammo=gun.mag;Sound("reload");}}
        if(fire&&cool<=0&&reload<=0)Shoot();
        for(int j=units.Count-1;j>=0;j--){
            var e=units[j];
            if(e.fall>0){
                e.fall-=dt;e.p+=(e.pull-e.center)*Math.Min(1,dt*2.7/Math.Max(.32,e.fall));
                if(e.fall<=0){e.fall=-1;Kill(e);}continue;
            }
            if(e.k=="man"&&e.p.z>0){e.p.z=Math.Max(0,e.p.z-dt*2);continue;}
            if(e.d>(e.k=="man"?7:e.air?22:14)){e.d-=dt*e.speed;e.step+=dt*5;}
            else if(e.air)e.a+=dt*.1;
            e.p=Dir(e.a)*e.d+up*e.p.z;
            e.shoot-=dt;
            if(e.shoot<=0&&e.d<56){
                if(e.burst==0){
                    string k=e.kit;
                    e.burst=k=="smg"||k=="heavy"?3:k=="dual"||k=="rifle"||k=="plane"||k=="heli"?2:1;
                    e.damage=wave==5||e.burst>1?1:e.k!="man"?3:2;
                }
                shots.Add(new Shot{k="enemy",p=e.center,tail=e.center,v=(eye-e.center).unit*21,damage=e.damage});
                Sound("enemy");e.shoot=--e.burst>0?.18:Rand(4,6)-wave*.022;
            }
        }
        Fly(dt);
        if(kills==Goal){
            if(wave<5){var old=effects;effects=new List<FX>();StartWave(wave+1);effects=old;}
            else{state="win";t=0;fire=scope=false;Sound("win");}
        }
    }
}
