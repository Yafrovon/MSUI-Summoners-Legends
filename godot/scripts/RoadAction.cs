using Godot;
namespace ScrollsAndSlots;

public partial class WarGame
{
    // All movement is sampled from the scene clock so advancing a line
    // cannot leave a passing actor stranded halfway across the shot.
    Action<float>? RoadBusiness(string motif,bool ending,float[] marks,float end,
        Func<int,int,float,float,float,float,Node3D> actor){
        Vector3 Floor(float x,float z,float h=0)=>valley.OnRoad(x,z,h);
        if(motif=="Snow"){
            var weather=Drawing(0,0,c=>Snowfall(c,storyTime,.76f));
            return _=>weather.QueueRedraw();
        }
        if(motif is "Pride" or "Well"){
            var calf=actor(919,1230,-2,-3.3f,0,1.31f);
            var cow=actor(920,1230,-4,-5,0,2.85f);
            valley.Play(920,"Walk",.74f);
            bool recovers=ending&&motif=="Well";
            if(recovers)valley.Play(919,"Walk");
            return t=>{
                float step=Math.Min(t*.73f,10);
                calf.Position=Floor(-1.3f+(recovers?Math.Min(7.5f,step):0),-3.3f);
                cow.Position=Floor(-5+(recovers?step:Math.Min(step,4.7f)),-5);
                if(recovers&&step>=7.5f)calf.Hide();
                if(t>=(recovers?13.7f:6.44f)&&!cow.HasMeta("halt")){
                    cow.SetMeta("halt",true);valley.Play(920,"Stand");
                }
            };
        }
        if(motif is "Nest" or "Rookery" or "Watcher" or "Flight"){
            bool watcher=motif is "Watcher" or "Rookery";
            int model=watcher?4615:motif=="Flight"?3210:388;
            var bird=actor(919,model,-4,-4,0,watcher?.86f:2.63f);
            float fly=motif switch{
                "Watcher"=>ending?marks[0]:end,
                "Flight"=>ending?.52f:end,
                "Rookery"=>ending?marks[2]-1.2f:.31f,_=>.17f
            };
            bool held=motif is "Watcher" or "Flight";
            bool flying=false;
            return t=>{
                float age=t-fly;
                bird.Visible=(held||age>=0)&&age<6;
                if(!bird.Visible)return;
                if(age>=0&&!flying){flying=true;valley.Play(919,"Run");}
                float u=Math.Clamp(age/5,0,1);
                float x=held?u*10:-6.4f+13*u;
                float z=held?-3.3f-u*5:-5.1f;
                float h=held?u*(1.7f+u*7):2.63f+u*.48f;
                bird.Position=Floor(x,z,h+.13f*Mathf.Sin(t*6)*Math.Min(1,5*u));
            };
        }
        if(motif=="Bait"&&!ending){
            var distant=actor(919,1690,1.7f,-7,2.39f,2.1f);
            OnTheRidge(distant);
            valley.Carry(919,"db-19356-0");
            bool walking=false;
            return t=>{
                float u=Math.Clamp((t-marks[1]-.5f)/6,0,1);
                if(u>0&&!walking){walking=true;valley.Play(919,"Walk");}
                distant.Position=Floor(1.7f-2*u,-7-2.8f*u);
                distant.Visible=u<1;
            };
        }
        if(motif is "Lesson" or "Relay" or "Answer"){
            var pupil=actor(919,ending&&motif=="Lesson"?8489:1943,-2.3f,-5.3f,-1.07f,1.9f);
            valley.Play(919,"KneelLoop");
            bool rose=false;
            return t=>{
                if(!ending)return;
                float u=Math.Clamp((t-marks[2])/4,0,1);
                if(u>0&&!rose){rose=true;valley.Play(919,"Walk");}
                pupil.Position=Floor(-2.3f+u*1.84f,-5.3f+u*3.87f);
                if(u>=1&&!pupil.HasMeta("ready")){
                    pupil.SetMeta("ready",true);valley.Play(919,"Wave");
                }
            };
        }
        return null;
    }
}
