namespace ScrollsAndSlots;

// Dreadlords, Felhound Keepers, Human Wizards, Ogre Brutes and Grave Ghouls.
public partial class Valley
{
    static void GroundNightcourt()
    {
        // The fel wax that falls off the ring eats a neat round hole.
        Ground("kind:15:0",new Turf("Rot drop",Mouth.Burn,"60ff20","e8ffa0","101c0a",Kerb.None,0,Poise.Lift,Order.Burst){Least=.36f});
        // The bed rises out of sleep. It is dark and soft and has no floor, and the curtain rings hang over it.
        Ground("kind:15:1:Web",new Turf("Headboard|Bed post",Mouth.Ink,"a040ff","f0c8ff","140a1c",Kerb.Link,13,Poise.Float,Order.Unzip){Stuff="6a4a8a",Metal=.5f,Craft=Craft.Vines,Sides=9});
        // The thrones have always been here, under the floor of the world. Black glass stands round the way down.
        Ground("book:Nerazoth",new Turf("Empty throne",Mouth.Well,"9a30ff","f0b8ff","160e24",Kerb.Crystal,10,Poise.Bow,Order.Burst){Stuff="2a1c44",Craft=Craft.Fissure,Depth=1.7f,Tall=.65f});
    }
    static void GroundFelpack()
    {
        // What drips from the split horn goes on burning downward.
        Ground("kind:14:0",new Turf("Horn drips",Mouth.Burn,"58ff10","f0ff80","14200a",Kerb.Flame,4,Poise.Lift,Order.Burst){Stuff="3a7a10",Least=.42f});
        // Feelers grope up out of a wet dark that has teeth in it.
        Ground("kind:14:1:Strip",new Turf("Feeler",Mouth.Ink,"e030ff","ffd0ff","1e0a20",Kerb.Fang,8,Poise.Bow,Order.Spiral){Stuff="7a5a70",Craft=Craft.Stream,Sides=6,Least=.68f});
        // The kennel is only the door. The pit goes down behind it, and the bars are bent outward.
        Ground("book:Korgul",new Turf("Kennel arch|Kennel door",Mouth.Grave,"ff5010","ffd060","1c1412",Kerb.Claw,11,Poise.Lift,Order.Burst){Stuff="3a302c",Metal=.4f,Craft=Craft.Char,Depth=1.8f,Tall=.6f,Reach=1.08f},
            new Turf("Hound's leg",Mouth.Burn,"ff5010","ffd060","1c1412",Kerb.Flame,6,Poise.Lift,Order.Scatter){Stuff="7a2a10",Least=.55f,Most=6,Share=.8f});
        // The torn boons are swallowed by a green hush, one little mouth to each.
        Ground("book:Vezran",new Turf("Boon scrap",Mouth.Seam,"40ffb0","e0fff0","10241c",Kerb.None,0,Poise.Lift,Order.Unzip){Least=.4f,Sides=5});
        // Driven stake, live chain. The charge goes to earth in a ring of links.
        Ground("book:Durmak",new Turf("Stake|Spiked collar",Mouth.Geode,"20ffc8","e8fff8","14221e",Kerb.Link,11,Poise.March,Order.Spiral){Stuff="3a5a50",Metal=.6f,Craft=Craft.Storm,Sides=8},
            new Turf("Leash|Immunity scrap",Mouth.Rend,"20ffc8","e8fff8","14221e",Kerb.None,0,Poise.Lift,Order.Burst){Least=.34f});
        // It is bolted to nothing. The ground winds the same way as the drum, and drags at their heels too.
        Ground("book:Xorath",new Turf("Windlass|Drum",Mouth.Sand,"8a30ff","e8c0ff","20142c",Kerb.Splinter,12,Poise.March,Order.Spiral){Stuff="3a2a3a",Craft=Craft.Grain,Turn=2.2f},
            new Turf("Heels dragged",Mouth.Sand,"8a30ff","e8c0ff","20142c",Kerb.Clod,4,Poise.Lift,Order.Unzip){Stuff="3a3020",Turn=2.2f,Least=.5f});
    }
    static void GroundObservatory()
    {
        // The broken letters settle and burn their own shapes away.
        Ground("kind:1:1:Hush",new Turf("Spell circle",Mouth.Ring,"ff7010","ffe890","2a140a",Kerb.None,0,Poise.Lift,Order.Spiral){Sides=5,Least=.42f,In=false});
        // The hand grows from a coil in the earth. Five sockets open and copper points stand to catch the spark.
        Ground("catalog:Human Wizard:4:Static Lock",new Turf("Copper finger",Mouth.Iris,"2898ff","f0faff","3a2418",Kerb.Needle,8,Poise.Bow,Order.Scatter){Stuff="8a4a24",Metal=.6f,Craft=Craft.Storm,Sides=6,Least=.58f});
    }
    static void GroundOgrehold()
    {
        // The wrong stump comes up with everything that was holding it, and is furious about it.
        Ground("kind:19:1:Dig",new Turf("Great stump",Mouth.Roots,"40e020","f0ff80","22180e",Kerb.Clod,14,Poise.Lift,Order.Burst){Stuff="42401c",Craft=Craft.Grain,Sides=8,Depth=1.6f,Tall=.65f},
            new Turf("Heaved turf|Earth off the roots",Mouth.Rend,"40e020","f0ff80","22180e",Kerb.Clod,5,Poise.Lift,Order.Scatter){Stuff="42401c",Most=5});
        // The laugh starts underground. It is written round each hole before the hoop rolls out of it.
        Ground("kind:19:1:Roar",new Turf("Laughing hoop",Mouth.Ring,"ff7a08","ffe860","2c1408",Kerb.Flame,10,Poise.March,Order.Spiral){Stuff="8a3a0c",Craft=Craft.Runes,Sides=9,Turn=2,Reach=1});
        // The scrap heap. Rivets float up out of it to the plates they came from.
        Ground("book:Ogg",new Turf("Patch",Mouth.Iris,"38a0ff","d8f4ff","24242e",Kerb.Coin,9,Poise.Float,Order.Scatter){Stuff="5a5a68",Metal=.6f,Craft=Craft.Fissure,Sides=6,Turn=.7f,Over=.75f,Share=1.6f,Most=1,Out=false,Reach=.5f},
            new Turf("Tent pole|Lacing|Patch",Mouth.Iris,"38a0ff","d8f4ff","24242e",Kerb.Coin,7,Poise.Float,Order.Scatter){Stuff="5a5a68",Metal=.6f,Craft=Craft.Fissure,Sides=5,Turn=-.7f,Least=.55f,Most=5});
        // Gums. The teeth were in the ground as teeth are, and they go back to the same place.
        Ground("book:Giblet",new Turf("Upper teeth|Lower teeth|Winding key",Mouth.Bloom,"ff1828","ffa070","3a0c10",Kerb.Fang,14,Poise.Bow,Order.Unzip){Stuff="a08c6c",Craft=Craft.Fissure,Sides=12,Turn=0,Tall=.55f});
        // The dead sat down to it. The feast goes back under with its candles lit and each dish has a plot of its own.
        Ground("book:Grin",new Turf("Laid table|Lion's leg",Mouth.Grave,"90f020","f8ffa0","1c2010",Kerb.Candle,12,Poise.Lift,Order.Unzip){Stuff="8a8458",Craft=Craft.Vines,Depth=1.6f,Most=3},
            new Turf("Dish",Mouth.Grave,"90f020","f8ffa0","1c2010",Kerb.None,0,Poise.Lift,Order.Burst){Least=.45f});
    }
    static void GroundCharnel()
    {
    }
}
