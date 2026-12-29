using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    // QA only. Keep the normal model loader, sizing and animation player.
    // Render both sides of each local display, without effects obscuring joins.
    void BodyViews(string folder)
    {
        int kind=int.Parse(Arg("family","79"));
        var name=Arg("study-family");
        var (rig,_)=Valley.StudyModel(name);
        if(name!=""&&(rig==""||!File.Exists(media.FileName(rig+".glb"))))
            throw new InvalidDataException("Missing body for "+name);
        int[] displays=name==""?Book.Families[kind].Models.Distinct().ToArray():[int.Parse(Path.GetFileName(rig))];
        if(name!="")kind=displays[0];
        (string clip,double fraction)[] poses=[
            ("Stand",.14),("Run",.29),("AttackUnarmed",.45),("Death",.92),("Stand",.61)];
        bool rifle=name=="Dwarf Rifleman";
        if(rifle)poses=[("Stand",.14),("ReadyRifle",.3),("AttackRifle",.1),("AttackRifle",.25),("AttackRifle",.4),("AttackRifle",.6),("AttackRifle",.85)];
        bool great=name is "Scarlet Champion" or "Scarlet Commander";
        if(great)poses=[("Ready2H",.3),("Attack2H",.15),("Attack2H",.35),("Attack2H",.5),("Attack2H",.7),("Attack2HL",.3),("Attack2HL",.5),("Anim58",.3),("Anim58",.5),("Anim58",.7),("Anim126",.3),("Anim95",.4)];
        // --clip Name walks one clip in even steps and prints how the weapon sits in the fighter's own frame.
        if(Arg("clip")!="")poses=[..Enumerable.Range(0,48).Select(j=>(Arg("clip"),j/48.0))];
        int index=(frames-1)/3,step=(frames-1)%3;
        if(index>=displays.Length*poses.Length*2){CloseGame();return;}
        int display=displays[index/(poses.Length*2)];
        var (clip,fraction)=poses[index/2%poses.Length];
        if(kind is 28 or 30&&clip=="AttackUnarmed")clip="Attack1H";
        if(step==0){
            if(index%(poses.Length*2)==0){
                Reset("body-views");
                valley=new Valley();
                AddChild(valley);
                valley.Setup(media,workshop:true);
                valley.AddUnit(1,display,School.Light,Vector3.Zero,0,2.85f,study:name==""?null:new Valley.StudyBody(1,rig,1));
            }
            if(kind==28&&index%10==0)valley.SteppeSpear(1);
            if(kind==30&&index%10==0)valley.GroveWand(1);
            if(rifle&&index%(poses.Length*2)==0)valley.ShoulderRifle(1,Arg("gun","source-rifle-8095"));
            if(great&&index%(poses.Length*2)==0)valley.ArmCrusader(1,name,Arg("gun"));
            var actor=valley.Figures[1];
            actor.RotationDegrees=new(0,index%2==0?102:282,0);
            var player=actor.FindChildren("*","AnimationPlayer",true,false).OfType<AnimationPlayer>().First();
            var key=player.GetAnimationList().FirstOrDefault(s=>s.EndsWith(clip,StringComparison.OrdinalIgnoreCase));
            if(key==null)throw new InvalidDataException($"Missing {clip} for {display}");
            player.Play(key,0);
            player.Seek(player.CurrentAnimationLength*fraction,true);
            player.Pause();
            valley.Camera.Fov=clip=="Stand"?39:49;
            valley.Camera.Position=new(0,2.45f,5.54f);
            valley.Camera.LookAt(Vector3.Up*1.32f);
            if(kind==28){
                // Include the spear point on the run and the full length of
                // the collapsed body, even when it falls towards the lens.
                actor.RotationDegrees=new(0,index%2==0?58:238,0);
                valley.Camera.Fov=46;
                valley.Camera.Position=new(0,clip=="Death"?5.6f:3.062f,8.493f);
                valley.Camera.LookAt(Vector3.Up*(clip=="Death"?.421f:1.957f));
            }
            if(kind==30){
                valley.Camera.Fov=46;
                valley.Camera.Position=new(0,2.413f,6.198f);
                valley.Camera.LookAt(Vector3.Up*1.731f);
            }
            if(kind==10){
                // A hovering harpy starts several body heights above the ring
                // and lands at ground level in the death clip.
                valley.Camera.Fov=51;
                valley.Camera.Position=new(0,3.854f,8.216f);
                valley.Camera.LookAt(Vector3.Up*2.831f);
            }
        }
        if(step!=2)return;
        if(Arg("clip")!=""&&index%2==0&&valley.WeaponSeat(1) is {} seat)
            GD.Print(FormattableString.Invariant($"SEAT {clip} {index/2} {seat.Origin.X:F3} {seat.Origin.Y:F3} {seat.Origin.Z:F3} {seat.Basis.X.X:F3} {seat.Basis.X.Y:F3} {seat.Basis.X.Z:F3} {seat.Basis.Y.X:F3} {seat.Basis.Y.Y:F3} {seat.Basis.Y.Z:F3}"));
        using var shot=GetViewport().GetTexture().GetImage();
        var path=Path.Combine(folder,$"body-{kind}-{index:00}-{display}-{clip}.jpg");
        if(shot.SaveJpg(path,.97f)!=Error.Ok)throw new IOException(path);
        GD.Print("BODY VIEW ",path);
    }
}
