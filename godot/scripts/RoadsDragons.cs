namespace ScrollsAndSlots;

// How the dragons move. They lift off, breathe down on the foes and glide back to their place.
public partial class Valley
{
    static void RoadsDragons()
    {
        // Dragon Guardian.
        Go("kind:16:0",Hover(1,.32f,1.2f,.4f,.2f,0,-12,1,.24f)with{High=1.1f});
        Go("kind:16:1:Brand",Swoop(2,1.4f,1.9f,1.4f,.08f));
        Go("kind:16:1:Mark",Hover(2,.26f,1.8f,.52f,.3f,-.5f,-6));
        Go("kind:16:1:Nova",Hover(2,.5f,1.9f,.56f,.3f,0,-22,1)with{High=1.6f});
        Go("kind:16:1:Volley",Hover(2,.38f,1.7f,.5f,.25f,.5f,-12,1)with{High=1.45f});
        Go("book:Caladormu",Hover(3,.44f,1.9f,.72f,.5f,.6f,-14,1)with{High=1.6f});
        Go("book:Orygos",Hover(3,.5f,2.2f,.8f,1.2f,0,-18));
        Go("book:Velastrasz",Hover(3,.46f,2.1f,.76f,.3f,0,-22,1)with{High=1.8f});
        Go("book:Zerythia",Hover(3,.4f,2f,.8f,.3f,-.7f,-16));
        // Peak Drake.
        Go("kind:75:0",Hover(1,.3f,1.1f,.4f,.2f,0,-10,1,.24f)with{High=1f});
        Go("kind:75:1:Drain",Hover(2,.42f,1.6f,.5f,.2f,.4f,-12,1)with{High=1.4f});
        Go("kind:75:1:Hush",Hover(2,.4f,1.8f,.56f,.5f,0,-6));
        Go("kind:75:1:Nova",Hover(2,.5f,2f,.56f,.3f,0,-22,1)with{High=1.7f});
        Go("kind:75:1:Strip",Swoop(2,1.6f,1.9f,1.7f,.1f));
        Go("book:Kyranna",Swoop(3,1.1f,2.3f,-2.4f,.36f,Goal.Row,.4f));
        Go("book:Solonar",Hover(3,.42f,1.9f,.7f,.3f,0,-20,1)with{High=1.6f});
        Go("book:Tharax",Swoop(3,1.2f,3.2f,1.8f,.2f));
        Go("book:Vaeros",Hover(3,.56f,2.2f,.84f,1.9f,0,-10,blow:true)with{Land=1.6f,Thud=.2f});
        // Hatchling. Short wings and a great deal of effort.
        Go("kind:74:0",Hover(1,.36f,.8f,.4f,.15f,.3f,-10,1,.24f)with{High=.7f});
        Go("kind:74:1:Dazzle",Hover(2,.5f,1f,.54f,.2f,-.4f,-12,1)with{High=.85f});
        Go("kind:74:1:Nova",Hover(2,.46f,1.2f,.54f,.2f,0,-16,1)with{High=1f});
        Go("kind:74:1:Volley",Hover(2,.4f,1.1f,.5f,.2f,.5f,-12,1,.5f)with{High=.95f});
        Go("book:Mizu",Hover(3,.48f,1.2f,.7f,.3f,.5f,-14,1)with{High=1f});
        Go("book:Oxi",Rush(3,1.5f,.9f,.6f,.42f));
        Go("book:Piri",Hover(3,.52f,1.1f,.6f,.4f,-.4f,-16,1)with{High=.9f});
        Go("book:Tavi",Hover(3,.4f,1.1f,.62f,.5f,0,-4));
        // Chimaera.
        Go("book:Rivra",Hover(3,.42f,1.8f,.76f,.4f,0,-18,1)with{High=1.5f});
        Go("book:Syrak",Swoop(3,1.8f,2.2f,2f,.3f,Goal.Row));
    }
}
