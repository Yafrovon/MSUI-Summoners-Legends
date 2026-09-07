using Godot;
using System.Text.Json;
using ScrollsAndSlots.Game.Core;
namespace ScrollsAndSlots.M0.World;
public partial class WorldStage
{
    private static int ChangedPixels(Image a,Image b)
    {
        a.Convert(Image.Format.Rgba8);b.Convert(Image.Format.Rgba8);byte[] x=a.GetData(),y=b.GetData();int count=0;
        for(int i=0;i<x.Length;i+=4) if(Math.Abs(x[i]-y[i])+Math.Abs(x[i+1]-y[i+1])+Math.Abs(x[i+2]-y[i+2])>18)count++;
        return count;
    }
    public async Task AuditGearVisibility(GameContent content,string directory,bool quick,string? filter=null)
    {
        EndBattle();_hubMode=false;_monsterMode=false;
        var members=content.Families.Values.SelectMany(f=>f.Members).Where(m=>m.Visual?.Appearance is not null).DistinctBy(m=>m.Visual!.AssetId).ToArray();
        var cases=new List<(string Member,string Label,string[] Gear)> {
            ("warrior-fire","starter-sword",["elwynn-main-hand-01"]),
            ("dwarf-male-priest-fire","starter-staff",["elwynn-main-hand-07"]),
            ("troll-male-hunter-fire","starter-bow",["elwynn-main-hand-09"])
        };
        if(!quick)
        {
            foreach(var member in members)
            foreach(string id in new[]{"elwynn-main-hand-01","elwynn-main-hand-07","elwynn-main-hand-09"})
                cases.Add((member.Id,id,[id]));
            foreach(string family in new[]{"Axe1H","Axe2H","Mace1H","Mace2H","Sword2H","Dagger","Polearm","Gun","Crossbow","Fist","Wand"})
            {
                var item=content.Items.Values.First(i=>i.Slot==GearSlot.MainHand&&i.Visual?.WeaponClass==family);
                foreach(string member in new[]{"warrior-fire","dwarf-male-priest-fire","troll-male-hunter-fire"})cases.Add((member,family,[item.Id]));
            }
            foreach(var member in members)
            {
                var shield=content.Items.Values.First(i=>i.Slot==GearSlot.OffHand&&i.Visual?.ArmorClass=="Shield");
                cases.Add((member.Id,"sword-shield",["elwynn-main-hand-01",shield.Id]));
            }
        }
        if(!quick)
        {
            foreach(var member in members)
            {
                cases.Add((member.Id,"unarmored",[]));
                cases.Add((member.Id,"armored-staff-cape",["elwynn-main-hand-07","elwynn-back-01","plate-head-01","plate-shoulder-01","plate-chest-01","plate-legs-01","plate-feet-01","plate-hands-01"]));
                cases.Add((member.Id,"armored-sword-shield-cape",["elwynn-main-hand-01","elwynn-off-hand-01","elwynn-back-02","mail-head-01","mail-shoulder-01","mail-chest-01","mail-legs-01","mail-feet-01","mail-hands-01"]));
                foreach(string id in new[]{"elwynn-back-01","elwynn-back-02","source-vanilla-1190"})cases.Add((member.Id,id,[id]));
                foreach(string material in new[]{"cloth","leather","mail","plate"})
                {
                    string[] outfit=new[]{"head","shoulder","chest","legs","feet","hands","wrist","waist"}.Select(slot=>$"{material}-{slot}-01").Where(content.Items.ContainsKey).ToArray();
                    cases.Add((member.Id,material+"-outfit",outfit));
                }
            }
        }
        var selected=cases.DistinctBy(c=>c.Member+string.Join(';',c.Gear)).Where(c=>string.IsNullOrEmpty(filter)||c.Label.Contains(filter,StringComparison.OrdinalIgnoreCase)).ToArray();
        var reports=new List<object>();int index=0;
        foreach(var test in selected)
        {
            var member=members.First(m=>m.Id==test.Member);
            var unit=new CombatUnitTemplate{Id="gear-visibility",DisplayName=member.DisplayName,Element=member.Element,Visual=member.Visual,Stats=member.Stats,SkillKit=content.Kit(member.SkillKitId),GearVisualIds=test.Gear};
            SetRoster([unit]);_region!.Visible=false;_hubMode=false;_groundSnapFrames=0;
            var actor=_summons[0];actor.Target=null;actor.Body.Position=Vector3.Zero;actor.Body.Rotation=Vector3.Zero;
            var character=actor.Character!;var gear=PackGltf.FindNodes<Node3D>(character.Root).Where(n=>n.HasMeta("gear_slot")).ToArray();
            _camera!.MinDistance=2;_camera.InputEnabled=false;
            var samples=new List<object>();
            foreach(bool ready in (test.Label.EndsWith("outfit") || test.Label=="unarmored" || test.Label.Contains("back-") || test.Label=="source-vanilla-1190" ? new[]{false}:new[]{false,true}))
            {
                character.SetCombatReady(ready);character.Play("Stand");
                foreach(var player in PackGltf.FindNodes<AnimationPlayer>(character.Root))player.Active=true;
                for(int f=0;f<20;f++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                foreach(var player in PackGltf.FindNodes<AnimationPlayer>(character.Root)){ if(player.IsPlaying())player.Seek(.5,true);player.Active=false; }
                foreach(int yaw in new[]{0,90,180,270})
                {
                    _camera.LookAtFocus(Vector3.Up*1.1f,4.7f,yaw,8);
                    for(int f=0;f<3;f++)await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var visible=GetViewport().GetTexture().GetImage();
                    string capture=$"{index:D3}-{test.Member}-{test.Label}-{(ready?"held":"stowed")}-{yaw}.jpg";
                    visible.SaveJpg(Path.Combine(directory,capture),.92f);
                    if(gear.Length==0)samples.Add(new{ready,yaw,animation=character.Current,capture});
                    foreach(var item in gear)
                    {
                        item.Hide();await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                        using var hidden=GetViewport().GetTexture().GetImage();int pixels=ChangedPixels(visible,hidden);item.Show();
                        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                        samples.Add(new{ready,yaw,animation=character.Current,item=item.Name.ToString(),socket=item.GetParent().Name.ToString(),pixels,capture,
                            position=(character.Root.GlobalTransform.AffineInverse()*item.GlobalPosition).ToString(),basis=item.GlobalBasis.ToString()});
                    }
                }
            }
            reports.Add(new{test.Member,test.Label,test.Gear,samples});
            File.WriteAllText(Path.Combine(directory,"audit.json"),JsonSerializer.Serialize(reports));GD.Print($"Gear visibility {++index}/{selected.Length}: {test.Member} {test.Label}");
        }
        _region!.Visible=true;
    }
}
