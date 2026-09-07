using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

public partial class WorldStage
{
    private bool EmitRecipientSpell(Combatant target, SpellPresentationVariant? recipe, string phase, bool sound = true) =>
        EmitSourceSpell(target.Body.Position + Vector3.Up, recipe, phase, sound, target.Character?.Root);

    private string ActionAnimation(Combatant actor, BattleActionPresentation action)
    {
        // Equipped hand geometry is attached to the rig. Spell gestures never select
        // a weapon swing merely because the rig lacks a generic "SpellCast" clip.
        int order = _summons.FindIndex(x => ReferenceEquals(x, actor));
        int enemyOrder = _enemies.FindIndex(x => ReferenceEquals(x, actor));
        var visualIds = order >= 0 ? _roster[order].GearVisualIds :
            enemyOrder >= 0 && _liveWave > 0 && _liveWave <= _liveWaves.Count ? _liveWaves[_liveWave - 1][enemyOrder].GearVisualIds : [];
        ItemDefinition? weapon = visualIds
            .Select(id => _presentationContent?.Items.GetValueOrDefault(id)).FirstOrDefault(x => x?.Slot == GearSlot.MainHand);
        if (weapon?.OccupiesBothHands == true && action.Style is "melee" or "sweep" &&
            action.Animations.FirstOrDefault() is "Special1H" or "Attack1H" or "Attack1HPierce")
        {
            string preferred = action.Animations.Contains("Special1H") ? "Special2H" :
                weapon.Visual?.WeaponClass?.Contains("Staff", StringComparison.OrdinalIgnoreCase) == true ? "Attack2HL" : "Attack2H";
            if (actor.Character?.Has(preferred) == true) return preferred;
        }
        if (action.Style == "shoot" && weapon?.Visual?.WeaponClass?.Contains("Gun", StringComparison.OrdinalIgnoreCase) == true && actor.Character?.Has("AttackRifle") == true)
            return "AttackRifle";
        return action.Animations.FirstOrDefault(x => actor.Character?.Has(x) == true) ?? "Stand";
    }

    private void PlayGesture(Combatant actor, string clip, double windup, double recovery, float speed)
    {
        if (actor.Character is not { } character || actor.Dead) return;
        double seconds = windup + recovery;
        // Source strike/cast clips reach their contact/release pose near the middle.
        float rate = (float)Math.Clamp(character.Duration(clip) * .48 / Math.Max(.08, windup), .35, 4) * speed;
        character.Play(clip, rate, restart: true);
        if (clip == "Stand")
        {
            // Small critters author no attack/cast clip. A bounded body motion
            // accompanies their real run-up/impact instead of a motionless idle.
            Vector3 rest = character.Root.Position;
            Vector3 restRotation = character.Root.Rotation;
            Vector3 forward = Vector3.Right; // Imported M2 rigs face local +X.
            var gesture = character.Root.CreateTween(); _liveTweens.Add(gesture);
            gesture.TweenProperty(character.Root, "position", rest - forward * .12f + Vector3.Up * .06f, windup * .55 / speed).SetTrans(Tween.TransitionType.Sine);
            gesture.TweenProperty(character.Root, "position", rest + forward * .32f + Vector3.Up * .12f, windup * .45 / speed).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
            gesture.TweenProperty(character.Root, "position", rest, Math.Max(.1, recovery) / speed).SetTrans(Tween.TransitionType.Sine);
            gesture.TweenCallback(Callable.From(() => { if (GodotObject.IsInstanceValid(character.Root)) { character.Root.Position = rest; character.Root.Rotation = restRotation; } }));
        }
    }

    private Vector3 ContactPoint(Combatant actor, Combatant target, Vector3 from)
    {
        Vector3 direction = target.Body.Position - from; direction.Y = 0;
        if (direction.LengthSquared() < .001f) direction = Vector3.Right;
        direction = direction.Normalized();
        float Radius(Combatant unit)
        {
            Aabb bounds = unit.Body.GlobalTransform * BattleBounds(unit.Body.GetInstanceId().ToString(), unit.Body);
            return Math.Clamp((Math.Abs(direction.X) * bounds.Size.X + Math.Abs(direction.Z) * bounds.Size.Z) * .35f, .3f, 4.5f);
        }
        float reach = Math.Clamp(Radius(actor) + Radius(target) + .25f, 1.05f, 9f);
        Vector3 point = target.Body.Position - direction * reach;
        point.Y = _region?.GroundHeight(point.X, point.Z, point.Y) ?? point.Y;
        return point;
    }

    private void RunTo(Combatant actor, Vector3 from, Vector3 to, double duration, float speed, Action? completed = null)
    {
        if (!GodotObject.IsInstanceValid(actor.Body) || actor.Dead) return;
        string clip = actor.Character?.Has("Run") == true ? "Run" : "Walk";
        actor.Character?.Play(clip, (float)Math.Clamp(from.DistanceTo(to) / Math.Max(.01, duration) / 7, .7 * speed, 2.4 * speed));
        FaceDirection(actor.Body, to - from);
        Tween tween = actor.Body.CreateTween(); _liveTweens.Add(tween);
        tween.TweenMethod(Callable.From<float>(weight =>
        {
            if (!GodotObject.IsInstanceValid(actor.Body)) return;
            // Short acceleration/deceleration ramps, with constant speed through the middle.
            const float ramp = .18f; const float peak = 1f / (1f - ramp);
            float travel = weight < ramp ? peak * weight * weight / (2 * ramp) : weight > 1 - ramp
                ? 1 - peak * (1 - weight) * (1 - weight) / (2 * ramp) : peak * (weight - ramp * .5f);
            Vector3 point = from.Lerp(to, travel);
            point.Y = _region?.GroundHeight(point.X, point.Z, point.Y) ?? point.Y;
            actor.Body.Position = point;
        }), 0f, 1f, Math.Max(.01, duration));
        if (completed is not null) tween.TweenCallback(Callable.From(completed));
    }

    private double Choreograph(CombatEvent[] events, SkillDefinition? skill, SpellPresentationVariant? recipe)
    {
        CombatEvent first = events[0];
        Combatant? actor = Resolve(first.ActorSide, first.ActorOrder);
        float speed = _liveSpeed;
        BattleActionPresentation action = recipe?.Action ?? BattleActionPresentation.For(skill);
        bool acts = actor is not null && !actor.Dead && skill is not null;
        bool close = acts && action.Style is "melee" or "sweep" &&
            events.Any(x => x.TargetSide != first.ActorSide);
        Vector3 home = actor?.Body.Position ?? Vector3.Zero;
        Vector3 rotation = actor?.Body.Rotation ?? Vector3.Zero;
        Vector3 current = home;
        if (actor is Summon summon) summon.Target = null;
        Node3D[] held = actor?.Character is { } rig ? PackGltf.FindNodes<Node3D>(rig.Root)
            .Where(x => x.HasMeta("gear_slot") && x.GetMeta("gear_slot").AsString() is "MainHand" or "OffHand")
            .Where(x => x.Visible).ToArray() : [];
        if (acts && action.Style is "cast" or "channel" or "aura" or "shout")
            foreach (var item in held) item.Visible = false;
        string clip = actor is null ? "Stand" : ActionAnimation(actor, action);
        // Buffs emit one log entry per status. Present the cast once, retaining real heals/revives.
        var perTarget = events.GroupBy(x => (x.TargetSide, x.TargetOrder)).Select(group =>
            group.Where(x => !x.IsStatusChange && (skill?.Damage is not null || x.Damage != 0))
                .DefaultIfEmpty(group.Last()).ToArray()).ToArray();
        int beats = perTarget.Max(x => x.Length);
        double clock = 0;
        if (acts && !close)
        {
            var focusEvent = events.FirstOrDefault(x => x.TargetSide != first.ActorSide) ?? first;
            if (Resolve(focusEvent.TargetSide, focusEvent.TargetOrder) is { } focus && focus != actor)
                FaceDirection(actor!.Body, focus.Body.Position - home);
            string ready = clip.Contains("Omni") ? "ReadySpellOmni" : action.Style == "shoot" ? "ReadyBow" : "ReadySpellDirected";
            actor!.Character?.Play(actor.Character.Has(ready) ? ready : clip, speed, restart: true);
            EmitSourceSpell(home + Vector3.Up, recipe, "precast", anchor: actor.Character?.Root);
        }
        for (int beat = 0; beat < beats; beat++)
        {
            CombatEvent[] hits = perTarget.Where(x => x.Length > beat).Select(x => x[beat]).ToArray();
            CombatEvent contact = hits.FirstOrDefault(x => x.TargetSide != first.ActorSide) ?? hits[0];
            Combatant? victim = Resolve(contact.TargetSide, contact.TargetOrder);
            if (close && victim is not null && contact.TargetSide != first.ActorSide)
            {
                Vector3 next = ContactPoint(actor!, victim, current);
                double run = current.DistanceTo(next) / action.RunSpeed / speed;
                Vector3 from = current;
                Schedule(clock, () => RunTo(actor!, from, next, run, speed));
                clock += run; current = next;
            }
            int beatIndex = beat;
            double gestureAt = clock;
            if (acts)
                Schedule(gestureAt, () =>
                {
                    if (!GodotObject.IsInstanceValid(actor!.Body) || actor.Dead) return;
                    if (victim is not null && victim != actor) FaceDirection(actor.Body, victim.Body.Position - actor.Body.Position);
                    PlayGesture(actor, clip, beatIndex == 0 ? action.Windup : action.HitSpacing, action.Recovery, speed);
                    EmitSourceSpell(actor.Body.Position + Vector3.Up, recipe, "cast", anchor: actor.Character?.Root);
                });
            double release = clock + (beat == 0 ? action.Windup : action.HitSpacing) / speed;
            bool projectile = acts && !close && action.Style is "shoot" or "throw" or "cast" or "channel" &&
                (action.Style is "shoot" or "throw" || _spellVisuals?.HasVisual(recipe, "travel") == true);
            double impactAt = release + (projectile ? action.ProjectileSeconds / speed : 0);
            foreach (CombatEvent hit in hits)
            {
                Combatant? target = Resolve(hit.TargetSide, hit.TargetOrder);
                if (target is null) continue;
                if (projectile && target != actor)
                    Schedule(release, () =>
                    {
                        if (GodotObject.IsInstanceValid(actor!.Body) && GodotObject.IsInstanceValid(target.Body))
                            LiveProjectile(actor.Body.Position + Vector3.Up * 1.25f, target.Body.Position + Vector3.Up, recipe, action.ProjectileSeconds / speed);
                    });
                Schedule(impactAt, () =>
                {
                    if (!GodotObject.IsInstanceValid(target.Body)) return;
                    ApplyLiveImpact(hit);
                    bool wasDead = target.Dead;
                    target.Dead = hit.TargetHealth <= 0;
                    if (hit.Damage != 0) SpawnDamageNumber(target.Body.Position, hit.Damage, hit.Critical, hit.Glancing, hit.Crushing);
                    bool sourced = EmitRecipientSpell(target, recipe, "impact");
                    if (hit.Damage <= 0 || action.Style is "aura" or "shout" or "channel")
                        sourced |= EmitRecipientSpell(target, recipe, "aura", false);
                    if (!sourced) EmitLiveImpact(target.Body.Position + Vector3.Up, recipe, hit.Damage < 0);
                    // Contact accents remain visible even on static-only source meshes.
                    EmitActionAccent(target.Body.Position, recipe, action.Style, speed);
                    if (target.Dead) target.Character?.Play("Death", speed, restart: !wasDead);
                    else if (wasDead) target.Character?.Play("Stand");
                    else if (hit.Damage > 0 && target != actor)
                    {
                        target.Character?.Play("CombatWound", speed, restart: true);
                        Schedule(.2 / speed, () => { if (GodotObject.IsInstanceValid(target.Body) && !target.Dead) target.Character?.Play("Stand"); });
                    }
                });
            }
            clock = impactAt + action.HitSpacing / speed;
        }
        // Status updates belong to this action's last impact, not another attack animation.
        Schedule(Math.Max(0, clock - action.HitSpacing / speed) + .001, () =>
        {
            foreach (var state in events.GroupBy(x => x.TargetId).Select(x => x.Last())) ApplyLiveImpact(state);
        });
        if (acts)
        {
            clock += action.Recovery / speed;
            if (close)
            {
                Vector3 from = current;
                double run = current.DistanceTo(home) / action.RunSpeed / speed;
                Schedule(clock, () => RunTo(actor!, from, home, run, speed, () =>
                {
                    if (!GodotObject.IsInstanceValid(actor!.Body)) return;
                    actor.Body.Position = home; actor.Body.Rotation = rotation;
                    foreach (var item in held) if (GodotObject.IsInstanceValid(item)) item.Visible = true;
                    if (!actor.Dead) actor.Character?.Play("Stand");
                })); clock += run;
            }
            Schedule(clock + .04, () =>
            {
                if (!GodotObject.IsInstanceValid(actor!.Body)) return;
                actor.Body.Position = home; actor.Body.Rotation = rotation;
                foreach (var item in held) if (GodotObject.IsInstanceValid(item)) item.Visible = true;
                if (!actor.Dead) actor.Character?.Play("Stand");
            });
        }
        return clock + .12;
    }

    private static ImmediateMesh SlashMesh()
    {
        var mesh = new ImmediateMesh(); mesh.SurfaceBegin(Mesh.PrimitiveType.Triangles);
        const int segments = 14;
        Vector3 Point(float angle, float radius) => new(MathF.Cos(angle) * radius, MathF.Sin(angle) * radius, 0);
        for (int i = 0; i < segments; i++)
        {
            float a = -1.3f + 2.5f * i / segments, b = -1.3f + 2.5f * (i + 1) / segments;
            float widthA = .16f * MathF.Sin(MathF.PI * i / segments), widthB = .16f * MathF.Sin(MathF.PI * (i + 1) / segments);
            Vector3 innerA = Point(a, .85f), outerA = Point(a, .85f + widthA);
            Vector3 innerB = Point(b, .85f), outerB = Point(b, .85f + widthB);
            foreach (Vector3 p in new[] { innerA, outerA, outerB, innerA, outerB, innerB }) mesh.SurfaceAddVertex(p);
        }
        mesh.SurfaceEnd(); return mesh;
    }

    private void EmitActionAccent(Vector3 point, SpellPresentationVariant? recipe, string style, float speed)
    {
        if (_effectRoot is null) return;
        Color color = new(recipe?.Emitters.FirstOrDefault(x => x.Phase == "impact")?.MidColor ?? "#d4dff0");
        bool ring = style is "aura" or "shout" or "channel" or "sweep";
        var mesh = new MeshInstance3D { Position = point + Vector3.Up * (ring ? .12f : 1f),
            Mesh = style == "melee" ? SlashMesh() : new TorusMesh { InnerRadius = ring ? .7f : .2f, OuterRadius = ring ? .85f : .26f, Rings = 24, RingSegments = 8 },
            MaterialOverride = new StandardMaterial3D { AlbedoColor = color with { A = .8f },
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled } };
        if (!ring) mesh.RotationDegrees = new Vector3(65, 20, 25);
        _effectRoot.AddChild(mesh);
        if (style == "melee" && _camera is not null) mesh.LookAt(_camera.GlobalPosition, Vector3.Up);
        var material = (StandardMaterial3D)mesh.MaterialOverride;
        Tween tween = mesh.CreateTween(); _liveTweens.Add(tween); tween.SetParallel();
        tween.TweenProperty(mesh, "scale", Vector3.One * (ring ? 2f : 1.7f), .35 / speed);
        tween.TweenProperty(material, "albedo_color:a", 0f, .35 / speed);
        tween.Chain().TweenCallback(Callable.From(mesh.QueueFree));
    }
}
