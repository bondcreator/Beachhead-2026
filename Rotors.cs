using System.Diagnostics;

partial class Coast {
    readonly Stopwatch rotorClock=Stopwatch.StartNew();
    void Aircraft(string k,V p,double a,double s) {
        double seconds=rotorClock.Elapsed.TotalSeconds%(20*pi);
        glPushMatrix();
        glTranslated(p.x,p.y,p.z);
        glRotated(a*deg,0,0,1);
        glScaled(s,s,s);
        glCallList(meshes[k]);
        if(k=="heli"){
            Mesh("mainRotor",new V(0,.88,2.35),seconds*14.2);
            glTranslated(.55,-7,1.12);
            glRotated(90,0,1,0);
            Mesh("tailRotor",new V(),-seconds*28.3);
        }else if(k=="drone"){
            for(int x=-1;x<=1;x+=2)
                for(int y=-1;y<=1;y+=2)
                    Mesh("droneRotor",new V(1.28*x,y,.27),seconds*38*x*y+x*.35);
        }else if(k=="plane"){
            glTranslated(0,4.29,0);
            glRotated(-90,1,0,0);
            Mesh("propeller",new V(),seconds*26.3);
        }
        glPopMatrix();
    }
}
