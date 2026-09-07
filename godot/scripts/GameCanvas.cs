using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

/// <summary>Original procedural placeholder art and the small interactive hub surface.</summary>
public partial class GameCanvas : Control
{
    private readonly Vector2[] _summonPositions =
    [
        new(250, 542), new(392, 486), new(525, 575), new(653, 471), new(782, 555),
    ];
    private readonly Vector2[] _summonTargets =
    [
        new(250, 542), new(392, 486), new(525, 575), new(653, 471), new(782, 555),
    ];

    public event Action<Vector2>? HubClick;

    private GameView _view = GameView.Start;
    private bool _worldActive;

    public GameView View
    {
        get => _view;
        set { _view = value; RefreshMouseFilter(); }
    }

    /// <summary>
    /// True when a 3D world is rendering behind this canvas. Hub and battle
    /// then paint nothing and let pointer input fall through to the world.
    /// </summary>
    public bool WorldActive
    {
        get => _worldActive;
        set { _worldActive = value; RefreshMouseFilter(); }
    }

    private bool WorldShowing => WorldActive && View is GameView.Hub or GameView.Battle or GameView.Gear;

    /// <summary>
    /// Falling through takes Ignore, not Pass: a Pass control is still picked as
    /// the mouse focus, and the viewport marks the event handled either way, so
    /// _UnhandledInput in the 3D world would never see it.
    /// </summary>
    private void RefreshMouseFilter() =>
        MouseFilter = WorldShowing ? MouseFilterEnum.Ignore : MouseFilterEnum.Pass;
    public int SelectedSummon { get; set; }
    public int StageNumber { get; set; } = 1;
    public GameDifficulty Difficulty { get; set; } = GameDifficulty.Normal;

    public override void _Ready() => SetProcess(true);

    public override void _Process(double delta)
    {
        if (View != GameView.Hub) return;
        bool changed = false;
        for (int index = 0; index < _summonPositions.Length; index++)
        {
            Vector2 before = _summonPositions[index];
            _summonPositions[index] = before.MoveToward(_summonTargets[index], (float)delta * 145f);
            changed |= !before.IsEqualApprox(_summonPositions[index]);
        }
        if (changed) QueueRedraw();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (WorldShowing) return;
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } mouse) return;
        HubClick?.Invoke(mouse.Position);
        AcceptEvent();
    }

    public int FindSummonAt(Vector2 point)
    {
        for (int index = 0; index < _summonPositions.Length; index++)
            if (_summonPositions[index].DistanceTo(point) < 48f) return index;
        return -1;
    }

    public void MoveSelected(Vector2 point)
    {
        if (SelectedSummon < 0 || SelectedSummon >= _summonTargets.Length) return;
        _summonTargets[SelectedSummon] = new Vector2(
            Mathf.Clamp(point.X, 80, 875),
            Mathf.Clamp(point.Y, 315, 650));
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (WorldShowing) return;
        switch (View)
        {
            case GameView.Start: DrawRect(new Rect2(Vector2.Zero, Size), new Color("#09070a")); break;
            case GameView.Hub: DrawHub(); break;
            case GameView.Campaign: DrawCampaignMap(); break;
            case GameView.Battle: DrawBattlefield(); break;
            case GameView.Gear: DrawGearBackdrop(); break;
        }
    }

    private void DrawStartLandscape()
    {
        DrawSky(new Color("#22354c"), new Color("#8caeae"));
        DrawCircle(new Vector2(1040, 155), 72, new Color("#e9c9856c"));
        DrawCircle(new Vector2(1040, 155), 45, new Color("#f5d891"));
        DrawPolygon(
            [new Vector2(0, 375), new Vector2(250, 265), new Vector2(490, 380), new Vector2(780, 238), new Vector2(1100, 370), new Vector2(1280, 280), new Vector2(1280, 720), new Vector2(0, 720)],
            [new Color("#344d43")]);
        DrawPolygon(
            [new Vector2(0, 445), new Vector2(230, 346), new Vector2(470, 433), new Vector2(750, 328), new Vector2(1040, 440), new Vector2(1280, 355), new Vector2(1280, 720), new Vector2(0, 720)],
            [new Color("#4f684c")]);
        DrawPath(new Vector2(875, 720), new Vector2(790, 365), new Color("#bba67d"), 170, 44);
        DrawAbbey(new Vector2(810, 314), 1.25f, new Color("#9b8770"), new Color("#534943"));
        DrawTree(new Vector2(690, 390), 1.15f);
        DrawTree(new Vector2(1140, 405), 1.35f);
        DrawTree(new Vector2(1230, 475), 1.05f);
        DrawFence(new Vector2(635, 535), 390, 0.13f);
        DrawRect(new Rect2(0, 680, 1280, 40), new Color("#1118208e"));
    }

    private void DrawHub()
    {
        DrawSky(new Color("#5e8ba5"), new Color("#c5d5c2"), 76, 390);
        DrawCircle(new Vector2(820, 146), 43, new Color("#efd592"));
        DrawPolygon(
            [new Vector2(0, 315), new Vector2(190, 236), new Vector2(385, 326), new Vector2(610, 235), new Vector2(790, 322), new Vector2(947, 272), new Vector2(947, 720), new Vector2(0, 720)],
            [new Color("#496947")]);
        DrawRect(new Rect2(0, 350, 947, 370), new Color("#61804e"));
        DrawPath(new Vector2(420, 720), new Vector2(605, 335), new Color("#bdaa7d"), 250, 65);
        DrawCircle(new Vector2(123, 524), 85, new Color("#355e69"));
        DrawCircle(new Vector2(123, 518), 72, new Color("#4d8090"));
        DrawAbbey(new Vector2(584, 282), 0.9f, new Color("#9b8a73"), new Color("#514944"));
        DrawTree(new Vector2(90, 355), 1.15f);
        DrawTree(new Vector2(855, 352), 1.25f);
        DrawTree(new Vector2(720, 340), 0.82f);
        DrawFence(new Vector2(20, 650), 350, -0.04f);
        DrawFence(new Vector2(615, 625), 285, 0.04f);
        DrawRect(new Rect2(18, 174, 910, 495), new Color(0, 0, 0, 0), false, 2);

        Element[] elements = [Element.Fire, Element.Water, Element.Earth, Element.Light, Element.Dark];
        for (int index = 0; index < _summonPositions.Length; index++)
            DrawAvatar(_summonPositions[index], elements[index], 1f, index == SelectedSummon, index);
    }

    private void DrawCampaignMap()
    {
        DrawRect(new Rect2(0, 0, 1280, 720), new Color("#1b2029"));
        DrawRect(new Rect2(20, 82, 922, 613), new Color("#282e35"));
        DrawPolygon(
            [new Vector2(24, 700), new Vector2(24, 320), new Vector2(220, 210), new Vector2(420, 290), new Vector2(680, 182), new Vector2(940, 305), new Vector2(940, 700)],
            [new Color("#334137")]);
        for (int index = 0; index < 10; index++)
        {
            float x = 80 + index * 91;
            DrawLine(new Vector2(x, 178), new Vector2(x - 230, 700), new Color("#816f4e20"), 2);
        }
        DrawCircle(new Vector2(790, 310), 120, new Color("#263c35"));
        DrawCircle(new Vector2(790, 310), 94, new Color("#365a51"));
    }

    private void DrawBattlefield()
    {
        DrawSky(new Color("#273c4c"), new Color("#a4a895"), 76, 340);
        DrawPolygon(
            [new Vector2(0, 340), new Vector2(250, 290), new Vector2(530, 355), new Vector2(770, 282), new Vector2(1030, 355), new Vector2(1280, 290), new Vector2(1280, 720), new Vector2(0, 720)],
            [new Color("#465642")]);
        DrawRect(new Rect2(0, 410, 1280, 310), new Color("#505b43"));
        DrawPath(new Vector2(680, 720), new Vector2(670, 325), new Color("#907f62"), 650, 160);

        Element[] elements = [Element.Fire, Element.Water, Element.Earth, Element.Light, Element.Dark];
        Vector2[] party = [new(120, 430), new(250, 510), new(115, 590), new(370, 410), new(380, 590)];
        for (int index = 0; index < party.Length; index++) DrawAvatar(party[index], elements[index], 0.92f, false, index);

        if (StageNumber == 18)
        {
            DrawBoss(new Vector2(695, 505));
        }
        else
        {
            DrawEnemy(new Vector2(625, 430), 1f);
            DrawEnemy(new Vector2(755, 505), 1.08f);
            DrawEnemy(new Vector2(620, 600), 0.95f);
        }
        DrawCircle(new Vector2(530, 505), 33, new Color("#e8cf7160"));
        DrawCircle(new Vector2(530, 505), 18, new Color("#ffe89b88"));
        for (int i = 0; i < 6; i++)
            DrawLine(new Vector2(530, 505), new Vector2(530, 505) + Vector2.FromAngle(i * Mathf.Pi / 3f) * 55,
                new Color("#f3d98170"), 4);
    }

    private void DrawGearBackdrop()
    {
        DrawRect(new Rect2(0, 0, 1280, 720), new Color("#1b2029"));
        DrawRect(new Rect2(0, 76, 1280, 644), new Color("#232934"));
        DrawCircle(new Vector2(185, 353), 102, new Color("#0e121974"));
        Element[] elements = [Element.Fire, Element.Water, Element.Earth, Element.Light, Element.Dark];
        DrawAvatar(new Vector2(185, 425), elements[Math.Clamp(SelectedSummon, 0, 4)], 1.3f, true, SelectedSummon);
        DrawLine(new Vector2(370, 166), new Vector2(742, 166), new Color("#806a46"), 2);
    }

    private void DrawAvatar(Vector2 feet, Element element, float scale, bool selected, int variant)
    {
        Color armor = ElementColor(element);
        Color armorDark = armor.Darkened(0.34f);
        Color skin = variant switch
        {
            1 => new Color("#c99670"),
            2 => new Color("#e0ad82"),
            3 => new Color("#a97452"),
            4 => new Color("#d49a72"),
            _ => new Color("#d9a47d"),
        };
        Color hair = variant switch
        {
            1 => new Color("#33241d"),
            2 => new Color("#6b3d25"),
            3 => new Color("#d6b16c"),
            4 => new Color("#24242b"),
            _ => new Color("#4a3025"),
        };
        if (selected)
        {
            DrawArc(feet + new Vector2(0, 2), 37 * scale, 0, Mathf.Tau, 48, new Color("#f2d476"), 3 * scale, true);
            DrawCircle(feet + new Vector2(0, 2), 31 * scale, new Color(armor, 0.14f));
        }
        else DrawCircle(feet + new Vector2(0, 2), 24 * scale, new Color("#15201855"));

        Vector2 pelvis = feet + new Vector2(0, -42 * scale);
        DrawLine(pelvis + new Vector2(-8, 0) * scale, feet + new Vector2(-11, -3) * scale, armorDark, 10 * scale);
        DrawLine(pelvis + new Vector2(8, 0) * scale, feet + new Vector2(11, -3) * scale, armorDark, 10 * scale);
        DrawLine(pelvis + new Vector2(-12, 0) * scale, pelvis + new Vector2(-19, -42) * scale, skin, 7 * scale);
        DrawLine(pelvis + new Vector2(12, 0) * scale, pelvis + new Vector2(19, -42) * scale, skin, 7 * scale);
        DrawRect(new Rect2(pelvis + new Vector2(-17, -48) * scale, new Vector2(34, 48) * scale), armor, true);
        DrawPolygon(
            [pelvis + new Vector2(-17, -17) * scale, pelvis + new Vector2(17, -17) * scale, pelvis + new Vector2(10, 1) * scale, pelvis + new Vector2(-10, 1) * scale],
            [armorDark]);
        DrawCircle(pelvis + new Vector2(-20, -41) * scale, 9 * scale, armor.Lightened(0.1f));
        DrawCircle(pelvis + new Vector2(20, -41) * scale, 9 * scale, armor.Lightened(0.1f));
        DrawRect(new Rect2(pelvis + new Vector2(-18, -3) * scale, new Vector2(36, 7) * scale), new Color("#5e472b"), true);
        DrawCircle(pelvis + new Vector2(0, -66) * scale, 16 * scale, skin);
        DrawArc(pelvis + new Vector2(0, -67) * scale, 16 * scale, Mathf.Pi, Mathf.Tau, 16, hair, 8 * scale, true);
        DrawCircle(pelvis + new Vector2(-5, -65) * scale, 1.4f * scale, new Color("#241a18"));
        DrawCircle(pelvis + new Vector2(5, -65) * scale, 1.4f * scale, new Color("#241a18"));
        DrawCircle(pelvis + new Vector2(0, -25) * scale, 5 * scale, armor.Lightened(0.35f));
    }

    private void DrawEnemy(Vector2 feet, float scale)
    {
        Color fur = new("#8c7154");
        DrawCircle(feet, 24 * scale, new Color("#171b18aa"));
        DrawLine(feet + new Vector2(-7, -37) * scale, feet + new Vector2(-13, -2) * scale, fur.Darkened(0.3f), 10 * scale);
        DrawLine(feet + new Vector2(7, -37) * scale, feet + new Vector2(13, -2) * scale, fur.Darkened(0.3f), 10 * scale);
        DrawCircle(feet + new Vector2(0, -58) * scale, 27 * scale, fur);
        DrawPolygon(
            [feet + new Vector2(-22, -72) * scale, feet + new Vector2(-13, -95) * scale, feet + new Vector2(-4, -73) * scale],
            [fur.Darkened(0.16f)]);
        DrawPolygon(
            [feet + new Vector2(22, -72) * scale, feet + new Vector2(13, -95) * scale, feet + new Vector2(4, -73) * scale],
            [fur.Darkened(0.16f)]);
        DrawRect(new Rect2(feet + new Vector2(-25, -48) * scale, new Vector2(50, 28) * scale), new Color("#65443b"), true);
        DrawCircle(feet + new Vector2(-8, -61) * scale, 2.3f * scale, new Color("#f3c75f"));
        DrawCircle(feet + new Vector2(8, -61) * scale, 2.3f * scale, new Color("#f3c75f"));
    }

    private void DrawBoss(Vector2 feet)
    {
        DrawCircle(feet, 62, new Color("#171914aa"));
        DrawEnemy(feet, 1.75f);
        DrawCircle(feet + new Vector2(-44, -87), 18, new Color("#7b302a"));
        DrawCircle(feet + new Vector2(44, -87), 18, new Color("#7b302a"));
        DrawLine(feet + new Vector2(52, -58), feet + new Vector2(88, -8), new Color("#4a3524"), 12);
        DrawLine(feet + new Vector2(88, -8), feet + new Vector2(105, -1), new Color("#b8a16d"), 7);
    }

    private void DrawSky(Color top, Color bottom, float y = 0, float height = 420)
    {
        const int strips = 18;
        for (int index = 0; index < strips; index++)
        {
            float t = index / (float)(strips - 1);
            DrawRect(new Rect2(0, y + height * index / strips, 1280, height / strips + 1), top.Lerp(bottom, t));
        }
    }

    private void DrawAbbey(Vector2 basePoint, float scale, Color stone, Color roof)
    {
        DrawRect(new Rect2(basePoint + new Vector2(-80, -100) * scale, new Vector2(160, 100) * scale), stone, true);
        DrawRect(new Rect2(basePoint + new Vector2(-28, -165) * scale, new Vector2(56, 165) * scale), stone.Lightened(0.06f), true);
        DrawPolygon(
            [basePoint + new Vector2(-42, -164) * scale, basePoint + new Vector2(0, -218) * scale, basePoint + new Vector2(42, -164) * scale],
            [roof]);
        DrawPolygon(
            [basePoint + new Vector2(-95, -100) * scale, basePoint + new Vector2(0, -145) * scale, basePoint + new Vector2(95, -100) * scale],
            [roof.Darkened(0.05f)]);
        DrawRect(new Rect2(basePoint + new Vector2(-17, -47) * scale, new Vector2(34, 47) * scale), new Color("#45382f"), true);
        DrawCircle(basePoint + new Vector2(0, -135) * scale, 10 * scale, new Color("#d9c989"));
    }

    private void DrawTree(Vector2 basePoint, float scale)
    {
        DrawRect(new Rect2(basePoint + new Vector2(-7, -80) * scale, new Vector2(14, 80) * scale), new Color("#5a4430"), true);
        DrawCircle(basePoint + new Vector2(0, -100) * scale, 42 * scale, new Color("#385f3b"));
        DrawCircle(basePoint + new Vector2(-30, -84) * scale, 30 * scale, new Color("#426e40"));
        DrawCircle(basePoint + new Vector2(30, -84) * scale, 32 * scale, new Color("#315536"));
        DrawCircle(basePoint + new Vector2(8, -127) * scale, 28 * scale, new Color("#4e7b47"));
    }

    private void DrawFence(Vector2 start, float width, float slope)
    {
        Color wood = new("#806849");
        Vector2 end = start + new Vector2(width, width * slope);
        DrawLine(start, end, wood, 7);
        DrawLine(start + new Vector2(0, -22), end + new Vector2(0, -22), wood, 6);
        for (int index = 0; index <= 6; index++)
        {
            Vector2 at = start.Lerp(end, index / 6f);
            DrawLine(at + new Vector2(0, 12), at + new Vector2(0, -39), wood.Darkened(0.08f), 8);
        }
    }

    private void DrawPath(Vector2 near, Vector2 far, Color color, float nearWidth, float farWidth)
    {
        DrawPolygon(
            [near + new Vector2(-nearWidth / 2, 0), near + new Vector2(nearWidth / 2, 0), far + new Vector2(farWidth / 2, 0), far + new Vector2(-farWidth / 2, 0)],
            [color]);
    }

    public static Color ElementColor(Element element) => element switch
    {
        Element.Fire => new Color("#d85d42"),
        Element.Water => new Color("#3f8fc8"),
        Element.Earth => new Color("#70a34b"),
        Element.Light => new Color("#e5c85c"),
        Element.Dark => new Color("#8557aa"),
        _ => Colors.White,
    };
}
