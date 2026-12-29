using Godot;
using War;
namespace ScrollsAndSlots;

// The light on the ground under a unit. It says three things: which element the unit is, whose turn it is, and
// which units a chosen skill can reach. The player picks one of three styles in the options and sets how strong
// each of those is. It is the second child of a unit, after the body, and a cast that leaves the spot hides it.
public sealed partial class FootMark:Node3D
{
    public static readonly string[] Styles=["Living ground","Carved seal","Soft light"];
    static int style;
    static float waiting=1,turning=1,aiming=1;
    static Shader? ground,curtain;
    // Hot, main, deep and second colour, in the order of School. The second is the element's other colour.
    static readonly Color[][] Tones=[
        [new(1,.9f,.55f),new(1,.36f,.04f),new(.62f,.04f,.02f),new(1,.75f,.15f)],
        [new(.85f,1,.97f),new(.12f,.6f,1),new(.03f,.14f,.6f),new(.2f,1,.82f)],
        [new(.95f,1,.7f),new(.36f,.95f,.25f),new(.04f,.36f,.14f),new(1,.92f,.3f)],
        [new(1,.97f,.8f),new(1,.72f,.22f),new(.6f,.32f,.05f),new(.66f,.88f,1)],
        [new(.9f,.7f,1),new(.55f,.2f,1),new(.12f,.03f,.36f),new(.4f,1,.3f)]];

    readonly ShaderMaterial sheet=new(),light=new();
    readonly MeshInstance3D plane,glow;
    readonly float girth;
    float turn,aim;
    (bool Turn,int Aim,bool Steady) shown;
    Tween? change;

    // Takes the player's choice. Marks already on the field follow once they are refreshed.
    public static void Use(Profile p)
    {
        style=p.MarkStyle;
        (waiting,turning,aiming)=(p.MarkStrength(0)/100f,p.MarkStrength(1)/100f,p.MarkStrength(2)/100f);
    }
    public static FootMark Of(Node3D figure)=>figure.GetChild<FootMark>(1);

    /// <param name="width">The wider side of the body as it stands, in metres. The mark fits round it.</param>
    public FootMark(School school,float width)
    {
        girth=Math.Clamp(width*.46f,.66f,2.3f);
        ground??=GD.Load<Shader>("res://shaders/foot_mark.gdshader");
        curtain??=GD.Load<Shader>("res://shaders/foot_light.gdshader");
        sheet.Shader=ground;light.Shader=curtain;
        var tones=Tones[(int)school];
        sheet.SetShaderParameter("element",(int)school);
        sheet.SetShaderParameter("hot",tones[0]);sheet.SetShaderParameter("mid",tones[1]);
        sheet.SetShaderParameter("deep",tones[2]);sheet.SetShaderParameter("second",tones[3]);
        light.SetShaderParameter("hot",tones[0]);light.SetShaderParameter("mid",tones[1]);
        // Below every spell, so a cast always draws over the marks.
        sheet.RenderPriority=-40;light.RenderPriority=-39;
        plane=new(){MaterialOverride=sheet,Position=Vector3.Up*.03f,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
        glow=new(){MaterialOverride=light,Position=Vector3.Up*.44f,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            Mesh=new CylinderMesh{TopRadius=girth*1.22f,BottomRadius=girth*1.12f,Height=.86f,RadialSegments=40,Rings=1,CapTop=false,CapBottom=false}};
        AddChild(plane);AddChild(glow);
        Crown(false);
    }
    // A boss stands in a band of runes in every style.
    public void Crown(bool boss)
    {
        float reach=boss?2.15f:1.85f;
        plane.Mesh=new PlaneMesh{Size=Vector2.One*girth*reach*2};
        sheet.SetShaderParameter("reach",reach);sheet.SetShaderParameter("crown",boss?1f:0f);
        Refresh();
    }
    /// <param name="target">0 none, 1 a foe the chosen skill can hit, 2 a friend it can help.</param>
    /// <param name="steady">The foe that automatic play goes for first. Its hooks do not beat.</param>
    public void Show(bool active,int target,bool steady=false)
    {
        if(shown==(active,target,steady))return;
        shown=(active,target,steady);
        if(target!=0){sheet.SetShaderParameter("ally",target==2);sheet.SetShaderParameter("steady",steady);}
        change?.Kill();
        float turnFrom=turn,aimFrom=aim,turnTo=active?1:0,aimTo=target!=0?1:0;
        if(!IsInsideTree()){turn=turnTo;aim=aimTo;Refresh();return;}
        change=CreateTween();
        change.TweenMethod(Callable.From<float>(k=>{
            turn=Mathf.Lerp(turnFrom,turnTo,k);aim=Mathf.Lerp(aimFrom,aimTo,k);Refresh();
        }),0f,1f,.2f).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);
    }
    public void Refresh()
    {
        sheet.SetShaderParameter("style",style);
        sheet.SetShaderParameter("waiting",waiting);sheet.SetShaderParameter("turning",turning);sheet.SetShaderParameter("aiming",aiming);
        sheet.SetShaderParameter("turn",turn);sheet.SetShaderParameter("aim",aim);
        light.SetShaderParameter("power",turn*turning);
        // Nothing is drawn for a strength of zero.
        glow.Visible=turn*turning>.004f;
        plane.Visible=waiting*(1-turn)+turning*turn+aiming*aim>.004f;
    }
    // Neighbours do not move in step.
    public override void _Ready()=>sheet.SetShaderParameter("phase",(GlobalPosition.X*1.7f+GlobalPosition.Z*.9f)%20+20);
}
