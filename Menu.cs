using System;
using System.Drawing;
using System.Collections.Generic;
using System.IO;
partial class Coast {
    List<Tuple<RectangleF,string>> buttons=new List<Tuple<RectangleF,string>>();
    void Button(double x,double y,double w,double h,string label,string key,bool primary=false){
        bool over=mx>=x&&mx<x+w&&my>=y&&my<y+h;
        buttons.Add(Tuple.Create(new RectangleF((float)x,(float)y,(float)w,(float)h),key));
        Rect(x,y,w,h,over?paper:primary?gold:ink,248);Rect(x,y,4,h,over||primary?ink:gold);
        Label(x+(w<100?w/2:20),y+h/2,label,w<100?21:24,over||primary?ink:paper,w<100?1:0);
        if(w>100)Label(x+w-19,y+h/2,">",25,over||primary?ink:gold,2);
    }
    void Menus(){
        buttons.Clear();double h=W/2,x=W*.073;
        if(state=="home"){
            glBegin(7);Colorize(0x071018,250);glVertex2d(0,0);glVertex2d(0,900);
            Colorize(0x071018,0);glVertex2d(W*.78,900);glVertex2d(W*.78,0);glEnd();
            glBegin(7);Colorize(ink,200);glVertex2d(0,900);glVertex2d(W,900);
            Colorize(ink,0);glVertex2d(W,720);glVertex2d(0,720);glEnd();
            for(int i=0;i<3;i++)Line(x+i*17,122,x+i*17+10,100,10,gold);
            Label(x+72,111,"2026   /   OUTPOST  07",19);
            Label(x+4,236,"BEACH",176,ink,0,true);Label(x,230,"BEACH",176,paper,0,true);
            Label(x+4,382,"HEAD",176,ink,0,true);Label(x,376,"HEAD",176,gold,0,true);
            Label(x+4,492,"360° DEFENSE    /    5 WAVES",22);
            Button(x,549,378,68,"START GAME","start",true);Button(x,633,378,62,"DEVELOPER CONSOLE","dev");
            Button(x,711,378,60,"QUIT","quit");Label(x,850,"LMB   FIRE      MOUSE   AIM      MMB   PAUSE",18,muted);
            Label(W-45,850,"BEACHHEAD   //   2026",18,paper,2);return;
        }
        if(state=="ready"){
            Rect(h-306,355,612,180,ink,238);Label(h,387,"NEW WAVE   /   GET READY",22,gold,1);
            Label(h,438,"WAVE "+wave.ToString("00"),61,paper,1,true);
            Label(h,496,gun.name.ToUpperInvariant()+"   /   "+Goal+" SOLDIERS",23,paper,1);Rect(h-306,530,612*Math.Min(1,t/2.3),5,gold);
            if(wave==5){
                Rect(h-306,538,612,56,ink,238);
                Label(h,566,"60 SECONDS   /   FULL SHIELD EVERY 25 KILLS",21,gold,1);
            }
            return;
        }
        if(state=="play")return;
        Rect(0,0,W,900,0x05090b,204);
        string title=state=="pause"?"PAUSED":state=="lost"?(timedOut?"TIME UP":"SHIELD DOWN"):state=="dev"?"DEVELOPER CONSOLE":state=="win"?"CONGRATULATIONS":"CREDITS";
        Label(h,175,title,72,paper,1,true);Rect(h-39,234,78,6,gold);
        if(state=="dev"){
            Label(h-330,313,"WAVE",23,gold);
            for(int i=1;i<=5;i++)Button(h-238+(i-1)*116,284,98,58,i.ToString("00"),"set"+i,selection==i);
            Label(h-330,418,"WEAPON",23,gold);
            Button(h-214,389,62,58,"-","g-1");
            Label(h+58,418,weapons[pick].name.ToUpperInvariant(),23,paper,1);
            Button(h+268,389,62,58,"+","g1");
            Button(h-330,486,320,59,"INVINCIBLE   "+(god?"ON":"OFF"),"god",god);
            Button(h+10,486,320,59,"LOCK GUN   "+(keep?"ON":"OFF"),"lock",keep);
            Button(h-330,571,660,64,"START SELECTED WAVE","jump",true);
            if(prior=="pause")Button(h-330,654,660,61,"EQUIP AND RESUME","equip");
            Button(h-330,733,660,61,"BACK","back");
            Label(h,836,"Changing the wave selects its standard weapon unless locked.",18,muted,1);
        }else if(state=="pause"||state=="lost"){
            Label(h,302,"WAVE  "+wave.ToString("00")+"    /    "+kills.ToString("00")+" / "+Goal+" KILLS",24,gold,1);
            Button(h-190,376,380,65,state=="pause"?"RESUME":"RETRY WAVE",state=="pause"?"resume":"retry",true);
            Button(h-190,460,380,65,"DEVELOPER CONSOLE","dev");Button(h-190,544,380,65,"HOME SCREEN","home");Button(h-190,628,380,65,"QUIT","quit");
        }else if(state=="win"){
            Label(h,402,"COAST SECURED",82,gold,1,true);Label(h,500,"ALL 5 WAVES COMPLETE",28,paper,1);
            Button(h-175,641,350,62,"VIEW CREDITS","credits");
        }else{
            Label(h,335,"THE MIND",21,gold,1);Label(h,390,"Satya Karthik Bhadrachalam",42,paper,1);
            Label(h,501,"DEVELOPMENT   /   ART   /   SOUND",21,gold,1);Label(h,556,"Clankers",42,paper,1);
            Button(h-195,680,390,68,"GO TO HOME SCREEN","home",true);
        }
    }
    void ActionKey(string k){
        Sound("click");
        switch(k){
            case "start":fixedGun=0;god=false;yaw=0;StartWave(1);break;
            case "home":fixedGun=0;god=false;yaw=0;wave=1;Equip(1);state="home";break;
            case "dev":prior=state;selection=wave;pick=index;keep=fixedGun!=0;state="dev";break;
            case "back":state=prior;break;
            case "resume":state=saved;break;
            case "lock":keep=!keep;break;
            case "god":god=!god;break;
            case "credits":state="credits";break;
            case "retry":StartWave(wave);break;
            case "jump":case "equip":
                fixedGun=keep?pick:0;
                if(k=="jump")StartWave(selection);else state="play";
                Equip(pick);break;
            case "quit":running=false;break;
            default:
                if(k.StartsWith("set")){selection=int.Parse(k.Substring(3));if(!keep)pick=selection;}
                else pick=(pick+4+int.Parse(k.Substring(1)))%5+1;break;
        }
        buttons.Clear();
    }
    void Preview(int i){
        if(i==1){ActionKey("dev");ActionKey("set5");}
        if(i==2){StartWave(2);state="play";Tick(.01);}
        if(i==3){StartWave(5);state="play";for(int j=0;j<100;j++)Tick(.01);}
        if(i==4){StartWave(4);state="play";for(int j=0;j<1000;j++)Tick(.01);
            var plane=units.Find(e=>e.air);if(plane!=null){yaw=plane.a;pitch=.12;}}
        if(i==5)state="credits";
        if(i==6){System.Threading.Thread.Sleep(37);ActionKey("home");}
    }
    void Verify(){
        random=new Random(47);test=true;
        ActionKey("dev");ActionKey("set5");ActionKey("jump");if(wave!=5||index!=5)throw new Exception("Jump");
        ActionKey("start");state="play";Tick(.01);Shoot();
        for(int i=0;i<15;i++)Tick(.01);
        if(kills>0||shots.Count!=1)throw new Exception("Instant damage");
        for(int i=0;i<85;i++)Tick(.01);
        if(kills<1)throw new Exception("No hit");
        StartWave(3);state="play";pitch=.85;fire=true;
        for(int i=0;i<60;i++)Tick(.01);
        if(shots.Count<5||kills!=0)throw new Exception("Trail");
        StartWave(5);state="play";god=true;
        for(int j=0;j<6010;j++)Tick(.01);
        if(state!="lost"||!timedOut)throw new Exception("Timeout");
        god=false;
        using(var log=new StreamWriter("simulation.txt")){
            for(int run=0;run<3;run++){
                StartWave(1);
                int rate=new[]{60,144,400}[run];
                for(int w=1;w<=5;w++){
                    if(wave!=w||index!=w||Goal!=new[]{10,25,35,50,100}[w-1])throw new Exception("Roster");
                    int i=0;
                    for(;i<95*rate;i++){
                        if(state=="play"){
                            var e=units.Find(u=>u.fall<=0&&u.k=="man");fire=e!=null;
                            if(fire){
                                V v=e.center-eye;double a=Math.Atan2(v.x,v.y);
                                double delta=Math.Atan2(Math.Sin(a-yaw),Math.Cos(a-yaw));
                                yaw+=Clamp(delta,-4.5/rate,4.5/rate);
                                pitch=Math.Atan2(v.z,Math.Sqrt(v.x*v.x+v.y*v.y));
                                fire=Math.Abs(delta)<.035;
                            }
                        }
                        Tick(1.0/rate);
                        if(state=="win"||state=="lost"||wave!=w)break;
                    }
                    log.WriteLine("Rate {0}, wave {1}, seconds {2:F2}, state {3}, restores {4}",rate,w,(double)i/rate,state,restores);
                    if(i>=95*rate||state=="lost"||w==5&&(state!="win"||restores!=4))throw new Exception("Wave "+w);
                }
                Tick(4.2);if(state!="credits")throw new Exception("Credits");
            }
            log.WriteLine("PASS");
        }
    }
}

