using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    private Node3D? _refugeRoot;
    private string? _refugeKey;
    private double _refugeClock;
    public event Action<string>? RefugeServiceSelected;

    public void ShowRefuge(GameContent content, PlayerProfile profile, string packsRoot)
    {
        if (!_hubMode || _region is null) return;
        string key = _zone!.Id + "/" + string.Join(';', profile.Account.UpgradeLevels.OrderBy(x => x.Key).Select(x => x.Key + "=" + x.Value));
        if (_refugeKey == key && _refugeRoot is not null) { _refugeRoot.Visible = true; foreach (Node3D prop in _refugeRoot.GetChildren()) { prop.Visible = true; foreach (Node child in prop.GetChildren()) if (child is Label3D label) label.Visible = true; } return; }
        RegionPack? pack = RegionPack.Open(Path.Combine(packsRoot, content.Refuge.SourcePack), out string? error);
        if (pack is null) { GD.PrintErr("Refuge props unavailable: " + error); return; }
        _refugeRoot?.QueueFree(); _refugeRoot = new Node3D { Name = "RefugeServices" }; AddChild(_refugeRoot); _refugeKey = key;
        foreach (RefugeProp prop in content.Refuge.Props)
        {
            RegionPack sourcePack = prop.PackId is null ? pack : RegionPack.Open(Path.Combine(packsRoot, prop.PackId), out _) ?? pack;
            if (sourcePack.Find(prop.AssetId) is not { } asset) continue;
            int level = prop.UpgradeId is null ? 0 : profile.Account.UpgradeLevels.GetValueOrDefault(prop.UpgradeId);
            var body = new StaticBody3D { Name = "Refuge_" + prop.Id, CollisionLayer = UnitLayer, CollisionMask = 0 };
            body.SetMeta("refuge_service", prop.Service);
            Vector3 point = _hubFocus + new Vector3(prop.X, 0, prop.Z);
            point.Y = _region.GroundHeight(point.X, point.Z, point.Y) ?? point.Y; body.Position = point;
            Node3D model = PackGltf.LoadScene(sourcePack.PathOf(asset.Id), sourcePack.Root);
            model.Scale = Vector3.One * prop.Scale * (1 + level * .02f); body.AddChild(model);
            if (prop.Service == "shrine") { _hengeModel = model; model.Position = new Vector3(0, 0, -3.25f); AddHengeRing(body); }
            body.AddChild(new CollisionShape3D { Position = Vector3.Up, Shape = new CapsuleShape3D { Radius = 1, Height = 3 } });
            body.AddChild(new Label3D { Text = prop.Name + (prop.UpgradeId is null ? "" : $" • {level}"), Position = Vector3.Up * (prop.Service == "shop" ? 5.2f : 3.3f),
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, FontSize = 38, PixelSize = .012f, Modulate = level > 0 ? new Color("#e3ad54") : new Color("#e7dfc5"), OutlineSize = 8 });
            _refugeRoot.AddChild(body);
        }
    }

    private void WanderRefuge(double delta)
    {
        if (!_hubMode || _region is null) return;
        _refugeClock += delta;
        for (int index = 0; index < _summons.Count; index++)
        {
            Summon summon = _summons[index];
            if (summon.Target is not null || index == SelectedSummon || _refugeClock < summon.NextWander) continue;
            double phase = index * 2.399963 + _refugeClock * .11;
            Vector3 point = _hubFocus + new Vector3((float)Math.Cos(phase), 0, (float)Math.Sin(phase)) * (3 + index % 4);
            float? floor = _region.GroundHeight(point.X, point.Z, _hubFocus.Y);
            summon.NextWander = _refugeClock + 7 + index % 7;
            if (floor is null || Math.Abs(floor.Value - summon.Body.Position.Y) > 3) continue;
            point.Y = floor.Value; summon.Target = point; summon.Character?.Play("Run");
        }
    }
}
