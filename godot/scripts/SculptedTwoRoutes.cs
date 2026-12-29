using Godot;
using War;
namespace ScrollsAndSlots;

// One table for every cast that belongs to Agent Two after the first family. The shared score list, the tour and the
// register all read it, so later families do not touch those files again.
public partial class Valley
{
    static readonly Dictionary<string,(Func<Valley,Casting,float> Build,float Weight,CastMode Mode)> TwoRoutes=new(){
        // Granite Watcher
        ["kind:41:0"]=((v,c)=>v.TwoNightDrawer(c),.05f,CastMode.Close),
        ["kind:41:1:Mark"]=((v,c)=>v.TwoGeodeStare(c),.04f,CastMode.Stand),
        ["kind:41:1:Dig"]=((v,c)=>v.TwoStrataPost(c),.09f,CastMode.Stand),
        ["book:Ulmos"]=((v,c)=>v.TwoFrozenBlaze(c),.1f,CastMode.Stand),
        ["book:Kelrun"]=((v,c)=>v.TwoHoarFeathers(c),.06f,CastMode.Stand),
        ["book:Varro"]=((v,c)=>v.TwoWeighedArch(c),0,CastMode.Stand),
        ["book:Amon"]=((v,c)=>v.TwoKeyWheel(c),0,CastMode.Stand),
        ["book:Thulgar"]=((v,c)=>v.TwoVoiceMaw(c),.19f,CastMode.Stand),
        // Harvest Reaper
        ["kind:39:0"]=((v,c)=>v.TwoDuskScythe(c),.05f,CastMode.Close),
        ["kind:39:1:Bash"]=((v,c)=>v.TwoIronOx(c),.11f,CastMode.Close),
        ["kind:39:1:Pounce"]=((v,c)=>v.TwoMoonWheel(c),.11f,CastMode.Close),
        ["kind:39:1:Rip"]=((v,c)=>v.TwoGlassHooks(c),.07f,CastMode.Close),
        ["kind:39"]=((v,c)=>v.TwoMapleFlail(c),.13f,CastMode.Close),
        ["book:Bushel"]=((v,c)=>v.TwoRazorGrass(c),.15f,CastMode.Close),
        ["book:Chaff"]=((v,c)=>v.TwoCornIdol(c),.15f,CastMode.Stand),
        ["book:Gleaner"]=((v,c)=>v.TwoNightScarecrow(c),.09f,CastMode.Stand),
        ["book:Scythe"]=((v,c)=>v.TwoBackSails(c),.09f,CastMode.Stand),
        // Hive Wasp
        ["kind:48:0"]=((v,c)=>v.TwoAmberTeeth(c),.05f,CastMode.Close),
        ["kind:48:1:Plague"]=((v,c)=>v.TwoWrittenNest(c),.05f,CastMode.Stand),
        ["kind:48:1:Pounce"]=((v,c)=>v.TwoStrungLance(c),.11f,CastMode.Close),
        ["kind:48:1:Volley"]=((v,c)=>v.TwoSmokeDrones(c),.04f,CastMode.Stand),
        ["book:Zik"]=((v,c)=>v.TwoWhiteNeedle(c),.09f,CastMode.Close),
        ["book:Viri"]=((v,c)=>v.TwoWaterSting(c),.13f,CastMode.Close),
        ["book:Skree"]=((v,c)=>v.TwoWindowWings(c),.08f,CastMode.Stand),
        ["book:Kizzi"]=((v,c)=>v.TwoWaxBeacon(c),.09f,CastMode.Stand),
        ["book:Tzara"]=((v,c)=>v.TwoCellQueen(c),.13f,CastMode.Stand),
        ["kind:44:0"]=((v,c)=>v.TwoTideBeak(c),.06f,CastMode.Close),
        ["rule:Shield"]=((v,c)=>v.TwoStarShell(c),.09f,CastMode.Stand),
        ["kind:44:1:Guard"]=((v,c)=>v.TwoHelmetCrab(c),.07f,CastMode.Stand),
        ["kind:44:1:Bash"]=((v,c)=>v.TwoDrownedProw(c),.12f,CastMode.Close),
        ["book:Biscuit"]=((v,c)=>v.TwoRedReef(c),.11f,CastMode.Stand),
        ["book:Tolu"]=((v,c)=>v.TwoAuroraFloe(c),.13f,CastMode.Stand),
        ["book:Kappa"]=((v,c)=>v.TwoRoomShell(c),.12f,CastMode.Close),
        ["book:Sunny"]=((v,c)=>v.TwoLampBoats(c),.07f,CastMode.Stand),
        ["book:Dredge"]=((v,c)=>v.TwoMoonOyster(c),.1f,CastMode.Stand),
        ["kind:46:0"]=((v,c)=>v.TwoKeystoneBite(c),.05f,CastMode.Close),
        ["kind:46:1:Howl"]=((v,c)=>v.TwoRoseWindow(c),.09f,CastMode.Stand),
        ["kind:46:1:Rip"]=((v,c)=>v.TwoCopperTalons(c),.08f,CastMode.Close),
        ["kind:46:1:Drain"]=((v,c)=>v.TwoNightCenser(c),.1f,CastMode.Stand),
        ["book:Ashspire"]=((v,c)=>v.TwoWalkingNave(c),.11f,CastMode.Stand),
        ["book:Tidespire"]=((v,c)=>v.TwoFrozenJet(c),.1f,CastMode.Stand),
        ["book:Galespire"]=((v,c)=>v.TwoFallingSpires(c),.12f,CastMode.Stand),
        ["book:Dawnspire"]=((v,c)=>v.TwoDawnBelfry(c),.07f,CastMode.Stand),
        ["book:Duskspire"]=((v,c)=>v.TwoNightstoneFall(c),.13f,CastMode.Stand),
        ["kind:58:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoQuickRing),.05f,CastMode.Stand),
        ["kind:58:1:Blight"]=((v,c)=>v.TwoWeepingStill(c),.05f,CastMode.Stand),
        ["kind:58:1:Strip"]=((v,c)=>v.TwoRoyalWater(c),.07f,CastMode.Stand),
        ["kind:58:1:Drain"]=((v,c)=>v.TwoGlassPelican(c),.09f,CastMode.Stand),
        ["kind:58:2:TimeBomb"]=((v,c)=>v.TwoSleepingEgg(c),.1f,CastMode.Stand),
        ["book:Brine"]=((v,c)=>v.TwoThreeBasins(c),0,CastMode.Stand),
        ["book:Pesto"]=((v,c)=>v.TwoGreenLion(c),.13f,CastMode.Stand),
        ["book:Honey"]=((v,c)=>v.TwoLastBreath(c),.11f,CastMode.Stand),
        ["book:Tar"]=((v,c)=>v.TwoTarRaven(c),.12f,CastMode.Stand),
        ["kind:54:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoGlassLightning),.06f,CastMode.Stand),
        ["kind:54:1:Blight"]=((v,c)=>v.TwoDesertRose(c),.05f,CastMode.Stand),
        ["kind:54:1:Rip"]=((v,c)=>v.TwoSandDervish(c),.07f,CastMode.Close),
        ["kind:54:1:Drain"]=((v,c)=>v.TwoHourThief(c),.09f,CastMode.Stand),
        ["kind:54:1:Brand"]=((v,c)=>v.TwoNameStone(c),.08f,CastMode.Stand),
        ["book:Pinch"]=((v,c)=>v.TwoTwinJars(c),.11f,CastMode.Stand),
        ["book:Koro"]=((v,c)=>v.TwoFrostSphinx(c),.12f,CastMode.Stand),
        ["book:Skex"]=((v,c)=>v.TwoStarNeedles(c),.09f,CastMode.Stand),
        ["book:Azzi"]=((v,c)=>v.TwoWhiteUraeus(c),.09f,CastMode.Stand),
        ["book:Viper"]=((v,c)=>v.TwoFallenPyramid(c),.13f,CastMode.Stand),
        // Hive Oracle
        ["kind:52:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoMindPrism),.07f,CastMode.Stand),
        ["kind:52:1:Blight"]=((v,c)=>v.TwoPageCranes(c),.05f,CastMode.Stand),
        ["kind:52:1:Drain"]=((v,c)=>v.TwoMindOrrery(c),.09f,CastMode.Stand),
        ["kind:52:1:Strip"]=((v,c)=>v.TwoFalsePattern(c),.09f,CastMode.Stand),
        ["book:Ishara"]=((v,c)=>v.TwoSeerOctopus(c),0,CastMode.Stand),
        ["book:Aseth"]=((v,c)=>v.TwoSilencedOrgan(c),0,CastMode.Stand),
        ["book:Yl'qar"]=((v,c)=>v.TwoJealousMimic(c),0,CastMode.Stand),
        // Moon Owl
        ["kind:85:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoWinterGlobe),0,CastMode.Close),
        ["kind:85:1:Prolong"]=((v,c)=>v.TwoMoonflowers(c),0,CastMode.Stand),
        ["kind:85:1:Pulse"]=((v,c)=>v.TwoMoonLyre(c),0,CastMode.Stand),
        ["kind:85:1:Mend"]=((v,c)=>v.TwoNightQuilt(c),0,CastMode.Stand),
        ["kind:85:1:Purify"]=((v,c)=>v.TwoWaterSwan(c),0,CastMode.Stand),
        ["book:Ketta"]=((v,c)=>v.TwoMoonGate(c),0,CastMode.Stand),
        ["book:Ondine"]=((v,c)=>v.TwoMoonRabbit(c),0,CastMode.Stand),
        ["book:Tulla"]=((v,c)=>v.TwoStarPegasus(c),0,CastMode.Stand),
        ["book:Selene"]=((v,c)=>v.TwoDreamCatcher(c),0,CastMode.Stand),
        ["book:Noctua"]=((v,c)=>v.TwoNightChandelier(c),0,CastMode.Stand),
        // Reef Myrmidon
        ["kind:90:0"]=((v,c)=>v.TwoSawfish(c),.06f,CastMode.Close),
        ["kind:90:1:Rally"]=((v,c)=>v.TwoDolphinHoops(c),0,CastMode.Stand),
        ["kind:90:1:Riposte"]=((v,c)=>v.TwoBarracudaWatch(c),0,CastMode.Stand),
        ["kind:90:1:Bash"]=((v,c)=>v.TwoMantisShrimp(c),.12f,CastMode.Close),
        ["book:Narzesh"]=((v,c)=>v.TwoFurnaceLobster(c),.13f,CastMode.Close),
        ["book:Vashrek"]=((v,c)=>v.TwoDrownedKing(c),0,CastMode.Stand),
        ["book:Ssarun"]=((v,c)=>v.TwoReefStar(c),.11f,CastMode.Close),
        ["book:Thassar"]=((v,c)=>v.TwoWhaleBreath(c),0,CastMode.Stand),
        ["book:Krazeth"]=((v,c)=>v.TwoLureJaws(c),.17f,CastMode.Close),
        // Sea Serpent
        ["kind:89:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoLionfish),.06f,CastMode.Stand),
        ["kind:89:1:Dazzle"]=((v,c)=>v.TwoLanternSquid(c),.05f,CastMode.Stand),
        ["kind:89:1:Gust"]=((v,c)=>v.TwoSkyManta(c),.07f,CastMode.Stand),
        ["kind:89:1:Drain"]=((v,c)=>v.TwoSeaLily(c),.07f,CastMode.Stand),
        ["kind:89:1:Volley"]=((v,c)=>v.TwoMarlinShoals(c),.06f,CastMode.Stand),
        ["book:Thalos"]=((v,c)=>v.TwoIceGorgon(c),.13f,CastMode.Stand),
        ["book:Nymor"]=((v,c)=>v.TwoHammerhead(c),.19f,CastMode.Stand),
        ["book:Rassik"]=((v,c)=>v.TwoOarfish(c),.13f,CastMode.Stand),
        ["book:Illyra"]=((v,c)=>v.TwoPaintedAmphora(c),.04f,CastMode.Stand),
        ["book:Ulmar"]=((v,c)=>v.TwoBlackNarwhal(c),.15f,CastMode.Stand),
        // Chimaera
        ["catalog:Chimaera:1:Forked Tongue"]=((v,c)=>TwoEarly(c,1.05f,v.TwoChameleon),.06f,CastMode.Stand),
        ["catalog:Chimaera:2:Hissing Frost"]=((v,c)=>v.TwoFrostSkaters(c),.05f,CastMode.Stand),
        ["catalog:Chimaera:2:Scalding Venom"]=((v,c)=>v.TwoSnapdragon(c),.07f,CastMode.Stand),
        ["book:Zephra"]=((v,c)=>v.TwoJadeCrocodiles(c),.15f,CastMode.Stand),
        ["book:Auril"]=((v,c)=>v.TwoGriffin(c),.15f,CastMode.Stand),
        ["book:Nyxar"]=((v,c)=>v.TwoMountainJaws(c),.17f,CastMode.Stand),
        // Corsair
        ["kind:95:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoPowderMonkey),.05f,CastMode.Stand),
        ["kind:95:1:Volley"]=((v,c)=>v.TwoEmberGrapes(c),.06f,CastMode.Stand),
        ["kind:95:1:Pounce"]=((v,c)=>v.TwoAlbatross(c),.11f,CastMode.Stand),
        ["kind:95:1:Strip"]=((v,c)=>v.TwoDrownedChest(c),.09f,CastMode.Stand),
        ["kind:95:1:Quicken"]=((v,c)=>v.TwoGhostHelm(c),0f,CastMode.Stand),
        ["kind:95"]=((v,c)=>v.TwoBroadside(c),.13f,CastMode.Stand),
        ["book:Tobias"]=((v,c)=>v.TwoShipInBottle(c),.13f,CastMode.Stand),
        ["book:Quinn"]=((v,c)=>v.TwoConchCall(c),.15f,CastMode.Stand),
        ["book:Ambrose"]=((v,c)=>v.TwoLivingMap(c),.15f,CastMode.Stand),
        ["book:Crowe"]=((v,c)=>v.TwoJollyRoger(c),0f,CastMode.Stand),
        // Faerie Dragon
        ["catalog:Faerie Dragon:1:Glimmer Dart"]=((v,c)=>TwoEarly(c,1.05f,v.TwoPrismBird),.05f,CastMode.Stand),
        ["catalog:Faerie Dragon:2:Dust Veil"]=((v,c)=>v.TwoDustHog(c),0f,CastMode.Stand),
        ["catalog:Faerie Dragon:2:Scatterwing"]=((v,c)=>v.TwoDustwing(c),0f,CastMode.Stand),
        ["book:Fira"]=((v,c)=>v.TwoJackBox(c),.15f,CastMode.Stand),
        ["book:Lumei"]=((v,c)=>v.TwoJanusMask(c),0f,CastMode.Stand),
        ["book:Sylphi"]=((v,c)=>v.TwoDarner(c),0f,CastMode.Stand),
        ["book:Pimsy"]=((v,c)=>v.TwoLadybirds(c),0f,CastMode.Stand),
        ["book:Vexi"]=((v,c)=>v.TwoPuppeteer(c),.15f,CastMode.Stand),
        ["kind:97:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoMoonLynx),.06f,CastMode.Stand),
        ["kind:97:1:Volley"]=((v,c)=>v.TwoRootBallista(c),.07f,CastMode.Stand),
        ["kind:97:1:Rally"]=((v,c)=>v.TwoDawnStag(c),0f,CastMode.Stand),
        ["kind:97:1:Embolden"]=((v,c)=>v.TwoStarSpyglass(c),0f,CastMode.Stand),
        ["kind:97:1:Mark"]=((v,c)=>v.TwoNineTails(c),.07f,CastMode.Stand),
        ["book:Dathen"]=((v,c)=>v.TwoNoonArrows(c),.15f,CastMode.Stand),
        ["book:Caelis"]=((v,c)=>v.TwoHuntBox(c),0f,CastMode.Stand),
        ["book:Talior"]=((v,c)=>v.TwoWindRose(c),0f,CastMode.Stand),
        ["book:Arannis"]=((v,c)=>v.TwoMoonHuntress(c),.15f,CastMode.Stand),
        ["book:Voren"]=((v,c)=>v.TwoPaintedScreen(c),.13f,CastMode.Stand),
        ["catalog:Felhunter:1:Spell Fang"]=((v,c)=>TwoEarly(c,1.05f,v.TwoRuneMoray),.07f,CastMode.Stand),
        ["catalog:Felhunter:2:Tear Ward"]=((v,c)=>v.TwoNutcracker(c),.11f,CastMode.Stand),
        ["catalog:Felhunter:2:Drain Thread"]=((v,c)=>v.TwoTimeSpinner(c),.08f,CastMode.Stand),
        ["book:Raksh"]=((v,c)=>v.TwoCerberus(c),.13f,CastMode.Stand),
        ["book:Ulro"]=((v,c)=>v.TwoCometAnteater(c),.11f,CastMode.Stand),
        ["book:Threk"]=((v,c)=>v.TwoHoundPillory(c),.15f,CastMode.Stand),
        ["book:Esha"]=((v,c)=>v.TwoDreamTapir(c),0f,CastMode.Stand),
        ["book:Vrak"]=((v,c)=>v.TwoTwinSnake(c),.12f,CastMode.Stand),
        ["catalog:Goblin Shredder:1:Sawtooth"]=((v,c)=>TwoEarly(c,1.05f,v.TwoEmberBeaver),.08f,CastMode.Stand),
        ["book:Sprock"]=((v,c)=>v.TwoMoltenSaw(c),.14f,CastMode.Stand),
        ["book:Tink"]=((v,c)=>v.TwoGhostTrain(c),.17f,CastMode.Stand),
        ["book:Rivet"]=((v,c)=>v.TwoRivetToad(c),.11f,CastMode.Stand),
        ["book:Brass"]=((v,c)=>v.TwoFurnaceArmadillo(c),.13f,CastMode.Stand),
        ["book:Crank"]=((v,c)=>v.TwoCrankRhino(c),.17f,CastMode.Stand),
        // Spellbinder: things that are shut, stopped or written down.
        ["kind:98:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoMossSloth),.09f,CastMode.Stand),
        ["kind:98:1:Nova"]=((v,c)=>v.TwoIceCarousel(c),.13f,CastMode.Stand),
        ["kind:98:1:Hush"]=((v,c)=>v.TwoBlackGramophone(c),.11f,CastMode.Stand),
        ["kind:98:1:Strip"]=((v,c)=>v.TwoSpellFisher(c),.13f,CastMode.Stand),
        ["book:Lyssara"]=((v,c)=>v.TwoRuneTypewriter(c),.15f,CastMode.Stand),
        ["book:Miriel"]=((v,c)=>v.TwoWanderingBerg(c),.17f,CastMode.Stand),
        ["book:Elysse"]=((v,c)=>v.TwoFrostMetronome(c),.15f,CastMode.Stand),
        ["book:Aveline"]=((v,c)=>v.TwoHungryPostbox(c),.07f,CastMode.Stand),
        ["book:Yvaine"]=((v,c)=>v.TwoAuroraYeti(c),.17f,CastMode.Stand),
        // Spellbreaker: what lives behind the shield.
        ["kind:99:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoVeinWoodpecker),.09f,CastMode.Stand),
        ["kind:99:1:Rally"]=((v,c)=>v.TwoWarUnicorn(c),0f,CastMode.Stand),
        ["kind:99:1:Drain"]=((v,c)=>v.TwoNectarBird(c),.11f,CastMode.Stand),
        ["kind:99:1:Mirror"]=((v,c)=>v.TwoHundredMirrors(c),0f,CastMode.Stand),
        ["kind:99:1:Bash"]=((v,c)=>v.TwoAmberMammoth(c),.17f,CastMode.Stand),
        ["book:Daeron"]=((v,c)=>v.TwoShieldTestudo(c),0f,CastMode.Stand),
        ["book:Ithalas"]=((v,c)=>v.TwoManaPiranhas(c),.17f,CastMode.Stand),
        ["book:Vaelor"]=((v,c)=>v.TwoSecretaryBird(c),.13f,CastMode.Stand),
        ["book:Calion"]=((v,c)=>v.TwoMirrorCaryatid(c),0f,CastMode.Stand),
        ["book:Serath"]=((v,c)=>v.TwoScythedChariot(c),.15f,CastMode.Stand),
        // Sun Priest: the household of the sun.
        ["kind:96:0"]=((v,c)=>TwoEarly(c,1.05f,v.TwoSlowSunfish),.07f,CastMode.Stand),
        ["kind:96:1:Mend"]=((v,c)=>v.TwoThreeSpoutPot(c),0f,CastMode.Stand),
        ["kind:96:1:Purify"]=((v,c)=>v.TwoLionBath(c),0f,CastMode.Stand),
        ["kind:96:2:Sanctum"]=((v,c)=>v.TwoNestingSaint(c),0f,CastMode.Stand),
        ["book:Elaria"]=((v,c)=>v.TwoSixWingedSeraph(c),0f,CastMode.Stand),
        ["book:Solenne"]=((v,c)=>v.TwoDawnStork(c),0f,CastMode.Stand),
        ["kind:96:2:Haven"]=((v,c)=>v.TwoEclipseHouse(c),0f,CastMode.Stand),
        // Anubisath Sentinel: what the tomb was painted with.
        ["catalog:Anubisath Sentinel:1:Obsidian Fist"]=((v,c)=>TwoEarly(c,1.05f,v.TwoWritingIbis),.09f,CastMode.Stand),
        ["catalog:Anubisath Sentinel:2:Stone Command"]=((v,c)=>v.TwoDawnBaboon(c),.13f,CastMode.Stand),
        ["catalog:Anubisath Sentinel:2:Gate Watch"]=((v,c)=>v.TwoHippoMother(c),0f,CastMode.Stand),
        ["book:Khepra"]=((v,c)=>v.TwoCanopicHeir(c),0f,CastMode.Stand),
        ["book:Sobek"]=((v,c)=>v.TwoKindMummy(c),0f,CastMode.Stand),
        ["book:Karun"]=((v,c)=>v.TwoYearCamel(c),.13f,CastMode.Stand),
        ["book:Rahel"]=((v,c)=>v.TwoHeartEater(c),.15f,CastMode.Stand),
        ["book:Setek"]=((v,c)=>v.TwoPapyrusHush(c),.13f,CastMode.Stand),
        // Forsaken Apothecary: the stock is alive.
        ["catalog:Forsaken Apothecary:1:Scalpel"]=((v,c)=>TwoEarly(c,1.05f,v.TwoMothSyringe),.05f,CastMode.Stand),
        ["catalog:Forsaken Apothecary:2:Quick Dose"]=((v,c)=>v.TwoLampIsopods(c),0f,CastMode.Stand),
        ["catalog:Forsaken Apothecary:2:Antidote"]=((v,c)=>v.TwoWashRaccoon(c),0f,CastMode.Stand),
        ["book:Corbitt"]=((v,c)=>v.TwoToxinArcher(c),0f,CastMode.Stand),
        ["book:Doss"]=((v,c)=>v.TwoSutureWorm(c),0f,CastMode.Stand),
        ["book:Fennick"]=((v,c)=>v.TwoAuroraSkunk(c),0f,CastMode.Stand),
        ["book:Mirel"]=((v,c)=>v.TwoFoamBeluga(c),0f,CastMode.Stand),
        ["book:Grigg"]=((v,c)=>v.TwoHoneyAnt(c),0f,CastMode.Stand),
        // Human Paladin: what stands in a cathedral at night.
        ["catalog:Human Paladin:1:Hammerfall"]=((v,c)=>TwoEarly(c,1.05f,v.TwoCandleKnight),.09f,CastMode.Stand),
        ["catalog:Human Paladin:2:Vow of Iron"]=((v,c)=>v.TwoIronPeacock(c),0f,CastMode.Stand),
        ["catalog:Human Paladin:2:Shelter"]=((v,c)=>v.TwoChapelHound(c),0f,CastMode.Stand),
        ["book:Alden"]=((v,c)=>v.TwoForgeCock(c),0f,CastMode.Stand),
        ["book:Mera"]=((v,c)=>v.TwoGoldSeamJar(c),0f,CastMode.Stand),
        ["book:Garth"]=((v,c)=>v.TwoSwiftGazelle(c),0f,CastMode.Stand),
        ["book:Corvin"]=((v,c)=>v.TwoPrayerDove(c),0f,CastMode.Stand),
        ["book:Rowan"]=((v,c)=>v.TwoOathThrone(c),0f,CastMode.Stand),
        // Night Elf Druid: what was in the wood already.
        ["catalog:Night Elf Druid:1:Briar Thorn"]=((v,c)=>TwoEarly(c,1.05f,v.TwoBriarPorcupine),.07f,CastMode.Stand),
        ["catalog:Night Elf Druid:2:Windseed"]=((v,c)=>v.TwoThistleHeron(c),0f,CastMode.Stand),
        ["catalog:Night Elf Druid:2:Rainseed"]=((v,c)=>v.TwoRainOtter(c),0f,CastMode.Stand),
        ["book:Anara"]=((v,c)=>v.TwoSeedPanda(c),0f,CastMode.Stand),
        ["book:Rynel"]=((v,c)=>v.TwoRunningBean(c),0f,CastMode.Stand),
        ["book:Eluneir"]=((v,c)=>v.TwoBirchMoose(c),0f,CastMode.Stand),
        ["book:Myren"]=((v,c)=>v.TwoCuckooTree(c),0f,CastMode.Stand),
        // Night Elf Sentinel: whatever hunts by moonlight and finds its way home.
        ["catalog:Night Elf Sentinel:1:Moon Glaive"]=((v,c)=>TwoEarly(c,1.05f,v.TwoMoonCheetah),.09f,CastMode.Stand),
        ["catalog:Night Elf Sentinel:2:Pinion"]=((v,c)=>v.TwoStormHippogriff(c),.11f,CastMode.Stand),
        ["catalog:Night Elf Sentinel:2:Silver Path"]=((v,c)=>v.TwoSilverErmines(c),.07f,CastMode.Stand),
        ["book:Shara"]=((v,c)=>v.TwoSunriseWheel(c),.11f,CastMode.Stand),
        ["book:Merith"]=((v,c)=>v.TwoMoonSeal(c),.09f,CastMode.Stand),
        ["book:Tyrali"]=((v,c)=>v.TwoSilverSnail(c),.07f,CastMode.Stand),
        ["book:Orae"]=((v,c)=>v.TwoMirrorFencer(c),.09f,CastMode.Stand),
        ["book:Selis"]=((v,c)=>v.TwoWaningFan(c),.09f,CastMode.Stand),
        // Obsidian Destroyer: what the dark kept, and what it kept it for.
        ["catalog:Obsidian Destroyer:1:Glass Shard"]=((v,c)=>TwoEarly(c,1.05f,v.TwoGlassTrilobite),.11f,CastMode.Stand),
        ["catalog:Obsidian Destroyer:2:Void Siphon"]=((v,c)=>v.TwoVoidLamprey(c),.11f,CastMode.Stand),
        ["catalog:Obsidian Destroyer:2:Ebon Shell"]=((v,c)=>v.TwoLacquerPangolin(c),0f,CastMode.Stand),
        ["book:Atrax"]=((v,c)=>v.TwoNullAtlas(c),.11f,CastMode.Stand),
        ["book:Kalar"]=((v,c)=>v.TwoBasaltManticore(c),.13f,CastMode.Stand),
        ["book:Osira"]=((v,c)=>v.TwoStonePomegranate(c),0f,CastMode.Stand),
        ["book:Nefri"]=((v,c)=>v.TwoSmokeGenie(c),0f,CastMode.Stand),
        ["book:Mekhet"]=((v,c)=>v.TwoTideVampire(c),.09f,CastMode.Stand),
        // Orc Warlock: borrowed things, and one imp who does the errands.
        ["catalog:Orc Warlock:1:Ash Bolt"]=((v,c)=>TwoEarly(c,1.05f,v.TwoAshSalamander),.09f,CastMode.Stand),
        ["catalog:Orc Warlock:2:Dark Bargain"]=((v,c)=>v.TwoDebtLedger(c),.11f,CastMode.Stand),
        ["catalog:Orc Warlock:2:Wither"]=((v,c)=>v.TwoGloryHand(c),.09f,CastMode.Stand),
        ["book:Graz"]=((v,c)=>v.TwoLeashBreaker(c),.13f,CastMode.Stand),
        ["book:Kroth"]=((v,c)=>v.TwoCurseBarrow(c),.11f,CastMode.Stand),
        ["book:Brokan"]=((v,c)=>v.TwoSoulPress(c),.13f,CastMode.Stand),
        ["book:Thura"]=((v,c)=>v.TwoPactDart(c),0f,CastMode.Stand),
        ["book:Nazek"]=((v,c)=>v.TwoBoilingKettle(c),.11f,CastMode.Stand),
    };
    // A ranged basic lands at .72 s. A cast drawn round a later hit is played on a clock whose hit is the real one, so the
    // picture, the wound and the swing meet at the same moment at every speed.
    static float TwoEarly(Casting c,float drawn,Func<Casting,float> build)
    {
        float k=c.K,hit=c.Contact,length=c.Length;c.K=k*hit/drawn;c.Contact=drawn;c.Length=length*drawn/hit;
        float act=build(c);c.K=k;c.Contact=hit;c.Length=length;return act;
    }
    // How a caster of mine runs in: leaves home, arrives, starts its swing, gap to the foe, how long it stays after the hit,
    // how long the way home takes and how high it flies. Seconds at 1x. Without a row the shared run applies, and that run
    // is squeezed to nothing on bodies whose swing clip is longer than the wind-up.
    readonly record struct TwoRun(float Go,float There,float Swing,float Gap,float Stay,float Back,float Lift=0);
    static readonly Dictionary<string,TwoRun> TwoRuns=new(){
        ["kind:85:0"]=new(.02f,.61f,.53f,1.31f,.23f,.51f,1.27f),
        ["kind:90:0"]=new(.02f,.47f,.43f,1.63f,.34f,.41f),
        ["kind:90:1:Bash"]=new(.11f,.69f,.63f,1.57f,.34f,.43f),
        ["book:Narzesh"]=new(.31f,.93f,.87f,2.17f,.57f,.47f),
        ["book:Ssarun"]=new(.57f,1.13f,.83f,1.41f,.31f,.53f),
        ["book:Krazeth"]=new(.33f,.93f,.87f,2.31f,.41f,.47f),
    };
    // Passives whose rule can fail to trigger. The tour films them once with no cast at all.
    public static readonly HashSet<string> TwoSilent=["book:Kelrun","book:Esha","book:Scythe","book:Kizzi","book:Dredge","book:Tidespire","book:Honey","book:Azzi","book:Yl'qar","book:Selene","book:Ssarun","book:Ulmar","book:Ambrose","book:Fira","book:Sylphi","book:Voren","book:Vaelor","book:Khepra","book:Rahel"];
    // Who is hurt before a cast begins, as a share of full health. The off film withholds it.
    static readonly Dictionary<string,(int Ally,float Share)> TwoWounds=new(){
        ["book:Anara"]=(1,.37f),
        ["book:Myren"]=(1,.23f),
        ["book:Corvin"]=(1,.23f),
        ["book:Amon"]=(0,.3f),
        ["book:Yl'qar"]=(1,.31f),
        ["book:Selene"]=(1,.21f),
        ["book:Tobias"]=(0,.43f),
        ["kind:96:2:Haven"]=(1,.05f),
        ["book:Rahel"]=(0,.37f),
    };
    // Casts whose rule asks for a fallen ally. The off film has nobody fallen.
    public static readonly HashSet<string> TwoMourns=["book:Noctua"];
    // Their "single" film has one foe on the lawn, because the rule itself changes when nobody stands beside the victim.
    public static readonly HashSet<string> TwoLoneFoe=["book:Rassik","book:Auril","book:Nyxar","book:Rahel"];
    // Their "off" film leaves the caster without friends, because the rule then pays the caster instead.
    public static readonly HashSet<string> TwoNoFriends=["book:Quinn"];
    // Their "single" film leaves the caster alone, and a rule for somebody else then falls to the caster.
    public static readonly HashSet<string> TwoAlone=["book:Calion","catalog:Anubisath Sentinel:2:Gate Watch","catalog:Human Paladin:2:Shelter"];
    // Their rule counts a friend who has just fallen. One lies on the lawn in every film but the "off" one.
    public static readonly HashSet<string> TwoLost=["book:Khepra","book:Karun","book:Rahel","book:Setek"];
    public int TwoFallenFriend=int.MinValue;
    public static bool TwoOwns(string key)=>TwoRoutes.ContainsKey(key.Replace("retained:",""));
    public void TwoStage(string key,Battle fight,Fighter caster,int[] marks,string condition,bool awake)
    {
        key=key.Replace("retained:","");TwoFallenFriend=TwoLost.Contains(key)&&condition!="off"?fight.Fighters.First(f=>!f.Enemy&&!f.Alive).Id:int.MinValue;
        var team=fight.Fighters.Where(f=>f.Alive&&!f.Enemy).ToArray();var foes=fight.Fighters.Where(f=>f.Alive&&f.Enemy).ToArray();
        if(TwoWounds.TryGetValue(key,out var w)&&condition!="off"){
            var hurt=team.Where(f=>f.Id!=caster.Id).ElementAt(w.Ally);hurt.Hp=Math.Max(1,(int)(hurt.Max*w.Share));
        }
        TwoStudy=new(condition,awake,team.Select(f=>f.Id).ToArray(),foes.Select(f=>f.Id).ToArray(),marks[0],
            team.Where(f=>f.Hp*2<f.Max).Select(f=>f.Id).ToArray());
    }
}
