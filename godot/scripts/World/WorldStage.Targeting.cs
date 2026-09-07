using Godot;
using ScrollsAndSlots.Game.Core;
namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    private HashSet<string> _battleTargets = new(StringComparer.Ordinal);
    private string? _battleActor;
    private readonly Dictionary<string, Aabb> _battleBounds = new(StringComparer.Ordinal);
    private Aabb BattleBounds(string id, Node3D body)
    {
        if (_battleBounds.TryGetValue(id, out var cached)) return cached;
        Transform3D inverse = body.GlobalTransform.AffineInverse();
        Aabb? bounds = null;
        foreach (MeshInstance3D mesh in PackGltf.FindNodes<MeshInstance3D>(body))
        {
            if (mesh.Mesh is null || !mesh.IsVisibleInTree() || mesh.HasMeta("presentation_shadow")) continue;
            Aabb part = (inverse * mesh.GlobalTransform) * mesh.GetAabb();
            bounds = bounds is { } current ? current.Merge(part) : part;
        }
        return _battleBounds[id] = bounds ?? new Aabb(new Vector3(-.65f, 0, -.65f), new Vector3(1.3f, 2.4f, 1.3f));
    }
    public event Action<string>? BattleUnitSelected;
    public void SetBattleTargets(IEnumerable<string> targets, string? actor)
    { _battleTargets = targets.ToHashSet(StringComparer.Ordinal); _battleActor = actor; }

    public sealed record UnitAnchor(string Id, Vector2 Point, Vector2 Head, BattleUnitView Unit, bool Targetable, bool Actor, Element Element, ElementalOutcome Affinity, int Level);
    public IReadOnlyList<UnitAnchor> BattleAnchors()
    {
        if (_liveId is null || _camera is null || !Visible || _waveTransition) return [];
        var result = new List<UnitAnchor>();
        foreach (var unit in _liveSnapshot)
        {
            Combatant? body = Resolve(unit.Side, unit.Order);
            if (body is null || !GodotObject.IsInstanceValid(body.Body)) continue;
            Aabb bounds = BattleBounds(unit.Id, body.Body);
            Vector3 center = body.Body.GlobalTransform * bounds.GetCenter();
            // Use an upright, rotation-invariant envelope. Attack facing changes and
            // skeletal idle animation must not drag a plate across the body.
            Vector3 head = body.Body.GlobalPosition + Vector3.Up * (bounds.End.Y + .2f);
            float radius = Math.Max(bounds.Size.X, bounds.Size.Z) * .5f;
            Vector2 projectedHead = _camera.UnprojectPosition(head);
            for (int corner = 0; corner < 4; corner++)
            {
                Vector3 edge = head + new Vector3((corner & 1) == 0 ? -radius : radius, 0, (corner & 2) == 0 ? -radius : radius);
                projectedHead.Y = Math.Min(projectedHead.Y, _camera.UnprojectPosition(edge).Y);
            }
            projectedHead.Y -= 24;
            if (_camera.IsPositionBehind(center)) continue;
            result.Add(new(unit.Id, _camera.UnprojectPosition(center),
                projectedHead, unit,
                _battleTargets.Contains(unit.Id) && !LiveBusy, unit.Id == _battleActor,
                _liveTemplates.GetValueOrDefault(unit.Id)?.Element ?? Element.Earth,
                StageCombatSimulator.Affinity(_liveTemplates.GetValueOrDefault(_battleActor ?? "")?.Element ?? Element.Earth,
                    _liveTemplates.GetValueOrDefault(unit.Id)?.Element ?? Element.Earth),
                _liveTemplates.GetValueOrDefault(unit.Id)?.Level ?? 1));
        }
        return result;
    }

    public object[] BattleModelDiagnostics() => _liveSnapshot.Select(unit =>
    {
        var body = Resolve(unit.Side, unit.Order);
        return (object)new { unit.Id, visible = body?.Body.IsVisibleInTree(), position = body?.Body.Position.ToString(),
            meshes = body is null ? [] : PackGltf.FindNodes<MeshInstance3D>(body.Body).Select(m => new {
                name = m.GetPath().ToString(), visible = m.IsVisibleInTree(), resource = m.Mesh?.ResourceName.ToString(), bounds = m.GetAabb().ToString(), transform = m.GlobalTransform.ToString(),
                material = m.Mesh is null ? "none" : m.GetActiveMaterial(0)?.ResourceName.ToString() }).ToArray() };
    }).ToArray();

    private void TapBattleUnit(Vector2 point)
    {
        if (_camera is null || LiveBusy || _battleTargets.Count == 0) return;
        // Ray against body-space bounds. Works for moving characters, bosses,
        // captured allies and dead allies offered by a resurrection skill.
        Vector3 origin = _camera.ProjectRayOrigin(point);
        Vector3 direction = _camera.ProjectRayNormal(point);
        string? picked = null;
        float nearest = float.PositiveInfinity;
        foreach (var unit in _liveSnapshot)
        {
            Combatant? model = Resolve(unit.Side, unit.Order);
            if (model is null || !GodotObject.IsInstanceValid(model.Body)) continue;
            Transform3D inverse = model.Body.GlobalTransform.AffineInverse();
            Vector3 from = inverse * origin;
            Vector3 ray = inverse.Basis * direction;
            Aabb bounds = BattleBounds(unit.Id, model.Body).Grow(.15f);
            float low = 0, high = 600;
            for (int axis = 0; axis < 3 && high >= low; axis++)
            {
                if (MathF.Abs(ray[axis]) < .00001f)
                { if (from[axis] < bounds.Position[axis] || from[axis] > bounds.End[axis]) high = -1; continue; }
                float a = (bounds.Position[axis] - from[axis]) / ray[axis];
                float b = (bounds.End[axis] - from[axis]) / ray[axis];
                low = Math.Max(low, Math.Min(a, b)); high = Math.Min(high, Math.Max(a, b));
            }
            if (high < low || low >= nearest) continue;
            nearest = low; picked = unit.Id;
        }
        // Do not target a legal unit through an invalid unit in front of it.
        if (picked is null || !_battleTargets.Contains(picked)) return;
        var query = PhysicsRayQueryParameters3D.Create(origin, origin + direction * nearest, RegionScene.TerrainLayer);
        if (GetWorld3D().DirectSpaceState.IntersectRay(query).Count > 0) return;
        GetViewport().SetInputAsHandled();
        BattleUnitSelected?.Invoke(picked);
    }
}

public partial class BattleUnitOverlay : Control
{
    private readonly WorldStage _world;
    private readonly GameContent _content;
    private readonly Func<string, Texture2D?>? _icons;
    public BattleUnitOverlay(WorldStage world, GameContent content, Func<string, Texture2D?>? icons = null)
    { _world = world; _content = content; _icons = icons; MouseFilter = MouseFilterEnum.Ignore; ProcessPriority = 100; SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); }
    private readonly List<Rect2> _layoutBounds = [];
    public IReadOnlyList<Rect2> LayoutBounds => _layoutBounds;
    private readonly Dictionary<string, (float Health, float Bar)> _display = [];
    private readonly Dictionary<string, Vector2> _positions = [];
    private readonly List<Rect2> _solvedBounds = [];
    private readonly List<(WorldStage.UnitAnchor Anchor, Vector2 Position, float StatusHeight)> _plates = [];
    private static int StatusCount(BattleUnitView unit) => unit.Statuses.Count + (unit.BarrierHits > 0 ? 1 : 0) + (unit.Captured ? 1 : 0);
    public override void _Process(double delta)
    {
        float blend = 1 - MathF.Exp(-14 * (float)delta);
        var anchors = _world.BattleAnchors();
        foreach (string id in _display.Keys.Except(anchors.Select(x => x.Id)).ToArray()) _display.Remove(id);
        foreach (var anchor in anchors)
        {
            var u = anchor.Unit; float health = (float)u.Health / Math.Max(1, u.MaxHealth), bar = (float)u.AttackBar / 100;
            var old = _display.GetValueOrDefault(u.Id, (health, bar));
            _display[u.Id] = (Mathf.Lerp(old.Item1, health, blend), Mathf.Lerp(old.Item2, bar, blend));
        }
        _plates.Clear(); _layoutBounds.Clear(); _solvedBounds.Clear();
        foreach (string id in _positions.Keys.Except(anchors.Select(x => x.Id)).ToArray()) _positions.Remove(id);
        // Stable team/slot ordering; resolve collisions locally and only upward.
        // Never search the viewport or put a label underneath its own monster.
        foreach (var anchor in anchors.OrderByDescending(x => x.Unit.Side).ThenBy(x => x.Unit.Order))
        {
            if (anchor.Unit.Health <= 0 && !anchor.Targetable) continue;
            float statusHeight = Math.Min(2, (StatusCount(anchor.Unit) + 4) / 5) * 22;
            Vector2 desired = anchor.Head;
            desired.X = Math.Clamp(desired.X, 68, Math.Max(68, Size.X - 48));
            // Solve from raw anchors, never from last frame's eased output:
            // feeding easing back into collision selection oscillates lanes.
            Vector2 p = desired;
            Rect2 Box(Vector2 at) => new(at.X - 65, at.Y - statusHeight - 34, 108, statusHeight + 53);
            bool Free(Vector2 at)
            {
                Rect2 box = Box(at);
                if (box.Position.X < 3 || box.End.X > Size.X - 3 || box.Position.Y < 3 ||
                    _solvedBounds.Any(x => x.Intersects(box))) return false;
                return true;
            }
            float BodyPenalty(Vector2 at)
            {
                Rect2 box = Box(at);
                return anchors.Count(x => x.Id != anchor.Id && Math.Abs(x.Point.X - at.X) < 46 &&
                    x.Point.Y > box.Position.Y && x.Head.Y + 16 < box.End.Y) * 20000;
            }
            if (!Free(p) || BodyPenalty(p) > 0)
            {
                float best = float.PositiveInfinity;
                // A fixed, small neighborhood, always above the model. Choose
                // the nearest free spot, rather than jumping straight sideways.
                for (int row = 0; row <= 10; row++)
                for (int column = -4; column <= 4; column++)
                {
                    Vector2 candidate = desired + new Vector2(column * 28, -row * 22);
                    float distance = candidate.DistanceSquaredTo(desired) + BodyPenalty(candidate);
                    if (distance >= best || !Free(candidate)) continue;
                    p = candidate; best = distance;
                }
                if (float.IsPositiveInfinity(best))
                {
                    // Extremely dense formations still keep ownership obvious:
                    // retain the head anchor rather than scanning distant screen space.
                    p = desired;
                }
            }
            _solvedBounds.Add(Box(p));
            if (_positions.TryGetValue(anchor.Id, out var previous))
                p = previous.Lerp(p, 1 - MathF.Exp(-22 * (float)delta));
            p.Y = Math.Min(p.Y, desired.Y);
            _positions[anchor.Id] = p;
            _layoutBounds.Add(Box(p)); _plates.Add((anchor, p, statusHeight));
        }
        QueueRedraw();
    }
    public override void _Draw()
    {
        foreach (var (anchor, p, statusHeight) in _plates)
        {
            var unit = anchor.Unit;
            float health = Math.Clamp(_display.GetValueOrDefault(unit.Id, ((float)unit.Health / Math.Max(1, unit.MaxHealth), 0)).Item1, 0, 1);
            float attack = Math.Clamp(_display.GetValueOrDefault(unit.Id, (0, (float)unit.AttackBar / 100)).Item2, 0, 1);
            // The official SW battle guide uses green HP on both teams;
            // affiliation is conveyed by formation and target arrows.
            Vector2[] frame = [p + new Vector2(-41,-1), p + new Vector2(43,-1), p + new Vector2(40,12), p + new Vector2(-41,12)];
            DrawColoredPolygon(frame, new Color("#121b16"));
            DrawPolyline(frame.Append(frame[0]).ToArray(), new Color("#c3b684"), 1, true);
            DrawRect(new Rect2(p.X - 38, p.Y + 2, 76 * health, 7), new Color("#55d62b"));
            DrawRect(new Rect2(p.X - 38, p.Y + 2, 76 * health, 2), new Color("#b4f54e"));
            DrawRect(new Rect2(p.X - 38, p.Y + 7, 76 * health, 2), new Color("#299c27"));
            DrawRect(new Rect2(p.X - 39, p.Y + 13, 78, 4), new Color("#16232c"));
            DrawRect(new Rect2(p.X - 38, p.Y + 13, 76 * attack, 3), new Color("#58c8ef"));
            if (anchor.Targetable || anchor.Actor)
            {
                Color marker = !anchor.Targetable ? new Color("#74cff3") : unit.Side == 0 && !unit.Captured ? new Color("#60e447") : anchor.Affinity switch {
                    ElementalOutcome.Advantage => new Color("#60e447"), ElementalOutcome.Disadvantage => new Color("#f66a35"), _ => new Color("#ffe45c") };
                Vector2[] arrow = [p+new Vector2(-5,-31),p+new Vector2(5,-31),p+new Vector2(5,-20),p+new Vector2(11,-20),p+new Vector2(0,-7),p+new Vector2(-11,-20),p+new Vector2(-5,-20)];
                for (int i = 0; i < arrow.Length; i++) arrow[i].Y -= statusHeight;
                DrawColoredPolygon(arrow,marker); DrawPolyline(arrow.Append(arrow[0]).ToArray(),new Color("#322519"),2,true);
            }
            Color element = anchor.Element switch { Element.Fire=>new Color("#b9372d"),Element.Water=>new Color("#287bb8"),Element.Earth=>new Color("#bea33f"),Element.Light=>new Color("#c9c8a4"),_=>new Color("#815596") };
            Vector2 badge = p + new Vector2(-49, 5);
            DrawCircle(badge + Vector2.Down, 15, new Color("#10100ddb"), antialiased: true);
            DrawCircle(badge, 14, new Color("#f1dfaa"), antialiased: true);
            DrawCircle(badge, 12.1f, new Color("#40301c"), antialiased: true);
            DrawCircle(badge, 10.6f, element.Darkened(.42f), antialiased: true);
            DrawArc(badge, 11, Mathf.Pi, Mathf.Tau, 32, element.Lightened(.4f), 1.4f, true);
            DrawArc(badge, 13.1f, -2.65f, -.55f, 32, new Color("#fff8da"), 1.1f, true);
            string level = anchor.Level.ToString(System.Globalization.CultureInfo.InvariantCulture);
            int size = level.Length > 2 ? 12 : 14;
            float textWidth = ThemeDB.FallbackFont.GetStringSize(level, fontSize: size).X;
            Vector2 number = badge + new Vector2(-textWidth * .5f, 5);
            DrawStringOutline(ThemeDB.FallbackFont, number, level, fontSize: size, size: 3, modulate: new Color("#141821"));
            DrawString(ThemeDB.FallbackFont, number, level, fontSize: size, modulate: Colors.White);
            var statuses = unit.Statuses.Select(x => (id:x.EffectId, turns:x.Turns,
                positive:_content.Effect(x.EffectId).Polarity == EffectPolarity.Beneficial)).OrderBy(x => x.positive).ThenBy(x => x.id, StringComparer.Ordinal).ToList();
            if (unit.BarrierHits > 0) statuses.Insert(0,("barrier",unit.BarrierHits,true));
            if (unit.Captured) statuses.Insert(0,("captured",0,false));
            for (int i=0;i<Math.Min(statuses.Count,10);i++)
            {
                var status=statuses[i];Vector2 at=p+new Vector2(-62+i%5*22,-4-statusHeight+i/5*22);
                DrawRect(new Rect2(at-Vector2.One,Vector2.One*22),new Color("#d2b277"));
                DrawRect(new Rect2(at,Vector2.One*20),new Color(status.positive?"#4298df":"#e05551"));
                if(_icons?.Invoke(status.id) is { } icon)DrawTextureRect(icon,new Rect2(at+Vector2.One*2,Vector2.One*16),false);
                else DrawString(ThemeDB.FallbackFont,at+new Vector2(5,15),status.id=="barrier"?"B":"C",fontSize:12,modulate:Colors.White);
                string text=i==9&&statuses.Count>10?"+"+(statuses.Count-9):status.turns>0?status.turns.ToString():"";
                if(text.Length>0){Vector2 label=at+new Vector2(Math.Max(0,20-ThemeDB.FallbackFont.GetStringSize(text,fontSize:10).X),20);DrawStringOutline(ThemeDB.FallbackFont,label,text,fontSize:10,size:3,modulate:Colors.Black);DrawString(ThemeDB.FallbackFont,label,text,fontSize:10,modulate:Colors.White);}
            }
        }
    }
}
