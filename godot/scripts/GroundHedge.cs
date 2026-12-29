namespace ScrollsAndSlots;

// Forest Grell and Timbermaw: the ground their things come out of and go home to.
public partial class Valley
{
    static void GroundHedge()
    {
        // The bulb grew downward into the same night it carries. Toadstools come up to look.
        Ground("kind:45:1:Plague",new Turf("Peel|Spore sac",Mouth.Well,"8a4cff","fff2c8","2a1a34",Kerb.Mushroom,11,Poise.Lift,Order.Scatter){Stuff="6a4038",Craft=Craft.Comb,Depth=1.4f});
        // The hedge is one plant. Its roots draw apart to let the hands up and lace shut over them.
        Ground("kind:45:1:Web",new Turf("Hedge hand|Hedge leaf",Mouth.Roots,"58f028","dcff8a","1c140c",Kerb.Root,13,Poise.Bow,Order.Unzip){Stuff="33241c",Craft=Craft.Grain,Sides=9},
            // The cradle goes slack between the hands and the ground winds it in.
            new Turf("Cradle string",Mouth.Seam,"58f028","dcff8a","1c140c",Kerb.None,0,Poise.Lift,Order.Unzip){Sides=9,Least=.4f,Share=1.2f,Most=4,In=false});
        // What walks in the boot has scorched its way up. The lace draws its own seam in the turf round his feet.
        Ground("book:Fizbit",new Turf("Old boot",Mouth.Burn,"ff5a12","ffd060","1c100a",Kerb.Cobble,9,Poise.Lift,Order.Burst){Stuff="3a2218",Sides=6},
            new Turf("Lace round his feet",Mouth.Seam,"ff5a12","ffd060","2a1a10",Kerb.Needle,8,Poise.Bow,Order.Unzip){Stuff="6a5a48",Metal=.5f,Craft=Craft.Stream,Sides=9});
        // It pours itself out of the ground: a round of blue glaze, turning, with beads of it standing at the lip.
        Ground("book:Glib",new Turf("Greybeard jug|Cork",Mouth.Pool,"1ea8ff","c8f4ff","0c2a44",Kerb.Drop,9,Poise.Float,Order.Spiral){Stuff="16486e",Craft=Craft.Crystal});
        // Every way is the wrong way, so the turf runs backwards round the post and the splinters walk with it.
        Ground("book:Noggle",new Turf("Signpost|Finger board",Mouth.Sand,"18f08a","c8ffd8","2c2a18",Kerb.Splinter,10,Poise.March,Order.Spiral){Stuff="3a2c22",Craft=Craft.Runes,Turn=-1.7f},
            new Turf("Bent footprint",Mouth.Sand,"18f08a","c8ffd8","2c2a18",Kerb.None,0,Poise.Lift,Order.Spiral){Turn=-1.7f,Least=.34f,Most=12});
        // A square of the lawn is folded back like the paper it says it is.
        Ground("book:Skritch",new Turf("Box|Lid|Spring",Mouth.Grave,"9a4cff","fff0ff","1a0c28",Kerb.Petal,8,Poise.Fold,Order.Scatter){Stuff="3a1c5a",Craft=Craft.Stars,Tall=.7f,Depth=1.5f});
    }
    static void GroundTimberden()
    {
        // The club is let go back to the hive under the hill. Cells open to take it, brimming.
        Ground("kind:31:0",new Turf("Hive club",Mouth.Comb,"ff9010","ffe070","3a240c",Kerb.Drop,8,Poise.Lift,Order.Scatter){Stuff="8a4a08",Craft=Craft.Stream,Sides=8,In=false});
        // The log bursts from the den, and the den is still hot from what slept in it.
        Ground("kind:31:1:Bash",new Turf("Ram frame|Bear ram|Ram rope",Mouth.Rend,"ff4a18","ffc048","24140c",Kerb.Splinter,15,Poise.Lift,Order.Burst){Stuff="3c2214",Craft=Craft.Grain,Sides=8,Tall=.6f});
        // Bears come out of the northern sky. Marker stones stand round each piece of it.
        Ground("kind:31:1:Guard",new Turf("Great bear|Small bear",Mouth.Well,"10d8b0","d8fff4","0a2026",Kerb.Stele,8,Poise.Lift,Order.Spiral){Stuff="24484c",Craft=Craft.Runes,Depth=1.6f});
        // Three old rakes in the ground show where he stood last year. The claws are still in them.
        Ground("kind:31:1:Embolden",new Turf("Rubbing tree",Mouth.Roots,"ff7a18","ffd860","20140c",Kerb.Claw,10,Poise.Bow,Order.Unzip){Stuff="4a2c14",Craft=Craft.Fissure,Sides=6});
        // Red earth that is dug for paint. It is a wound with a warm bottom and it runs together after the stamp.
        Ground("kind:31:1:Mark",new Turf("Ochre tray|Ochre",Mouth.Sand,"ff3a10","ff9a40","4a1a0c",Kerb.Cobble,12,Poise.Lift,Order.Scatter){Stuff="6a2410",Craft=Craft.Char},
            new Turf("Clan's paw",Mouth.Burn,"ff3a10","ffb050","2c0e08",Kerb.Flame,9,Poise.Bow,Order.Burst){Stuff="6a1c08",Craft=Craft.Stream},
            new Turf("Rot drop",Mouth.Burn,"ff3a10","ffb050","2c0e08",Kerb.None,0,Poise.Lift,Order.Burst){Least=.3f});
        // The river comes up to be played. Scales turn up at its edge and lie down when the drum is done.
        Ground("book:Orok",new Turf("Fish drum|Drum cradle|Drum stick",Mouth.Pool,"18b8ff","b8f4ff","0a2c40",Kerb.Scale,16,Poise.Fold,Order.Spiral){Stuff="2a5a68",Craft=Craft.Scales,Tall=.55f},
            new Turf("Turf rolls",Mouth.Rend,"18b8ff","b8f4ff","20180e",Kerb.Clod,7,Poise.Lift,Order.Scatter){Stuff="2c3418",Share=.6f,Most=14});
        // Where it lies down to breathe the turf opens like a hand of leaves. The cups stand in small springs of it.
        Ground("book:Nenuk",new Turf("Breathing bear|Bear's belly",Mouth.Bloom,"28d890","d0ffd8","14281a",Kerb.Leaf,14,Poise.Fold,Order.Burst){Stuff="24502c",Craft=Craft.Vines,Sides=7,Tall=.7f},
            new Turf("Birch cup|Life in the cup",Mouth.Pool,"28d890","d0ffd8","102c20",Kerb.Reed,7,Poise.Bow,Order.Scatter){Stuff="3c5a2c",Craft=Craft.Stream});
        // The cave is underneath. Its wall comes up in slabs and the painted beasts climb off it.
        Ground("book:Hamu",new Turf("Beast of the wall",Mouth.Rend,"ff5a20","ffd070","5a3a24",Kerb.Slab,9,Poise.Lift,Order.Unzip){Stuff="7a5236",Craft=Craft.Grain,Sides=5,Tall=.6f,Depth=1.4f});
        // It is hung in thunder. Cloud turns under it with the bolt still in, and brass knobs ride the rim.
        Ground("book:Pala",new Turf("Twist drum|Drum knob|Knob cord",Mouth.Cloud,"ff1a38","ffb890","2a0a10",Kerb.Coin,9,Poise.Float,Order.Spiral){Stuff="7a4a14",Metal=.6f,Craft=Craft.Storm,Sides=9});
    }
}
