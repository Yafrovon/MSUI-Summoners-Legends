namespace ScrollsAndSlots;

// Which bodies end how. One row a cast, and the reason stands above it. A changed row reopens the checks of that cast only.
public partial class Valley
{
    static void TwoPlanRims()
    {
        // Night Elf Sentinel. The mirror fencer is not here: glass that somebody cut has an edge, and that is the point of him.
        // The cheetah leaves a little of the night behind on every bound. Claws and moon stay crisp.
        Rim("catalog:Night Elf Sentinel:1:Moon Glaive",new TwoRim("Che pelt",TwoHem.Motes,"6f8cff","eef2ff"){Reach=.23f,Bite=.35f,Most=14,Grain=6},new TwoRim("Che mane",TwoHem.Smoke,"4a5fe0","cfd8ff"){Reach=.27f,Bite=.6f,Most=8});
        // A thundercloud has no skin where the weather is thick. Beak, hooves and quills stay crisp.
        Rim("catalog:Night Elf Sentinel:2:Pinion",new TwoRim("Hip coat",TwoHem.Smoke,"5a6a92","dfe8ff"){Reach=.29f,Bite=.35f,Power=.6f,Most=12,Grain=3.4f},new TwoRim("Hip hair",TwoHem.Static,"7fa4ff","ffffff"){Reach=.17f,Bite=.4f,Most=10});
        // Cold comes off the two ermines and falls. The ribbon and its knots must be counted, so they stay crisp.
        Rim("catalog:Night Elf Sentinel:2:Silver Path",new TwoRim("Erm fur",TwoHem.Frost,"9fc4ff","ffffff"){Reach=.11f,Bite=.3f,Most=26,Layers=2,Power=.7f});
        // Petals of flame on iron. The iron stays hard, or it would not cut.
        Rim("book:Shara",new TwoRim("Whe flame",TwoHem.Flame,"ff5a24","ffe08a"){Reach=.31f,Bite=.5f,Most=16,Grain=4.3f});
        // The pool that follows the nautilus is water and has no surface to hold on to. The shell is the hard thing.
        Rim("book:Merith",new TwoRim("Sel water",TwoHem.Tide,"4fd8ff","9fe8ff"){Reach=.07f,Bite=0,Layers=2,Most=17,Grain=6.1f});
        // Shell and horns are crisp. Only what it has written gives off light.
        Rim("book:Tyrali",new TwoRim("Sna trail",TwoHem.Motes,"8ff2cf","ffffff"){Reach=.15f,Bite=.3f,Most=40,Layers=2,Grain=7});
        // The dark runs out of the wings. The edges that cut are bright and stay crisp.
        Rim("book:Selis",new TwoRim("Fan silk",TwoHem.Smoke,"7a4dff","1a1033"){Reach=.19f,Bite=0,Dark=true,Most=9,Grain=3.1f});
        // Obsidian Destroyer. Its glass is crisp in every cast. What is caught in the glass is not.
        Rim("catalog:Obsidian Destroyer:1:Glass Shard",new TwoRim("Tri vein",TwoHem.Flame,"ff6a2a","ffd98a"){Reach=.13f,Bite=.6f,Most=13,Layers=2,Grain=7});
        Rim("catalog:Obsidian Destroyer:2:Void Siphon",new TwoRim("Lam fin",TwoHem.Smoke,"a86bff","5a2bd0"){Reach=.19f,Bite=0,Most=11,Layers=2});
        Rim("book:Atrax",new TwoRim("Atl null",TwoHem.Flame,"ff9a3a","ffc070"){Reach=.27f,Bite=0,Most=1});
        // The mane burns. Rock, spines and claws are what hits, so they are hard.
        Rim("book:Kalar",new TwoRim("Mant mane",TwoHem.Flame,"ff5a1f","ffe09a"){Reach=.27f,Bite=.5f,Most=22,Layers=2,Grain=5.3f},new TwoRim("Mant heat",TwoHem.Flame,"ff6a24","fff0c0"){Reach=.21f,Most=2});
        // The rind is stone and stays sharp. Only what is thrown burns at the edge, and the flower while it is used up.
        Rim("book:Osira",new TwoRim("Pom gem",TwoHem.Flame,"ff5a2e","ffd08a"){Reach=.23f,Most=3});
        Rim("kind:99:1:Drain",new TwoRim("Hum petal",TwoHem.Flame,"3f8fff","9fe0ff"){Reach=.11f,Most=8});
        // Below the belt he is smoke with no surface. Above it he has made an effort. The rings and the bottle are hard.
        Rim("book:Nefri",new TwoRim("Gen wisp",TwoHem.Smoke,"b07aff","ffd9c0"){Reach=.17f,Soft="4a2f7a",Thick=.9f,Most=9,Grain=4.3f},new TwoRim("Gen smoke",TwoHem.Smoke,"8f6ae0","ffd9e8"){Reach=.15f,Bite=.3f,Power=.55f,Most=8,Layers=2,Grain=3.7f});
        // The hem of the cloak runs out into the evening. Face, teeth and hands stay sharp.
        Rim("book:Mekhet",new TwoRim("Vam cloak",TwoHem.Smoke,"3a1550","07030c"){Reach=.21f,Bite=0,Dark=true,Most=16,Layers=2,Grain=4.1f});
        // Orc Warlock. Iron, oak, teeth and the imp himself are crisp. Fel fire and spilled soul are not.
        Rim("catalog:Orc Warlock:1:Ash Bolt",new TwoRim("Sal plume",TwoHem.Flame,"ff5a1f","ffe08a"){Reach=.13f,Bite=.6f,Most=30,Layers=2,Grain=6.3f},new TwoRim("Sal venom",TwoHem.Flame,"6fe03a","f0ffb0"){Reach=.17f,Most=9});
        Rim("catalog:Orc Warlock:2:Dark Bargain",new TwoRim("Led hide",TwoHem.Smoke,"6a1020","ff9a5a"){Reach=.17f,Bite=.3f,Power=.6f,Most=3,Layers=2,Grain=3.7f},new TwoRim("Led ink",TwoHem.Flame,"ff4a1f","ffd08a"){Reach=.11f,Most=36,Layers=2});
        Rim("catalog:Orc Warlock:2:Wither",new TwoRim("Glo fire",TwoHem.Flame,"7dff3c","f4ffc8"){Reach=.19f,Most=6},new TwoRim("Glo cold",TwoHem.Smoke,"8a5ae0","f0e0ff"){Reach=.23f,Most=4});
        Rim("book:Graz",new TwoRim("Bal heat",TwoHem.Flame,"8dff2a","f8ffd0"){Reach=.27f,Most=9},new TwoRim("Bal spike",TwoHem.Flame,"7ce82a","f0ffb8"){Reach=.13f,Bite=.5f,Power=.6f,Most=7,Layers=2});
        // The box is iron and nothing leaks from it but the light in its face.
        Rim("book:Kroth",new TwoRim("Car glow",TwoHem.Flame,"8dff3c","c8ff7a"){Reach=.13f,Bite=0,Most=9,Layers=2});
        Rim("book:Brokan",new TwoRim("Pre wine",TwoHem.Smoke,"e0204a","ffb0a0"){Reach=.17f,Most=14,Layers=2},new TwoRim("Pre boon",TwoHem.Bloom,"ffc65a","fff4d0"){Reach=.15f,Bite=.4f,Most=5,Layers=2});
        // Paper is crisp or it does not fly. The words on it burn.
        Rim("book:Thura",new TwoRim("Pac rune",TwoHem.Flame,"6fff4a","f0ffd8"){Reach=.07f,Bite=.6f,Power=.7f,Most=36,Layers=2});
        Rim("book:Nazek",new TwoRim("Ket brew",TwoHem.Smoke,"6fc42a","eaffb0"){Reach=.17f,Bite=.35f,Power=.55f,Most=26,Layers=2,Grain=4.3f});
        // Finished families, looked at again on 23 December. Only what is fire, water, smoke, wind or spirit gets an edge. Everything else in them stays crisp.
        Rim("kind:46:1:Drain",new TwoRim("Night smoke",TwoHem.Smoke,"6e52e0","d8c8ff"){Reach=.23f,Soft="3a2a8a",Thick=.85f,Most=12});
        Rim("book:Azzi",new TwoRim("Uraeus sun",TwoHem.Bloom,"ffd45e","fffbe0"){Reach=.27f,Bite=.4f,Power=.7f,Most=1},new TwoRim("Pale fire",TwoHem.Flame,"ffe08a","ffffff"){Reach=.19f,Most=12});
        Rim("kind:90:1:Bash",new TwoRim("Struck water",TwoHem.Tide,"8fe8ff","ffffff"){Reach=.17f,Soft="4fb8d8",Thick=.8f,Most=16});
        Rim("kind:89:1:Gust",new TwoRim("Pushed water",TwoHem.Tide,"6fdcff","ffffff"){Reach=.21f,Bite=.6f,Most=12});
        Rim("kind:89:1:Volley",new TwoRim("Marlin spray",TwoHem.Tide,"bfe8ff","ffffff"){Reach=.13f,Bite=.6f,Most=20,Layers=2});
        Rim("book:Thalos",new TwoRim("Cold beam",TwoHem.Frost,"9fdcff","ffffff"){Reach=.19f,Bite=.5f,Most=6});
        Rim("book:Zephra",new TwoRim("Croc water",TwoHem.Tide,"2fd49a","e8fff4"){Reach=.21f,Bite=.55f,Most=10});
        Rim("kind:95:1:Pounce",new TwoRim("Bird cloud",TwoHem.Smoke,"cfe0f8","ffffff"){Reach=.23f,Soft="8fa6c8",Thick=.9f,Most=14});
        Rim("kind:95:1:Quicken",new TwoRim("Helm foam",TwoHem.Tide,"3fd8b0","a9ffe6"){Reach=.15f,Bite=0,Power=.6f,Most=12},new TwoRim("Helm glow",TwoHem.Bloom,"7d5fe0","b99bff"){Reach=.15f,Bite=0,Power=.6f,Most=10,Layers=2});
        Rim("kind:95",new TwoRim("Ship smoke",TwoHem.Smoke,"a9ffe6","ffffff"){Reach=.27f,Soft="5f9a90",Thick=.85f,Most=48});
        Rim("book:Tobias",new TwoRim("Brig foam",TwoHem.Tide,"bff4ff","ffffff"){Reach=.15f,Bite=.6f,Most=14,Layers=2});
        Rim("book:Quinn",new TwoRim("Conch wind",TwoHem.Motes,"7dffb8","f4fff8"){Reach=.21f,Bite=.65f,Most=16});
        Rim("catalog:Faerie Dragon:2:Scatterwing",new TwoRim("Dust hem",TwoHem.Motes,"7f9bff","ffffff"){Reach=.17f,Bite=.5f,Most=12,Layers=2,Grain=7});
        Rim("kind:97:1:Mark",new TwoRim("Fox flame",TwoHem.Flame,"c070ff","f8e8ff"){Reach=.25f,Bite=.55f,Most=20});
        Rim("book:Talior",new TwoRim("Rose gust",TwoHem.Motes,"b8ff9a","ffffff"){Reach=.17f,Bite=.6f,Most=16,Layers=2});
        Rim("book:Arannis",new TwoRim("Hunt hair",TwoHem.Smoke,"6f8cff","dfe8ff"){Reach=.23f,Bite=0,Power=.8f,Most=12},new TwoRim("Hunt trunk",TwoHem.Smoke,"6f8cff","dfe8ff"){Reach=.19f,Bite=0,Power=.7f,Most=2});
        Rim("book:Esha",new TwoRim("Baku cloud",TwoHem.Smoke,"c8a8ff","fff8ff"){Reach=.25f,Soft="8f78c8",Thick=.9f,Most=20});
        Rim("book:Tink",new TwoRim("Train fire",TwoHem.Flame,"ff6a1f","ffe09a"){Reach=.23f,Most=10},new TwoRim("Train flame",TwoHem.Flame,"ffa040","fff4c8"){Reach=.21f,Most=10},new TwoRim("Train steam",TwoHem.Smoke,"b8cce0","ffffff"){Reach=.25f,Soft="8a9cb0",Thick=.6f,Most=48});
        Rim("book:Serath",new TwoRim("Char flame",TwoHem.Flame,"ff5c8a","fff0d8"){Reach=.23f,Bite=.6f,Most=16});
        Rim("kind:96:1:Mend",new TwoRim("Tea stream",TwoHem.Tide,"ffb040","fff4d0"){Reach=.13f,Bite=.5f,Most=10,Layers=2});
        Rim("catalog:Anubisath Sentinel:2:Gate Watch",new TwoRim("Taw flame",TwoHem.Flame,"ff6a3a","ffd9a0"){Reach=.27f,Bite=0,Most=12});
        Rim("book:Sobek",new TwoRim("Mum ghost",TwoHem.Smoke,"3fe0d0","e8fffa"){Reach=.21f,Soft="1f8a90",Thick=.9f,Most=14},new TwoRim("Mum flame",TwoHem.Flame,"3fe0d0","f0fff0"){Reach=.19f,Most=10,Layers=2});
        Rim("catalog:Forsaken Apothecary:2:Antidote",new TwoRim("Rac water",TwoHem.Tide,"8fe8e0","ffffff"){Reach=.15f,Bite=.5f,Most=14,Layers=2});
        Rim("book:Corbitt",new TwoRim("Arc venom",TwoHem.Smoke,"9dff4a","f8ffd8"){Reach=.17f,Most=10,Layers=2},new TwoRim("Arc water",TwoHem.Tide,"9fe8e0","ffffff"){Reach=.15f,Bite=.5f,Most=12,Layers=2});
        Rim("book:Fennick",new TwoRim("Sku mist",TwoHem.Smoke,"9dff4a","f4ffd0"){Reach=.27f,Soft="4f9a30",Thick=.8f,Most=60});
        Rim("book:Mirel",new TwoRim("Bel foam",TwoHem.Tide,"dff6ff","ffffff"){Reach=.15f,Bite=.5f,Most=16,Layers=2},new TwoRim("Bel wave",TwoHem.Tide,"9fd8ff","ffffff"){Reach=.19f,Bite=.6f,Most=8});
        Rim("catalog:Human Paladin:1:Hammerfall",new TwoRim("Kni flame",TwoHem.Flame,"ff9a30","fff4c0"){Reach=.23f,Most=4});
        Rim("book:Alden",new TwoRim("Coc fire",TwoHem.Flame,"ff8a2a","fff0b0"){Reach=.23f,Bite=.5f,Most=14});
        Rim("book:Rowan",new TwoRim("Thr smoke",TwoHem.Smoke,"7a45d6","e0c8ff"){Reach=.25f,Bite=.65f,Most=12});
    }
}
