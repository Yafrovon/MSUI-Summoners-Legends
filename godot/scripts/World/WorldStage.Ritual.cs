using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    public void ShowSummonReveal(int index, string? packsRoot = null)
    {
        ShowMonster(index);
        if (_camera is null || _summons.Count == 0) return;
        var summon = _summons[Math.Clamp(index, 0, _summons.Count - 1)];
        AddRevealHenge(summon.Body.Position, packsRoot);
        Aabb bounds = summon.Body.GlobalTransform * BattleBounds("reveal-" + summon.Body.GetInstanceId(), summon.Body);
        float height = Math.Max(.5f, bounds.Size.Y);
        var focus = new Vector3(bounds.GetCenter().X, bounds.Position.Y + height * .5f, bounds.GetCenter().Z);
        _camera.LookAtFocus(focus, Math.Max(10.5f, height * 4.2f + bounds.Size.Z * .3f), 0, 22);
    }

    public void PlaySummonRitual(SpellPresentationVariant? recipe, bool lightning = false)
    {
        if (_summons.Count == 0 || _effectRoot is null) return;
        Summon summon = _summons[0];
        summon.Body.Visible = false;
        Vector3 point = summon.Body.Position;
        _liveSpeed = 1;
        if (lightning) _effectRoot.AddChild(new SummonLightning { Position = point });
        EmitSourceSpell(point + Vector3.Up, recipe, "cast");
        var ring = new MeshInstance3D { Position = point + Vector3.Up * .08f, Mesh = new TorusMesh { InnerRadius = .9f, OuterRadius = 1.05f },
            MaterialOverride = new StandardMaterial3D { AlbedoColor = new Color(recipe?.Emitters.FirstOrDefault()?.BirthColor ?? "#7bd9ff"),
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, Transparency = BaseMaterial3D.TransparencyEnum.Alpha } };
        _effectRoot.AddChild(ring);
        Tween turn = ring.CreateTween(); turn.TweenProperty(ring, "rotation:y", Mathf.Tau, 1.5);
        Schedule(.65, () =>
        {
            if (!GodotObject.IsInstanceValid(summon.Body)) return;
            summon.Body.Visible = true;
            EmitSourceSpell(point + Vector3.Up, recipe, "impact");
            summon.Character?.Play(summon.Character.Has("SpellCastOmni") ? "SpellCastOmni" : "Stand");
        });
        Schedule(1.6, () => { if (GodotObject.IsInstanceValid(summon.Body)) summon.Character?.Play("Stand"); if (GodotObject.IsInstanceValid(ring)) ring.QueueFree(); });
    }
}
