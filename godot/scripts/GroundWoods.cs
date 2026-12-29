namespace ScrollsAndSlots;

// Treants, Cliff Giants, Clockwork Walkers and Cloud Serpents.
public partial class Valley
{
    static void GroundOldwood()
    {
        // Three hundred rings go on down. The turf parts along them and the old roots stand clear.
        Ground("kind:35:1:Mark",new Turf("Old stump|Stump's root",Mouth.Roots,"ff9420","ffe890","2a1c10",Kerb.Root,9,Poise.Lift,Order.Spiral){Stuff="4a3520",Craft=Craft.Grain,Sides=11},
            new Turf("Root round his legs",Mouth.Rend,"ff9420","ffe890","2a1c10",Kerb.Thorn,8,Poise.Bow,Order.Spiral){Stuff="33271e",Craft=Craft.Grain});
        // Next year's forest is already under the grass. Seedlings bow in as the cone comes up.
        Ground("kind:35:1:Guard",new Turf("Cone's heart|Cone scale",Mouth.Bloom,"30e860","e0ffa0","14240e",Kerb.Splinter,12,Poise.Fold,Order.Spiral){Stuff="4a2c1a",Craft=Craft.Vines,Sides=9},
            new Turf("Shield scale",Mouth.Roots,"30e860","e0ffa0","14240e",Kerb.Leaf,6,Poise.Bow,Order.Scatter){Stuff="2c5020",Craft=Craft.Vines,Sides=5});
        // The whole span is rooted under the lawn before it is crossed, green below and amber reeds at the lip.
        Ground("book:Oakley",new Turf("Living bridge|Bridge leaf",Mouth.Bloom,"38e048","f0ffa0","1a2c10",Kerb.Reed,9,Poise.Bow,Order.Unzip){Stuff="6a6a20",Craft=Craft.Stream,Sides=5,Turn=.4f});
        // The mat was woven through the soil, so the soil comes undone stitch by stitch.
        Ground("book:Wendel",new Turf("Old taproot|Root mat",Mouth.Seam,"ff7020","ffe070","2e1c10",Kerb.Root,14,Poise.Lift,Order.Unzip){Stuff="4a2e1c",Craft=Craft.Weave,Sides=12,Most=3},
            new Turf("Knot at his feet",Mouth.Roots,"ff7020","ffe070","2e1c10",Kerb.Root,7,Poise.Bow,Order.Spiral){Stuff="4a2e1c",Craft=Craft.Grain});
        // A hedge stands up out of its own trench. The thorns are first through and last back.
        Ground("book:Hawthorn",new Turf("Hedge knight|Thorn shield",Mouth.Rend,"50f030","f0ffb0","142010",Kerb.Thorn,15,Poise.Lift,Order.Scatter){Stuff="2c5020",Craft=Craft.Vines,Sides=9,Tall=.6f},
            new Turf("Rot drop",Mouth.Burn,"50f030","f0ffb0","142010",Kerb.None,0,Poise.Lift,Order.Burst){Least=.3f});
        // The sap that was lost collects here. The mallet and the pail stand in it and drops hang over the edge.
        Ground("book:Grumble",new Turf("Root mallet|Sap pail|Life in the pail",Mouth.Pool,"ff1840","ffb080","3a0a10",Kerb.Mushroom,8,Poise.Lift,Order.Scatter){Stuff="6a2028",Craft=Craft.Stream});
    }
    static void GroundHighpass()
    {
        // The seam the flint was knocked from. It takes the axe back in a mouthful of glass.
        Ground("kind:42:0",new Turf("Flint axe",Mouth.Geode,"ff6a18","ffe080","2c2018",Kerb.Blade,9,Poise.Lift,Order.Burst){Stuff="3a302c",Craft=Craft.Crystal,Sides=6});
        // Columns cool from the outside in, so each stands in a six-sided well with the fire still at the bottom.
        Ground("kind:42:1:Guard",new Turf("Basalt column",Mouth.Comb,"ff4a10","ffc040","1c2026",Kerb.Slab,6,Poise.Bow,Order.Scatter){Stuff="2c323a",Craft=Craft.Traces,Sides=6,Depth=1.4f,Most=10});
        // It charges out of the ore. Silver stands in the broken face of the hole.
        Ground("kind:42:1:Bash",new Turf("Bighorn",Mouth.Geode,"3a9cff","d8f4ff","241c1c",Kerb.Clod,12,Poise.Lift,Order.Burst){Stuff="44322c",Craft=Craft.Fissure,Sides=9,Tall=.6f});
        // Burrows. A ring of cut stone goes with the big one and the young come up through plain earth.
        Ground("kind:42:1:Roar",new Turf("Old marmot|Lookout rock",Mouth.Ring,"ffa818","fff0a0","2a1c10",Kerb.Cobble,11,Poise.Bow,Order.Spiral){Stuff="5a4430",Craft=Craft.Runes,Sides=8},
            new Turf("Young marmot",Mouth.Rend,"ffa818","fff0a0","2a1c10",Kerb.Clod,6,Poise.Lift,Order.Burst){Stuff="4a3a20"});
        // The mountain stands on its own ice. Snow falls into small blue crevasses and is not seen again.
        Ground("book:Rorik",new Turf("Rock wall|Cornice",Mouth.Frost,"2090ff","d8f8ff","1c3450",Kerb.Icicle,15,Poise.Lift,Order.Unzip){Stuff="6c94c0",Craft=Craft.Frost,Sides=9,Tall=.7f},
            new Turf("Drift|Snow block|Blue ice",Mouth.Frost,"2090ff","d8f8ff","1c3450",Kerb.Icicle,5,Poise.Bow,Order.Scatter){Stuff="88a8c8",Craft=Craft.Frost,Sides=5,Most=9});
        // The hill leaves a hill-shaped hole, hung with the roots that let go of it.
        Ground("book:Sten",new Turf("Bare scarp|Slice of hill",Mouth.Rend,"48e830","f0ff90","3a2616",Kerb.Clod,17,Poise.Lift,Order.Unzip){Stuff="3a4420",Craft=Craft.Vines,Sides=11,Tall=.65f,Depth=1.5f},
            new Turf("Pine still standing",Mouth.Roots,"48e830","f0ff90","3a2616",Kerb.Clod,6,Poise.Lift,Order.Burst){Stuff="3a4420"});
        // Scree that has made up its mind. The stones circle the hole they are leaving.
        Ground("book:Vigdar",new Turf("Scree vulture|Loose stone",Mouth.Geode,"9a40ff","f0c8ff","1e1a24",Kerb.Cobble,12,Poise.Float,Order.Spiral){Stuff="3a3644",Craft=Craft.Crystal,Sides=7});
    }
    static void GroundClockyard()
    {
        // A shutter in the lawn. It winds open for the weights and winds shut on the hour.
        Ground("kind:40:0",new Turf("Clock chain|Pine cone weight",Mouth.Iris,"10d8ff","d0ffff","4a3a20",Kerb.Cog,7,Poise.March,Order.Spiral){Stuff="6a4a1c",Metal=.6f,Craft=Craft.Runes,Sides=6});
        // Everything it comes out of is hot and turned: spoil round the rim, red at the bottom, the run smouldering behind.
        Ground("kind:40:1:Dig",new Turf("Clockwork mole|Mole's drill",Mouth.Rend,"ff7a10","ffe080","2a1a0e",Kerb.Clod,14,Poise.March,Order.Burst){Stuff="4a3016",Craft=Craft.Char,Sides=8,Turn=2,Most=3},
            new Turf("Mole run",Mouth.Burn,"ff7a10","ffe080","2a1a0e",Kerb.Clod,5,Poise.Lift,Order.Scatter){Stuff="4a3016"});
        // Under the chest is the workshop floor. The hatch is a brass iris with the lamp on below.
        Ground("kind:40:1:Volley",new Turf("Tool chest",Mouth.Iris,"20f0b0","f0ffc0","3a2c1c",Kerb.Blade,10,Poise.Fold,Order.Spiral){Stuff="5a4a2c",Metal=.6f,Craft=Craft.Scales,Sides=8,Turn=-1});
        // The pressure had to come from somewhere. A round plate is lifting off it and the bolts are out.
        Ground("book:Hotshot",new Turf("Pressure gauge",Mouth.Iris,"ff2808","ffb030","2c2420",Kerb.Coin,12,Poise.Lift,Order.Scatter){Stuff="5a3a20",Metal=.6f,Craft=Craft.Fissure,Sides=12,Turn=.5f},
            new Turf("Torn end|Loose pipe",Mouth.Rend,"ff2808","ffb030","2c2420",Kerb.Cog,5,Poise.Lift,Order.Burst){Stuff="5a3a20",Metal=.5f});
        // The line runs over a cutting that opens ahead of the engine, sleeper by sleeper.
        Ground("book:Cogsworth",new Turf("Rail",Mouth.Seam,"28b0ff","d8f6ff","241c18",Kerb.Stele,8,Poise.Bow,Order.Unzip){Stuff="3a2a20",Craft=Craft.Runes,Sides=7,Least=.5f,Join=.3f,Share=.7f,Most=7},
            new Turf("Engine wheel",Mouth.Burn,"ff6a10","ffe080","1c1410",Kerb.Flame,7,Poise.Lift,Order.Burst){Stuff="7a2c10",Craft=Craft.Char,Share=1.6f,Most=2});
        // The stove is set on a hot plate. Ribs of gold turn up at the edge like the shelter it makes.
        Ground("book:Sparky",new Turf("Pressure pot|Safety valve",Mouth.Iris,"ff8a10","fff080","3a2412",Kerb.Rib,10,Poise.Bow,Order.Burst){Stuff="7a5a1c",Metal=.6f,Craft=Craft.Stream,Sides=10});
        // Rust has eaten down through the turf and is still going. Old gear wheels lie half out of it.
        Ground("book:Rivnut",new Turf("Works frame|Train wheel|Walker's own gear",Mouth.Burn,"a040ff","f0c0ff","3a2010",Kerb.Cog,11,Poise.Lift,Order.Scatter){Stuff="5a3418",Metal=.4f,Craft=Craft.Char,Sides=9,Tall=.65f},
            new Turf("Mainspring",Mouth.Iris,"a040ff","f0c0ff","2a1c24",Kerb.Cog,7,Poise.March,Order.Spiral){Stuff="5a3418",Metal=.4f,Sides=7});
    }
    static void GroundSkyfair()
    {
        // What falls out of this sky falls through. The tubes go down into a scrap of cloud.
        Ground("kind:43:1:Volley",new Turf("Chime tube",Mouth.Cloud,"30b8ff","f0fcff","2a4458",Kerb.Puff,6,Poise.Lift,Order.Burst){Stuff="8ca8bc",Craft=Craft.Storm,Sides=6,In=false});
        // Weather on the ground: the sack is set down in the middle of its own wind.
        Ground("kind:43:1:Gust",new Turf("Wind sack",Mouth.Cloud,"28d8e8","e0ffff","16364a",Kerb.Feather,11,Poise.March,Order.Spiral){Stuff="6aa0b0",Craft=Craft.Stream,Sides=8,Turn=2.2f},
            new Turf("Curled cloud",Mouth.Cloud,"28d8e8","e0ffff","16364a",Kerb.Puff,7,Poise.Float,Order.Spiral){Stuff="9cc4d0",Craft=Craft.Stream,Turn=1.6f});
        // Temple stone, cut with the lion's name. Incense stands round it and is lit as it rises.
        Ground("kind:43:1:Dazzle",new Turf("Incense lion|Incense pot",Mouth.Ring,"40f080","f0ffc8","123a2c",Kerb.Candle,9,Poise.Lift,Order.Spiral){Stuff="2a6a4c",Craft=Craft.Vines,Sides=9});
        // The tassel's end drags a red stitch open and shut.
        Ground("book:Isumi",new Turf("Tassel",Mouth.Seam,"ff2848","ffd890","3a0a12",Kerb.Link,6,Poise.Float,Order.Unzip){Stuff="7a4a14",Metal=.5f,Craft=Craft.Weave,Sides=8,Least=.6f});
        // Fairground turf. It opens in striped petals the way the sails do, and small ones answer at every pole.
        Ground("book:Kohaku",new Turf("Great pole|Great pinwheel",Mouth.Bloom,"ff4018","ffe080","3a1a10",Kerb.Petal,10,Poise.Fold,Order.Spiral){Stuff="8a2010",Craft=Craft.Stream,Sides=10,Turn=5,Tall=.7f},
            new Turf("Small pole|Small pinwheel",Mouth.Bloom,"ff4018","ffe080","3a1a10",Kerb.Petal,6,Poise.Fold,Order.Spiral){Stuff="8a2010",Craft=Craft.Stream,Sides=6,Turn=5});
        // Where the roof comes down the ground is already sky. It goes through, and its bells mark the place.
        Ground("book:Renmei",new Turf("Temple roof|Eave bell",Mouth.Well,"6a50ff","e8e0ff","141a3c",Kerb.Scale,18,Poise.Fold,Order.Unzip){Stuff="24306a",Craft=Craft.Scales,Depth=1.8f,Tall=.6f,In=false,Most=3});
    }
}
