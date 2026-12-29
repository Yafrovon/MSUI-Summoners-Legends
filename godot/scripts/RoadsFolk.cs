namespace ScrollsAndSlots;

// How the marching bodies move: ogres, gnolls, inquisitors, walkers, wizards and their machines.
public partial class Valley
{
    static partial void PlanRoads(){RoadsFolk();RoadsBeasts();RoadsDead();RoadsDragons();}
    static void RoadsFolk()
    {
        // Ogre Brute. He does with his own body what the big thing does.
        Go("book:Grok",Leap(3,1.9f,.72f,1.15f,.3f,10,Goal.Row,.44f)with{Last=2.06f,Thud=.2f,Acts=[new(1.7f,"AttackUnarmed",1.45f,.06f)]});
        Go("book:Umbo",Leap(3,.75f,.98f,2.7f,.12f,-38,stay:.36f)with{Thud=.26f});
        Go("book:Kragg",Stalk(3,2.3f,.62f,-1.5f,.1f,.75f,1.16f)with{Goal=Goal.Row,Land=1.3f,Thud=.14f});
        Go("book:Lug",Stalk(3,1.5f,.45f,.5f,.12f,.7f,1.02f,.46f,Gait.Walk));
        Go("kind:19:1:Dig",Rush(2,1.9f,.24f,.7f,.34f)with{Goal=Goal.Row});
        // Riverpaw Gnoll. He carries the iron in himself.
        Go("book:Grizzik",Rush(3,1.6f,.98f,-.9f,.5f));
        // Scarlet Inquisitor. The pen from close range, and the book shut by hand.
        Go("catalog:Scarlet Inquisitor:1:Censure",Out(1,.36f,.02f,.3f,.26f));
        Go("catalog:Scarlet Inquisitor:2:Accuse",Stalk(2,1.7f,.5f,-.5f,.06f,.52f,.68f,.36f,Gait.Walk));
        // Human Wizard. Two of them trust a ring of light more than their legs.
        var frost=new Turf("",Mouth.Frost,"8a7aff","e8e4ff","141238",Kerb.Icicle,6,Poise.Lift,Order.Burst){Stuff="9aa8e8",Craft=Craft.Frost};
        var seal=new Turf("",Mouth.Ring,"ffc24a","fff4d0","241a08",Kerb.Coin,7,Poise.Float,Order.Spiral){Stuff="caa050",Craft=Craft.Runes,Metal=.4f};
        Go("kind:1:1:Nova",Blink(2,.56f,.04f,frost,Goal.Middle,forms:1,blow:false,stay:.34f));
        Go("kind:1:1:Hush",Blink(2,.42f,.05f,seal,Goal.Middle,.6f,forms:1,blow:false));
        Go("book:Elowen",Out(3,.44f,.06f,.62f,.5f,-.7f,Gait.Walk,0));
        // Clockwork Walker.
        Go("book:Bilge",Charge(3,.86f,.12f,-1.9f)with{Gap=1.7f,Last=2.1f});
        Go("book:Rivnut",Rush(3,1.7f,.92f,.8f,.42f));
        Go("book:Hotshot",Out(3,.34f,.04f,.5f,.5f));
        // Cliff Giant. Four strides shake the field.
        Go("book:Haldur",Out(3,.4f,.05f,.95f,.46f,0,Gait.Walk,0)with{Land=.95f,Thud=.13f});
        Go("book:Sten",Out(3,.46f,.05f,.9f,.44f,.6f,Gait.Walk,0)with{Land=1.5f,Thud=.16f});
        // Felhound Keeper.
        Go("kind:14:1:Blight",Out(2,.38f,.02f,.42f,.32f));
        Go("kind:14:1:Strip",Out(2,.5f,.02f,.5f,.32f,.5f,forms:0));
        Go("book:Vezran",Rush(3,1.55f,.86f,-.8f,.44f));
        // Forest Grell. They run in, do it and run off.
        Go("kind:45:0",Rush(1,1.4f,.05f,.8f,.24f));
        Go("kind:45:1:Plague",Out(2,.52f,.04f,.5f,.3f,-.6f,forms:0));
        Go("kind:45:1:Dazzle",Leap(2,1.35f,.3f,1.5f,.2f));
        Go("book:Fizbit",Stalk(3,1.4f,.6f,1.3f,.1f,.9f,1.24f,.4f,Gait.Walk));
        Go("book:Glib",Out(3,.55f,.1f,.7f,.4f,.7f,forms:0));
        Go("book:Puck",Rush(3,1.3f,.94f,1.1f,.36f));
        // Timbermaw and Treant.
        Go("kind:31:1:Mark",Leap(2,1.7f,.26f,1.5f,.24f,12,Goal.Row)with{Thud=.18f});
        Go("book:Grumble",Stalk(3,1.9f,.4f,-.6f,.06f,.72f,.98f,.46f,Gait.Walk));
    }
}
