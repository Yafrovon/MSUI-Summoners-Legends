using Godot;
using ScrollsAndSlots.Game.Core;
using System.Text.Json;
namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    private static AppearanceReference? LastAppearance(GameContent content, VisualReference? visual)
    {
        if(content.PlayerAppearance.For(visual) is not { } choices)return null;
        int skin=choices.Skins.Last(),hair=choices.ColorsByHairStyle.Keys.Last();
        return choices.Default with {SkinId=skin,FaceId=choices.FacesBySkin[skin].Last(),HairStyleId=hair,
            HairColorId=choices.ColorsByHairStyle[hair].Last(),FacialHairId=choices.FacialHairStyles.Last()};
    }
    public void ShowStatusStress(GameContent content)
    {
        if (_zone is { IsHome: true } home && CampaignPresentation.Scene(home, 1) is { } scene && scene.Id != home.Id)
            if (!TravelTo(scene, GameApp.DefaultPacksRoot())) throw new InvalidOperationException("Cannot load status QA scene.");
        var roster=content.Families.Values.Where(f=>f.StartingWeaponId is not null).Take(5).Select((f,i)=>
            new CombatUnitTemplate {Id="status-"+i,DisplayName=f.Members[0].DisplayName,Level=40+i*5,Visual=f.Members[0].Visual,
                Element=f.Members[0].Element,Stats=f.Members[0].Stats,SkillKit=content.Kit(f.Members[0].SkillKitId),GearVisualIds=[f.StartingWeaponId!]}).ToArray();
        EndBattle();SetRoster(roster);ShowStage(1);_liveStage=1;_liveId="status-stress";_liveWaves=[roster];SpawnLiveWave(1);FrameBattleCamera();
        var statuses=content.Effects.Keys.Select((id,i)=>new BattleStatus(id,i%4+1,10,"qa")).ToArray();
        var units=new List<BattleUnitView>();_liveTemplates.Clear();
        for(int side=0;side<2;side++)for(int i=0;i<5;i++)
        {string id=$"status-{side}-{i}";_liveTemplates[id]=roster[i];units.Add(new BattleUnitView(id,roster[i].DisplayName,side,i,75,100,50,new Dictionary<string,int>(),statuses,Captured:side==1&&i==0,BarrierHits:3));}
        _liveSnapshot=units;SetBattleTargets(units.Where(x=>x.Side==1).Select(x=>x.Id),units[0].Id);
    }
    public async Task AuditEquipment(GameContent content,string directory)
    {
        var results=new List<object>();int index=0;
        foreach(var family in content.Families.Values.Where(x=>x.StartingWeaponId is not null))
        {
            var member=family.Members[0];var owned=OwnedSummonRules.Create(content,member.Id,"qa-equipped");
            bool Legal(ItemDefinition item)=>GearSystems.CanWear(content,owned,ItemRoller.Roll(item,1,ItemQuality.Common,1,content.GearRules));
            var weapons=content.Items.Values.Where(x=>x.Slot==GearSlot.MainHand&&x.Visual?.WeaponClass is not null&&Legal(x))
                .GroupBy(x=>(x.Visual!.WeaponClass,x.OccupiesBothHands)).Select(x=>x.First()).ToArray();
            var offhand=content.Items.Values.Where(x=>x.Slot==GearSlot.OffHand&&x.Visual is not null&&Legal(x)).GroupBy(x=>x.Visual!.WeaponClass).Select(x=>x.First()).ToArray();
            var recipes=content.SpellPresentation.Variants.Where(x=>x.MemberId==member.Id).GroupBy(x=>x.Action.Style).Select(x=>x.First()).ToArray();
            foreach(var weapon in weapons)
            foreach(var recipe in recipes)
            {
                IReadOnlyList<string> gear=!weapon.OccupiesBothHands&&offhand.Length>0?[weapon.Id,offhand[index%offhand.Length].Id]:[weapon.Id];
                SetBattleCamera((BattleCameraPreset)(index%3));
                var appearance=index%2==0?content.PlayerAppearance.For(member.Visual)?.Default:LastAppearance(content,member.Visual);
                results.Add(await AuditPresentation(content,recipe.SkillId,Path.Combine(directory,$"{index:0000}-{family.Id}.png"),3,weapon.Id,gear,appearance));index++;
                File.WriteAllText(Path.Combine(directory,"audit.json"),JsonSerializer.Serialize(results));
                GD.Print($"Equipment audit {index}: {family.Id} {weapon.Visual!.WeaponClass} {recipe.Action.Style}");
            }
        }
        SetBattleCamera(BattleCameraPreset.SummonersWar);
    }
    public async Task AuditSummonFraming(GameContent content,string directory)
    {
        var results=new List<object>();int index=0;
        foreach(var family in content.Families.Values)
        foreach(var member in family.Members)
        {
            var unit=new CombatUnitTemplate {Id="qa-frame",DisplayName=member.DisplayName,Element=member.Element,Visual=member.Visual,
                Stats=member.Stats,SkillKit=content.Kit(member.SkillKitId),GearVisualIds=family.StartingWeaponId is { } weapon?[weapon]:[]};
            EndBattle();SetRoster([unit]);ShowSummonReveal(0);
            for(int f=0;f<12;f++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            var body=_summons[0].Body;Aabb bounds=BattleBounds("framing-"+body.GetInstanceId(),body);var points=new List<Vector2>();
            for(int c=0;c<8;c++)points.Add(_camera!.UnprojectPosition(body.GlobalTransform*(bounds.Position+new Vector3((c&1)==0?0:bounds.Size.X,(c&2)==0?0:bounds.Size.Y,(c&4)==0?0:bounds.Size.Z))));
            Vector2 low=new(points.Min(x=>x.X),points.Min(x=>x.Y)),high=new(points.Max(x=>x.X),points.Max(x=>x.Y));
            // The reveal's unobstructed center lies between its title and result panels.
            bool fits=low.X>=220&&high.X<=1060&&low.Y>=208&&high.Y<=487;
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            string capture=Path.Combine(directory,member.Id+".png");using var image=GetViewport().GetTexture().GetImage();image.SavePng(capture);
            results.Add(new {member=member.Id,low=low.ToString(),high=high.ToString(),height=high.Y-low.Y,distance=_camera!.Distance,pixelColors=CaptureColors(image),passed=fits&&CaptureColors(image)>64,capture});
            File.WriteAllText(Path.Combine(directory,"audit.json"),JsonSerializer.Serialize(results));GD.Print($"Framing audit {++index}: {member.Id} fits={fits}");
        }
    }
}
