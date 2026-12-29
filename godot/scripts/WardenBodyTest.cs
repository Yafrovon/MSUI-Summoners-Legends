using Godot;
using War;
namespace ScrollsAndSlots;
public partial class Valley
{
    // --tour sculpt --key book:Dawnrock --warden-test yes
    public void CheckWardenBodies()
    {
        foreach(int display in Book.Families[79].Models.Distinct()){
            var body=media.Model(display.ToString(),School.Light);
            AddChild(body);
            try{
                var parts=body.FindChildren("*","MeshInstance3D",true,false)
                    .OfType<MeshInstance3D>().Where(n=>n.HasMeta("warden_part")).ToArray();
                var player=body.FindChildren("*","AnimationPlayer",true,false).OfType<AnimationPlayer>().Single();
                void Check(string state,bool dead){
                    var active=parts.Where(n=>n.Visible).Select(n=>n.GetMeta("warden_part").AsInt32()).Order().ToArray();
                    if(parts.Length!=4||!active.SequenceEqual(dead?new[]{2,3}:new[]{0,1}))
                        throw new InvalidDataException($"Warden {display} {state} active {string.Join(',',active)}");
                }
                Check("spawn",false);
                foreach(int speed in new[]{1,2,3}){
                    foreach(string action in new[]{"Stand","Run","AttackUnarmed","CombatWound","Death","Stand"}){
                        player.Play(action,.03f,speed);
                        player.Advance(.09);
                        Check(action,false);
                        if(action!="Death")continue;
                        player.Advance(.81/speed-.09);Check("before shatter",false);
                        player.Advance(.14/speed);Check("shatter",true);
                        player.Seek(player.CurrentAnimationLength-.04,true);Check("fallen",true);
                    }
                    GD.Print($"WARDEN PASS {display} {speed}x");
                }
            }finally{body.Free();}
        }
    }
}
