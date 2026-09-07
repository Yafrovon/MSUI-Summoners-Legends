using Godot;
using System.Text.Json;
using ScrollsAndSlots.Game.Core;
namespace ScrollsAndSlots.M0.World;
public partial class WorldStage
{
    public async Task AuditAwakening(GameContent content, string directory)
    {
        EndBattle(); _hubMode=false; _monsterMode=false;
        var reports=new List<object>();
        foreach(string id in new[]{"warrior-fire","dwarf-male-priest-light","gnome-female-mage-water","tauren-male-shaman-earth"})
        {
            var member=OwnedSummonRules.Definition(content,id).Member;
            string armor=id=="warrior-fire"?"plate":id.StartsWith("tauren")?"mail":"cloth";
            string[] outfit=new[]{"head","shoulder","chest","hands","legs","feet"}.Select(s=>armor+"-"+s+"-01").Where(content.Items.ContainsKey).ToArray();
            foreach(bool armored in new[]{false,true})
            {
                var unit=new CombatUnitTemplate { Id="awakening-qa",DisplayName=id,Awakened=true,Element=member.Element,
                    Visual=member.Visual,Stats=member.Stats,SkillKit=content.Kit(member.SkillKitId),GearVisualIds=armored?outfit:[] };
                SetRoster([unit]);_region!.Visible=false;_hubMode=false;_groundSnapFrames=0;
                var actor=_summons[0];actor.Target=null;actor.Body.Position=Vector3.Zero;actor.Body.Rotation=Vector3.Zero;
                var character=actor.Character!;
                for(int f=0;f<12;f++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                foreach(var player in PackGltf.FindNodes<AnimationPlayer>(character.Root)){if(player.IsPlaying())player.Seek(.5,true);player.Active=false;}
                _camera!.MinDistance=2;_camera.InputEnabled=false;_camera.LookAtFocus(Vector3.Up*(id.StartsWith("tauren")?1.5f:1.05f),id.StartsWith("tauren")?6f:4.7f,90,8);
                async Task<Image> Capture(string label,bool on)
                {
                    RenderingServer.GlobalShaderParameterSet("awakening_visibility",on?1f:0f);
                    for(int f=0;f<3;f++)await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    var image=GetViewport().GetTexture().GetImage();
                    image.SaveJpg(Path.Combine(directory,$"{id}-{(armored?"armor":"body")}-{label}.jpg"),.9f);
                    return image;
                }
                using var off=await Capture("off",false);
                using var on=await Capture("on",true);
                using var repeat=await Capture("steady",true);
                var plain=CreatePortraitBody(unit with { Awakened=false })!;
                int leaked=PackGltf.FindNodes<MeshInstance3D>(plain).Where(m=>m.Mesh is not null)
                    .Sum(m=>Enumerable.Range(0,m.Mesh!.GetSurfaceCount()).Count(i=>m.GetActiveMaterial(i) is ShaderMaterial mat && mat.GetShaderParameter("awakening_amount").AsSingle()>0));
                plain.Free();
                reports.Add(new { member=id,armored,changedPixels=ChangedPixels(off,on),steadyChangedPixels=ChangedPixels(on,repeat),unawakenedMaterialLeaks=leaked });
                File.WriteAllText(Path.Combine(directory,"audit.json"),JsonSerializer.Serialize(reports));
            }
        }
        _region!.Visible=true;
        RenderingServer.GlobalShaderParameterSet("awakening_visibility",1f);
    }
}
