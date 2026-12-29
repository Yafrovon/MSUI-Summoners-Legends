namespace ScrollsAndSlots;

// Grove Dryads, Highland Wyverns, Jungle Silverbacks and Lost Banshees.
public partial class Valley
{
    static void GroundGreenwood()
    {
        // The pine drinks amber. It stands in a pool of it, and its roots make small ones as they reach each friend.
        Ground("kind:30:1:Prolong",new Turf("Trunk|Bough|Clod",Mouth.Pool,"ffa010","fff0a0","3a200c",Kerb.Root,11,Poise.Bow,Order.Spiral){Stuff="4a3018",Craft=Craft.Grain,Share=1.5f,Most=1},
            new Turf("Root",Mouth.Roots,"ffa010","fff0a0","3a200c",Kerb.Reed,4,Poise.Bow,Order.Unzip){Stuff="3a6a28",Sides=5,Least=.4f,Most=12,Share=.7f,Reach=.9f});
        // The leaves are a lily's. Moonlit water lies under them and a drop stands at each side.
        Ground("kind:30:1:Purify",new Turf("Leaf half",Mouth.Pool,"20e8a0","e8fff0","0c3428",Kerb.Petal,10,Poise.Fold,Order.Spiral){Stuff="2a7a50",Craft=Craft.Vines,Share=1.6f,Most=1,Tall=.6f},
            new Turf("Thorn|Runnel|Barb",Mouth.Pool,"20d8ff","f0ffff","0c3428",Kerb.Drop,4,Poise.Float,Order.Burst){Stuff="3a9aa0",Craft=Craft.Stream,Least=.42f,Most=9,Share=.55f});
        // The rain has soaked down and come back up as cups. Each stalk stands in a ring of fern.
        Ground("book:Nymira",new Turf("Stalk|Cupped half",Mouth.Bloom,"40f050","f4ffb0","102c14",Kerb.Reed,7,Poise.Lift,Order.Scatter){Stuff="3a7a30",Craft=Craft.Stream,Sides=6,Least=.6f,Share=.9f,Most=6});
        // The acorn's own year: the ground turns to autumn where it was planted and to spring where it steps.
        Ground("book:Thessa",new Turf("Seed|Sprout",Mouth.Rend,"ffb010","fff8b0","2c1c0c",Kerb.Leaf,9,Poise.Fold,Order.Burst){Stuff="8a5a18",Craft=Craft.Vines,Sides=6,Least=.62f,Share=.7f,Most=6},
            new Turf("Shoot leaf|Thorn|Clod",Mouth.Bloom,"60e030","f8ffb0","1c2c0c",Kerb.None,0,Poise.Lift,Order.Burst){Sides=5,Least=.38f,Most=5});
        // Brown on one side and living on the other. Petals of the same rose hold the lip.
        Ground("book:Liora",new Turf("Calyx|Living petal|Living stem",Mouth.Bloom,"ff3088","ffe0f0","2c1420",Kerb.Petal,11,Poise.Fold,Order.Spiral){Stuff="8a3050",Craft=Craft.Grain,Sides=5,Share=.9f,Most=2,Tall=.6f,Reach=.95f},
            new Turf("Dead petal|Dry petal",Mouth.Burn,"ff7a30","ffe0b0","241410",Kerb.None,0,Poise.Lift,Order.Burst){Least=.36f,Most=6,Share=.8f,Reach=1},
            new Turf("New grass",Mouth.Roots,"50f040","f0ffb0","18280e",Kerb.Blade,5,Poise.Bow,Order.Scatter){Stuff="4a8a28",Least=.42f,Most=9});
        // A bud's gate has one sill, cut round the feet it guards. Plates of the same green iron lie on it and lift when it seals.
        Ground("book:Bryony",new Turf("Sepal plate|Keel",Mouth.Geode,"20f090","e0fff0","0c2418",Kerb.Scale,8,Poise.Fold,Order.Spiral){Stuff="1c5a3c",Craft=Craft.Vines,Sides=14,Least=.6f,Share=2.6f,Most=1,Reach=1});
    }
    static void GroundCragnest()
    {
        // The debt is plumbed first. Gold letters mark the drop and the turf splits along the line of it.
        Ground("kind:38:2:Execute",new Turf("Plumb bob|Fallen cord|Cross hair",Mouth.Ring,"ff9010","fff0a0","2c1c0c",Kerb.Blade,9,Poise.Bow,Order.Spiral){Stuff="7a5a1c",Metal=.6f,Craft=Craft.Runes,Sides=8,Most=1},
            new Turf("Split turf",Mouth.Rend,"ff9010","fff0a0","2c1c0c",Kerb.Clod,5,Poise.Lift,Order.Burst){Stuff="4a4420",Most=7,Share=.8f});
        // Venom off the glass eats through the grass to somewhere green.
        Ground("book:Toruk",new Turf("Rot drop",Mouth.Comb,"18e050","e0ffa0","0c2414",Kerb.None,0,Poise.Lift,Order.Burst){Sides=9,Least=.42f});
        // The peaks come from the bottom of the range. Broken ice rings each, and the snow shuts after itself.
        Ground("book:Azra",new Turf("Peak|Snow cap",Mouth.Frost,"3890ff","e8f6ff","242c38",Kerb.Crystal,12,Poise.Lift,Order.Scatter){Stuff="5a7ca8",Craft=Craft.Frost,Sides=8,Tall=.75f,Most=2},
            new Turf("Snow$",Mouth.Cloud,"58c0ff","f8ffff","405468",Kerb.Puff,5,Poise.Lift,Order.Scatter){Stuff="b8ccdc",Craft=Craft.Frost,Least=.5f,Most=6});
    }
    static void GroundGreatcanopy()
    {
        // The step is the top of a temple that sank. Rain pools on it and the frogs come up through the water.
        Ground("kind:33:1:Roar",new Turf("Tree frog|Temple step",Mouth.Pool,"2878ff","d8f0ff","101a34",Kerb.Stele,11,Poise.Lift,Order.Spiral){Stuff="3a4a5a",Craft=Craft.Stars,Most=4});
        // Drummed earth. It jumps up in rings at the log, and the wreath's leaves bury themselves.
        Ground("book:Uba",new Turf("Hollow log|Forked rest",Mouth.Rend,"ff4a10","ffd870","2a180c",Kerb.Mushroom,13,Poise.Lift,Order.Burst){Stuff="7a3018",Craft=Craft.Grain,Sides=10},
            new Turf("Leaf wreath|Loose leaf",Mouth.Bloom,"ff4a10","ffd870","2a180c",Kerb.Leaf,10,Poise.Bow,Order.Spiral){Stuff="6a5a1c",Craft=Craft.Vines,Sides=8,Most=2});
        // There is a gorge under every sworn bridge. It opens along the span and jade carvings stand over the drop.
        Ground("book:Nuru",new Turf("Bridge bay",Mouth.Grave,"20f0a0","e8fff0","1c241c",Kerb.Stele,14,Poise.Bow,Order.Unzip){Stuff="3a6a54",Craft=Craft.Vines,Depth=2,Share=1.6f,Most=3},
            // Each post is driven through a paved collar at its own end of the gorge, before the span is strung.
            new Turf("Bridge post",Mouth.Geode,"20f0a0","e8fff0","1c241c",Kerb.Slab,6,Poise.Fold,Order.Spiral){Stuff="4a5a4c",Craft=Craft.Vines,Sides=6,Least=.75f,Most=2},
            new Turf("Temple block",Mouth.Geode,"20f0a0","e8fff0","1c241c",Kerb.Slab,8,Poise.Lift,Order.Burst){Stuff="4a5a4c",Sides=4,In=false});
    }
    static void GroundHauntparlour()
    {
        // Spilt scent. It is a dark sweet pool with a moon in it, and what the bottle regrets drips into the grass.
        Ground("kind:32:0",new Turf("Scent bottle|Silk bulb",Mouth.Pool,"c038ff","ffe0ff","1c0c2c",Kerb.Petal,9,Poise.Fold,Order.Scatter){Stuff="6a2c6a",Craft=Craft.Stars},
            new Turf("Rot drop",Mouth.Pool,"c038ff","ffe0ff","1c0c2c",Kerb.None,0,Poise.Lift,Order.Burst){Least=.32f});
        // Hours, laid flat. The dial turns the wrong way in the turf and the numbers stand up round it.
        Ground("kind:32:1:Drain",new Turf("Long case|Dial",Mouth.Ring,"18d0e8","e8ffff","1a1c20",Kerb.Stele,12,Poise.March,Order.Spiral){Stuff="4a4a44",Craft=Craft.Runes,Sides=6,Turn=-2,Least=.75f});
        // The parlour is still down there. Gold leaf curls back from the floor and the strings go on below it.
        Ground("book:Leonora",new Turf("Harp",Mouth.Seam,"ffa818","fff8c8","2c1e0c",Kerb.Feather,11,Poise.Fold,Order.Unzip){Stuff="a07a34",Metal=.4f,Craft=Craft.Vines,Sides=13,Least=.62f});
        // Velvet and a music that comes from under it. The lining folds back and small mirrors hang over the lip.
        Ground("book:Edith",new Turf("Music box|Lid|Winding key",Mouth.Bloom,"ff48a8","ffe4f4","2c1020",Kerb.Coin,10,Poise.Float,Order.Spiral){Stuff="a08088",Metal=.7f,Craft=Craft.Stars,Sides=9,Turn=1.5f});
        // They were planted on somebody. The bed is red a long way down and the hedge has thorns enough for all of it.
        // The two halves of the ward are cut loose at the foe's feet and drop through panes of the same blue glass.
        Ground("book:Sybil",new Turf("Ward half",Mouth.Frost,"1890ff","d8f0ff","0c2440",Kerb.Splinter,7,Poise.Fold,Order.Scatter){Stuff="3a78b0",Craft=Craft.Crystal,Sides=6,Least=.6f,Reach=1.05f,In=false});
        Ground("book:Rosamund",new Turf("Rose stem|White rose",Mouth.Ink,"ff1838","ffb0b0","1c0a0c",Kerb.Thorn,11,Poise.Bow,Order.Scatter){Stuff="2c4a24",Craft=Craft.Stream,Sides=7,Least=.6f,Most=4},
            new Turf("Petal",Mouth.Ink,"ff1838","ffb0b0","1c0a0c",Kerb.None,0,Poise.Lift,Order.Burst){Least=.36f,Most=3});
    }
}
