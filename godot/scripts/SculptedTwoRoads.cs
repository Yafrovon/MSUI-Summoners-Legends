using Godot;
namespace ScrollsAndSlots;

// The ways Agent Two's finished casts take across the field. The casts were built to be thrown from home. The layer in
// CasterRoads moves the body and leaves the cast alone. Every row is measured for its own body and its own picture.
public partial class Valley
{
    static void TwoRoads()
    {
        var pitch=new Turf("",Mouth.Pool,"7d62ff","d8ccff","0b0812",Kerb.Drop,5,Poise.Float,Order.Spiral);
        var sand=new Turf("",Mouth.Sand,"f2c26b","fff0c0","3a2812",Kerb.Cobble,6,Poise.Lift,Order.Scatter);
        var brine=new Turf("",Mouth.Pool,"3aa7d8","d8fff7","031019",Kerb.Shell,6,Poise.Float,Order.Spiral);
        var thought=new Turf("",Mouth.Ring,"a86bff","f0e2ff","140a2a",Kerb.Crystal,5,Poise.Float,Order.Spiral);
        // Glade Keeper. A stag: two bounds, the antlers go down with the snare.
        Go("kind:47:0",Leap(1,.43f,.03f,.67f,0,11,Goal.Middle,.21f)with{Thud=.05f});
        // Granite Watcher. It weighs as much as a house and does not hurry.
        Go("kind:41:1:Mark",Out(2,.37f,.02f,.71f,.37f,-.7f,Gait.Walk)with{Forms=null});
        Go("kind:41:1:Dig",Leap(2,.44f,.31f,.93f,.19f,9,Goal.Middle)with{Thud=.17f});
        Go("book:Ulmos",Charge(3,.93f,.21f,2.17f));
        Go("book:Thulgar",Stalk(3,3.61f,.43f,-1.31f,.11f,.83f,1.21f,.41f,Gait.Walk)with{Land=1.6f,Thud=.15f});
        // Harvest Reaper. Straw, blades and wheels.
        Go("book:Chaff",Out(3,.49f,.17f,.93f,.37f,-1.1f)with{Forms=null,Blow=true});
        Go("book:Gleaner",Charge(3,.77f,.33f,-2.29f));
        Go("book:Scythe",new(Goal.Foe,1.73f,new(.91f,0),new(1.23f,.47f,1.13f,Turn:360,Gait:Gait.Stand,Pace:Pace.Gather),new(1.51f,1,Turn:900,Gait:Gait.Stand,Pace:Pace.Even),new(1.6f,1,Turn:1080),
            new(1.93f,1,Turn:1080),new(2.27f,.43f,-1.07f,Turn:1440,Gait:Gait.Stand,Pace:Pace.Gather),new(2.73f,0,Turn:1800,Gait:Gait.Stand,Pace:Pace.Settle)){Last=1.93f});
        // Hive Wasp. It never flies the same line twice.
        Go("kind:48:1:Plague",Swoop(2,.93f,1.47f,-1.37f,.04f,Goal.Row,.37f));
        Go("kind:48:1:Volley",Hover(2,.51f,2.07f,.57f,.29f,.43f,-13));
        Go("book:Skree",Swoop(3,.21f,1.87f,1.93f,.89f,Goal.Row,.51f));
        Go("book:Tzara",Swoop(3,1.31f,2.29f,-1.57f,.83f,Goal.Foe,.07f));
        // Reef Turtle. On its shell when it can.
        Go("book:Biscuit",Leap(3,.47f,.91f,.57f,.53f,7,Goal.Middle)with{Thud=.18f});
        Go("book:Tolu",Charge(3,.71f,.17f,1.73f));
        // Stone Gargoyle. Stone that flies, and falls better than it flies.
        Go("kind:46:1:Drain",Hover(2,.61f,1.59f,.61f,.47f,1.13f,-9));
        Go("book:Ashspire",Hover(3,.47f,1.93f,1.09f,.19f,-.67f));
        Go("book:Tidespire",Swoop(3,1.53f,1.61f,1.23f,.97f,Goal.Foe,.05f));
        Go("book:Galespire",Swoop(3,1.23f,2.71f,-1.13f,.71f,Goal.Foe,.23f));
        Go("book:Duskspire",Leap(3,3.67f,.69f,3.07f,0,23,Goal.Foe,.43f)with{Thud=.23f});
        // Alchemist Slime. It pours, hops and leaks.
        Go("kind:58:1:Blight",Out(2,.39f,.03f,.73f,.31f,-.61f)with{Forms=null});
        Go("kind:58:1:Strip",Rush(2,1.71f,.27f,-.73f,.31f));
        Go("kind:58:2:TimeBomb",Leap(3,.43f,.53f,.83f,.07f,11,Goal.Middle)with{Thud=.04f});
        Go("book:Brine",Out(3,.35f,.37f,1.17f,.29f,.43f)with{Forms=null});
        Go("book:Pesto",Leap(3,2.71f,.97f,1.67f,.37f,15));
        Go("book:Tar",Burrow(3,2.07f,.51f,1.13f,1.27f,pitch,1.13f,.37f,-.87f));
        // Dune Scorpid. Sideways, fast, or under the sand.
        Go("kind:54:0",Out(2,.37f,.13f,.71f,.31f,-.67f)with{Forms=null,Blow=true});
        Go("kind:54:1:Blight",Out(2,.46f,.02f,.63f,.33f,.93f)with{Forms=null,Blow=true});
        Go("kind:54:1:Drain",Burrow(2,1.69f,.03f,.57f,1.03f,sand,.93f,.23f,-.79f));
        Go("kind:54:1:Brand",Stalk(2,1.87f,.51f,1.23f,.02f,.49f,.73f,.31f));
        Go("book:Pinch",Burrow(3,2.63f,.57f,1.21f,1.03f,sand,1.03f,.34f,-1.31f));
        Go("book:Koro",Rush(3,1.83f,.93f,-1.17f,.43f));
        Go("book:Azzi",Out(3,.51f,.91f,1.37f,.37f,.63f)with{Forms=null});
        Go("book:Viper",Stalk(3,1.97f,.34f,-1.03f,.21f,.87f,1.19f,.33f));
        // Hive Oracle. It floats, or it is simply somewhere else.
        Go("kind:52:1:Blight",Hover(2,.33f,1.47f,.59f,0,.83f,7));
        Go("kind:52:1:Drain",Blink(2,1.77f,.47f,thought,Goal.Foe,-1.13f,.79f,stay:.17f));
        Go("kind:52:1:Strip",Out(2,.53f,.23f,.71f,.31f,-.97f)with{Forms=null});
        Go("book:Aseth",Out(3,.59f,.51f,1.19f,.37f,1.07f)with{Forms=null,Blow=true});
        // Sea Serpent. It crosses the lawn as if the lawn were deep, and goes under it when that is quicker.
        Go("kind:89:0",Rush(2,2.13f,.23f,-1.23f,.31f));
        Go("kind:89:1:Dazzle",Stalk(2,1.93f,.57f,1.31f,.03f,.51f,.79f,.23f));
        Go("kind:89:1:Gust",Charge(2,.47f,1.13f,-2.37f));
        Go("kind:89:1:Drain",Out(2,.61f,.13f,.79f,.37f,.77f)with{Forms=null,Blow=true});
        Go("kind:89:1:Volley",Charge(2,.61f,.47f,-2.13f));
        Go("book:Thalos",Out(3,.47f,.31f,1.03f,.51f,-.91f)with{Forms=null,Blow=true});
        Go("book:Nymor",Burrow(3,2.03f,.23f,.93f,1.51f,brine,1.17f,.41f,-1.37f));
        Go("book:Rassik",Charge(3,1.01f,.93f,2.51f,Goal.Row));
        Go("book:Illyra",Out(3,.57f,.41f,1.13f,.43f,1.21f)with{Forms=null});
        Go("book:Ulmar",Leap(3,2.17f,1.03f,1.27f,.41f,19));
        // Chimaera. It is seldom on the ground when it bites.
        Go("catalog:Chimaera:1:Forked Tongue",Hover(2,.47f,1.31f,.61f,.23f,-1.07f,-13));
        Go("catalog:Chimaera:2:Hissing Frost",Hover(2,.41f,1.61f,.57f,.31f,-.97f,-17));
        Go("catalog:Chimaera:2:Scalding Venom",Out(2,.47f,.03f,.63f,.33f,.91f)with{Blow=true});
        Go("book:Zephra",Hover(3,.53f,2.03f,1.13f,.71f,-.93f,-19));
        Go("book:Auril",Hover(3,.43f,1.47f,1.17f,.41f,.71f,-11));
        Go("book:Nyxar",Rush(3,3.07f,.97f,-1.13f,.37f));
        // Corsair. Quick feet, never the same road twice.
        Go("kind:95:0",Rush(2,1.61f,.31f,1.27f,.17f));
        Go("kind:95:1:Volley",Out(2,.41f,.03f,.57f,.41f,-.73f)with{Forms=null});
        Go("kind:95:1:Pounce",Leap(2,1.03f,.51f,1.57f,.17f,19,Goal.Foe,.29f));
        Go("kind:95:1:Strip",Stalk(2,1.47f,.39f,1.51f,.05f,.53f,.79f,.27f));
        Go("kind:95",Out(3,.67f,.57f,1.23f,.61f,1.31f)with{Forms=null,Blow=true});
        Go("book:Tobias",Rush(3,1.57f,.91f,1.41f,.51f));
        Go("book:Quinn",Out(3,.39f,.03f,.61f,.27f,.37f)with{Forms=null});
        Go("book:Ambrose",Rush(3,1.13f,1.01f,0,.43f));
        // Faerie Dragon. It never arrives the way it left.
        Go("catalog:Faerie Dragon:1:Glimmer Dart",Swoop(2,1.83f,1.17f,1.77f,.07f,Goal.Foe,.13f));
        Go("book:Fira",Blink(3,1.47f,.71f,new Turf("",Mouth.Iris,"ffc65a","fff0d8","3a1030",Kerb.Coin,7,Poise.Float,Order.Spiral),Goal.Foe,1.31f,.71f,stay:.21f));
        Go("book:Vexi",Hover(3,.61f,1.53f,1.21f,.53f,1.17f,-15));
        // Farstrider. It walks among the things it has called, and is seldom where it was last seen.
        Go("kind:97:0",Rush(2,1.71f,.27f,.93f,.23f));
        Go("kind:97:1:Volley",Out(2,.37f,.05f,.67f,.47f,.81f)with{Forms=null});
        Go("kind:97:1:Mark",Out(2,.33f,.07f,.71f,.31f,1.13f)with{Forms=null});
        Go("book:Dathen",Out(3,.47f,.17f,.97f,.33f,.71f)with{Forms=null});
        Go("book:Arannis",Out(3,.31f,.13f,.83f,.41f,.67f)with{Forms=null});
        Go("book:Voren",Blink(3,1.53f,1.19f,new Turf("",Mouth.Ink,"b8437a","ffd58a","2a0c22",Kerb.Scale,9,Poise.Fold,Order.Unzip),Goal.Foe,-1.27f,.67f,stay:.27f));
        // Felhunter: a hound that would rather have its own teeth in it. Only Esha stays, whose business is with an ally.
        Go("catalog:Felhunter:1:Spell Fang",Rush(2,1.57f,.23f,-.41f,.19f));
        Go("catalog:Felhunter:2:Tear Ward",Leap(2,1.63f,.41f,1.21f,.31f,17,Goal.Foe,.27f)with{Forms=null});
        Go("catalog:Felhunter:2:Drain Thread",Out(2,.29f,.11f,.73f,.43f,-1.31f)with{Forms=null});
        Go("book:Raksh",Stalk(3,1.59f,.47f,1.07f,.23f,.71f,1.27f,.37f)with{Forms=null});
        Go("book:Ulro",Out(3,.41f,.19f,.91f,.57f,-.37f)with{Forms=null});
        Go("book:Threk",Leap(3,1.71f,.97f,1.41f,.43f,14,Goal.Foe,.31f)with{Forms=null});
        Go("book:Vrak",Out(3,.39f,.13f,.87f,.61f,-.53f)with{Forms=null});
        // Goblin Shredder: a machine with legs. It goes where its things go, and only the toad is left to do the shooting alone.
        Go("catalog:Goblin Shredder:1:Sawtooth",Out(2,.79f,.11f,.71f,.27f,2.97f)with{Forms=null,Blow=true});
        Go("book:Sprock",Out(3,.43f,.17f,.93f,.51f,.61f)with{Forms=null});
        Go("book:Tink",Out(3,.79f,.61f,1.27f,.39f,3.11f)with{Forms=null,Blow=true});
        Go("book:Rivet",Out(3,.27f,.21f,.89f,.47f,.83f)with{Forms=null});
        Go("book:Brass",Charge(3,1.17f,1.31f,.43f)with{Forms=null});
        Go("book:Crank",Out(3,.77f,.23f,1.31f,.43f,3.05f)with{Forms=null,Blow=true});
        // Spellbinder: robes and a staff, so it walks out to say the word and steps through a shut door only to strike. The postboxes do their work without it.
        Go("kind:98:0",Rush(2,1.67f,.31f,.71f,.17f));
        Go("kind:98:1:Nova",Out(2,.27f,.09f,.63f,.41f,1.21f)with{Forms=null});
        Go("kind:98:1:Hush",Out(2,.31f,.07f,.59f,.47f,1.37f)with{Forms=null});
        Go("kind:98:1:Strip",Blink(2,1.61f,.51f,new Turf("",Mouth.Pool,"1f8fff","d8f4ff","0b2340",Kerb.Drop,8,Poise.Bow,Order.Unzip),Goal.Foe,.93f,.59f,stay:.31f));
        Go("book:Lyssara",Out(3,.33f,.23f,.97f,.53f,1.43f)with{Forms=null});
        Go("book:Miriel",Out(3,.29f,.17f,1.03f,.49f,1.57f)with{Forms=null});
        Go("book:Elysse",Blink(3,1.63f,1.07f,new Turf("",Mouth.Frost,"9fe4ff","fff2cf","1b3350",Kerb.Needle,12,Poise.Fold,Order.Spiral),Goal.Foe,1.03f,.63f,stay:.29f));
        Go("book:Yvaine",Out(3,.57f,.37f,1.17f,.41f,1.51f)with{Forms=null});
        // Spellbreaker: a shield in front and a glaive behind it. It goes in with what it lets out. The three that help the party stay with the party.
        Go("kind:99:0",Rush(2,1.77f,.21f,1.41f,.21f));
        Go("kind:99:1:Drain",Out(2,.47f,.13f,.73f,.37f,1.61f)with{Forms=null});
        Go("kind:99:1:Bash",Out(2,.73f,.31f,.83f,.33f,2.31f)with{Forms=null,Blow=true});
        Go("book:Ithalas",Leap(3,2.27f,1.13f,1.37f,.31f,21,Goal.Foe,.37f));
        Go("book:Vaelor",Rush(3,1.67f,1.01f,1.57f,.43f));
        Go("book:Serath",Out(3,.71f,.47f,1.21f,.53f,2.47f)with{Forms=null,Blow=true});
        // Sun Priest: one spell for a foe and six for friends. The one is delivered by hand.
        Go("kind:96:0",Rush(2,1.83f,.19f,1.33f,.23f));
        // Anubisath Sentinel. Something that heavy is not quick, but it does not need to be.
        Go("catalog:Anubisath Sentinel:1:Obsidian Fist",Rush(2,2.03f,.17f,1.61f,.27f));
        Go("catalog:Anubisath Sentinel:2:Stone Command",Out(2,.39f,.09f,.71f,.41f,2.27f)with{Forms=null});
        Go("book:Karun",Out(3,.77f,.51f,1.31f,.47f,2.81f)with{Forms=null,Blow=true});
        Go("book:Rahel",Leap(3,2.31f,.97f,1.61f,.37f,17,Goal.Foe,.41f));
        Go("book:Setek",Blink(3,2.17f,.83f,new Turf("",Mouth.Ink,"3fe0d0","ffc24d","120d2b",Kerb.Reed,9,Poise.Bow,Order.Spiral),Goal.Foe,1.71f,1.03f,stay:.37f));
        // Forsaken Apothecary. It comes up from behind, as it did to all its patients.
        Go("catalog:Forsaken Apothecary:1:Scalpel",Stalk(2,1.31f,.47f,1.13f,.03f,.51f,.77f,.29f));
        // Human Paladin. In armour, so the jump is heavy and low and the ground answers.
        Go("catalog:Human Paladin:1:Hammerfall",Leap(2,1.23f,.37f,1.07f,.71f,13,Goal.Row,.29f)with{Thud=.27f});
        // Night Elf Druid. Roots take the druid under and put them down beside the foe.
        Go("catalog:Night Elf Druid:1:Briar Thorn",Burrow(2,1.37f,.03f,.61f,1.23f,new Turf("",Mouth.Roots,"5fd36a","ff6fa3","1d120e",Kerb.Thorn,9,Poise.Bow,Order.Spiral),.97f,.29f,1.31f));
        // Night Elf Sentinel. All of them go. That is what a sentinel does when somebody is at the fence.
        Go("catalog:Night Elf Sentinel:1:Moon Glaive",Rush(2,1.41f,.13f,1.17f,.23f));
        Go("catalog:Night Elf Sentinel:2:Pinion",Leap(2,1.57f,.29f,1.71f,.41f,19,Goal.Foe,.27f));
        Go("catalog:Night Elf Sentinel:2:Silver Path",Charge(2,.21f,1.37f,1.51f));
        Go("book:Shara",Out(3,.47f,.31f,1.13f,.57f,1.71f)with{Forms=null});
        Go("book:Merith",Out(3,.29f,.19f,.93f,.61f,2.13f)with{Forms=null});
        Go("book:Tyrali",Stalk(3,1.47f,.51f,1.61f,.27f,.87f,1.31f,.37f));
        Go("book:Orae",Rush(3,1.51f,.93f,1.83f,.39f));
        Go("book:Selis",Blink(3,1.39f,1.03f,new Turf("",Mouth.Iris,"8a62ff","f5efff","120f24",Kerb.Feather,10,Poise.Fold,Order.Spiral),Goal.Foe,1.37f,.67f,stay:.43f));
        // Obsidian Destroyer. It is as wide as a gate, so it goes round what it called up. Atrax rises over the row and comes down.
        Go("catalog:Obsidian Destroyer:1:Glass Shard",Out(2,.61f,.07f,.89f,.27f,-1.33f)with{Forms=null,Blow=true});
        Go("catalog:Obsidian Destroyer:2:Void Siphon",Out(2,.57f,.19f,.93f,.35f,-1.71f)with{Forms=null,Blow=true});
        Go("book:Atrax",Hover(3,.41f,1.31f,1.21f,.53f,-1.83f,-9));
        Go("book:Kalar",Out(3,.59f,.61f,1.47f,.51f,-1.87f)with{Forms=null,Blow=true});
        Go("book:Mekhet",Out(3,.61f,.41f,1.27f,.71f,-1.71f)with{Forms=null,Blow=true});
        // Orc Warlock. Two of them step through a hole of their own to stand by what they signed. Kroth stays at home on purpose: it is not his barrow.
        var pact=new Turf("",Mouth.Ring,"8dff3c","f0ffc8","10240f",Kerb.Claw,7,Poise.Fold,Order.Spiral);
        Go("catalog:Orc Warlock:1:Ash Bolt",Out(2,.47f,.09f,.83f,.29f,-1.31f)with{Forms=null});
        Go("catalog:Orc Warlock:2:Dark Bargain",Blink(2,3.67f,.47f,pact,Goal.Foe,-.77f,.71f,stay:.43f));
        Go("catalog:Orc Warlock:2:Wither",Out(2,.43f,.11f,.87f,.37f,-1.13f)with{Forms=null});
        Go("book:Graz",Out(3,.31f,.43f,1.19f,.57f,-1.53f)with{Forms=null,Blow=true});
        Go("book:Brokan",Blink(3,2.31f,.73f,pact,Goal.Foe,-.97f,.71f,stay:.61f));
        Go("book:Nazek",Out(3,.49f,.51f,1.23f,.63f,-1.61f)with{Forms=null});
        TwoInstallRims();
    }
    // These answer something a foe did, but their only recipient is the caster. The way across needs somebody to go to.
    static void TwoFaceFoes()
    {
        foreach(var key in new[]{"book:Ulmar","book:Ambrose","book:Fira","book:Voren"}){
            var still=BookEffects[key];
            BookEffects[key]=still with{Build=(v,c)=>{if(v.TwoStudy is {Foes.Length:>0} s&&!s.Foes.Contains(c.Marks[0]))c.Marks=[s.Foes[0]];return still.Build(v,c);}};
        }
    }
}
