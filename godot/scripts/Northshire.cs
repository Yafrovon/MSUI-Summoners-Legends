using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    // The guide borrows the wizard rig. Override only her body material on
    // this instance, never the prototype, hair mesh or collectible wizard.
    void DressMara(Node3D actor){
        if(media.Texture("muster-mara") is not {} portrait)return;
        var replacements=new Dictionary<ulong,StandardMaterial3D>();
        foreach(var mesh in actor.GetChild<Node3D>(0).FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>()){
            for(int i=0;i<mesh.GetSurfaceOverrideMaterialCount();i++){
                if(mesh.GetActiveMaterial(i) is not StandardMaterial3D material ||
                   material.AlbedoTexture is not {} atlas || atlas.GetSize()!=portrait.GetSize())continue;
                var id=material.GetInstanceId();
                if(!replacements.TryGetValue(id,out var local)){
                    local=(StandardMaterial3D)material.Duplicate();
                    local.AlbedoTexture=portrait;
                    replacements[id]=local;
                }
                mesh.SetSurfaceOverrideMaterial(i,local);
            }
        }
        if(tour=="opening")GD.Print($"MARA face 8 on {replacements.Count} body materials");
    }

    // Coordinates run up the vineyard lane toward the abbey at +Z.
    Action<float> Northshire(){
        Scene(0,portrait:true);
        const int Mara=71,Tom=72,Watch=73,Mare=74,Raider=75,Second=76;
        bool rescue=beat==1;
        bool horse=rescue&&File.Exists(media.FileName("2405.glb"));
        Node3D Actor(int id,int model,Vector3 pos,float yaw,float size=2.13f){
            valley.AddUnit(id,model,School.Light,pos,yaw-Mathf.Pi,size,true,performance:id is >=118 and <122);
            var actor=valley.Figures[id];actor.GetChild<Node3D>(1).Hide();
            return actor;
        }
        var keeper=Actor(Mara,10129,new(-1.57f,0,1.65f),.79f,2.06f);
        DressMara(keeper);
        var tom=Actor(Tom,10151,new(1.39f,0,.74f),-1.57f);
        var watch=Actor(Watch,10291,new(2.1f,0,-1.66f),1.64f);
        var bandit=Actor(Raider,5035,new(-.46f,0,-7.2f),-1.6f);
        var other=Actor(Second,2357,new(1.5f,0,-8.1f),-1.94f);
        Node3D? mare=horse?Actor(Mare,2405,new(-.24f,0,-20),-1.57f,2.65f):null;
        // The two sides of the road are defended independently.
        var crowd=new List<Node3D>();
        for(int i=0;i<10;i++){
            int id=100+i;
            crowd.Add(Actor(id,i%3==1?2357:5035,new(0,0,-28),-1.57f,1.92f+i%3*.08f));
            valley.Carry(id,"elwynn-main-hand-01");
            valley.Play(id,"Run",.82f);
        }
        for(int i=0;i<2;i++){
            Actor(115+i,10291,new(i==0?-2.1f:2.31f,0,-5.34f),1.57f);
            valley.Play(115+i,"Ready1H");
        }
        var workers=new List<Node3D>();
        if(rescue)for(int i=0;i<4;i++){
            workers.Add(Actor(118+i,i%2==0?1943:8489,new(0,0,-11),-1.57f,1.82f));
            valley.Play(118+i,"Run",1.09f);
        }
        valley.Carry(Raider,"elwynn-main-hand-01");valley.Carry(Second,"elwynn-main-hand-01");
        int[] postures=Enumerable.Repeat(-1,10).ToArray();
        void Attack(float t){
            for(int i=0;i<crowd.Count;i++){
                float side=i%2==0?-1:1;
                float line=i<2?-7.21f:-9.1f-(i/2)*2.06f;
                float z=-37+i%2*1.33f+t*(2.85f-.092f*i);
                int phase=z<line?-1:(int)((t+i*.76f)*1.04f)%4;
                if(postures[i]!=phase){
                    postures[i]=phase;
                    valley.Play(100+i,phase==0&&i<2?"Attack1H":phase==2&&i<2?"CombatWound":"Ready1H",.88f,.16f);
                    if(i<2)valley.Play(115+i,phase==2?"Attack1H":phase==0?"CombatWound":"Ready1H",1,.13f);
                }
                crowd[i].Position=new(side*(i<2?2.24f:.87f+i%4*.49f)+.13f*Mathf.Sin(i+t),0,Mathf.Min(line,z)+(i<2&&phase==0?.29f:0));
            }
            for(int i=0;i<workers.Count;i++){
                float z=-8-i*4.13f+4.76f*t;
                workers[i].Visible=z<9.4f;
                workers[i].Position=new((i%2==0?-1:1)*(1.4f+.94f*Ease(t,1,3)),0,z);
            }
        }
        var cam=valley.Camera;
        var cast=new Dictionary<string,FilmSpeech>();
        foreach(var (role,actor) in new[]{("Mara",keeper),("Tom",tom),("Abbey guard",watch)}){
            if(actor.FindChildren("*","Skeleton3D",true,false).OfType<Skeleton3D>().FirstOrDefault() is not {} rig)continue;
            var voice=new FilmSpeech();
            cast[role]=voice;rig.AddChild(voice);
        }
        void Aim(Vector3 eye,Vector3 focus,float lens){
            cam.Fov=lens;cam.Position=eye;cam.LookAt(focus);
        }
        void Turn(Node3D n,float angle)=>n.GetChild<Node3D>(0).Rotation=new(0,angle,0);
        var calls=new Queue<(float start,int actor,string action,float tempo)>();
        void Act(float t,int id,string action,float tempo=1)=>calls.Enqueue((t,id,action,tempo));
        void Animate(float now){
            Attack(rescue?now:now+14);
            string? speaking=FilmLines[beat].FirstOrDefault(c=>now>=c.Start&&now<c.End).Voice;
            int sample=(int)(now*30);
            float mouth=sample+1<speech.Length?(speech[sample]+speech[sample+1])*.5f:0;
            foreach(var (role,rig) in cast){
                rig.Open=role==speaking?mouth:0;
                rig.Pitch=.023f*Mathf.Sin(now*3)+.06f*rig.Open;
                rig.Yaw=.045f*Mathf.Sin(now*1.7f);
                if(!rescue&&role=="Mara"){
                    float glance=Ease(now,5.35f,5.98f)-Ease(now,10.15f,11.1f);
                    rig.Pitch-=.23f*glance;
                    rig.Yaw+=.24f*(Ease(now,5.38f,6)-Ease(now,6,6.98f));
                }
            }
            while(calls.TryPeek(out var cue)&&now>=cue.start){
                calls.Dequeue();valley.Play(cue.actor,cue.action,cue.tempo,.11f);
            }
        }
        static float Ease(float t,float from,float to)=>Mathf.SmoothStep(from,to,t);
        if(rescue){
            if(horse)Act(0,Mare,"Run",1.06f);
            Act(0,Tom,"Run",.89f);
            Act(0,Raider,"Run",.83f);
            Act(0,Second,"Run",.8f);
            Act(4.2f,Watch,"Ready1H");
            Act(7.62f,Watch,"Run",.85f);
            Act(7.88f,Tom,"StandWound",.71f);
            Act(9.1f,Watch,"Ready1H");
            Act(9.91f,Raider,"Ready1H");
            Act(10,Second,"Ready1H");
            Act(10.28f,Watch,"Attack1H",.93f);
            Act(10.74f,Raider,"CombatWound");
            Act(11.32f,Watch,"Ready1H");
            Act(11.44f,Raider,"Ready1H");
            Act(11.91f,Second,"Attack1H");
            Act(12.38f,Watch,"CombatWound");
            Act(12.94f,Watch,"Ready1H");
            Act(13.03f,Second,"Ready1H");
            return t=>{
                Animate(t);
                float run=Math.Min(t,7.93f);
                tom.Position=new(1.39f-.12f*(7.93f-run),0,.74f+(run-7.93f)*4.23f);
                Turn(tom,-1.57f-1.16f*Ease(t,7.63f,8.36f));
                Turn(keeper,.79f-.45f*Ease(t,5,8.2f));
                watch.Position=new Vector3(2.1f,0,-1.66f).Lerp(new(.29f,0,-5.26f),Math.Clamp((t-7.62f)/1.48f,0,1));
                Turn(watch,1.97f-.09f*Ease(t,8.7f,9.2f)-.9f*Ease(t,11.25f,11.95f));
                bandit.Position=new(-.46f,0,-7.2f+Math.Min(0,t-9.91f)*3.75f+.69f*Ease(t,9.85f,10.24f)-.82f*Ease(t,10.74f,11));
                other.Position=new(1.5f,0,-8.1f+Math.Min(0,t-10)*3.66f+1.79f*Ease(t,11.32f,12.1f));
                if(mare!=null){
                    mare.Position=new(-.22f,0,-20.5f+7.44f*t);
                    mare.Visible=t<4.13f;
                }
                if(!p.Cinema){
                    Aim(new(4.7f,5.6f,7.7f),new(0,1,-3.8f),43);
                }else if(t<3.52f){
                    float u=t/3.52f;
                    Aim(new(-3.06f+u*1.25f,5.4f-3.66f*u,-26+19.7f*u),new(.18f,3.2f-1.54f*u,-8+15*u),48-11*u);
                }else if(t<5.43f){
                    float u=(t-3.52f)/1.91f;
                    Aim(new(2.5f,.93f+.57f*u,6.81f),new(-.74f,1.34f,1.94f-u*4),36);
                }else if(t<7.68f){
                    // Track between Mara and the relief guard on the approach.
                    Aim(new(.14f,1.32f,tom.Position.Z+5.5f),tom.Position+new Vector3(-.48f,1.37f,0),28);
                }else if(t<10.32f){
                    float u=Ease(t,7.68f,10.32f);
                    Aim(new(-.67f+u,2.05f,5.65f-u*.61f),new(.44f+u*.66f,1.57f,.85f),27);
                }else{
                    float u=Ease(t,10.32f,14);
                    Aim(new(2.91f-u,1.6f+2.42f*u,-2.6f+u*1.58f),new(.38f,1.17f,-6.37f),37);
                }
            };
        }
        watch.Position=new(.29f,0,-5.26f);
        other.Position=new(1.5f,0,-6.84f);
        Turn(tom,-2.73f);
        Act(0,Tom,"StandWound",.65f);
        Act(0,Watch,"Ready1H");Act(0,Raider,"Ready1H");Act(0,Second,"Ready1H");
        Act(2.23f,Mara,"Walk",.91f);
        Act(3.86f,Mara,"Stand");
        Act(10.42f,Mara,"StandWound",.65f);
        Act(13.49f,Mara,"ReadyUnarmed",.9f);
        Act(15.47f,Mara,"SpellCastOmni",.76f);
        Act(17.6f,Mara,"Stand");
        var bear=Actor(128,1006,new(-.69f,0,-1.34f),1.57f,2.18f);
        bear.Visible=false;
        Act(17.26f,128,"Run",.73f);
        Act(18.71f,128,"ReadyUnarmed");
        var ward=new OmniLight3D{Position=new(-.57f,1.2f,3.61f),OmniRange=3.71f,LightColor=new("78dafa")};
        valley.AddChild(ward);
        bool linked=false,guarded=false;
        // Keep the rearguard engaged while the camera turns to the circle.
        int exchange=-1;
        var at=new Vector3(.6f,0,3.16f);
        bool invoked=false;
        return t=>{
            Animate(t);
            float approach=Ease(t,2.23f,3.86f);
            float duel=t%5.2f;
            float strike=duel%2.6f;
            bool right=duel>=2.6f;
            int move=(strike<.61f?0:strike<1.19f?1:2)+(right?3:0);
            if(exchange!=move){
                exchange=move;
                if(move%3==0)valley.Play(right?Second:Watch,"Attack1H",.93f);
                if(move%3==1)valley.Play(right?Watch:Raider,"CombatWound");
                if(move%3==2){
                    valley.Play(Watch,"Ready1H");valley.Play(Raider,"Ready1H");valley.Play(Second,"Ready1H");
                }
            }
            Turn(watch,1.94f-.95f*(Ease(duel,1.84f,2.6f)-Ease(duel,4.6f,5.19f)));
            var shift=Ease(strike,0,.57f)-Ease(strike,.64f,1.5f);
            watch.Position=new(.29f,0,-5.26f+(right?.18f:-.4f)*shift);
            other.Position=new(1.43f,0,-6.84f+(right?.68f:0)*shift);
            keeper.Position=new(-1.57f+.24f*approach,0,1.65f+1.5f*approach);
            Turn(keeper,-1.45f+2.84f*Ease(t,9.9f,11.63f)-2.46f*Ease(t,18.53f,20.51f));
            ward.LightEnergy=(.82f+.18f*Mathf.Sin(t*5))*Ease(t,1,3.26f)*(1-Ease(t,9.4f,12));
            if(!linked&&t>=3.01f){linked=true;InvokeCircle(new(-.48f,0,3.78f),School.Water);}
            if(!guarded&&t>=16.71f){guarded=true;InvokeCircle(new(-.69f,0,-1.34f),School.Light);}
            bear.Visible=t>17.24f;
            if(bear.Visible){
                bear.Scale=Vector3.One*(.1f+.9f*Ease(t,17.24f,17.55f));
                bear.Position=new(-.69f,0,-1.34f-2.21f*Ease(t,17.44f,18.82f));
            }
            if(!invoked&&t>=23.47f){
                invoked=true;InvokeCircle(at,School.Wind);
            }
            if(!p.Cinema){
                Aim(new(3.51f,4.81f,9.44f),new(-.17f,1.02f,.31f),42);
            }else if(t<4.04f){
                float u=Ease(t,0,4);
                Aim(new(-2.83f+u*1.25f,2.21f,5.84f+u*1.7f),new(-.33f-u*.92f,1.3f,1.8f+u*1.35f),32);
            }else if(t<10.1f){
                float u=Ease(t,4.04f,10.1f);
                Aim(new(-.64f-u*.34f,1.75f,6.78f-u*.74f),new(-1.25f,1.62f,3.15f),28);
            }else if(t<14.93f){
                float u=Ease(t,10,15);
                Aim(new(-3.6f,1.9f,5.7f-u*1.4f),new(-.96f,1.36f,2.82f-u*.85f),37);
            }else if(t<19.47f){
                float u=Ease(t,15,19);
                Aim(new(-2.56f-.41f*u,2.58f-.74f*u,4.49f-u*4.08f),new(-.69f,.88f,-.51f-u*2.93f),43);
            }else if(t<22.24f){
                Aim(new(-.21f,1.83f,6.6f),new(-1.18f,1.57f,3.15f),31);
            }else{
                float u=Ease(t,22.24f,26.8f);
                Aim(new(2.72f-u*2.45f,5.6f-u*2.82f,8.26f+u*1.32f),new(-.17f,.56f+.28f*u,3.06f),37-6*u);
            }
        };
    }
}
