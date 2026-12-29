using Godot;
using War;
namespace ScrollsAndSlots;

// Quality rule 13 at the last step. ElementTones colours a piece when its stage is built, and there were four ways
// round it: a stage or a piece that switched it off, a colour handed straight to a material, and a colour written in
// a shader file. Here every spell material takes the caster's element once more where its colour leaves the shader.
// A colour that already belongs to the element is not touched. Any other becomes what the palette in ElementTones
// makes of it, so a spell of several colours keeps several. Stone, bone, iron and smoke keep how little colour they
// have and only turn toward the element. shaders/worn.gdshaderinc does the same on the graphics card.
//
// A colour that did pass through ElementTones is trusted with the element's second colour: sky in Light, fel green and
// slate in Dark. One that never did is raw. A water spell cast by a Light member would then be all sky and a leaf spell
// cast by a Dark member all green, so raw colours have ramps of their own below. They lead to the element's main
// colours and keep the second one for an accent. Provisional tuning.
public static class ElementWear
{
    /// <summary>The element of the cast being built or posed now. Null for a named boss, who keeps its own colours.</summary>
    public static Look? Caster;
    /// <param name="Core">A cast in which the element's second colour had taken over.</param>
    public readonly record struct Look(School School,bool Core);
    public static Look For(School school,string key)=>new(school,CoreCasts[(int)school].Contains(key.Replace("retained:","")));

    // Each element has a second colour, which belongs beside its own colours and not in their place: gold in Fire, sea foam in Water,
    // pollen yellow in Wind, pale sky and amber in Light, fel green in Dark. What a spell was first written in decides how much of
    // it comes out that way, and in these casts it led. A Dark spell was green nearly all over and read as Wind, a Wind
    // one all gold as Light, a Light one all sky as Water or all amber as Fire, and a Fire one all gold as Light. They keep to the element's own colours. Dark's lit parts keep
    // the green, which leaves it as the accent. Chosen by measure, about half of the spell or more, and by eye.
    static readonly HashSet<string>[] CoreCasts=[
        ["basic:Rend","book:Gnaw","book:Calanthe","book:Shara","book:Vance","catalog:Tauren Spiritwalker:2:Ancestral Rain","catalog:Troll Witch Doctor:2:Spirit Water","catalog:Sporeling:2:Spore Mist",
            "catalog:Ethereal:2:Fold Time","catalog:Wisp:1:Mote","kind:1","kind:11:0","kind:21:1:Gust","kind:26:1:Dazzle","kind:30:0","kind:32:1:Drain","kind:33:1:Dig","kind:34:1:Brand",
            "kind:36:1:Rip","kind:48:1:Plague","kind:59:0","kind:72:0","kind:72:1:Hush","kind:80:0","kind:81:0","kind:96:1:Mend"],
        ["kind:31:1:Guard","kind:59:0","book:Naruk"],
        ["book:Razan","book:Jamba","book:Yip","book:Shani","catalog:Tauren Shaman:2:Bison Call","catalog:Devilsaur:2:Slam","kind:10:1:Dazzle","kind:13:0",
            "kind:21:1:Volley","kind:26:1:Strip","kind:2:1:Strip","kind:34:1:Brand","kind:51:1:Rally","kind:56:1:Gust","kind:62:0","kind:64:0","kind:74:0","kind:75:0","kind:76:0","kind:87:0",
            "kind:87:1:Howl","kind:93:0","kind:94:0","kind:94:1:Rally"],
        ["catalog:Tauren Shaman:2:Spirit Rain","catalog:Sea Giant:1:Anchor Blow","catalog:Troll Witch Doctor:2:Spirit Water","book:Dorvian","kind:44:0","kind:64:1:Brand","kind:69:0","kind:78:0","kind:86:3",
            "book:Ormaz","book:Blythe","book:Sunshower","kind:35:1:Mark","kind:70:1:Mark","kind:3:1:Roar","kind:40:1:Dig","catalog:Infernal:1:Falling Stone","catalog:Infernal:2:Ruin","catalog:Obsidian Destroyer:2:Ebon Shell",
            "catalog:Dragonhawk:1:Featherbolt","catalog:Dragonhawk:2:Thermal","kind:31:1:Mark","kind:33:0","book:Auril","book:Velta"],
        ["book:Morsel","book:Mottle","catalog:Devilsaur:2:Quarry Cry","catalog:Troll Magi:4:Venom Pact",
            "kind:13:2:Haven","kind:14:0","kind:14:1:Blight","kind:16:1:Brand","kind:18:0","kind:19:1:Dig","kind:3:1:Rip","kind:59:0","kind:67:1:Plague",
            "kind:72:0","kind:72:1:Blight","kind:74:0","kind:82:1:Blight","kind:87:0","kind:8:0","kind:35:0","kind:39:1:Rip","kind:45:1:Web","kind:84:1:Rip",
            "basic:Hex","book:Nazek","book:Peat","kind:75:0","catalog:Sea Giant:2:Keelhaul","catalog:Night Elf Druid:1:Briar Thorn","kind:15:0","kind:26:0","kind:38:1:Plague",
            "kind:43:1:Dazzle","kind:47:0","kind:58:0","kind:64:0","kind:65:0","kind:79:1:Bash","kind:86:3","kind:93:0","kind:93:1:Bash","kind:94:0"]];
    static readonly (float From,float To)[] CoreHome=[(352,390),(183,222),(80,158),(42,60),(240,314)];
    static readonly Color[]?[] CoreRamp=[
        // Fire shines hardest, and an orange that is brighter than the screen turns yellow, so these start deeper.
        Keys((0,3,.95f,.98f),(20,15,1,1),(36,21,1,1),(46,25,1,1),(58,21,1,1),(75,15,1,1),(95,11,1,1),(130,6,1,.95f),(158,20,1,1),(184,26,1,1),(203,16,1,1),(222,8,1,1),(245,3,1,.95f),(275,356,1,.9f),(310,2,.95f,.95f),(345,2,1,1)),
        Keys((0,218,.85f,.98f),(40,206,.85f,1),(90,190,.75f,1),(150,186,.75f,1),(182,188,.8f,1),(222,214,.9f,1),(250,216,.85f,1),(300,214,.8f,1),(340,218,.8f,1)),
        Keys((0,104,.85f,.95f),(25,98,.88f,1),(43,92,.9f,1),(55,84,.85f,1),(75,84,.88f,1),(100,100,.88f,1),(150,150,.75f,1),(168,149,.7f,1),(208,146,.75f,1),(250,130,.85f,.95f),(300,100,.8f,.95f),(335,104,.8f,.95f)),
        Keys((0,43,.88f,.96f),(20,44,.85f,1),(40,48,.75f,1),(62,55,.5f,1),(90,53,.55f,1),(150,50,.45f,1),(180,52,.35f,1),(215,46,.7f,1),(250,43,.8f,1),(300,43,.6f,1),(340,43,.75f,.96f)),
        Keys((0,330,.95f,.85f),(14,318,.9f,.95f),(28,296,.85f,1),(42,280,.75f,1),(50,274,.7f,1),(57,112,.85f,1),(68,112,.85f,1),(76,292,.8f,1),(90,280,.85f,1),(97,298,.85f,1),(103,296,.85f,1),(112,264,.88f,1),(120,258,.88f,1),(135,254,.88f,1),(156,292,.6f,1),(184,288,.66f,1),(206,266,.82f,1),(232,254,.92f,1),(350,332,.92f,.85f))];

    // Where each element's colours lie on the wheel, in degrees. The pale ones are only right while they stay pale or
    // dull: a sky in Light, a slate in Dark. The strong ones are only right while they are strong: a crimson in Fire.
    // tools/roster-map/design/visuals/spell_colour.py judges by the same places.
    static readonly (float From,float To)[][] Home=[[(358,418)],[(160,247)],[(46,158)],[(13,61)],[(240,340),(104,143)]];
    // Light is added to what lies behind it. Over sunlit grass a wine red light turns orange, and Dark read as Fire; an
    // orange light in Light did too. As light the wine becomes orchid and the orange amber. Lit parts keep both.
    static readonly (float From,float To)[][] HomeGlow=[[(358,418)],[(160,247)],[(46,158)],[(31,61)],[(240,314),(104,143)]];
    static readonly (float From,float To)[] Pale=[default,default,default,(184,220),(192,238)];
    static readonly (float From,float To)[] Strong=[(334,360),default,default,default,default];
    // The same for raw colours, first for light and then for lit parts.
    static readonly (float From,float To)[][] RawGlow=[[(352,397)],[(170,246)],[(58,152)],[(33,60)],[(242,314),(104,136)]];
    static readonly (float From,float To)[][] RawBody=[[(352,396)],[(170,246)],[(56,152)],[(33,60)],[(242,334)]];
    static Color[] Keys(params (float At,float H,float S,float V)[] keys)
    {
        var ramp=new Color[Hues];
        for(int x=0;x<Hues;x++){
            float at=(x+.5f)*360/Hues;int n=Array.FindIndex(keys,k=>k.At>at);var b=n<0?keys[0]:keys[n];var a=keys[n<=0?^1:n-1];
            float from=a.At,to=b.At;if(n<0)to+=360;if(n==0)from-=360;
            ramp[x]=Color.FromHsv(a.H/360,a.S,a.V).Lerp(Color.FromHsv(b.H/360,b.S,b.V),(at-from)/(to-from));
        }
        return ramp;
    }
    // From a hue, to a colour of the element. In the order of School.
    static readonly Color[][] RawGlowRamp=[
        // Cold light is flame from the coal up: blue the red of it, cyan its gold, violet its crimson.
        Keys((40,37,1,1),(48,38,.95f,1),(57,43,.88f,1),(66,45,.88f,1),(95,38,.95f,1),(130,30,1,1),(158,36,.9f,1),(184,40,.85f,1),(203,24,.95f,1),(222,11,1,1),(245,3,1,.95f),(275,356,1,.9f),(310,348,.95f,.95f),(345,354,1,1)),
        Keys((0,230,.85f,1),(14,216,.9f,1),(24,200,.9f,1),(36,186,.8f,1),(46,180,.7f,1),(56,178,.55f,1),(80,172,.65f,1),(112,174,.85f,.95f),(150,178,.9f,1),(170,184,.9f,1),(252,240,.85f,1),(285,234,.8f,1),(320,230,.75f,1)),
        Keys((0,104,.85f,.95f),(16,92,.9f,1),(32,80,.9f,1),(46,66,.85f,1),(58,60,.8f,1),(168,149,.7f,1),(188,148,.62f,1),(208,146,.75f,1),(235,138,.85f,.95f),(265,124,.8f,.9f),(300,96,.8f,.95f),(335,110,.8f,.95f)),
        Keys((0,30,.9f,.98f),(18,34,.88f,1),(31,37,.85f,1),(62,53,.6f,1),(90,50,.6f,1),(130,46,.65f,1),(154,48,.5f,1),(163,196,.46f,1),(178,200,.5f,1),(187,48,.6f,1),(214,42,.85f,1),(238,34,.92f,1),(262,30,.8f,1),(292,32,.6f,1),(330,28,.75f,1)),
        Keys((0,330,.95f,.85f),(14,318,.9f,.95f),(28,296,.85f,1),(42,280,.75f,1),(50,274,.7f,1),(58,114,.85f,1),(90,112,.88f,1),(140,125,.85f,.9f),(156,296,.5f,1),(184,292,.62f,1),(206,266,.82f,1),(232,254,.92f,1),(350,332,.92f,.85f))];
    static readonly Color[][] RawBodyRamp=[
        Keys((40,36,.9f,1),(50,36,.85f,.97f),(62,40,.82f,.96f),(95,34,.86f,.92f),(140,28,.87f,.9f),(178,38,.85f,1),(200,22,.92f,.98f),(220,11,.94f,.92f),(245,2,.9f,.75f),(280,352,.9f,.7f),(320,348,.85f,.8f),(350,356,.9f,.95f)),
        Keys((0,230,.8f,.85f),(18,211,.7f,.8f),(32,197,.62f,.82f),(46,186,.58f,.95f),(66,180,.5f,.95f),(100,174,.7f,.85f),(150,178,.8f,.9f),(170,184,.82f,.92f),(252,238,.8f,.9f),(290,232,.7f,.85f),(325,228,.7f,.8f)),
        Keys((0,100,.7f,.7f),(18,84,.6f,.72f),(34,74,.6f,.8f),(48,66,.65f,.95f),(58,62,.65f,.95f),(168,148,.6f,.9f),(192,147,.57f,.9f),(215,144,.65f,.8f),(240,136,.75f,.7f),(275,122,.7f,.68f),(320,98,.65f,.8f)),
        Keys((0,29,.82f,.92f),(18,33,.8f,.95f),(31,36,.76f,.98f),(62,50,.55f,1),(100,46,.6f,.95f),(145,46,.5f,1),(161,198,.36f,1),(178,202,.42f,1),(188,46,.6f,1),(218,39,.82f,1),(245,30,.82f,.97f),(280,30,.5f,.92f),(330,27,.66f,.93f)),
        Keys((0,330,.85f,.6f),(20,312,.6f,.55f),(36,292,.5f,.6f),(50,272,.4f,.75f),(66,268,.45f,.72f),(95,282,.6f,.62f),(135,270,.65f,.62f),(163,290,.45f,.78f),(186,286,.55f,.82f),(208,264,.76f,.85f),(234,252,.84f,.8f),(350,332,.85f,.62f))];

    // Saturation and brightness between which a colour stops being pale and becomes strong.
    static readonly Vector4[] Loud=[new(.5f,.6f,9,10),new(9,10,9,10),new(9,10,9,10),new(.44f,.54f,9,10),new(.54f,.64f,.6f,.7f)];

    static bool ToCore(Look look,bool solid)=>look.Core&&!(solid&&look.School==School.Dark);
    static float Past(float hue,(float From,float To) w)=>w==default?360:Math.Max(0,Math.Abs(Mathf.Wrap(hue-(w.From+w.To)/2,-180f,180f))-(w.To-w.From)/2);
    /// <summary>How far a hue is outside the element: 0 is home, 1 is a stranger.</summary>
    static float Stranger(Look look,float hue,bool loud,bool solid,bool toned)
    {
        int s=(int)look.School;bool core=ToCore(look,solid);
        float past=core?Past(hue,CoreHome[s]):(toned?solid?Home:HomeGlow:solid?RawBody:RawGlow)[s].Min(w=>Past(hue,w));
        if(toned&&!(core&&look.School==School.Light))past=Math.Min(past,Past(hue,(loud?Strong:Pale)[s]));
        // Between fel green and violet lies grey, so there the step is short.
        return core?Mathf.SmoothStep(0f,3f,past):Mathf.SmoothStep(1f,9f,past);
    }
    // A blend between two ramp colours may pass through a hue the element does not have. It goes to the nearest it does.
    static Color Homed(School school,Color c,bool solid)
    {
        float hue=c.H*360,best=360,to=hue;
        foreach(var w in (solid?Home:HomeGlow)[(int)school].Append(c.S<.55f&&(school!=School.Dark||c.V<.72f)?Pale[(int)school]:default).Append(c.S>.6f?Strong[(int)school]:default)){
            if(w==default)continue;float past=Past(hue,w);if(past>=best)continue;best=past;
            if(past>0)to=Past(hue+past+3,w)<=0?hue+past+3:hue-past-3;
        }
        return best<=0?c:Color.FromHsv(Mathf.PosMod(to,360)/360,c.S,c.V);
    }

    static Color Tint(Look look,float hue,float v,bool solid,bool toned)
    {
        var school=look.School;bool core=ToCore(look,solid);
        if(toned&&!core)return Homed(school,ElementTones.Ramp(school,hue,v,solid).Tint,solid);
        var ramp=core?CoreRamp[(int)school]!:(solid?RawBodyRamp:RawGlowRamp)[(int)school];float at=hue*Hues-.5f;int from=Mathf.FloorToInt(at);
        var tint=ramp[Mathf.PosMod(from,Hues)].Lerp(ramp[Mathf.PosMod(from+1,Hues)],at-from);
        return Homed(school,solid?ElementTones.Lean(school,tint,v):tint,solid);
    }
    // How coloured a raw colour must be before it stops being stone: pale raw smoke turns warm in Fire and not pink.
    static float Quiet(bool toned)=>toned?.3f:.5f;
    // A raw cloud or mist is conjured, so it is more than stone and takes more of the element. Bone and iron are below this.
    static float Misty(float s,bool toned)=>toned?s:Math.Min(1,s*(1+.7f*Mathf.SmoothStep(.13f,.3f,s)));

    /// <summary>One colour as the element wears it. The same sum as the shader.</summary>
    public static Color Worn(Look look,Color c,bool solid,bool toned=false)
    {
        var school=look.School;
        float s=c.S,v=c.V;if(!ElementTones.Enabled||v<.004f||s<.02f)return c;
        var limit=Loud[(int)school];
        float loud=Math.Max(Mathf.SmoothStep(limit.X,limit.Y,s),Mathf.SmoothStep(limit.Z,limit.W,v)),hue=c.H*360;
        float away=Mathf.Lerp(Stranger(look,hue,false,solid,toned),Stranger(look,hue,true,solid,toned),loud)*Mathf.SmoothStep(.02f,.09f,s);
        if(away<=0)return c;
        var (_,rich,stone)=ElementTones.Ramp(school,c.H,v,solid);var tint=Tint(look,c.H,v,solid,toned);
        var vivid=Colors.White.Lerp(tint,MathF.Pow(s,rich))*v;var quiet=Colors.White.Lerp(stone,Misty(s,toned))*v;
        var result=c.Lerp(quiet.Lerp(vivid,Mathf.SmoothStep(.08f,Quiet(toned),s)),away);result.A=c.A;return result;
    }
    /// <summary>For a lamp, a spark or a plain material of the cast at hand.</summary>
    public static Color Worn(this Color c,bool solid=false,bool toned=false)=>Caster is {} look?Worn(look,c,solid,toned):c;

    /// <summary>For a lamp that falls on the ground. Pollen yellow light on red earth is orange, so Wind's lamps are green.</summary>
    public static Color Lamp(this Color c,bool toned=false)
    {
        var worn=c.Worn(false,toned);
        return Caster is {School:School.Wind}&&worn.S>.02f&&worn.H*360<100?Color.FromHsv(100/360f,worn.S,worn.V):worn;
    }

    // The palette as a picture the shader looks up: 72 hues across. Rows 0 to 6 are lit parts from dark to bright, row 7
    // is light. Alpha says how much of a stranger the hue is there when strong. Rows 8 and 9 say it for pale colours.
    const int Hues=72,Rows=10;
    static readonly ImageTexture?[] ramps=new ImageTexture?[20];
    static ImageTexture Ramp(Look look,bool toned)
    {
        int slot=(int)look.School*4+(toned?1:0)+(look.Core?2:0);if(ramps[slot] is {} made)return made;
        using var image=Image.CreateEmpty(Hues,Rows,false,Image.Format.Rgba8);
        for(int x=0;x<Hues;x++)
            for(int y=0;y<Rows;y++){
                float hue=(x+.5f)/Hues;bool solid=y is not(7 or 9),strong=y<8;
                var tint=Tint(look,hue,Math.Min(y,6)/6f,solid,toned);
                image.SetPixel(x,y,new(tint.R,tint.G,tint.B,Stranger(look,hue*360,strong,solid,toned)));
            }
        return ramps[slot]=ImageTexture.CreateFromImage(image);
    }
    public static void Release(){for(int i=0;i<ramps.Length;i++){ramps[i]?.Dispose();ramps[i]=null;}}

    /// <summary>Gives a spell material the element of the cast at hand. A material made for a named boss is left alone.</summary>
    /// <param name="toned">Its colours went through ElementTones on the way here.</param>
    public static ShaderMaterial Worn(this ShaderMaterial paint,bool toned=false)=>Worn(paint,Caster,toned);
    public static ShaderMaterial Worn(this ShaderMaterial paint,Look? caster,bool toned)
    {
        if(caster is not {} look||!ElementTones.Enabled)return paint;var school=look.School;
        var deep=ElementTones.Ramp(school,0,0,true).Stone;var pale=ElementTones.Ramp(school,0,1,true).Stone;
        paint.SetShaderParameter("elem_on",1+(int)school+(look.Core?.25f:0));
        paint.SetShaderParameter("elem_ramp",Ramp(look,toned));
        paint.SetShaderParameter("elem_loud",Loud[(int)school]);
        paint.SetShaderParameter("elem_deep",new Vector4(deep.R,deep.G,deep.B,ElementTones.Ramp(school,0,0,true).Rich));
        paint.SetShaderParameter("elem_pale",new Vector4(pale.R,pale.G,pale.B,Quiet(toned)));
        return paint;
    }
}
