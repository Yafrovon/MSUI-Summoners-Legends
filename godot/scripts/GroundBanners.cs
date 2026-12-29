namespace ScrollsAndSlots;

// Dwarf Riflemen, Scarlet Champions and Commanders, Plague Walkers, Plainstriders and Risen Watchmen.
public partial class Valley
{
    static void GroundPowderhouse()
    {
        // Hot plate falls and the grass takes it in with a hiss of sparks.
        Ground("catalog:Dwarf Rifleman:1:Flintlock",new Turf("Lame|Collar",Mouth.Burn,"ff7a10","ffe890","24160c",Kerb.Cobble,5,Poise.Lift,Order.Burst){Stuff="4a3018",Craft=Craft.Char,Least=.48f,In=false,Most=4});
        // An eye to look out of needs an eye to come out of. Brass leaves, blue sight below.
        Ground("catalog:Dwarf Rifleman:2:Sight In",new Turf("Rim|Iris leaf|Lever",Mouth.Iris,"20b8ff","d8f8ff","3a2c14",Kerb.Scale,12,Poise.Fold,Order.Spiral){Stuff="7a5a24",Metal=.6f,Craft=Craft.Frost,Sides=8},
            new Turf("Thrown leaf",Mouth.Iris,"20b8ff","d8f8ff","3a2c14",Kerb.None,0,Poise.Lift,Order.Spiral){Sides=5,Least=.45f,Most=4,In=false});
        // The auger has struck water. The buckle and the straps go down the bore after it.
        Ground("book:Keldan",new Turf("Strap|Buckle|Bore jet",Mouth.Pool,"10c8ff","e0fcff","0c2c3c",Kerb.Shell,9,Poise.Bow,Order.Spiral){Stuff="4a7a8a",Craft=Craft.Stream,Least=.6f,Most=3},
            new Turf("Spent water",Mouth.Pool,"10c8ff","e0fcff","0c2c3c",Kerb.None,0,Poise.Lift,Order.Burst){Least=.32f,Most=5},
            // The guard already up on the foe stands in a sill of its own water, and its plates go back into it.
            new Turf("Ward pane|Ward stile|Ward rail",Mouth.Pool,"2a90ff","e0f4ff","0c2438",Kerb.Shell,6,Poise.Fold,Order.Burst){Stuff="3a6a9a",Craft=Craft.Stream,Sides=6,Least=.5f,Share=1.1f,Most=4,Reach=1});
        // The blind grows back down into the oak it was cut from, and gold sap stands in every post hole.
        Ground("book:Torvald",new Turf("Plank|Post|Batten|Tie beam|Shingle",Mouth.Roots,"ffa818","fff0a0","2a1a0c",Kerb.Splinter,13,Poise.Lift,Order.Unzip){Stuff="5a3a1a",Craft=Craft.Grain,Sides=9,Tall=.5f,Share=.6f,Reach=1.02f,Most=5},
            new Turf("Found|Point",Mouth.Ring,"ffa818","fff0a0","2a1a0c",Kerb.Candle,6,Poise.Lift,Order.Spiral){Stuff="6a4a20",Sides=6,Share=.6f,Most=6});
        // The cellar trap. Violet powder glows under it, and what the blast throws leaves its own small craters.
        Ground("book:Dolm",new Turf("Hoop|Lip|Stave|Keg head",Mouth.Geode,"a030ff","f0c0ff","1c1020",Kerb.Splinter,10,Poise.Lift,Order.Burst){Stuff="3a2418",Craft=Craft.Fissure,Sides=8,Share=1.3f,Most=5},
            new Turf("Thrown hoop|Broken stave|Violet spike",Mouth.Burn,"a030ff","f0c0ff","1c1020",Kerb.Flame,5,Poise.Lift,Order.Burst){Stuff="5a2080",Least=.42f,Most=8,Share=.8f,In=false});
    }
    static void GroundCrusade()
    {
        // Spent plates are given to the fire they came from.
        Ground("catalog:Scarlet Champion:2:Shoulder Check",new Turf("Spent plate",Mouth.Burn,"ff2a10","ffb850","2c0c0c",Kerb.Flame,4,Poise.Lift,Order.Burst){Stuff="8a2010",Least=.42f});
        // A font of rings. The rail comes up out of holy water and the mail runs back into it.
        Ground("catalog:Scarlet Champion:2:Split Mail",new Turf("Rail",Mouth.Pool,"1088f0","c8ecff","0c2038",Kerb.Link,10,Poise.Float,Order.Spiral){Stuff="6a5a34",Metal=.6f,Craft=Craft.Stream,Least=.7f,Share=1.4f},
            new Turf("Link",Mouth.Pool,"1088f0","c8ecff","0c2038",Kerb.None,0,Poise.Lift,Order.Burst){Least=.36f,Most=6,In=false});
        // The procession's road is sewn into the lawn. It is unpicked in gold thread for the carpet and sewn up behind it.
        Ground("book:Bastian",new Turf("Roll|Gold hem|Inner line|Woven sun|Lozenge",Mouth.Seam,"ffb010","fff4a0","4a0c18",Kerb.Shell,12,Poise.Fold,Order.Unzip){Stuff="8a6420",Metal=.4f,Craft=Craft.Weave,Sides=11,Most=6,Share=1.1f});
        // The plate is stamped into the ground and the coil winds up out of the dent.
        Ground("book:Conradin",new Turf("Footplate|Cuff|Strut|Spring steel",Mouth.Iris,"ff2410","ffb850","2c2220",Kerb.Rib,11,Poise.Lift,Order.Spiral){Stuff="5a4a40",Metal=.6f,Craft=Craft.Storm,Sides=9,Most=4},
            new Turf("Leaf spring",Mouth.Rend,"ff2410","ffb850","2c2220",Kerb.Blade,5,Poise.Lift,Order.Burst){Stuff="5a4a40",Metal=.5f,Least=.5f});
    }
    static void GroundHighcommand()
    {
        // Consecrated cold. Each collar rises from a disc of it with the order's words frozen round the edge.
        Ground("catalog:Scarlet Commander:2:Brace",new Turf("Gorget lame|Rolled lip|Bib point",Mouth.Frost,"18b8ff","e8fcff","1c3a50",Kerb.Shell,8,Poise.Bow,Order.Spiral){Stuff="8cb0c4",Craft=Craft.Runes,Sides=7,Share=1.1f,Least=.6f,Most=4,Reach=1.05f});
        // The wax runs down through the lawn, and what drips stands up again as little seals.
        Ground("book:Roderic",new Turf("Ribbon|Pressed wax",Mouth.Pool,"ff2410","ffc050","5a0614",Kerb.Drop,8,Poise.Bow,Order.Scatter){Stuff="8a0c1c",Craft=Craft.Fissure,Least=.62f,Share=1.1f});
        // The road the couriers ride is under the road. It shows white wherever a lance is planted.
        Ground("book:Edmund",new Turf("Shaft|Lance",Mouth.Ring,"50a0ff","f0f8ff","1c2c44",Kerb.Feather,7,Poise.Bow,Order.Burst){Stuff="a0b4cc",Craft=Craft.Stream,Sides=5,Least=.6f,Share=.9f,Most=5},
            new Turf("Safe road",Mouth.Cloud,"50a0ff","f0f8ff","1c2c44",Kerb.None,0,Poise.Lift,Order.Burst){Least=.36f,Most=12});
        // It gallops out of a gust that never quite closes, and every hoof leaves a turn of wind in the grass.
        Ground("book:Baldwin",new Turf("Cannon|Barrel",Mouth.Cloud,"10e898","e8fff0","10382c",Kerb.Feather,14,Poise.March,Order.Spiral){Stuff="4a9a80",Craft=Craft.Stream,Sides=9,Turn=2.6f,Share=2.2f,Most=2,Least=.9f,Stays=.6f},
            new Turf("Hoof light",Mouth.Cloud,"10e898","e8fff0","10382c",Kerb.None,0,Poise.Lift,Order.Spiral){Turn=2.6f,Least=.38f,Most=13});
        // An oath is sworn on the ground first. The words are laid down in gold and the hand comes up through them.
        Ground("book:Leofric",new Turf("Cuff|Wrist|Back plate|Line|Thumb|Finger",Mouth.Ring,"ffa010","fff4b8","3a2c14",Kerb.Stele,12,Poise.Bow,Order.Spiral){Stuff="8a7a50",Craft=Craft.Runes,Sides=9,Turn=.6f,Share=1.2f,Most=1,Tall=.6f,Reach=1});
        // The ledger's strongroom. The post stands in an iron-red vault and each weight is owed a grave.
        Ground("book:Mortimer",new Turf("Foot step|Post",Mouth.Grave,"ff1848","ffa0a8","1c1822",Kerb.Stele,10,Poise.Lift,Order.Unzip){Stuff="3a3244",Craft=Craft.Runes,Depth=1.7f,Most=1},
            new Turf("Weight body|Debt hook|Pan rim",Mouth.Iris,"a040ff","f0c0ff","241c30",Kerb.Coin,6,Poise.Float,Order.Scatter){Stuff="6a5a34",Metal=.6f,Sides=6,Least=.42f,Share=.8f,Most=8,Reach=1.05f});
    }
    static void GroundBlightfold()
    {
        // The house it was stolen from is under there with the hearth still in. The plate comes up warm.
        Ground("book:Merry",new Turf("Old plate",Mouth.Iris,"ff9a18","fff0a0","4c3c28",Kerb.Petal,12,Poise.Fold,Order.Spiral){Stuff="a08c64",Craft=Craft.Vines,Sides=12,Tall=.45f,Turn=.4f,Reach=1.05f});
        // Fairy ground, soft and rotten. Every cap has a dark round of its own to stand in.
        Ground("book:Barnaby",new Turf("Fairy ring|Spore body",Mouth.Ink,"b040ff","f4c8ff","1c0e28",Kerb.Mushroom,4,Poise.Lift,Order.Scatter){Stuff="5a3a7a",Craft=Craft.Grain,Sides=5,Least=.5f,Most=8},
            new Turf("Bracket",Mouth.Roots,"b040ff","f4c8ff","1c0e28",Kerb.Mushroom,6,Poise.Bow,Order.Scatter){Stuff="5a3a7a",Least=.55f});
    }
    static void GroundFarstride()
    {
        // The loose quills burn down into the plain and the grass closes on a coal.
        Ground("kind:84:0",new Turf("Ruff quill|Loose down",Mouth.Burn,"ff4a20","ffd070","2a120c",Kerb.Feather,6,Poise.Bow,Order.Burst){Stuff="8a2c14",Craft=Craft.Grain,Least=.42f,Most=8,In=false});
        // Where the down lands, morning comes up through the grass for a moment.
        Ground("book:Peep",new Turf("Lost down",Mouth.Bloom,"ffb818","fffad0","3a2c14",Kerb.None,0,Poise.Lift,Order.Burst){Sides=8,Least=.45f});
    }
    static void GroundDeadwatch()
    {
        // The watch was buried at its post. Each pole is handed up out of the same cold hole.
        Ground("kind:73:1:Guard",new Turf("Halberd",Mouth.Grave,"20c8e0","e0ffff","16242a",Kerb.Rib,8,Poise.Bow,Order.Unzip){Stuff="7a8074",Craft=Craft.Runes,Depth=1.5f,Least=.55f});
        // Lids of real graves. The plot opens under each and headstones lean round it to read the name.
        Ground("kind:73:1:Shield",new Turf("Tomb lid",Mouth.Grave,"58a0ff","e8f4ff","1c2028",Kerb.Stele,9,Poise.Lift,Order.Scatter){Stuff="4a5260",Craft=Craft.Runes,Depth=1.8f,Tall=.6f});
        // The rest of him is still down there. Marrow light stands in the hole and ribs hold it open.
        Ground("book:Wulfric",new Turf("Backbone",Mouth.Rend,"ff7a18","fff0b0","2c2014",Kerb.Rib,9,Poise.Bow,Order.Spiral){Stuff="8a7a58",Craft=Craft.Storm,Sides=6,Tall=.65f,Least=.6f,Share=1.3f,Most=3,Reach=1},
            // The broken shield was standing on the turf. A ring of the same blue holds it until it goes.
            new Turf("Ward rim",Mouth.Ring,"30a8ff","e0f6ff","14243a",Kerb.None,0,Poise.Lift,Order.Burst){Least=.6f,Share=1.4f,Most=1,Reach=1});
    }
}
