namespace ScrollsAndSlots;

// How the dead and the damned move: walkers, ghouls, guards, banshees and dreadlords.
public partial class Valley
{
    static void RoadsDead()
    {
        // Plague Walker. He is in no hurry, and that is the frightening part.
        Go("kind:72:0",Out(1,.36f,.02f,.32f,.26f));
        Go("kind:72:1:Hush",Rush(2,1.7f,.2f,-.7f,.36f)with{Goal=Goal.Row});
        Go("kind:72:1:Drain",Out(2,.4f,.02f,.46f,.36f));
        Go("kind:72:1:Blight",Out(2,.3f,.02f,.4f,.3f));
        Go("book:Clive",Out(3,.62f,.06f,1.3f,.5f,0,Gait.Walk,0));
        Go("book:Otis",Leap(3,1.35f,.9f,1.05f,.4f,6)with{Thud=.2f});
        Go("book:Wilf",Out(3,.48f,.06f,1.0f,.44f,-.6f,Gait.Walk,0));
        // Risen Watchman. Halt is said to the face.
        Go("book:Aldric",Stalk(3,1.8f,.5f,0,.08f,.78f,1.04f,.42f,Gait.Walk));
        // Bone Guard.
        Go("book:Osric",Out(3,.56f,.06f,1.0f,.44f,0,Gait.Walk,0)with{Land=1.6f,Thud=.12f});
        Go("kind:11:1:Mark",Out(2,.4f,.02f,.5f,.34f));
        // Grave Ghoul. The humps in the turf are the ghoul.
        var grave=new Turf("",Mouth.Grave,"9ae04a","f0ffd0","15140c",Kerb.Stele,6,Poise.Lift,Order.Scatter){Stuff="6a675c",Craft=Craft.Runes};
        Go("book:Gnaw",Burrow(3,2.1f,.24f,1.2f,2.1f,grave,side:-2.1f)with{Goal=Goal.Row});
        Go("book:Fletcher",Rush(3,1.25f,.78f,1.0f,.4f));
        Go("book:Giblet",Rush(3,1.7f,1.0f,-1.1f,.36f));
        Go("book:Grin",Rush(3,2.3f,1.02f,.9f,.36f));
        // Lost Banshee. Her feet do not touch anything.
        Go("kind:32:1:Nova",Out(2,.5f,.02f,.6f,.36f,0,Gait.Walk,0));
        Go("kind:32:1:Drain",Stalk(2,1.7f,.6f,.9f,.04f,.5f,.62f,.4f,Gait.Walk));
        Go("book:Odette",Stalk(3,2.1f,.5f,0,.06f,.8f,1.06f,.5f,Gait.Walk)with{Goal=Goal.Row});
        Go("book:Edith",Out(3,.5f,.06f,.9f,.44f,-.7f,Gait.Walk,0));
        Go("book:Rosamund",Out(3,.58f,.06f,1.0f,.5f,0,Gait.Walk,0));
        // Dreadlord. He steps through the dark, or he comes down from it.
        var rift=new Turf("",Mouth.Rend,"b04aff","f4d8ff","10061c",Kerb.Thorn,6,Poise.Fold,Order.Unzip){Stuff="4a3460",Craft=Craft.Fissure};
        Go("kind:15:1:Drain",Blink(2,1.9f,.16f,rift,size:1.15f));
        Go("kind:15:1:Plague",Hover(2,.4f,1.6f,.5f,.2f,0,-14,1)with{High=1.3f});
        Go("book:Sathrion",Leap(3,1.8f,.8f,2.5f,.14f,18));
        Go("book:Orbazul",Leap(3,1.9f,.74f,3f,.1f,14,Goal.Row)with{Thud=.24f});
        Go("book:Nerazoth",Hover(3,.44f,1.9f,.9f,.2f,0,-8));
    }
}
