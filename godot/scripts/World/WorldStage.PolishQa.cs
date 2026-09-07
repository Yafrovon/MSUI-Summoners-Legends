using Godot;
using System.Text.Json;
using ScrollsAndSlots.Game.Core;
namespace ScrollsAndSlots.M0.World;
public partial class WorldStage
{
    public async Task AuditWorldPolish(GameContent content,string directory)
    {
        if (_zone is {IsHome:true} home && CampaignPresentation.Scene(home,1) is {} sceneReference) TravelTo(sceneReference,GameApp.DefaultPacksRoot());
        var members=new[]{"warrior-fire","dwarf-male-priest-light","troll-male-hunter-earth"}.Select(id=>content.Families.Values.SelectMany(f=>f.Members).Single(m=>m.Id==id)).ToArray();
        var weapons=content.Items.Values.Where(i=>i.Slot==GearSlot.MainHand && i.Visual?.DisplayId>0).ToArray();
        string[] classes=["sword","staff","bow"];
        var team=members.Select((m,i)=>new CombatUnitTemplate{Id="polish-qa-"+i,DisplayName=m.DisplayName,Element=m.Element,Visual=m.Visual,Stats=m.Stats,SkillKit=content.Kit(m.SkillKitId),
            GearVisualIds=[weapons.First(w=>w.Visual!.WeaponClass!.Contains(classes[i],StringComparison.OrdinalIgnoreCase)).Id]}).ToArray();
        EndBattle();SetRoster(team);ShowStage(1);_liveStage=1;
        _camera!.LookAtFocus(GroundedStageFocus(1),12,StageYawDegrees(1)+40,25);
        var reports=new List<object>();
        foreach(bool ready in new[]{false,true,false})
        {
            foreach(var s in _summons){s.Character?.SetCombatReady(ready);s.Character?.Play("Stand");}
            for(int f=0;f<45;f++) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            var units=_summons.Select(s=>new{ready=s.Character!.CombatReady,animation=s.Character.Current,gear=PackGltf.FindNodes<Node3D>(s.Character.Root).Where(n=>n.HasMeta("gear_slot")).Select(n=>new{slot=n.GetMeta("gear_slot").AsString(),socket=n.GetParent().Name.ToString(),inventory=n.GetMeta("gear_inventory",0).AsInt32(),visible=n.Visible}).ToArray()}).ToArray();
            reports.Add(new{requestedReady=ready,units});
            using var image=GetViewport().GetTexture().GetImage();image.SaveJpg(Path.Combine(directory,"weapons-"+reports.Count+".jpg"),.9f);
            if(units.Any(u=>u.ready!=ready || (ready ? !u.animation!.StartsWith("Ready") : u.animation!="Stand") || u.gear.Length==0)) throw new InvalidOperationException("Weapon readiness or fixture gear missing.");
        }
        File.WriteAllText(Path.Combine(directory,"weapons.json"),JsonSerializer.Serialize(reports));
        var waterReports=new List<object>();
        foreach(string zoneId in new[]{"elwynn-northshire","redridge-mountains","activity-blackrock-spire-interior"})
        {
            // Load the actual pack, independent of encounter routing, to inspect authored surfaces.
            RegionPack pack=RegionPack.Open(Path.Combine(GameApp.DefaultPacksRoot(),zoneId),out string? error) ?? throw new InvalidOperationException(error);
            var scene=new RegionScene{Name="WaterQa"};AddChild(scene);scene.Load(pack,zoneId);
            _region!.Visible=false;
            var surface=PackGltf.FindNodes<MeshInstance3D>(scene.Liquids).Where(m=>zoneId.Contains("interior") || m.Name.ToString().StartsWith("MCLQ")).OrderBy(m=>m.GetAabb().GetCenter().DistanceTo(scene.Bounds.GetCenter())).FirstOrDefault();
            if(surface is null) throw new InvalidOperationException("Missing authored liquid: "+zoneId);
            Aabb bounds=surface.GetAabb();_camera.LookAtFocus(bounds.GetCenter(),zoneId.Contains("interior") ? 60 : 22,25,65);
            for(int f=0;f<30;f++) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var image=GetViewport().GetTexture().GetImage();image.SaveJpg(Path.Combine(directory,zoneId+".jpg"),.9f);
            waterReports.Add(new{zoneId,scene.LiquidCells,surfaces=scene.Liquids.GetChildCount()});
            scene.Free();_region.Visible=true;
        }
        File.WriteAllText(Path.Combine(directory,"water.json"),JsonSerializer.Serialize(waterReports));
        ShowHub();
    }
}
