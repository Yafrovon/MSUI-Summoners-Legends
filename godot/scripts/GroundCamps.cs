namespace ScrollsAndSlots;

// Orc Raiders, Riverpaw Gnolls, Bone Guards, Jungle Stalkers and Quillboar Scouts.
public partial class Valley
{
    static void GroundRaidcamp()
    {
        // The wolf leaves by the hole it bit. Its own teeth stand round it.
        Ground("kind:9:1:Rip",new Turf("Wolf axe",Mouth.Rend,"ff1c10","ffa040","24100c",Kerb.Fang,12,Poise.Bow,Order.Burst){Stuff="8a7c64",Craft=Craft.Fissure,Sides=7,Tall=.6f});
        // A forge pit. Coal at the bottom, cut stones to stand on, and small fires where the new edges are held.
        Ground("kind:9:1:Embolden",new Turf("Stone frame|Stone wheel",Mouth.Burn,"ff6a10","ffe070","241810",Kerb.Slab,9,Poise.Lift,Order.Scatter){Stuff="46423c",Craft=Craft.Char,Sides=7},
            new Turf("Fury edge",Mouth.Rend,"ff6a10","ffe070","241810",Kerb.None,0,Poise.Lift,Order.Burst){Least=.34f,Most=18});
        // Wheel ruts that were burned in on the way out of somebody's village. The loot falls into them.
        Ground("book:Hargan",new Turf("Wagon wheel|Plunder wagon",Mouth.Rend,"ff8a18","ffe880","2c1c10",Kerb.Splinter,8,Poise.Lift,Order.Unzip){Stuff="4a2c18",Craft=Craft.Runes,Sides=6,Most=4},
            new Turf("Cask stave|Spilled apple",Mouth.Burn,"ff8a18","ffe880","2c1c10",Kerb.None,0,Poise.Lift,Order.Burst){Least=.36f,Most=4});
    }
    static void GroundRiverpaw()
    {
        // The hex goes to ground with the fork. A witch's round closes over the tines.
        Ground("kind:3:0",new Turf("Hay fork",Mouth.Ring,"b030ff","f0b0ff","1c1024",Kerb.Needle,7,Poise.Bow,Order.Spiral){Stuff="4c4458",Metal=.4f,Craft=Craft.Runes,Sides=6,In=false});
        // The cooking pit, with bones round it from every supper before this one.
        Ground("kind:3:1:Roar",new Turf("Roasting spit",Mouth.Burn,"ff5a10","ffd860","2a160c",Kerb.Rib,12,Poise.Bow,Order.Scatter){Stuff="8a7a5c",Craft=Craft.Char,Sides=6,Tall=.65f},
            new Turf("Haunch|Hackle",Mouth.Burn,"b03808","d86a1c","1c0e08",Kerb.Flame,4,Poise.Lift,Order.Burst){Stuff="8a3010",Least=.3f,Most=9,Share=.8f,Reach=.97f});
        // The scarecrow was planted, and something came up with it. Feathers stand where the seed should.
        Ground("book:Riff",new Turf("Crow coat|Crow hat|Crow head|Crow straw|Straw",Mouth.Ink,"8a38ff","e8c0ff","120a1c",Kerb.Feather,14,Poise.Lift,Order.Scatter){Stuff="2a2238",Craft=Craft.Weave,Sides=8,Tall=.6f,Most=3},
            new Turf("Burst straw",Mouth.Ink,"8a38ff","e8c0ff","120a1c",Kerb.None,0,Poise.Lift,Order.Burst){Least=.34f,Most=3});
    }
    static void GroundCrypt()
    {
        // The plate he lost is taken as grave goods. Two small graves open under it and shut.
        Ground("kind:11:0",new Turf("Breast plate",Mouth.Grave,"20e0a0","d8ffe8","1a1c18",Kerb.Stele,5,Poise.Lift,Order.Burst){Stuff="4a5048",Craft=Craft.Runes,In=false});
        // The wreath is brought up from the plot it was laid on, tapers and all.
        Ground("kind:11:1:Mark",new Turf("Wreath post|Funeral wreath",Mouth.Grave,"40f0a0","e0ffd0","1e1a12",Kerb.Candle,8,Poise.Lift,Order.Unzip){Stuff="7a7458",Craft=Craft.Vines,Depth=1.6f});
        // One clean cut. Cold comes out of it, and the turf it lifted stands on edge round the hole.
        Ground("kind:11:1:Bash",new Turf("Grave spade|Cut turf",Mouth.Grave,"4090ff","d0e8ff","2c2014",Kerb.Clod,8,Poise.Fold,Order.Unzip){Stuff="3a3a20",Craft=Craft.Frost,Depth=1.7f,Stays=1.2f});
        // The gate stands over a furnace and everyone who went in left a rib.
        Ground("book:Torren",new Turf("Gate spine|Gate ribs",Mouth.Rend,"ff4a10","ffd060","2a1810",Kerb.Rib,14,Poise.Bow,Order.Unzip){Stuff="7a6c50",Craft=Craft.Stream,Sides=9,Tall=.75f,Depth=1.5f});
        // Holy ground, laid in gold as the shrine comes up through it. The tapers have a ring of light each.
        Ground("book:Edrin",new Turf("Reliquary",Mouth.Ring,"ffb828","fff8c0","3a2e14",Kerb.Shell,9,Poise.Fold,Order.Spiral){Stuff="8a7848",Craft=Craft.Vines,Sides=7,Turn=.4f,Reach=1.04f},
            new Turf("Taper",Mouth.Ring,"ffb828","fff8c0","3a2e14",Kerb.None,0,Poise.Lift,Order.Spiral){Sides=4,Least=.34f});
    }
    static void GroundCanopy()
    {
        // The jungle takes the paw back: grass blades bend in over it, still burning.
        Ground("kind:18:1:Rip",new Turf("Tiger hand",Mouth.Roots,"ff6a08","ffe060","2c1a08",Kerb.Blade,13,Poise.Bow,Order.Scatter){Stuff="5a6a18",Craft=Craft.Grain,Sides=8,In=false,Tall=.65f});
        // Green cane comes up out of wet ground. The burning leaf goes out in it.
        Ground("book:Kadjo",new Turf("Cane joint|Cane peg",Mouth.Pool,"60f020","f0ff90","1c2c0c",Kerb.Reed,7,Poise.Bow,Order.Scatter){Stuff="5a6a20",Craft=Craft.Stream,Least=.48f,Most=5,Share=1.4f},
            new Turf("Burning leaf",Mouth.Burn,"ff8a18","ffe880","1c1408",Kerb.None,0,Poise.Lift,Order.Burst){Least=.32f,Most=3});
        // The rest of the plant is down there. Its soft pink throat opens round each pitcher.
        Ground("book:Baku",new Turf("Pitcher",Mouth.Bloom,"ff2a90","ffd0e8","2a0c1c",Kerb.Leaf,9,Poise.Bow,Order.Spiral){Stuff="3a5a28",Craft=Craft.Vines,Sides=5,Turn=.6f,Least=.62f},
            new Turf("Swallow",Mouth.Bloom,"ff2a90","ffd0e8","2a0c1c",Kerb.None,0,Poise.Lift,Order.Burst){Sides=5,Least=.36f});
    }
    static void GroundRazorfen()
    {
        // A hedge was here before the hoop was. The thorns come up in a ring and the broken canes are taken in.
        Ground("kind:37:1:Pounce",new Turf("Thorn hoop",Mouth.Roots,"a0f010","fbff90","24200c",Kerb.Thorn,13,Poise.Bow,Order.Spiral){Stuff="4a3a1a",Craft=Craft.Grain,Sides=10,Tall=.6f},
            new Turf("Sprung cane|Sprung thorn",Mouth.Roots,"a0f010","fbff90","24200c",Kerb.Thorn,4,Poise.Lift,Order.Burst){Stuff="4a3a1a",Sides=5,Least=.36f,Most=13,Share=.5f});
        // The rack is driven into a firing pit, and spare quills stand ready round it.
        Ground("kind:37:1:Volley",new Turf("Crest rack",Mouth.Rend,"ff7818","ffe880","2a1a10",Kerb.Needle,16,Poise.Lift,Order.Unzip){Stuff="8a7448",Craft=Craft.Stream,Sides=7,Tall=.8f});
        // Seed of a bad country. The dirt cracks like a dry pan and turns up at the edges for it.
        Ground("book:Ruzka",new Turf("Goat's head seed",Mouth.Geode,"ff2c10","ffb848","3c2616",Kerb.Slab,11,Poise.Fold,Order.Scatter){Stuff="6a4628",Craft=Craft.Fissure,Sides=11,Tall=.6f,Reach=1,Join=.34f,Most=3},
            new Turf("Burst thorn",Mouth.Rend,"ff2c10","ffb848","3c2616",Kerb.None,0,Poise.Lift,Order.Burst){Least=.36f,Most=8});
        // Desert sand with the noon still in it, and more of the same pear coming.
        Ground("book:Pokka",new Turf("Pear pad",Mouth.Sand,"58f060","f0ffb0","5a4a28",Kerb.Drop,9,Poise.Lift,Order.Scatter){Stuff="2a6a38",Craft=Craft.Comb},
            new Turf("Pear spine",Mouth.Sand,"58f060","f0ffb0","5a4a28",Kerb.None,0,Poise.Lift,Order.Burst){Least=.36f,Most=3});
    }
}
