namespace ScrollsAndSlots;

// How the beasts move: striders, cats, apes, hydras, wyverns and the cloud serpent.
public partial class Valley
{
    static void RoadsBeasts()
    {
        // Plainstrider. Built to run, so it runs through them.
        Go("kind:84:1:Gust",Charge(2,.34f,.2f,1.9f));
        Go("book:Dash",Charge(3,.82f,.24f,-2.3f,Goal.Foe));
        Go("book:Scruff",Out(3,.42f,.08f,.62f,.42f,.9f));
        // Jungle Stalker.
        Go("kind:18:1:Mark",Leap(2,1.5f,.34f,1.55f,.26f,14,Goal.Row));
        Go("book:Baku",Leap(3,1.6f,.92f,1.9f,.3f,16,Goal.Row));
        // Jungle Silverback. Fists first.
        Go("kind:33:1:Dig",Leap(2,2.2f,.56f,1.35f,0,14,Goal.Row)with{Thud=.2f});
        Go("book:Bondo",Rush(3,1.9f,.96f,.6f,.56f)with{Goal=Goal.Row,Last=2.14f,Acts=[new(1.74f,"AttackUnarmed",1.5f,.06f)]});
        Go("book:Nuru",Leap(3,1.7f,.84f,2.9f,.2f,18,Goal.Row)with{Thud=.24f});
        // Brine Hydra. A great weight that slides rather than runs.
        Go("kind:34:0",Out(1,.3f,.02f,.34f,.26f));
        Go("kind:34:1:Nova",Out(2,.42f,.02f,.48f,.34f));
        Go("kind:34:1:Volley",Out(2,.28f,.02f,.4f,.44f));
        Go("kind:34:1:Strip",Out(2,.32f,.02f,.44f,.34f));
        Go("book:Krathos",Stalk(3,2.7f,.4f,0,.16f,.72f,1.06f,.46f,Gait.Walk)with{Goal=Goal.Row,Thud=.14f,Land=1.6f});
        Go("book:Pelagos",Backs(Rush(3,2.4f,.92f,.5f,.46f)));
        Go("book:Kuul",Backs(Stalk(3,2.5f,.34f,-1.1f,.1f,.6f,1.02f,.6f,Gait.Walk)with{Last=2.18f,Acts=[new(1.98f,"AttackUnarmed",1.7f,.08f)]}));
        // Grove Dryad. A canter out, the throw, and a canter home.
        Go("kind:30:0",Out(1,.34f,.02f,.32f,.24f,.7f));
        // Highland Wyvern. It fights from the air.
        Go("kind:38:1:Gust",Hover(2,.3f,1.1f,.6f,.35f,-1.3f));
        Go("kind:38:1:Plague",Swoop(2,1.5f,2.1f,1.7f,goal:Goal.Row));
        Go("book:Toruk",Swoop(3,1.7f,2.4f,-1.9f,.3f));
        Go("book:Keela",Hover(3,.56f,2.1f,.86f,.7f,.6f));
        Go("book:Azra",Hover(3,.46f,2.2f,.8f,.3f,0,-8));
        // Cloud Serpent. It swims in the air and never lands.
        Go("kind:43:0",Swoop(1,1.5f,1.2f,1.2f,.02f));
        Go("book:Arashi",Swoop(3,1.2f,2.3f,2.4f,.34f,Goal.Row,.36f));
        Go("kind:43:1:Volley",Hover(2,.44f,1.5f,.54f,.3f,.7f));
        Go("kind:43:1:Gust",Hover(2,.2f,1.5f,.44f,.35f,-.5f));
        Go("kind:43:1:Dazzle",Swoop(2,1.6f,1.5f,-1.5f,.1f));
        Go("book:Isumi",Swoop(3,1.4f,1.9f,1.9f,.5f,over:.2f));
        Go("book:Renmei",Hover(3,.62f,2.5f,.9f,1.9f,0,-16,blow:true));
    }
}
