using Godot;
using War;
using static ScrollsAndSlots.Sculpt;
namespace ScrollsAndSlots;
public partial class Valley
{

    // The sheets choose every pairing, path, part count and finish. These are
    // modeling tools in a camera-facing workshop frame, Z up. No hash seeds.
    static Valley(){InstallScores();PhoenixStudies();TempestStudies();ThreeWorks();InstallMatter();ThreeEdging();InstallKindled();InstallHallowed();TwoRoads();ThreeRoads();InstallRoads();TwoFaceFoes();}
    static void Retain(string key,int kind,School school,int slot,string title,string caption,int flags,int limit)
    {
        var previous=Sculptors[key];
        if(key=="kind:30:0")previous=previous with{Build=(v,c)=>v.LampWing(c)};
        if(key=="rule:Mend")previous=previous with{Build=(v,c)=>v.PondRose(c)};
        if(key=="kind:30:1:Prolong")previous=previous with{Build=(v,c)=>v.PineBud(c)};
        if(key=="kind:30:1:Purify")previous=previous with{Build=(v,c)=>v.LeafCup(c)};
        if(key=="kind:47:0")previous=previous with{Build=(v,c)=>v.TwoAntlerSnare(c)};
        if(key=="kind:47:1:Mend")previous=previous with{Build=(v,c)=>v.TwoBudMend(c)};
        if(key=="kind:47:1:Pulse")previous=previous with{Build=(v,c)=>v.TwoLentLeaves(c)};
        if(key=="kind:47:2:Haven")previous=previous with{Build=(v,c)=>v.TwoDreamMoth(c)};
        if(TwoRoutes.TryGetValue(key,out var twoRoute))previous=previous with{Build=twoRoute.Build,Weight=twoRoute.Weight,Mode=twoRoute.Mode};
        if(key=="kind:29:0")previous=previous with{Build=(v,c)=>v.WakeBite(c)};
        if(key=="kind:29:1:Pounce")previous=previous with{Build=(v,c)=>v.PadClap(c)};
        if(key=="kind:29:1:Rip")previous=previous with{Build=(v,c)=>v.JadeTrap(c)};
        if(key=="kind:29:1:Drain")previous=previous with{Build=(v,c)=>v.ReedFloat(c)};
        if(key=="kind:28:0")previous=previous with{Build=(v,c)=>v.ReedPoint(c)};
        if(key=="kind:28:1:Rally")previous=previous with{Build=(v,c)=>v.ManePole(c)};
        if(key=="kind:28:1:Volley")previous=previous with{Build=(v,c)=>v.GrassRain(c)};
        if(key=="kind:28:1:Quicken")previous=previous with{Build=(v,c)=>v.SpurClock(c)};
        if(key=="kind:28:2:WarSong")previous=previous with{Build=(v,c)=>v.BendHorn(c)};
        if(key=="kind:27:0")previous=previous with{Build=(v,c)=>v.KiteTear(c)};
        if(key=="kind:27:1:Gust")previous=previous with{Build=(v,c)=>v.KiteSail(c)};
        if(key=="kind:27:1:Drain")previous=previous with{Build=(v,c)=>v.KiteFork(c)};
        if(key=="kind:25:0")previous=previous with{Build=(v,c)=>v.PearlShears(c)};
        if(key=="kind:25:1:Guard")previous=previous with{Build=(v,c)=>v.PearlShelter(c)};
        if(key=="kind:25:1:Bash")previous=previous with{Build=(v,c)=>v.HeavyPincer(c)};
        if(key=="kind:24:0")previous=previous with{Build=(v,c)=>v.StudCrash(c)};
        if(key=="kind:24:1:Pounce")previous=previous with{Build=(v,c)=>v.IronPendulum(c)};
        if(key=="kind:24:1:Rip")previous=previous with{Build=(v,c)=>v.HideScars(c)};
        if(key=="kind:21:0")previous=previous with{Build=(v,c)=>v.RidgeRush(c)};
        if(key=="kind:21:1:Gust")previous=previous with{Build=(v,c)=>v.FeatherWind(c)};
        if(key=="kind:21:1:Rip")previous=previous with{Build=(v,c)=>v.GougingTip(c)};
        if(key=="kind:21:1:Volley")previous=previous with{Build=(v,c)=>v.FirePrism(c)};
        if(key=="basic:Hex")previous=previous with{Build=(v,c)=>v.BoneFetish(c)};
        if(key=="rule:Plague")previous=previous with{Build=(v,c)=>v.StewingPot(c)};
        if(key=="kind:2:1:Blight")previous=previous with{Build=(v,c)=>v.BubbleFish(c)};
        if(key=="kind:2:1:Strip")previous=previous with{Build=(v,c)=>v.AxeOfTeeth(c)};
        if(key=="kind:2:1:Brand")previous=previous with{Build=(v,c)=>v.StrawPin(c)};
        if(key=="kind:2")previous=previous with{Build=(v,c)=>v.NoonMask(c),Weight=0};
        if(key=="kind:2:2:DrainLife")previous=previous with{Build=(v,c)=>v.RedBasin(c)};
        if(key=="kind:2:2:Snare")previous=previous with{Build=(v,c)=>v.FenceOfBone(c)};
        if(key=="kind:20:0")previous=previous with{Build=(v,c)=>v.RamAugur(c)};
        if(key=="kind:20:1:Blight")previous=previous with{Build=(v,c)=>v.RoseCanker(c)};
        if(key=="kind:20:1:Strip")previous=previous with{Build=(v,c)=>v.RiverCord(c)};
        if(key=="kind:20:1:Drain")previous=previous with{Build=(v,c)=>v.RindCup(c)};
        if(key=="kind:20:1:Hush")previous=previous with{Build=(v,c)=>v.BitterPipes(c)};
        if(key=="kind:20:2:Snare")previous=previous with{Build=(v,c)=>v.HedgeGate(c)};
        if(key=="kind:26:0")previous=previous with{Build=(v,c)=>v.VenomLook(c)};
        if(key=="kind:26:1:Dazzle")previous=previous with{Build=(v,c)=>v.MarbleBlind(c)};
        if(key=="kind:26:1:Strip")previous=previous with{Build=(v,c)=>v.QuarryShot(c)};
        if(key=="kind:26:1:Plague")previous=previous with{Build=(v,c)=>v.TileBile(c)};
        if(key=="kind:26:1:Web")previous=previous with{Build=(v,c)=>v.GraniteSleep(c)};
        if(key=="kind:26")previous=previous with{Build=(v,c)=>v.StonyLikeness(c)};
        if(key=="kind:17:0")previous=previous with{Build=(v,c)=>v.PinkPearl(c)};
        if(key=="kind:17:1:Embolden")previous=previous with{Build=(v,c)=>v.AnthemShell(c)};
        if(key=="kind:17:1:Mend")previous=previous with{Build=(v,c)=>v.KelpWound(c)};
        if(key=="kind:17:1:Purify")previous=previous with{Build=(v,c)=>v.GlassChoir(c)};
        if(key=="kind:17:1:Pulse")previous=previous with{Build=(v,c)=>v.SurfVoices(c)};
        if(key=="kind:10:0")previous=previous with{Build=(v,c)=>v.SparkFork(c)};
        if(key=="kind:10:1:Drain")previous=previous with{Build=(v,c)=>v.CloudTalon(c)};
        if(key=="kind:10:1:Dazzle")previous=previous with{Build=(v,c)=>v.CrackedCry(c)};
        if(key=="kind:10:1:Volley")previous=previous with{Build=(v,c)=>v.DoubleComb(c)};
        if(key=="kind:10:1:Gust")previous=previous with{Build=(v,c)=>v.SleetLine(c)};
        if(key=="kind:8:0")previous=previous with{Build=(v,c)=>v.PitchBead(c)};
        if(key=="rule:Web")previous=previous with{Build=(v,c)=>v.DrowseWeb(c)};
        if(key=="kind:8:1:Plague")previous=previous with{Build=(v,c)=>v.HatchFog(c)};
        if(key=="kind:8:1:Dazzle")previous=previous with{Build=(v,c)=>v.VeilShot(c)};
        if(key=="kind:8:1:Drain")previous=previous with{Build=(v,c)=>v.BeadReel(c)};
        if(key=="kind:7:0")previous=previous with{Build=(v,c)=>v.HoneyRend(c)};
        if(key=="kind:7:1:Guard")previous=previous with{Build=(v,c)=>v.BerryGuard(c)};
        if(key=="kind:7:1:Roar")previous=previous with{Build=(v,c)=>v.RoaringPads(c)};
        if(key=="kind:7:1:Bash")previous=previous with{Build=(v,c)=>v.BlackSlate(c)};
        if(key=="kind:7")previous=previous with{Build=(v,c)=>v.SplitTrunk(c)};
        if(key=="kind:6:0")previous=previous with{Build=(v,c)=>v.SpittingFish(c)};
        if(key=="kind:6:1:Quicken")previous=previous with{Build=(v,c)=>v.RingShoal(c)};
        if(key=="kind:6:1:Mend")previous=previous with{Build=(v,c)=>v.FinsCup(c)};
        if(key=="kind:6:1:Pulse")previous=previous with{Build=(v,c)=>v.ReefBreaker(c)};
        if(key=="kind:6:1:Purify")previous=previous with{Build=(v,c)=>v.GoldSponge(c)};
        if(key=="kind:6")previous=previous with{Build=(v,c)=>v.ForkedConch(c)};
        if(key=="kind:13:0")previous=previous with{Build=(v,c)=>v.RacingCork(c)};
        if(key=="kind:13:1:Purify")previous=previous with{Build=(v,c)=>v.Sunbreak(c)};
        if(key=="kind:13:1:Quicken")previous=previous with{Build=(v,c)=>v.QuillRush(c)};
        if(key=="kind:13:1:Pulse")previous=previous with{Build=(v,c)=>v.CrossingWind(c)};
        if(key=="kind:13:1:Mend")previous=previous with{Build=(v,c)=>v.LeafHelix(c)};
        if(key=="kind:13:2:Haven")previous=previous with{Build=(v,c)=>v.StillEye(c)};
        if(key=="kind:5:0")previous=previous with{Build=(v,c)=>v.WedgeDriver(c)};
        if(key=="kind:5:1:Dig")previous=previous with{Build=(v,c)=>v.TunnelCall(c)};
        if(key=="kind:5:1:Bash")previous=previous with{Build=(v,c)=>v.TippingSkip(c)};
        if(key=="kind:5:1:Shield")previous=previous with{Build=(v,c)=>v.WickCage(c)};
        if(key=="kind:22:0")previous=previous with{Build=(v,c)=>v.HiltFan(c)};
        if(key=="kind:22:1:Strip")previous=previous with{Build=(v,c)=>v.CopperHook(c)};
        if(key=="kind:22:1:Pounce")previous=previous with{Build=(v,c)=>v.SackShot(c)};
        if(key=="kind:22:1:Rip")previous=previous with{Build=(v,c)=>v.BottleKnives(c)};
        if(key=="kind:59:0")previous=previous with{Build=(v,c)=>v.DrillGrind(c)};
        if(key=="kind:59:1:Blight")previous=previous with{Build=(v,c)=>v.FallenRot(c)};
        if(key=="kind:59:1:Drain")previous=previous with{Build=(v,c)=>v.StolenLeaf(c)};
        if(key=="kind:59:2:TimeBomb")previous=previous with{Build=(v,c)=>v.ArmedBelly(c),Weight=0};
        if(key=="kind:63:0")previous=previous with{Build=(v,c)=>v.RoostNeedles(c)};
        if(key=="kind:63:1:Drain")previous=previous with{Build=(v,c)=>v.StolenBeats(c)};
        if(key=="kind:63:1:Gust")previous=previous with{Build=(v,c)=>v.SonicClap(c)};
        if(key=="kind:63:1:Plague")previous=previous with{Build=(v,c)=>v.BlisterWax(c)};
        if(key=="kind:62:0")previous=previous with{Build=(v,c)=>v.GroveQuill(c)};
        if(key=="kind:62:1:Mend")previous=previous with{Build=(v,c)=>v.FeatherNest(c)};
        if(key=="kind:62:1:Pulse")previous=previous with{Build=(v,c)=>v.WingPass(c)};
        if(key=="kind:62:1:Embolden")previous=previous with{Build=(v,c)=>v.CrestCall(c)};
        if(key=="kind:62")previous=previous with{Build=(v,c)=>v.PlumeWeave(c)};
        if(key=="kind:62:2:Haven")previous=previous with{Build=(v,c)=>v.WingVault(c)};
        if(key=="kind:62:2:Revive")previous=previous with{Build=(v,c)=>v.GildedReturn(c)};
        if(key=="basic:Fang")previous=previous with{Build=(v,c)=>v.QuickCanines(c)};
        if(key=="kind:4:1:Rip")previous=previous with{Build=(v,c)=>v.RivetThroat(c)};
        if(key=="kind:4:1:Howl")previous=previous with{Build=(v,c)=>v.HowlingMoon(c)};
        if(key=="kind:4:1:Mark")previous=previous with{Build=(v,c)=>v.RiseCairn(c)};
        if(key=="kind:4:2:Ambush")previous=previous with{Build=(v,c)=>v.FromDrifts(c)};
        if(key=="kind:4")previous=previous with{Build=(v,c)=>v.LowRunner(c)};
        if(key=="kind:4:2:DrainLife")previous=previous with{Build=(v,c)=>v.SharedFeast(c)};
        if(key=="kind:12:0")previous=previous with{Build=(v,c)=>v.ShackleRend(c)};
        if(key=="kind:12:1:Howl")previous=previous with{Build=(v,c)=>v.SatinHowl(c)};
        if(key=="kind:12:1:Rip")previous=previous with{Build=(v,c)=>v.ToothRavage(c)};
        if(key=="kind:12:1:Drain")previous=previous with{Build=(v,c)=>v.FogHunter(c)};
        if(key=="kind:12:2:Ambush")previous=previous with{Build=(v,c)=>v.FarmRush(c)};
        if(key=="kind:12")previous=previous with{Build=(v,c)=>v.HuntPad(c)};
        if(key=="kind:12:2:DrainLife")previous=previous with{Build=(v,c)=>v.MoonDraw(c)};
        if(key=="kind:0:0")previous=previous with{Build=(v,c)=>v.HalfPlate(c)};
        if(key=="rule:Rally")previous=previous with{Build=(v,c)=>v.ProudFlag(c)};
        if(key=="kind:0:1:Bash")previous=previous with{Build=(v,c)=>v.BossStrike(c)};
        if(key=="kind:0:1:Mark")previous=previous with{Build=(v,c)=>v.BlackDare(c)};
        if(key=="kind:0")previous=previous with{Build=(v,c)=>v.GreatDivide(c)};
        if(key=="kind:0:2:Execute")previous=previous with{Build=(v,c)=>v.RoyalFall(c)};
        if(key=="kind:0:2:Bastion")previous=previous with{Build=(v,c)=>v.GuardAdvance(c)};
        if(key=="kind:0:3")previous=previous with{Build=(v,c)=>v.TowerCatch(c)};
        if(key=="kind:49:0")previous=previous with{Build=(v,c)=>v.RakeLimb(c)};
        if(key=="kind:49:1:Guard")previous=previous with{Build=(v,c)=>v.EmeraldCases(c)};
        if(key=="kind:49:1:Aegis")previous=previous with{Build=(v,c)=>v.ScuteRow(c)};
        if(key=="kind:49:1:Mark")previous=previous with{Build=(v,c)=>v.HiveScrape(c)};
        if(key=="kind:55:0")previous=previous with{Build=(v,c)=>v.YokeBreak(c)};
        if(key=="kind:55:1:Roar")previous=previous with{Build=(v,c)=>v.SpiritRun(c)};
        if(key=="kind:55:1:Dig")previous=previous with{Build=(v,c)=>v.PillarNail(c)};
        if(key=="kind:55:1:Quicken")previous=previous with{Build=(v,c)=>v.CallTimber(c)};
        if(key=="kind:50:0")previous=previous with{Build=(v,c)=>v.SpadeHead(c)};
        if(key=="kind:50:1:Bash")previous=previous with{Build=(v,c)=>v.LapisRam(c)};
        if(key=="kind:50:1:Dig")previous=previous with{Build=(v,c)=>v.ReturnBall(c)};
        if(key=="kind:50:1:Strip")previous=previous with{Build=(v,c)=>v.PuffDome(c)};
        if(key=="kind:57:0")previous=previous with{Build=(v,c)=>v.TailTeeth(c)};
        if(key=="kind:57:1:Volley")previous=previous with{Build=(v,c)=>v.BlackQuills(c)};
        if(key=="kind:57:1:Dig")previous=previous with{Build=(v,c)=>v.ClayBow(c)};
        if(key=="kind:57")previous=previous with{Build=(v,c)=>v.ScuteFan(c)};
        if(key=="kind:51:0")previous=previous with{Build=(v,c)=>v.WristClick(c)};
        if(key=="kind:51:1:Rally")previous=previous with{Build=(v,c)=>v.BronzeLeaves(c)};
        if(key=="kind:51:1:Rip")previous=previous with{Build=(v,c)=>v.TwinSickle(c)};
        if(key=="kind:56:0")previous=previous with{Build=(v,c)=>v.SparkGap(c)};
        if(key=="kind:56:1:Brand")previous=previous with{Build=(v,c)=>v.SearingLeader(c)};
        if(key=="kind:56:1:Gust")previous=previous with{Build=(v,c)=>v.FrillBreath(c)};
        if(key=="kind:56:1:Bash")previous=previous with{Build=(v,c)=>v.SkyBone(c)};
        if(key=="kind:56:1:Volley")previous=previous with{Build=(v,c)=>v.SailSnap(c)};
        if(key=="kind:53:0")previous=previous with{Build=(v,c)=>v.ShellPike(c)};
        if(key=="kind:53:1:Rally")previous=previous with{Build=(v,c)=>v.HornPair(c)};
        if(key=="kind:53:1:Aegis")previous=previous with{Build=(v,c)=>v.AmberDoor(c)};
        if(key=="kind:53:1:Bash")previous=previous with{Build=(v,c)=>v.WingSlap(c)};
        if(key=="kind:65:0")previous=previous with{Build=(v,c)=>v.HedgeAxe(c)};
        if(key=="kind:65:1:Rally")previous=previous with{Build=(v,c)=>v.LeafOath(c)};
        if(key=="kind:65:1:Bash")previous=previous with{Build=(v,c)=>v.BriarFist(c)};
        if(key=="kind:65:1:Mirror")previous=previous with{Build=(v,c)=>v.GreenMail(c)};
        if(key=="kind:65:1:Rip")previous=previous with{Build=(v,c)=>v.SapBill(c)};
        if(key=="kind:64:0")previous=previous with{Build=(v,c)=>v.ImpSpark(c)};
        if(key=="kind:64:1:Nova")previous=previous with{Build=(v,c)=>v.ImpNova(c)};
        if(key=="kind:64:1:Brand")previous=previous with{Build=(v,c)=>v.ImpPalm(c)};
        if(key=="kind:64:1:Volley")previous=previous with{Build=(v,c)=>v.ImpFuse(c)};
        if(key=="kind:71:0")previous=previous with{Build=(v,c)=>v.GreySpindle(c)};
        if(key=="kind:71:1:Web")previous=previous with{Build=(v,c)=>v.SilkBed(c)};
        if(key=="kind:71:1:Plague")previous=previous with{Build=(v,c)=>v.SplitJar(c)};
        if(key=="kind:71:1:Strip")previous=previous with{Build=(v,c)=>v.GlassRake(c)};
        if(key=="kind:71:2:TimeBomb")previous=previous with{Build=(v,c)=>v.HangBrood(c),Weight=0};
        if(key=="kind:61:0")previous=previous with{Build=(v,c)=>v.SaltHammer(c)};
        if(key=="kind:61:1:Guard")previous=previous with{Build=(v,c)=>v.CastShell(c)};
        if(key=="kind:61:1:Rip")previous=previous with{Build=(v,c)=>v.UrchinSplit(c)};
        if(key=="kind:67:0")previous=previous with{Build=(v,c)=>v.WireFang(c)};
        if(key=="kind:67:1:Howl")previous=previous with{Build=(v,c)=>v.FeverHowl(c)};
        if(key=="kind:67:1:Plague")previous=previous with{Build=(v,c)=>v.RattleBreath(c)};
        if(key=="kind:67:1:Rip")previous=previous with{Build=(v,c)=>v.RindBite(c)};
        if(key=="kind:69:0")previous=previous with{Build=(v,c)=>v.SpiritSpark(c)};
        if(key=="kind:69:1:Purify")previous=previous with{Build=(v,c)=>v.SpiritRelease(c)};
        if(key=="kind:69:1:Mend")previous=previous with{Build=(v,c)=>v.SpiritMend(c)};
        if(key=="kind:69:1:Pulse")previous=previous with{Build=(v,c)=>v.SpiritSteps(c)};
        if(key=="kind:70:0")previous=previous with{Build=(v,c)=>v.AbattoirChop(c)};
        if(key=="kind:70:1:Dig")previous=previous with{Build=(v,c)=>v.PailDrop(c)};
        if(key=="kind:70:1:Mark")previous=previous with{Build=(v,c)=>v.RailHaunch(c)};
        if(key=="kind:70")previous=previous with{Build=(v,c)=>v.RankRake(c)};
        if(key=="kind:60:0")previous=previous with{Build=(v,c)=>v.RaspWheel(c)};
        if(key=="rule:Dig")previous=previous with{Build=(v,c)=>v.ForkedBurrow(c)};
        if(key=="kind:60:1:Bash")previous=previous with{Build=(v,c)=>v.TusksUp(c)};
        if(key=="kind:60:1:Mark")previous=previous with{Build=(v,c)=>v.BaitLight(c)};
        if(key=="kind:60")previous=previous with{Build=(v,c)=>v.SideBreach(c)};
        if(key=="kind:66:0")previous=previous with{Build=(v,c)=>v.EyeWeave(c)};
        if(key=="kind:66:1:Strip")previous=previous with{Build=(v,c)=>v.PorcelainPull(c)};
        if(key=="kind:66:1:Web")previous=previous with{Build=(v,c)=>v.PleatedSky(c)};
        if(key=="kind:66:1:Hush")previous=previous with{Build=(v,c)=>v.GauzeTide(c)};
        if(key=="kind:68:0")previous=previous with{Build=(v,c)=>v.SeerClaw(c)};
        if(key=="kind:68:1:Drain")previous=previous with{Build=(v,c)=>v.Keyhole(c)};
        if(key=="kind:68:1:Web")previous=previous with{Build=(v,c)=>v.HauntWeb(c)};
        if(key=="kind:81:3"){
            previous=previous with{Build=(v,c)=>v.RootBastion(c),Weight=0};
            limit=99;
        }
        if(key=="kind:81:1:Roar")previous=previous with{Build=(v,c)=>v.ForestCall(c)};
        if(key=="kind:81:1:Bash")previous=previous with{Build=(v,c)=>v.BracketClub(c)};
        if(key=="kind:81:1:Aegis")previous=previous with{Build=(v,c)=>v.UmbrellaBranch(c)};
        if(key=="kind:81:0")previous=previous with{Build=(v,c)=>v.AntlerRake(c)};
        if(key=="kind:81:1:Guard")previous=previous with{Build=(v,c)=>v.YearWheel(c)};
        if(key=="kind:83:0")previous=previous with{Build=(v,c)=>v.BogTalons(c)};
        if(key=="kind:83:1:Bash")previous=previous with{Build=(v,c)=>v.BankHammer(c)};
        if(key=="kind:83:1:Guard")previous=previous with{Build=(v,c)=>v.SedgeRampart(c)};
        if(key=="kind:83:1:Plague")previous=previous with{Build=(v,c)=>v.JellyBloom(c)};
        if(key=="basic:Sunder")previous=previous with{Build=(v,c)=>v.KnuckleFault(c)};
        if(key=="kind:79:1:Dig")previous=previous with{Build=(v,c)=>v.IronFurrow(c)};
        if(key=="kind:79:1:Mark")previous=previous with{Build=(v,c)=>v.QuarryScript(c)};
        if(key=="kind:79:1:Bash")previous=previous with{Build=(v,c)=>v.VitreousMaul(c)};
        if(key=="kind:79")previous=previous with{Build=(v,c)=>v.MantleHeave(c)};
        if(key=="kind:77:0")previous=previous with{Build=(v,c)=>v.Escapement(c)};
        if(key=="kind:77:1:Nova")previous=previous with{Build=(v,c)=>v.ColdStrike(c)};
        if(key=="kind:77:1:Brand")previous=previous with{Build=(v,c)=>v.FireScript(c)};
        if(key=="kind:77:1:Strip")previous=previous with{Build=(v,c)=>v.VellumSeal(c)};
        if(key=="kind:77:1:Volley")previous=previous with{Build=(v,c)=>v.CinderFan(c)};
        if(key=="kind:74:0")previous=previous with{Build=(v,c)=>v.Chirrup(c)};
        if(key=="kind:74:1:Dazzle")previous=previous with{Build=(v,c)=>v.SmutBall(c)};
        if(key=="kind:74:1:Volley")previous=previous with{Build=(v,c)=>v.TwinHiccup(c)};
        if(key=="kind:74:1:Nova")previous=previous with{Build=(v,c)=>v.FrozenBladder(c)};
        if(key=="kind:80:0")previous=previous with{Build=(v,c)=>v.PodSling(c)};
        if(key=="kind:80:1:Mend")previous=previous with{Build=(v,c)=>v.TwinSprouts(c)};
        if(key=="kind:80:1:Prolong")previous=previous with{Build=(v,c)=>v.YearPulse(c)};
        if(key=="kind:80:1:Purify")previous=previous with{Build=(v,c)=>v.TinnedRain(c)};
        if(key=="kind:76:0")previous=previous with{Build=(v,c)=>v.WyrmPick(c)};
        if(key=="kind:76:1:Rally")previous=previous with{Build=(v,c)=>v.F76ScaleGong(c,true)};
        if(key=="kind:76:1:Mirror")previous=previous with{Build=(v,c)=>v.SilverScreen(c)};
        if(key=="kind:76:1:Mark")previous=previous with{Build=(v,c)=>v.F76BroodCall(c,true)};
        if(key=="kind:78:0")previous=previous with{Build=(v,c)=>v.F78HcStormTop(c,true)};
        if(key=="kind:78:1:Hush")previous=previous with{Build=(v,c)=>v.QuietEye(c)};
        if(key=="kind:78:1:Drain")previous=previous with{Build=(v,c)=>v.F78HcEyeOfWind(c,true)};
        if(key=="kind:78:1:Gust")previous=previous with{Build=(v,c)=>v.F78HcGust(c,true)};
        if(key=="kind:82:0")previous=previous with{Build=(v,c)=>v.F82HcBlackberry(c,true)};
        if(key=="kind:82:1:Blight")previous=previous with{Build=(v,c)=>v.WiltGarden(c)};
        if(key=="kind:82:1:Strip")previous=previous with{Build=(v,c)=>v.HookedBriar(c)};
        if(key=="kind:82:1:Dazzle")previous=previous with{Build=(v,c)=>v.GoldenPod(c)};
        if(key=="kind:92:0")previous=previous with{Build=(v,c)=>v.HookClaws(c)};
        if(key=="kind:92:1:Guard")previous=previous with{Build=(v,c)=>v.HornWatch(c)};
        if(key=="kind:92:1:Roar")previous=previous with{Build=(v,c)=>v.SnowHowl(c)};
        if(key=="kind:94:0")previous=previous with{Build=(v,c)=>v.FangSaw(c)};
        if(key=="kind:94:1:Rally")previous=previous with{Build=(v,c)=>v.WarBrands(c)};
        if(key=="kind:94:1:Rip")previous=previous with{Build=(v,c)=>v.BloodTethers(c)};
        if(key=="kind:75:0")previous=previous with{Build=(v,c)=>v.HighSpark(c)};
        if(key=="kind:75:1:Nova")previous=previous with{Build=(v,c)=>v.HailSplit(c)};
        if(key=="kind:75:1:Hush")previous=previous with{Build=(v,c)=>v.Altitude(c)};
        if(key=="kind:75:1:Drain")previous=previous with{Build=(v,c)=>v.BellVacuum(c)};
        if(key=="kind:75:1:Strip")previous=previous with{Build=(v,c)=>v.WingPiston(c)};
        if(key=="kind:91:0")previous=previous with{Build=(v,c)=>v.CinderEye(c)};
        if(key=="kind:91:1:Nova")previous=previous with{Build=(v,c)=>v.QuenchedDome(c)};
        if(key=="kind:91:1:Plague")previous=previous with{Build=(v,c)=>v.SulphurVent(c)};
        if(key=="kind:91:1:Strip")previous=previous with{Build=(v,c)=>v.FoundryPour(c)};
        if(key=="kind:93:0")previous=previous with{Build=(v,c)=>v.CobbleFist(c)};
        if(key=="kind:93:1:Bash")previous=previous with{Build=(v,c)=>v.KnottedClub(c)};
        if(key=="kind:93:1:Dig")previous=previous with{Build=(v,c)=>v.AntlerPick(c)};
        if(key=="kind:93:1:Mark")previous=previous with{Build=(v,c)=>v.PaintSlab(c)};
        if(key=="kind:84:0")previous=previous with{Build=(v,c)=>v.QuillRuff(c)};
        if(key=="kind:84:1:Rip")previous=previous with{Build=(v,c)=>v.SpurKick(c)};
        if(key=="kind:84:1:Gust")previous=previous with{Build=(v,c)=>v.PlumeWheel(c)};
        if(key=="kind:45:0")previous=previous with{Build=(v,c)=>v.BrewLadle(c)};
        if(key=="kind:45:1:Plague")previous=previous with{Build=(v,c)=>v.Earthstar(c)};
        if(key=="kind:45:1:Dazzle")previous=previous with{Build=(v,c)=>v.DustMoth(c)};
        if(key=="kind:45:1:Web")previous=previous with{Build=(v,c)=>v.CatsCradle(c)};
        if(key=="kind:43:0")previous=previous with{Build=(v,c)=>v.StormKite(c)};
        if(key=="kind:43:1:Volley")previous=previous with{Build=(v,c)=>v.ArcChimes(c)};
        if(key=="kind:43:1:Gust")previous=previous with{Build=(v,c)=>v.WindSack(c)};
        if(key=="kind:43:1:Dazzle")previous=previous with{Build=(v,c)=>v.LionCenser(c)};
        if(key=="kind:40:0")previous=previous with{Build=(v,c)=>v.CuckooStrike(c)};
        if(key=="kind:40:1:Dig")previous=previous with{Build=(v,c)=>v.MoleDig(c)};
        if(key=="kind:40:1:Bash")previous=previous with{Build=(v,c)=>v.MonkeyWrench(c)};
        if(key=="kind:40:1:Volley")previous=previous with{Build=(v,c)=>v.TinFish(c)};
        if(key=="kind:42:0")previous=previous with{Build=(v,c)=>v.FlintAxe(c)};
        if(key=="kind:42:1:Guard")previous=previous with{Build=(v,c)=>v.BasaltSteps(c)};
        if(key=="kind:42:1:Bash")previous=previous with{Build=(v,c)=>v.Bighorn(c)};
        if(key=="kind:42:1:Roar")previous=previous with{Build=(v,c)=>v.MarmotCall(c)};
        if(key=="kind:35:0")previous=previous with{Build=(v,c)=>v.RootMaul(c)};
        if(key=="kind:35:1:Mark")previous=previous with{Build=(v,c)=>v.StumpReel(c)};
        if(key=="kind:35:1:Guard")previous=previous with{Build=(v,c)=>v.ConeGuard(c)};
        if(key=="kind:31:0")previous=previous with{Build=(v,c)=>v.HiveClub(c)};
        if(key=="kind:31:1:Bash")previous=previous with{Build=(v,c)=>v.RamSwing(c)};
        if(key=="kind:31:1:Guard")previous=previous with{Build=(v,c)=>v.NestingBears(c)};
        if(key=="kind:31:1:Embolden")previous=previous with{Build=(v,c)=>v.RubbingTree(c)};
        if(key=="kind:31:1:Mark")previous=previous with{Build=(v,c)=>v.PawStamp(c)};
        if(key=="kind:32:0")previous=previous with{Build=(v,c)=>v.SourScent(c)};
        if(key=="kind:32:1:Drain")previous=previous with{Build=(v,c)=>v.StolenHours(c)};
        if(key=="kind:32:1:Nova")previous=previous with{Build=(v,c)=>v.IceChandelier(c)};
        if(key=="kind:33:0")previous=previous with{Build=(v,c)=>v.CrackNut(c)};
        if(key=="kind:33:1:Dig")previous=previous with{Build=(v,c)=>v.BuriedIdol(c)};
        if(key=="kind:33:1:Roar")previous=previous with{Build=(v,c)=>v.FrogChorus(c)};
        if(key=="kind:33:1:Embolden")previous=previous with{Build=(v,c)=>v.WarPaint(c)};
        if(key=="kind:38:0")previous=previous with{Build=(v,c)=>v.WindCups(c)};
        if(key=="kind:38:1:Gust")previous=previous with{Build=(v,c)=>v.CloudFace(c)};
        if(key=="kind:38:1:Plague")previous=previous with{Build=(v,c)=>v.ForkedTail(c)};
        if(key=="kind:38:2:Execute")previous=previous with{Build=(v,c)=>v.PlumbLine(c)};
        if(key=="basic:Rend")previous=previous with{Build=(v,c)=>v.StoneWing(c)};
        if(key=="kind:36:1:Rip")previous=previous with{Build=(v,c)=>v.BoneLash(c)};
        if(key=="kind:36:1:Howl")previous=previous with{Build=(v,c)=>v.SkinPipes(c)};
        if(key=="kind:34:0")previous=previous with{Build=(v,c)=>v.SpitLance(c)};
        if(key=="kind:34:1:Brand")previous=previous with{Build=(v,c)=>v.HeadSpit(c)};
        if(key=="kind:34:1:Nova")previous=previous with{Build=(v,c)=>v.SaltNova(c)};
        if(key=="kind:34:1:Volley")previous=previous with{Build=(v,c)=>v.SixDrops(c)};
        if(key=="kind:34:1:Strip")previous=previous with{Build=(v,c)=>v.ThreeStreams(c)};
        if(key=="kind:19:0")previous=previous with{Build=(v,c)=>v.RopedMillstone(c)};
        if(key=="kind:19:1:Dig")previous=previous with{Build=(v,c)=>v.WrongStump(c)};
        if(key=="kind:19:1:Roar")previous=previous with{Build=(v,c)=>v.LaughingQuoits(c)};
        if(key=="kind:19:1:Bash")previous=previous with{Build=(v,c)=>v.GriddleBrow(c)};
        if(key=="kind:1:0")previous=previous with{Build=(v,c)=>v.SparkComet(c)};
        if(key=="kind:1:1:Nova")previous=previous with{Build=(v,c)=>v.SpikeNova(c)};
        if(key=="kind:1:1:Hush")previous=previous with{Build=(v,c)=>v.StruckCircle(c)};
        if(key=="kind:1:1:Volley")previous=previous with{Build=(v,c)=>v.FinnedMissiles(c)};
        if(key=="kind:1:1:Drain")previous=previous with{Build=(v,c)=>v.CrystalGauntlet(c)};
        if(key=="kind:1")previous=previous with{Build=(v,c)=>v.Thunderhead(c)};
        if(key=="kind:14:0")previous=previous with{Build=(v,c)=>v.HornedYoke(c)};
        if(key=="kind:14:1:Blight")previous=previous with{Build=(v,c)=>v.SmokePaw(c)};
        if(key=="kind:14:1:Mark")previous=previous with{Build=(v,c)=>v.HuntPost(c)};
        if(key=="kind:14:1:Strip")previous=previous with{Build=(v,c)=>v.SpellFeelers(c)};
        if(key=="kind:15:0")previous=previous with{Build=(v,c)=>v.HornedSignetCast(c)};
        if(key=="kind:15:1:Web")previous=previous with{Build=(v,c)=>v.FourPoster(c)};
        if(key=="kind:15:1:Drain")previous=previous with{Build=(v,c)=>v.RentHand(c)};
        if(key=="kind:15:1:Plague")previous=previous with{Build=(v,c)=>v.CarrionBats(c)};
        if(key=="kind:37:0")previous=previous with{Build=(v,c)=>v.DrillQuill(c)};
        if(key=="kind:37:1:Pounce")previous=previous with{Build=(v,c)=>v.CinchHoop(c)};
        if(key=="kind:37:1:Volley")previous=previous with{Build=(v,c)=>v.CrestRack(c)};
        if(key=="kind:37:1:Strip")previous=previous with{Build=(v,c)=>v.SnoutRush(c)};
        if(key=="kind:9:0")previous=previous with{Build=(v,c)=>v.TuskWheel(c)};
        if(key=="kind:9:1:Rally")previous=previous with{Build=(v,c)=>v.RaidTotem(c)};
        if(key=="kind:9:1:Rip")previous=previous with{Build=(v,c)=>v.WolfAxe(c)};
        if(key=="kind:9:1:Roar")previous=previous with{Build=(v,c)=>v.SiegeHorn(c)};
        if(key=="kind:9:1:Embolden")previous=previous with{Build=(v,c)=>v.FuryStone(c)};
        if(key=="kind:9:2:WarSong")previous=previous with{Build=(v,c)=>v.DrumSong(c)};
        if(key=="kind:18:0")previous=previous with{Build=(v,c)=>v.ThongFang(c)};
        if(key=="rule:Pounce")previous=previous with{Build=(v,c)=>v.TempleGuardian(c)};
        if(key=="kind:18:1:Mark")previous=previous with{Build=(v,c)=>v.LeafStand(c)};
        if(key=="kind:18:1:Rip")previous=previous with{Build=(v,c)=>v.TigerRake(c)};
        if(key=="kind:11:0")previous=previous with{Build=(v,c)=>v.CoffinNail(c)};
        if(key=="kind:11:1:Mark")previous=previous with{Build=(v,c)=>v.FuneralWreaths(c)};
        if(key=="kind:11:1:Guard")previous=previous with{Build=(v,c)=>v.ShoulderWall(c)};
        if(key=="kind:11:1:Bash")previous=previous with{Build=(v,c)=>v.DiggerSpade(c)};
        if(key=="kind:3:0")previous=previous with{Build=(v,c)=>v.HexFork(c)};
        if(key=="kind:3:1:Pounce")previous=previous with{Build=(v,c)=>v.AnvilDrop(c)};
        if(key=="kind:3:1:Rip")previous=previous with{Build=(v,c)=>v.RuttedWheel(c)};
        if(key=="kind:3:1:Roar")previous=previous with{Build=(v,c)=>v.PackSupper(c)};
        if(key=="kind:73:0")previous=previous with{Build=(v,c)=>v.RustFalchion(c)};
        if(key=="kind:73:1:Guard")previous=previous with{Build=(v,c)=>v.CrossedWatch(c)};
        if(key=="kind:73:1:Bash")previous=previous with{Build=(v,c)=>v.RungHelm(c)};
        if(key=="kind:73:1:Shield")previous=previous with{Build=(v,c)=>v.StoneKnights(c)};
        if(key=="kind:72:0")previous=previous with{Build=(v,c)=>v.PlagueClapper(c)};
        if(key=="kind:72:1:Hush")previous=previous with{Build=(v,c)=>v.FesteringHand(c)};
        if(key=="kind:72:1:Drain")previous=previous with{Build=(v,c)=>v.SepticReach(c)};
        if(key=="kind:72:1:Blight")previous=previous with{Build=(v,c)=>v.RolledHead(c)};
        if(key=="kind:87:0")previous=previous with{Build=(v,c)=>v.Acacia(c)};
        if(key=="kind:87:1:Drain")previous=previous with{Build=(v,c)=>v.MummersCap(c)};
        if(key=="kind:87:1:Howl")previous=previous with{Build=(v,c)=>v.LaughSpots(c)};
        if(key=="kind:87:1:Rip")previous=previous with{Build=(v,c)=>v.BandedHorns(c)};
        if(key=="kind:87:1:Riposte")previous=previous with{Build=(v,c)=>v.SentinelJaws(c)};
        if(key=="kind:88:0")previous=previous with{Build=(v,c)=>v.F88TigerBite(c,true)};
        if(key=="kind:88:1:Howl")previous=previous with{Build=(v,c)=>v.F88HcHowl(c,true)};
        if(key=="kind:88:1:Rip")previous=previous with{Build=(v,c)=>v.F88StripeSlash(c,true)};
        if(key=="kind:86:0")previous=previous with{Build=(v,c)=>v.F86IcicleBite(c,true)};
        if(key=="kind:86:1:Pounce")previous=previous with{Build=(v,c)=>v.F86DriftPounce(c,true)};
        if(key=="kind:86:1:Rip")previous=previous with{Build=(v,c)=>v.F86IceFangs(c,true)};
        if(key=="kind:86")previous=previous with{Build=(v,c)=>v.SculptFrostsaber(c,true)};
        if(key=="kind:86:3")previous=previous with{Build=(v,c)=>v.ScentKill(c)};
        if(key=="kind:16:1:Volley")previous=previous with{Build=(v,c)=>v.F16ScaleVolley(c,true)};
        if(key=="kind:16:1:Mark")previous=previous with{Build=(v,c)=>v.F16DrakeCall(c,true)};
        string preview="retained:"+key;
        BookStudies.Add(preview,new(kind,school,title,caption,(flags&1)!=0,limit,Passive:(flags&2)!=0,Flags:flags,Slot:slot,Hits:key=="kind:70"?2:1));
        if(key=="kind:12")BookStudies[preview]=BookStudies[preview] with{Hits=3};
        if(key is "kind:29:1:Rip" or "kind:28:1:Volley" or "kind:22:1:Rip" or "kind:4:1:Rip" or "kind:4:2:Ambush" or "kind:12:1:Rip" or "kind:12:2:Ambush" or "kind:0" or "kind:57" or "kind:57:1:Volley" or "kind:51:1:Rip" or "kind:56:1:Volley" or "kind:65:1:Rip" or "kind:64:1:Volley" or "kind:61:1:Rip" or "kind:67:1:Rip" or "kind:74:1:Volley" or "kind:77:1:Volley" or "kind:79")BookStudies[preview]=BookStudies[preview] with{Hits=2};
        BookEffects.Add(preview,WithGrip(key,previous));
    }
    static readonly Dictionary<string,(Color Base,Color Rim,Color Hot,int Native)> Pigments=new(){
        ["coal"]=(new("612626"),new("f04a18"),new("ffd253"),133),
        ["cold"]=(new("163663"),new("4794c9"),new("bcffff"),116),
        ["moss"]=(new("283523"),new("59a338"),new("e1ef81"),139),
        ["wind"]=(new("284965"),new("5ab999"),new("efffbc"),100),
        ["gold"]=(new("583817"),new("bd7b2f"),new("ffe48d"),585),
        ["light"]=(new("6c4539"),new("e2ae47"),new("fff6cd"),2061),
        ["stone"]=(new("393134"),new("857459"),new("ffc376"),100),
        ["iron"]=(new("232334"),new("6e7e8c"),new("ffd973"),100),
        ["night"]=(new("221436"),new("7646a9"),new("ff89c6"),686),
        ["sand"]=(new("4e3227"),new("bc783f"),new("ffe4a2"),100),
        ["brine"]=(new("102f51"),new("208caa"),new("c0ffe6"),475),
        ["arc"]=(new("3c1b56"),new("655dda"),new("95faff"),421),
        ["venom"]=(new("43254a"),new("65a534"),new("ceff41"),589),
        ["blood"]=(new("410e21"),new("b62035"),new("fe9975"),589),
        ["bone"]=(new("442836"),new("b29968"),new("fff0d3"),686)
    };
    static void Score(string key,int kind,School school,int slot,string title,string caption,int flags,int limit,string path,string main,string trim,string finish,int hits,string? drawing=null,string? contact=null)
    {
        if(key=="book:Zol'tek")flags&=~1; // The opposing cleanser receives both poisons.
        if(key=="book:Kraal"){flags&=~1;limit=1;} // One attacker receives the returning barb.
        if(key=="book:Basha")flags&=~1; // Reflect only onto the attacker.
        if(key=="book:Molar")flags&=~1; // Hit the enemy who gained the extra turn.
        bool aid=(flags&1)!=0,proc=(flags&2)!=0;
        bool rush=!aid&&!proc&&path is "charge" or "slam" or "hook" or "bite" or "lunge" or "cleave" or "flurry";
        float weight=aid?0:slot==1?.046f:path is "fall" or "slam" or "charge"?.19f:slot==2?.089f:.124f;
        BookStudies.Add(key,new(kind,school,title,caption,aid,limit,Passive:proc,Flags:flags,Slot:slot,Hits:hits));
        var mode=rush?CastMode.Close:CastMode.Stand;
        var first=new Sculptor(key,title,(v,c)=>v.RenderScore(c,key,path,main,trim,finish,aid,proc,weight,slot,hits),weight,mode);
        if(drawing==null){BookEffects.Add(key,first);return;}
        BookEffects.Add("shelf:"+key,first with{Key="shelf:"+key});
        var drawn=new Sculptor(key,title,(v,c)=>v.RenderScore(c,key,path,main,trim,finish,aid,proc,weight,slot,hits,drawing,contact),weight,mode);
        if(key=="book:Amelith"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Sunwell(c,drawing,null),0));
            wellDrawing=drawing;
        }else if(key=="catalog:Frost Wyrm:2:Pale Breath"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Whiteout(c),.087f));
        }else if(key=="catalog:Sea Giant:1:Anchor Blow"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.AnchorBlow(c),.126f,CastMode.Close));
        }else if(key=="book:Balmar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Mooring(c,drawing),.236f));
        }else if(key=="book:Tharax"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SummitDive(c),.204f));
        }else if(key=="book:Tharn"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WinterLock(c),.135f));
        }else if(key=="book:Zareth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BlindingEye(c),.13f));
        }else if(key=="book:Khuun"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RoyalDecree(c),.176f));
        }else if(key=="book:Gulch"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.MudTrap(c,drawing),.108f));
        }else if(key=="book:Sarissa"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CoralChorus(c),0));
        }else if(key=="book:Ilyen"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.MoonlitSpring(c,null),0));
        }else if(key=="catalog:Sea Giant:2:Keelhaul"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Keelhaul(c),.09f));
        }else if(key=="catalog:Sea Giant:2:Deep Guard"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DeepGuard(c),0));
        }else if(key=="book:Vidar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Lifeboat(c,null),.146f));
        }else if(key=="book:Oros"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DeepAnchor(c),.212f));
        }else if(key=="book:Montero"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WeighAnchor(c),.151f));
        }else if(key=="book:Drel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ChainLocker(c),.194f));
        }else if(key=="book:Syrak"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SplitHorizon(c),.159f));
        }else if(key=="book:Rivra"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FrozenFork(c),.117f));
        }else if(key=="catalog:Goblin Shredder:2:Rotor Rush"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RotorRush(c),.089f));
        }else if(key=="catalog:Goblin Shredder:2:Strip Rivets"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StripRivets(c),.093f));
        }else if(key=="catalog:Doomguard:1:Glaive Rend"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GlaiveRend(c),.061f,CastMode.Close));
        }else if(key=="catalog:Doomguard:2:Execution Mark"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ExecutionMark(c),.088f));
        }else if(key=="catalog:Doomguard:2:Judgment"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.IronJudgment(c),.117f,CastMode.Close));
        }else if(key=="book:Dravok"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FinalSentence(c),.162f));
        }else if(key=="book:Neth"){
            BookEffects.Add("shelf:wrist:book:Neth",RetiredWrist());
            BookEffects.Add(key,new(key,title,(v,c)=>v.LastAppeal(c),.189f));
        }else if(key=="book:Kraz"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SoulTax(c),.13f));
        }else if(key=="book:Urel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GallowsStep(c),.212f));
        }else if(key=="book:Vorash"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Condemned(c),.15f));
        }else if(key=="catalog:Devilsaur:1:Rake"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.OuterRake(c),.073f,CastMode.Close));
        }else if(key=="catalog:Devilsaur:2:Quarry Cry"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.QuarryCry(c),.102f));
        }else if(key=="catalog:Devilsaur:2:Slam"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HipSlam(c),.137f));
        }else if(key=="book:Gorak"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ApexHunt(c,3),.197f));
        }else if(key=="book:Noxis"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.JawAges(c,3),.191f));
        }else if(key=="book:Razan"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RaceBeast(c,3),.16f));
        }else if(key=="book:Grond"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Territory(c,3),.188f));
        }else if(key=="book:Skarr"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BoneKing(c),.21f));
        }else if(key=="book:Velastrasz"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SealVault(c),.159f));
        }else if(key=="book:Orygos"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RendVault(c),.165f));
        }else if(key=="book:Theralis"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ThiefScale(c),.121f));
        }else if(key=="book:Caladormu"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GildedPrison(c),.148f));
        }else if(key=="book:Zerythia"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.VoidTithe(c),.185f));
        }else if(key=="book:Kaori"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EmberPounce(c),.109f,CastMode.Close));
        }else if(key=="book:Sirael"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SnowSprint(c),.11f));
        }else if(key=="book:Aluna"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WhiteFang(c),.139f));
        }else if(key=="book:Vasha"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LongWinter(c),.18f));
        }else if(key=="catalog:Tauren Shaman:1:Stone Tip"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KnapStone(c),.074f));
        }else if(key=="catalog:Tauren Shaman:2:Bison Call"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BisonCall(c),0));
        }else if(key=="catalog:Tauren Shaman:2:Spirit Rain"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SpiritRain(c),0));
        }else if(key=="book:Hokan"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BloodDrum(c),0));
        }else if(key=="book:Naya"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RiverStone(c),0));
        }else if(key=="book:Tahu"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RunningDrum(c),0));
        }else if(key=="book:Oru"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RainStick(c),0));
        }else if(key=="book:Sela"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.OldRoots(c),0));
        }else if(key=="book:Rajesh"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StripeRush(c),.089f));
        }else if(key=="book:Devi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RipCover(c),.102f,CastMode.Close));
        }else if(key=="book:Shani"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RunningLeap(c),.171f,CastMode.Close));
        }else if(key=="book:Ravi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HiddenClaws(c),.098f));
        }else if(key=="book:Balin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LastStripe(c),.176f,CastMode.Close));
        }else if(key=="book:Cackle"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PackFrenzy(c),.095f,CastMode.Close));
        }else if(key=="book:Zizi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SplitSpoils(c),.147f,CastMode.Close));
        }else if(key=="book:Yip"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HuntCall(c),0));
        }else if(key=="book:Jinx"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LastLaugh(c),.114f));
        }else if(key=="book:Snicker"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CacklingChorus(c),.15f));
        }else if(key=="book:Grubnak"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FlintSkip(c),.097f));
        }else if(key=="book:Drog"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BellySlam(c),.154f));
        }else if(key=="book:Bork"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PryBar(c),.114f,CastMode.Close));
        }else if(key=="book:Tugg"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Heckle(c),.085f));
        }else if(key=="book:Murg"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LooseRock(c),.112f));
        }else if(key=="book:Kharzul"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LavaTrack(c),.19f));
        }else if(key=="book:Morvax"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SteamVessels(c),0));
        }else if(key=="book:Zarek"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SearingWind(c),.147f));
        }else if(key=="book:Ormaz"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BurningFuse(c),.149f));
        }else if(key=="book:Valthok"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Backburn(c),.115f));
        }else if(key=="book:Kyranna"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RidgeFlight(c),.164f));
        }else if(key=="book:Solonar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RisingCrest(c),.142f));
        }else if(key=="book:Drazel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CliffHunter(c),.134f));
        }else if(key=="book:Zul'rok"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FuryCombo(c),.122f));
        }else if(key=="book:Tazjin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BloodReprisal(c),.128f));
        }else if(key=="book:Jamba"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SlateCharge(c),.204f));
        }else if(key=="book:Akil"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FeastCrescents(c),.166f));
        }else if(key=="book:Jinzak"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ReckoningHook(c),.217f));
        }else if(key=="book:Knut"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DriftWall(c),0));
        }else if(key=="book:Ulf"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GlacialHaul(c),.152f));
        }else if(key=="book:Ygvar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PowderFront(c),.163f));
        }else if(key=="book:Hrundi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PeakHammer(c),.188f));
        }else if(key=="book:Grendel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GrendelFault(c),.157f));
        }else if(key=="book:Briar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SeedRain(c),.128f));
        }else if(key=="book:Nettles"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BarkLariat(c),.142f));
        }else if(key=="book:Thistle"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WeedSnare(c),.135f));
        }else if(key=="book:Blossom"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HoneyBell(c),.128f));
        }else if(key=="book:Hemlock"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HungerCup(c),0));
        }else if(key=="book:Cinderwake"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ThunderRoll(c),.201f));
        }else if(key=="book:Cloudburst"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StormAnvil(c),.233f));
        }else if(key=="book:Galeheart"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WindRunner(c),.141f));
        }else if(key=="book:Sunshower"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SolarSquall(c),.173f));
        }else if(key=="book:Duskfall"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BlackSky(c),.184f));
        }else if(key=="book:Skarven"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EmberEgg(c),0));
        }else if(key=="book:Kalthos"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SpearLine(c),.151f,CastMode.Close));
        }else if(key=="book:Oranth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ClosedRanks(c),0));
        }else if(key=="book:Dorvian"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SunBrace(c),0));
        }else if(key=="book:Belrak"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PikeLunge(c),.187f,CastMode.Close));
        }else if(key=="book:Piproot"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SeedMantle(c),0));
        }else if(key=="book:Willow"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RainVeils(c),0));
        }else if(key=="book:Hazel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.UnfurlDew(c),0));
        }else if(key=="book:Birch"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SplitRoot(c),0));
        }else if(key=="book:Yew"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.NightCanopy(c),0));
        }else if(key=="book:Piri"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PilotLight(c),.135f));
        }else if(key=="book:Mizu"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FiredClay(c),.147f));
        }else if(key=="book:Tavi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DustLanes(c),.128f));
        }else if(key=="book:Lumi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WickerWard(c),0));
        }else if(key=="book:Oxi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CubRoar(c),.154f));
        }else if(key=="book:Razhel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BoreThrough(c),.164f));
        }else if(key=="book:Ithrys"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HotFilament(c),.117f));
        }else if(key=="book:Syrion"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FoehnWind(c),.158f));
        }else if(key=="book:Auron"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SunPuncture(c),.164f));
        }else if(key=="book:Vezara"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LookingGlass(c),.139f));
        }else if(key=="book:Tiderock"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Aqueduct(c),0));
        }else if(key=="book:Galerock"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ReturnShoulder(c),.184f));
        }else if(key=="book:Dawnrock"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ShelterVault(c),0));
        }else if(key=="book:Duskrock"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LateralSlip(c),.19f));
        }else if(key=="book:Boggart"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PitchCold(c),.166f));
        }else if(key=="book:Sedge"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FenBreaker(c),.183f));
        }else if(key=="book:Wicker"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SiltDrain(c),.164f));
        }else if(key=="book:Burr"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RushBasket(c),0));
        }else if(key=="book:Peat"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DrownPalm(c),.192f,CastMode.Close));
        }else if(key=="book:Granthir"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SpiralCork(c),0));
        }else if(key=="book:Orroth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LotusCanopy(c),0));
        }else if(key=="book:Melandor"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BraidedHeave(c),.191f));
        }else if(key=="book:Aurelon"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SolarClearing(c),.19f));
        }else if(key=="book:Tharnok"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LastSeed(c),0));
        }else if(key=="book:Ellis"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ForgeSnare(c),.152f));
        }else if(key=="book:Lorne"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BorrowedFaces(c),.107f));
        }else if(key=="book:Hush"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BreathLock(c),0));
        }else if(key=="book:Perrin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LoomSoul(c),.145f));
        }else if(key=="book:Veil"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ShadowFlight(c),0));
        }else if(key=="book:Sathia"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KnotOfFire(c),0));
        }else if(key=="book:Merise"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FrostSteps(c),0));
        }else if(key=="book:Lilika"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EchoHarp(c),0));
        }else if(key=="book:Estelle"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.VelvetSun(c),0));
        }else if(key=="book:Vesper"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TouchOfNight(c),.15f,CastMode.Close));
        }else if(key=="book:Gullet"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GulletSpill(c),.142f));
        }else if(key=="book:Jib"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TimberFault(c),.14f));
        }else if(key=="book:Corkscrew"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DrawUnder(c),.155f,CastMode.Close));
        }else if(key=="book:Molar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TurnCollapse(c),.128f));
        }else if(key=="book:Tallow"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RunningKnot(c),.131f));
        }else if(key=="book:Hitches"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WardPatch(c),0));
        }else if(key=="book:Buttons"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BellyShout(c),.175f));
        }else if(key=="book:Thread"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SeamRiposte(c),.137f));
        }else if(key=="book:Edwyn"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LastWick(c),0));
        }else if(key=="book:Elspeth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FogGate(c),0));
        }else if(key=="book:Ansel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SeedChorus(c),0));
        }else if(key=="book:Blythe"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HeartWard(c),0));
        }else if(key=="book:Marion"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WatchFlame(c),0));
        }else if(key=="book:Brutus"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SepticCord(c),.141f,CastMode.Close));
        }else if(key=="book:Ripper"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ShearVeil(c),.152f));
        }else if(key=="book:Scab"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RushPack(c),.133f));
        }else if(key=="book:Bones"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StrawTrap(c),.114f));
        }else if(key=="book:Mottle"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FrothJaw(c),.164f,CastMode.Close));
        }else if(key=="book:Krazik"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LineBeak(c),.15f));
        }else if(key=="book:Ullo"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.IcePliers(c),.145f));
        }else if(key=="book:Drozz"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SeaRamp(c),0));
        }else if(key=="book:Basha"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PearlHinge(c),0));
        }else if(key=="book:Orlok"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CrustBreak(c),.177f,CastMode.Close));
        }else if(key=="book:Nerubi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FloorNursery(c),.116f));
        }else if(key=="book:Thrix"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EarlyHatch(c),.149f));
        }else if(key=="book:Akhen"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GraveSew(c),.128f));
        }else if(key=="book:Zol'tek"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LastCluster(c),0));
        }else if(key=="book:Zippik"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GroundBrush(c),.136f));
        }else if(key=="book:Fizzle"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.IronEmbers(c),.147f));
        }else if(key=="book:Nix"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PaperWhite(c),.125f));
        }else if(key=="book:Greeble"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PaperBurst(c),.153f));
        }else if(key=="book:Zob"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.OilRun(c),0));
        }else if(key=="book:Rhokkar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RosePennon(c),.14f));
        }else if(key=="book:Burga"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BarbWard(c),0));
        }else if(key=="book:Tazok"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RootLash(c),.136f));
        }else if(key=="book:Oggra"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BrokenFork(c),.15f,CastMode.Close));
        }else if(key=="book:Kazrun"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DewPoint(c),.11f));
        }else if(key=="book:Razix"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SawWall(c),0));
        }else if(key=="book:Nekara"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.AmberSplit(c),0));
        }else if(key=="book:Tishet"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.QuillRank(c),.149f));
        }else if(key=="book:Qirasha"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WingDive(c),0));
        }else if(key=="book:Vel'keth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.VowStone(c),.182f));
        }else if(key=="book:Unka"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ArcPoles(c),.14f));
        }else if(key=="book:Kovu"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.IonVeil(c),0));
        }else if(key=="book:Drumm"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GroundBack(c),.11f));
        }else if(key=="book:Qar'zul"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ChalkFist(c),.192f,CastMode.Close));
        }else if(key=="book:Vekris"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.JawDance(c),.115f,CastMode.Close));
        }else if(key=="book:Krixan"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BloodLash(c),.124f));
        }else if(key=="book:Tal'qir"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PryGuard(c),.135f,CastMode.Close));
        }else if(key=="book:Xoth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PitClap(c),.134f));
        }else if(key=="book:Ozu"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RollScale(c),.14f));
        }else if(key=="book:Rekk"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RidgeTurn(c),.13f,CastMode.Close));
        }else if(key=="book:Chako"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DarkPin(c),.12f,CastMode.Close));
        }else if(key=="book:Kraal"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SpringCrest(c),.11f));
        }else if(key=="book:Djet"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DuneCrest(c),.145f));
        }else if(key=="book:Kheti"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WetCap(c),.124f));
        }else if(key=="book:Sefu"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GritVeil(c),.102f));
        }else if(key=="book:Aton"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GoldHusk(c),0));
        }else if(key=="book:Nebet"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SandNoose(c),.114f));
        }else if(key=="book:Rumble"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WarBarding(c),0));
        }else if(key=="book:Noma"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HerdBreak(c),.159f));
        }else if(key=="book:Tamka"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DoubleHoof(c),.143f,CastMode.Close));
        }else if(key=="book:Torob"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HideCarry(c),0));
        }else if(key=="book:Dun"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CallReply(c),.121f));
        }else if(key=="book:Khezz"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CrackingGlaze(c),.162f));
        }else if(key=="book:Othik"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.VaultingBrood(c),0));
        }else if(key=="book:Rekkis"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.InterlockShell(c),0));
        }else if(key=="book:Anukhet"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SilkenEgg(c),0));
        }else if(key=="book:Vurz"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LowPiercer(c),.14f,CastMode.Close));
        }else if(key=="book:Oswin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.OswinReturn(c),.14f));
        }else if(key=="book:Rourke"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FieldOfAsh(c),0));
        }else if(key=="book:Merrick"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PursuitFurrows(c),.143f,CastMode.Close));
        }else if(key=="book:Silas"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SpineFrenzy(c),.147f,CastMode.Close));
        }else if(key=="book:Fenric"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ThreadBite(c),.155f,CastMode.Close));
        }else if(key=="book:Bracken"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WhiteRidge(c),0));
        }else if(key=="catalog:Core Hound:1:Twin Maw"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DoubleScissor(c),.076f,CastMode.Close));
        }else if(key=="catalog:Core Hound:2:Cinder Collar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EmberBand(c),0));
        }else if(key=="catalog:Core Hound:2:Twin Howl"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ForkedCall(c),0));
        }else if(key=="book:Furnace"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KilnMaw(c),0));
        }else if(key=="book:Cobalt"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BlueWatch(c),0));
        }else if(key=="book:Sinter"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.MagmaDivide(c),0));
        }else if(key=="book:Aurex"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LintelGuard(c),0));
        }else if(key=="book:Slag"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HungryTwins(c),.113f));
        }else if(key=="book:Isarn"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FerryWind(c),0));
        }else if(key=="book:Aster"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BranchRescue(c),0));
        }else if(key=="catalog:Phoenix:1:Sun Spark"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DaySkip(c),.055f));
        }else if(key=="catalog:Phoenix:2:New Dawn"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LitHorizon(c),0));
        }else if(key=="catalog:Phoenix:2:Ash Rain"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.AshCarpet(c),0));
        }else if(key=="book:Squeak"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SanguineDive(c),.119f,CastMode.Close));
        }else if(key=="book:Echo"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BloodDonor(c),.134f));
        }else if(key=="book:Ziggy"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GlassFlutter(c),.108f));
        }else if(key=="book:Pipistrel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SoundMap(c),.11f));
        }else if(key=="book:Murk"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SonicTrap(c),0));
        }else if(key=="book:Grubbin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.UnderSkin(c),.114f));
        }else if(key=="book:Niblet"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.AcidPincers(c),.133f,CastMode.Close));
        }else if(key=="book:Pudding"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LarvalCast(c),0));
        }else if(key=="book:Muck"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SpiralEar(c),.087f));
        }else if(key=="book:Redmond"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RedSash(c),.148f));
        }else if(key=="book:Hobbes"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CutPouch(c),.112f));
        }else if(key=="book:Kit"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TripGate(c),.109f));
        }else if(key=="book:Larkin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ChalkCross(c),.13f));
        }else if(key=="book:Sly"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RedWake(c),.146f,CastMode.Close));
        }else if(key=="book:Nibs"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SplitRoof(c),.16f));
        }else if(key=="book:Dipper"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.OreSeam(c),.141f));
        }else if(key=="book:Pickles"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LostAxle(c),.156f));
        }else if(key=="book:Tupp"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Votive(c),0));
        }else if(key=="book:Soot"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ClaimStamp(c),.114f));
        }else if(key=="book:Scirocco"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FirstBreath(c),0));
        }else if(key=="book:Mistral"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.AirPocket(c),0));
        }else if(key=="book:Chinook"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CloudComb(c),0));
        }else if(key=="book:Etesia"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WindReversal(c),0));
        }else if(key=="book:Murlo"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ShoalFins(c),0));
        }else if(key=="book:Brrgl"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BaitSphere(c),0));
        }else if(key=="book:Glippa"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PearlDiver(c),0));
        }else if(key=="book:Oggle"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.MudSalve(c),0));
        }else if(key=="book:Ursa"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SnowHollow(c),0));
        }else if(key=="book:Barley"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RiverPaw(c),.186f,CastMode.Close));
        }else if(key=="book:Mellor"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HangingHide(c),0));
        }else if(key=="book:Orso"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BloodFan(c),.146f));
        }else if(key=="book:Crimp"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SnareKnot(c),0));
        }else if(key=="book:Purl"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SpitGland(c),.123f));
        }else if(key=="book:Skein"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LowTrip(c),.128f,CastMode.Close));
        }else if(key=="book:Bobbin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LifeThread(c),0));
        }else if(key=="book:Spindle"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StayPress(c),.157f));
        }else if(key=="book:Kestia"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CuttingSqualls(c),.128f));
        }else if(key=="book:Ivara"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Sliptube(c),.13f));
        }else if(key=="book:Shrike"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RakingFan(c),.12f));
        }else if(key=="book:Aella"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ThunderGuide(c),.105f));
        }else if(key=="book:Veskra"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CopperPeal(c),.148f));
        }else if(key=="book:Lyriss"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BrineCouplet(c),0));
        }else if(key=="book:Vashira"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PumpReef(c),0));
        }else if(key=="book:Ashalyn"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.AirBelow(c),0));
        }else if(key=="book:Sythren"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DissonantCry(c),0));
        }else if(key=="book:Selkir"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Sediment(c),.126f));
        }else if(key=="book:Drazzi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.VeinMirror(c),0));
        }else if(key=="book:Ithis"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RayFault(c),.142f));
        }else if(key=="book:Nesh"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CrawlStone(c),.131f));
        }else if(key=="book:Nyras"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BinderRoots(c),.124f));
        }else if(key=="book:Pheron"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PollenWind(c),.127f));
        }else if(key=="book:Ilthar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ScorchFlowers(c),.132f));
        }else if(key=="book:Zathris"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HungFruit(c),.161f));
        }else if(key=="book:Volani"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PaintedBreath(c),.133f));
        }else if(key=="book:Zanjal"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StolenSong(c),0));
        }else if(key=="catalog:Troll Magi:4:Venom Pact"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PactVeins(c),0));
        }else if(key=="book:Kiri"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TripleRake(c),.121f,CastMode.Close));
        }else if(key=="book:Tavo"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ToeClamp(c),.113f,CastMode.Close));
        }else if(key=="book:Zeka"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SkimCut(c),.164f,CastMode.Close));
        }else if(key=="book:Iksu"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WoundTrail(c),.111f));
        }else if(key=="book:Szik"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EmberTheft(c),.162f));
        }else if(key=="book:Grunter"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RisingIvory(c),.132f,CastMode.Close));
        }else if(key=="book:Bolo"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SowFurrow(c),.151f,CastMode.Close));
        }else if(key=="book:Nutter"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PullStump(c),.156f));
        }else if(key=="book:Oats"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GhostHerd(c),.103f));
        }else if(key=="book:Tusk"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TurnBristle(c),.124f));
        }else if(key=="book:Clack"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BarnacleGuard(c),0));
        }else if(key=="book:Otto"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SaltLock(c),.121f));
        }else if(key=="book:Skipper"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HeelSpur(c),.134f,CastMode.Close));
        }else if(key=="book:Pearl"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CarapaceRiposte(c),.105f));
        }else if(key=="book:Midge"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SplitNut(c),.138f,CastMode.Close));
        }else if(key=="book:Rufus"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KiteShred(c),.123f,CastMode.Close));
        }else if(key=="book:Croak"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KiteLift(c),.103f));
        }else if(key=="book:Quaver"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KiteDraft(c),.107f));
        }else if(key=="book:Lark"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KiteShade(c),0));
        }else if(key=="book:Ragwing"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KiteBasket(c),.128f));
        }else if(key=="book:Borchu"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CanterThree(c),.119f,CastMode.Close));
        }else if(key=="book:Altai"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RushShot(c),.09f));
        }else if(key=="book:Yesun"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PaleRun(c),0));
        }else if(key=="book:Khasar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LastCircuit(c),.145f,CastMode.Close));
        }else if(key=="book:Lethan"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TwoHawthornNave(c),0));
        }else if(key=="book:Olyndor"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TwoBirchScroll(c),0));
        }else if(key=="book:Orestan"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TwoRipeFurrow(c),0));
        }else if(key=="book:Sylvar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TwoHeartHusk(c),0));
        }else if(TwoRoutes.TryGetValue(key,out var twoRoute)){
            BookEffects.Add(key,new(key,title,twoRoute.Build,twoRoute.Weight,twoRoute.Mode));
        }else if(key=="book:Gorger"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RollScute(c),.12f));
        }else if(key=="book:Latch"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StillPulse(c),.10f));
        }else if(key=="book:Mako"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BogPrint(c),.078f));
        }else if(key=="book:Oldsnap"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BankEyes(c),.107f));
        }else if(key=="catalog:Scarlet Champion:1:Axe Hook"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EmberCrook(c),.11f,CastMode.Close));
        }else if(key=="catalog:Scarlet Champion:2:Shoulder Check"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RamPauldron(c),.17f,CastMode.Close));
        }else if(key=="catalog:Scarlet Champion:2:Split Mail"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ParsedLinks(c),.13f,CastMode.Close));
        }else if(key=="book:Halden"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KindledCrescent(c),.2f,CastMode.Close));
        }else if(key=="book:Ulric"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CounterQuern(c),.17f,CastMode.Close));
        }else if(key=="book:Bastian"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ScarletCarpet(c),.16f,CastMode.Close));
        }else if(key=="book:Conradin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BracedSpring(c),.18f,CastMode.Close));
        }else if(key=="book:Gervais"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RisingPeal(c),.12f,CastMode.Close));
        }else if(key=="catalog:Scarlet Commander:1:Mace Drill"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DrillCrown(c),.12f,CastMode.Close));
        }else if(key=="catalog:Scarlet Commander:2:March"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.MarchingGreaves(c),.1f));
        }else if(key=="catalog:Scarlet Commander:2:Brace"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WhiteGorget(c),.12f));
        }else if(key=="book:Roderic"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ScaldingSeal(c),.14f));
        }else if(key=="book:Edmund"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CourierPennons(c),.12f));
        }else if(key=="book:Baldwin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WindCharger(c),.12f));
        }else if(key=="book:Leofric"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RaisedHand(c),.18f));
        }else if(key=="book:Mortimer"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.IronBalance(c),.14f));
        }else if(key=="book:Pogo"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SkySteps(c),.12f,CastMode.Close));
        }else if(key=="book:Wally"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ThrownSod(c),.12f,CastMode.Close));
        }else if(key=="book:Dash"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DustRunner(c),.1f));
        }else if(key=="book:Peep"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LongNeck(c),.1f,CastMode.Close));
        }else if(key=="book:Scruff"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CrossedQuills(c),.1f));
        }else if(key=="book:Fizbit"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.OldBoot(c),.12f));
        }else if(key=="book:Glib"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GreybeardJug(c),.12f));
        }else if(key=="book:Noggle"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Fingerpost(c),.12f));
        }else if(key=="book:Puck"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HoneyStick(c),.12f));
        }else if(key=="book:Skritch"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SprungBox(c),.12f));
        }else if(key=="book:Arashi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StormJunk(c),.12f));
        }else if(key=="book:Isumi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EndlessKnot(c),.12f));
        }else if(key=="book:Hayate"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PaperCrane(c),.12f));
        }else if(key=="book:Kohaku"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Pinwheels(c),.12f));
        }else if(key=="book:Renmei"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RoofFalls(c),.12f));
        }else if(key=="book:Hotshot"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GaugeBurst(c),.12f));
        }else if(key=="book:Bilge"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BoringHead(c),.12f));
        }else if(key=="book:Cogsworth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CoalTrain(c),.12f));
        }else if(key=="book:Sparky"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ValveParasols(c),.12f));
        }else if(key=="book:Rivnut"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RustWorks(c),.12f));
        }else if(key=="book:Rorik"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CorniceFall(c),.12f));
        }else if(key=="book:Haldur"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ShaleFall(c),.12f));
        }else if(key=="book:Sten"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HillSlide(c),.12f));
        }else if(key=="book:Einar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FirstLight(c),.12f));
        }else if(key=="book:Vigdar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ScreeBird(c),.12f));
        }else if(key=="book:Oakley"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RootBridge(c),.12f));
        }else if(key=="book:Osier"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GreenHeart(c),.12f));
        }else if(key=="book:Wendel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.MatPull(c),.12f));
        }else if(key=="book:Hawthorn"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HedgeKnight(c),.12f));
        }else if(key=="book:Grumble"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SapTap(c),.12f));
        }else if(key=="book:Orok"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FishDrum(c),.12f));
        }else if(key=="book:Nenuk"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EvenCups(c),.12f));
        }else if(key=="book:Hamu"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BeastPanels(c),.12f));
        }else if(key=="book:Pala"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TwistDrum(c),.12f));
        }else if(key=="book:Grumm"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.MotherBear(c),.12f));
        }else if(key=="book:Leonora"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BrokenHarp(c),.12f));
        }else if(key=="book:Edith"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LockedAway(c),.12f));
        }else if(key=="book:Odette"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PipesScream(c),.12f));
        }else if(key=="book:Rosamund"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.WhiteRoses(c),.12f));
        }else if(key=="book:Sybil"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StorkScissors(c),.12f));
        }else if(key=="book:Bondo"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RollingBall(c),.12f));
        }else if(key=="book:Uba"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LogDrum(c),.12f));
        }else if(key=="book:Kemba"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.NightNest(c),.12f));
        }else if(key=="book:Nuru"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BridgeFalls(c),.12f));
        }else if(key=="book:Goro"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ApeChain(c),.12f));
        }else if(key=="book:Toruk"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GlassHornets(c),.12f));
        }else if(key=="book:Keela"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SwallowingSock(c),.12f));
        }else if(key=="book:Azra"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EchoPeaks(c),.12f));
        }else if(key=="book:Drask"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ComingBack(c),.12f));
        }else if(key=="book:Gnaw"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.HoppingLedger(c),.12f));
        }else if(key=="book:Fletcher"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TombRobbers(c),.12f));
        }else if(key=="book:Giblet"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.OtherTeeth(c),.12f));
        }else if(key=="book:Grin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ChargingTable(c),.12f));
        }else if(key=="book:Morsel"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TurnedMeat(c),.12f));
        }else if(key=="book:Krathos"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BoiledSea(c),.12f));
        }else if(key=="book:Pelagos"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ClosingThroat(c),.12f));
        }else if(key=="book:Vissara"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.Undertow(c),.12f));
        }else if(key=="book:Echara"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SilentWaterline(c),.12f));
        }else if(key=="book:Kuul"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SevenDeep(c),.12f));
        }else if(key=="book:Grok"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TwoFists(c),.12f));
        }else if(key=="book:Umbo"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BellyFlop(c),.12f));
        }else if(key=="book:Kragg"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LooseLedge(c),.12f));
        }else if(key=="book:Lug"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GreatClap(c),.12f));
        }else if(key=="book:Ogg"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PatchworkLine(c),.12f));
        }else if(key=="book:Maud"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EbbAndFlow(c),.12f));
        }else if(key=="book:Elowen"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GlassCells(c),.12f));
        }else if(key=="book:Sabine"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FallenStars(c),.12f));
        }else if(key=="book:Heloise"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.InvertedScript(c),.12f));
        }else if(key=="catalog:Human Wizard:4:Static Lock"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StaticHand(c),.12f));
        }else if(key=="book:Korgul"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.KennelRaid(c),.12f));
        }else if(key=="book:Vezran"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SpellMuzzle(c),.12f));
        }else if(key=="book:Durmak"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SnappedLeash(c),.12f));
        }else if(key=="book:Agreth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SoulBowl(c),.12f));
        }else if(key=="book:Xorath"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.IronLeash(c),.12f));
        }else if(key=="book:Sathrion"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BurntPortrait(c),.12f));
        }else if(key=="book:Malveth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StandingGlass(c),.12f));
        }else if(key=="book:Orbazul"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RearingMare(c),.12f));
        }else if(key=="book:Valtheris"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PaleContract(c),.12f));
        }else if(key=="book:Nerazoth"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.EmptyThrones(c),.12f));
        }else if(key=="book:Ruzka"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TripleBarb(c),.12f,CastMode.Close));
        }else if(key=="book:Tukka"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ScoutHedgehog(c),.14f,CastMode.Close));
        }else if(key=="book:Krik"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PinningQuill(c),.16f,CastMode.Close));
        }else if(key=="book:Pokka"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PricklyPear(c),.12f));
        }else if(key=="book:Zurg"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.OpeningThorn(c),.14f,CastMode.Close));
        }else if(key=="book:Drekul"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.AxeRelay(c),.12f,CastMode.Close));
        }else if(key=="book:Hargan"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PlunderStores(c),.16f,CastMode.Close));
        }else if(key=="book:Moktar"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SunChariot(c),.12f));
        }else if(key=="book:Zurgash"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RaidPillory(c),.18f,CastMode.Close));
        }else if(key=="book:Kadjo"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BentCanes(c),.12f,CastMode.Close));
        }else if(key=="book:Mosi"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RiverTeeth(c),.12f,CastMode.Close));
        }else if(key=="book:Ruma"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.VineLog(c),.16f,CastMode.Close));
        }else if(key=="book:Taji"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.GrassMantis(c),.12f));
        }else if(key=="book:Baku"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PitcherPride(c),.12f));
        }else if(key=="book:Torren"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RibGate(c),.12f,CastMode.Close));
        }else if(key=="book:Osric"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.IceCoffins(c),.12f));
        }else if(key=="book:Halvard"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BoneTrap(c),.12f,CastMode.Close));
        }else if(key=="book:Edrin"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ReliquaryLine(c),.06f));
        }else if(key=="book:Morcant"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ManyElbows(c),.12f));
        }else if(key=="book:Gnasher"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ScrapFlail(c),.12f,CastMode.Close));
        }else if(key=="book:Brugg"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.RiverHook(c),.12f,CastMode.Close));
        }else if(key=="book:Riff"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LooseScarecrow(c),.1f));
        }else if(key=="book:Lops"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TroddenRake(c),.12f,CastMode.Close));
        }else if(key=="book:Grizzik"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PawBrand(c),.12f));
        }else if(key=="book:Vance"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BoneMuster(c),.1f));
        }else if(key=="book:Bertram"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.DrownedPike(c),.12f,CastMode.Close));
        }else if(key=="book:Emmett"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TurnpikeArm(c),.12f,CastMode.Close));
        }else if(key=="book:Aldric"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SentryLine(c),.12f));
        }else if(key=="book:Wulfric"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SpineLash(c),.1f));
        }else if(key=="book:Clive"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.FeverBreath(c),.12f));
        }else if(key=="book:Otis"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LeadFeet(c),.18f));
        }else if(key=="book:Wilf"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.StaleLungs(c),.14f));
        }else if(key=="book:Merry"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LastMeal(c),.14f,CastMode.Close));
        }else if(key=="book:Barnaby"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SporeWind(c),.08f));
        }else if(key=="catalog:Scarlet Inquisitor:1:Censure"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.CensorsPen(c),.12f));
        }else if(key=="catalog:Scarlet Inquisitor:2:Accuse"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ChainedLedger(c),.12f));
        }else if(key=="catalog:Scarlet Inquisitor:2:Absolution"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SilverEwer(c),.12f));
        }else if(key=="catalog:Dwarf Rifleman:1:Flintlock"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.LeadBall(c),.1f));
        }else if(key=="catalog:Dwarf Rifleman:2:Sight In"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ApertureShot(c),.1f));
        }else if(key=="catalog:Dwarf Rifleman:2:Powder Shot"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PaperWad(c),.08f));
        }else if(key=="book:Bram"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SecondRound(c),.16f));
        }else if(key=="book:Keldan"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BuckleBore(c),.13f));
        }else if(key=="book:Flint"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.SkipTracer(c),.12f));
        }else if(key=="book:Torvald"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ShootingBlind(c),.12f));
        }else if(key=="book:Dolm"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.PowderKeg(c),.2f));
        }else if(key=="book:Calanthe"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.ResinWick(c),0));
        }else if(key=="book:Nymira"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.TipRain(c),0));
        }else if(key=="book:Thessa"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BudStep(c),0));
        }else if(key=="book:Liora"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BackBloom(c),0));
        }else if(key=="book:Bryony"){
            BookEffects.Add(key,new(key,title,(v,c)=>v.BudLock(c),0));
        }else if(ThreeCasts.TryGetValue(key,out var three)){
            BookEffects.Add(key,new(key,title,three.Build,three.Weight,three.Mode));
        }else {BookEffects.Add(key,drawn);return;}
        BookEffects[key]=WithGrip(key,BookEffects[key]);
        BookEffects.Add("shelf:drawn:"+key,drawn with{Key="shelf:drawn:"+key});
    }

    // The first part is load bearing. The second fits around it. Components
    // have separate pivots, natural highlights and a late luminous edge.
    static void Carve(Sculpt f,Piece parent,string token,bool trim,Vector3 face,Vector3 right,
        Color dark,Color enamel,Color light,float start,float hold,float end,float radius)
    {
        int count=char.IsDigit(token[^1])?token[^1]-'0':1;
        string part=count>1?token[..^1]:token;
        Vector3 O=parent.Origin,Z=SZ,X=right,Y=face;
        float r=radius*(trim?.81f:1);
        float front=trim?.24f:0;
        for(int j=0;j<count;j++){
            float u=count==1?.5f:j/(float)(count-1),x=2*u-1,side=j%2==0?1:-1;
            float a=MathF.Tau*j/count+(trim?.23f:0),w=.77f+.23f*MathF.Cos(j*2.4f);
            Vector3 U=X*MathF.Cos(a)+Z*MathF.Sin(a),V=Z*MathF.Cos(a)-X*MathF.Sin(a);
            Vector3 around=count==1?Vector3.Zero:U*.69f;
            float step=start+.029f*j;
            var colour=j%3==2?enamel.Lerp(dark,.32f):enamel;
            Vector3 P(Vector3 local)=>O+(local+Y*front)*r;
            Piece Set(Piece piece,float wait=0){
                On(piece,parent);
                HcGrow(piece,step+wait,.15f,end,.13f);
                return piece;
            }
            Piece Rod(Vector3 p,Vector3 q,float width,Color color,Shape shape=Shape.Cylinder,Surface paint=Surface.Bronze,float glow=0)
            {
                // The long axis of a chamfered block is X. A cylinder uses Z.
                if(shape!=Shape.BevelBlock)return Set(f.Limb(part,P(p),P(q),r*width,color,paint,glow>0?glow:null,shape));
                var diff=q-p;
                float yaw=Mathf.RadToDeg(Mathf.Atan2(diff.Y,diff.X));
                float pitch=-Mathf.RadToDeg(Mathf.Atan2(diff.Z,new Vector2(diff.X,diff.Y).Length()));
                return Set(f.Add(part,shape,P((p+q)*.5f),r*diff.Length(),r*width,color,paint,new(0,pitch,yaw)));
            }
            Piece Oval(Vector3 pos,Vector3 dir,float width,float height,Color color,Surface paint=Surface.Mint,float glow=0)=>
                Set(f.Ovoid(part,P(pos),dir,width*r,height*r,color,paint,glow>0?glow:null));
            void Edge(Vector3 p,Vector3 q,float width=.046f)=>Rod(p,q,width,light,Shape.Cone,Surface.Plain,.83f);
            void Bend(Vector3 p,Vector3 q,Vector3 mid,float width,Color col,bool taper=false){
                Vector3 prev=p;
                for(int k=1;k<=6;k++){
                    float v=k/6f;
                    var next=p.Lerp(mid,v).Lerp(mid.Lerp(q,v),v);
                    Rod(prev,next,width*(taper?1-.77f*v:1),col);
                    prev=next;
                }
            }
            void Hinge(Piece p,float degrees){
                p.Hinge=Y;
                float t=Math.Max(.17f,hold-step);
                p.Turn.AddRange([(0,-degrees*.48f),(t*.68f,-degrees*.48f),(t,degrees),(t+.155f,degrees*.34f)]);
            }
            switch(part){
                case "fang":case "thorn":case "tooth":case "spike":case "horn":case "claw":case "hook":case "pincer":case "rib": {
                    float reach=part switch{"horn"=>1.54f,"rib"=>1.4f,"claw"=>1.19f,"pincer"=>.99f,"tooth"=>.59f,_=>.89f};
                    float curl=part switch{"hook"=>.86f,"claw"=>.63f,"horn"=>.51f,"pincer"=>.67f,"rib"=>.89f,"spike"=>0,_=>.24f};
                    var d=part is "rib" or "pincer" or "hook"?X*side:part=="thorn"?U:Z;
                    var across=part is "rib" or "pincer" or "hook"?Z:X;
                    Vector3 p=part=="thorn"?U*.2f:across*x*.76f-d*.45f;
                    var k=p+d*reach*.62f+across*curl*.8f;
                    var q=k+d*reach*(part=="hook"?-.13f:.39f)-across*curl;
                    float breadth=part=="tooth"?.33f:part=="horn"?.38f:part=="rib"?.13f:.22f;
                    Rod(p,k,breadth,dark,Shape.Cylinder,Surface.Ivory);
                    Oval(k,d,breadth*1.08f,breadth,colour);
                    var tip=Rod(k,q,breadth,colour,Shape.Cone,Surface.Ivory);
                    if(part is "hook" or "pincer" or "claw")Hinge(tip,side*25);
                    Edge(k+Y*breadth*.51f,q);
                    break;
                }
                case "ring":case "rim":case "cuff":case "boss":case "disc":case "seal":case "wheel":case "socket":case "coin":case "bore":case "eye":case "void": {
                    float size=count>1?Math.Min(.64f,1.55f/count+.11f):part=="coin"?.48f:.88f;
                    var center=around;
                    float thick=part=="rim"?.048f:part=="cuff"?.24f:.107f;
                    if(part is "disc" or "seal" or "coin" or "boss" or "eye" or "void")
                        Oval(center,Y,size*1.83f,part=="eye"?size*1.32f:.24f,part=="void"?dark:colour,part=="seal"?Surface.Carving:Surface.Bronze);
                    if(part is "bore" or "socket" or "cuff")
                        Rod(center-Y*.56f,center+Y*.07f,size*1.62f,dark,Shape.Cylinder,Surface.Flute);
                    if(part=="eye"){
                        Oval(center+Y*size*.59f,Z,size*.38f,size*1.03f,dark);
                        Edge(center+Y*size*.81f,center+Y*size*.81f+Z*.31f,.13f);
                    }
                    int sides=count>=4?8:14;
                    for(int k=0;k<sides;k++){
                        Vector3 R(int n)=>center+Y*.156f+size*(X*MathF.Cos(n*MathF.Tau/sides)+Z*MathF.Sin(n*MathF.Tau/sides));
                        Rod(R(k),R(k+1),thick,part=="ring"?colour:dark);
                        if(part=="wheel"&&k%2==0)Rod(center,R(k),.084f,colour);
                        if(part is "seal" or "coin" or "void" or "rim"&&k%3==0)Edge(R(k)+Y*.04f,R(k+1)+Y*.04f,.075f);
                    }
                    break;
                }
                case "quill":case "wing":case "leaf":case "feather":case "fur":case "scale":case "shell":case "veil":case "film":{
                    var d=part switch{"wing"=>(X*side+Z*.61f).Normalized(),"fur"=>(Z+X*x*.4f).Normalized(),"veil"=>-Z,"scale"=>-Z,_=>U};
                    var cross=Y.Cross(d);
                    var p=part is "fur" or "scale" or "veil"?X*x*.78f-d*.32f:part=="wing"?Z*x*.28f:d*.18f;
                    float wide=part switch{"quill"=>.115f,"fur"=>.19f,"wing"=>.47f,"shell"=>.86f,"veil"=>.48f,_=>.35f};
                    float len=part=="wing"?1.37f:part=="quill"?1.27f:(.98f*w);
                    var q=p+d*len;
                    var vane=Rod(p,q,wide,colour,part is "shell" or "scale"?Shape.BevelBlock:Shape.Cone,part=="fur"?Surface.Bark:Surface.Mint);
                    if(part=="wing")Hinge(vane,side*-33);
                    if(part=="leaf"||part=="wing"||part=="feather"){
                        for(int k=1;k<=4;k++){
                            var tip=p.Lerp(q,.14f*k);
                            Hinge(Rod(tip,tip+d*.53f+cross*(.28f-k*.026f),wide*.61f,colour,Shape.Cone),side*15);
                        }
                    }
                    if(part is "film" or "veil" or "shell")Oval(p.Lerp(q,.49f),d,wide*1.6f,len,light,Surface.Silk,.28f);
                    Edge(p+Y*wide*.5f,q,.05f);
                    break;
                }
                case "chain":case "web":case "thread":case "coil":case "braid":case "wire":case "fuse":case "wick":case "band":case "vein":case "silk":case "sash":{
                    float loops=part=="coil"?2.56f:part=="braid"?1.52f:part=="sash"?.65f:.41f;
                    float thick=part switch{"silk"=>.088f,"wire"=>.043f,"band"=>.174f,"sash"=>.19f,"thread"=>.033f,_=>.083f};
                    Vector3 Path(float t){
                        float phase=a+t*loops*MathF.Tau;
                        return part=="web"?U*t*1.21f:part=="chain"?around+X*(t-.5f)*.31f+Z*MathF.Sin(t*MathF.Tau)*.21f:
                            X*(2*t-1)+Z*MathF.Sin(phase)*.43f+Y*.46f*MathF.Cos(phase);
                    }
                    int countLinks=part=="coil"?19:9;
                    for(int k=0;k<countLinks;k++){
                        var p=Path(k/(float)countLinks);var endPoint=Path((k+1f)/countLinks);
                        Rod(p,endPoint,thick,k%3==0?dark:colour);
                        if(part is "web" or "vein"&&k%3==1)Edge(p,p+V*.29f);
                        if(part=="fuse"||part=="wick"||part=="thread"||part=="silk")Edge(p+Y*.04f,endPoint+Y*.04f);
                    }
                    if(part is "web" or "chain")Rod(U*.76f,U.Rotated(Y,MathF.Tau/count)*.76f,.057f,colour);
                    if(part=="fuse"||part=="wick")Oval(Path(1),Z,.18f,.45f,light,Surface.Flame,.94f);
                    break;
                }

                case "arch":case "plank":case "beam":case "bar":case "log":case "brick":case "slab":case "plate":case "pole":case "flag":case "carpet":case "cart":case "boot":case "shoulder":{
                    var baseAt=X*x*.87f-Z*.75f;
                    bool timber=part is "plank" or "log" or "cart" or "beam";
                    Surface surf=timber?Surface.Plank:part is "slab" or "brick" or "arch"?Surface.Masonry:Surface.Carving;
                    if(part=="arch"){
                        var p=baseAt+X*.18f;var q=baseAt-X*.18f;
                        if(count==1){p+=X*.65f;q-=X*.65f;}
                        Rod(p,p+Z,.23f,dark,Shape.BevelBlock,surf);Rod(q,q+Z,.23f,dark,Shape.BevelBlock,surf);
                        Bend(p+Z,q+Z,baseAt+Z*2.12f,.24f,colour);break;
                    }
                    if(part=="flag"||part=="carpet"){
                        var anchor=baseAt+Z*1.72f;
                        if(part=="flag")Rod(baseAt,anchor+Z*.12f,.103f,dark);
                        for(int k=0;k<9;k++){
                            var pos=anchor+X*(k*.136f-.61f)+Y*.11f*MathF.Sin(a+k*.86f);
                            Hinge(Rod(pos,pos-Z*(1.36f-.45f*MathF.Abs(k-4)/4),.185f,k%4==0?dark:colour,Shape.BevelBlock,Surface.Carving),14);
                            Edge(pos,pos-Z*.58f);
                        }
                        break;
                    }
                    if(part=="cart"){
                        Rod(-X*.88f-Z*.32f,X*.88f-Z*.32f,.54f,dark,Shape.BevelBlock,surf);
                        for(int s=-1;s<=1;s+=2){
                            var pos=X*s*.66f;
                            Rod(pos-Z*.42f,pos*1.39f+Z*.64f,.21f,colour,Shape.BevelBlock,surf);
                            Oval(pos-Z*.63f+Y*.24f,Y,.69f,.24f,colour);
                        }
                        break;
                    }
                    float thick=part switch{"pole"=>.104f,"plank"=>.25f,"bar"=>.165f,"slab"=>.53f,"plate"=>.48f,"brick"=>.38f,"shoulder"=>.79f,_=>.31f};
                    var head=baseAt+Z*(part=="brick"?.61f:part=="pole"?1.93f:1.47f*w);
                    if(part=="beam"||part=="log"||part=="brick"){baseAt=-X*.91f+Z*x*.74f;head=baseAt+X*(part=="brick"?1.48f:1.85f);}
                    if(part=="boot")Rod(baseAt,baseAt+X*.79f,.53f,dark,Shape.BevelBlock,surf);
                    Rod(baseAt,head,thick,colour,part is "log" or "pole"?Shape.Cylinder:Shape.BevelBlock,surf);
                    Oval(head,Y,thick*1.12f,thick,dark,Surface.Stud);
                    Edge(baseAt+Y*thick*.5f,head+Y*thick*.5f);
                    break;
                }
                case "slit":case "line":case "scar":case "crack":case "seam":case "split":case "bolt":case "spark":case "trail":case "slash":case "cut":case "chalk":case "notch": {
                    var tangent=part switch{"slash"=>(Z+X*side).Normalized(),"cut"=>X,"seam"=>Z,"slit"=>Z,"line"=>X,_=>U};
                    var startAt=part is "slash" or "cut" or "seam" or "line"?Y.Cross(tangent)*x*.6f-tangent*.92f:U*.08f;
                    float len=part switch{"spark"=>.76f,"notch"=>.47f,"bolt"=>1.43f,"cut" or "slash" or "line" or "seam"=>1.9f,_=>1.09f};
                    float stepOut=part is "crack" or "bolt" or "scar" or "split"?.185f:.02f;
                    var prev=startAt;
                    for(int k=1;k<=4;k++){
                        var q=startAt+tangent*(len*k*.25f)+Y.Cross(tangent)*(k%2==0?-stepOut:stepOut);
                        Rod(prev,q,part=="chalk"?.14f:.082f,colour,Shape.BevelBlock);
                        Edge(prev+Y*.055f,q+Y*.055f,.078f);
                        if(part is "split" or "bolt"&&k==2)Edge(q,q+tangent*.34f+Y.Cross(tangent)*.29f,.072f);
                        prev=q;
                    }
                    break;
                }
                case "knuckle":case "jaw":case "beak":case "hoof":case "toe":case "neck":case "spine":case "joint":case "bone":{
                    var startAt=X*x*.74f-Z*.43f;
                    float size=part switch{"toe"=>.19f,"knuckle"=>.31f,"joint"=>.27f,"neck"=>.4f,_=>.32f};
                    if(part is "jaw" or "beak"){
                        var joint=Z*x*.43f-X*.56f;
                        Hinge(Rod(joint,joint+X*1.29f+Z*side*.39f,.41f,colour,Shape.Cone,Surface.Ivory),side*-21);
                        Oval(joint,X,.46f,.52f,dark);
                        if(part=="jaw")for(int k=0;k<4;k++){
                            var root=joint+X*(.22f+k*.21f)+Z*side*.15f;
                            Rod(root,root-Z*.27f*side,.14f,colour,Shape.Cone,Surface.Ivory);
                        }
                        break;
                    }
                    if(part=="spine"||part=="joint"){startAt=Z*x*.74f;size*=1.5f;}
                    var q=startAt+Z*(part=="neck"?1.29f:part=="bone"?1.17f:part=="joint"?.21f:.61f);
                    Rod(startAt,q,size*.82f,colour,Shape.Cylinder,Surface.Ivory);
                    Oval(startAt,X,size*1.24f,size*1.52f,dark);
                    Oval(q,Y,size*1.41f,size*1.24f,colour,Surface.Stud);
                    if(part=="hoof"||part=="toe")Rod(startAt,startAt-Z*.33f+Y*.23f,size*1.3f,colour,Shape.BevelBlock);
                    if(part=="spine")Rod(q,q+X*.63f,size*.52f,colour,Shape.Cone);
                    break;
                }
                case "acid":case "sac":case "boil":case "bead":case "egg":case "bulb":case "purse":case "drop":case "spore":case "smoke":case "dust":case "ash":case "grit":case "slug": {
                    float size=part switch{"egg"=>.93f,"sac"=>.76f,"bulb"=>.63f,"purse"=>.77f,"boil"=>.51f,"bead"=>.23f,"slug"=>.39f,"smoke"=>.46f,"dust" or "grit"=>.14f,_=>.28f};
                    size*=w;
                    var center=around+Y*MathF.Cos(j*2.4f)*.13f;
                    var bulb=Oval(center,Z,size,size*(part=="egg"||part=="purse"?1.42f:1.05f),colour,part=="purse"?Surface.Carving:Surface.Mint);
                    if(part is "purse" or "bulb" or "sac")Rod(center+Z*size*.55f,center+Z*size*.75f,.285f,dark);
                    if(part is "acid" or "drop" or "slug")Rod(center,center+U*(size*1.88f),size*.81f,colour,Shape.Cone);
                    if(part is "spore" or "boil" or "egg")for(int m=0;m<3;m++)
                        Oval(center+Y*.4f*size+V*(m-1)*size*.26f,Y,size*.24f,size*.29f,dark);
                    if(part is "dust" or "ash" or "smoke" or "grit"){
                        bulb.Travel=(U*.45f+Z*.34f)*r;
                        Brief(On(f.Light("Floating matter",P(center),size*3.9f*r,colour,Surface.Smoke,.58f),parent),step,end-step,.45f);
                    }
                    else Oval(center+Y*size*.38f,Z,size*.47f,size*.67f,light,Surface.Plain,.54f);
                    break;
                }
                case "curl":case "gust":case "echo":case "stream":case "crescent":case "flame":case "nest":{
                    float bend=part=="crescent"?1.82f:part=="nest"?1.4f:part=="stream"?.6f:1.16f;
                    var p=part=="flame"?X*x*.65f-Z*.69f:U*.28f-V*.89f;
                    var q=part=="flame"?p+Z*1.47f+X*.25f:U*.28f+V*.89f;
                    var mid=part=="flame"?p+Z*.82f-X*side*.42f:U*bend;
                    Bend(p,q,mid,part=="nest"?.093f:.18f,colour,true);
                    Bend(p+Y*.055f,q,mid+Y*.13f,.06f,dark,true);
                    Edge(mid.Lerp((p+q)*.5f,.5f)+Y*.12f,q,.11f);
                    if(part=="flame"||part=="gust")Oval(p.Lerp(q,.52f),q-p,.39f,1.36f,light,Surface.Flame,.59f);
                    break;
                }
                case "nail":case "rust":case "chip":case "shard":case "stud":case "frost":case "twig":{
                    var p=around*.66f;
                    float reach=part switch{"stud"=>.22f,"twig"=>.84f,"nail"=>.77f,"chip"=>.38f,"rust"=>.29f,_=>.69f};
                    var q=p+U*reach*w;
                    float width=part=="nail"?.125f:part=="chip"?.32f:part=="twig"?.094f:.21f;
                    Rod(p,q,width,colour,part=="rust"||part=="chip"?Shape.BevelBlock:Shape.Cone,Surface.Mint);
                    if(part=="nail"||part=="stud")Oval(p,Y,.24f,.16f,dark,Surface.Stud);
                    if(part=="frost"||part=="twig"){
                        for(int k=-1;k<=1;k+=2)Rod(p.Lerp(q,.45f),q+V*k*.22f,.09f,colour,Shape.Cone);
                    }
                    Edge(p+Y*.12f,q);
                    break;
                }
                default:throw new InvalidDataException("Unknown sculpt part "+part);
            }
        }
    }

    float RenderScore(Casting c,string key,string path,string primary,string secondary,string finish,bool support,bool proc,float weight,int slot,int hits,string? drawing=null,string? contact=null)
    {
        var (dark,mid,hot,native)=Pigments[finish];
        float hit=c.Contact,lead=Math.Min(hit-.025f,slot==1?.62f:slot==2?.96f:1.32f),born=hit-lead;
        float stageStart=.05f*lead,go=.64f*lead,fly=lead-go;
        float hold=slot==1?.23f:slot==2?.46f:.57f;
        float size=slot==1?.64f:slot==2?.73f:.88f;
        bool travels=path is "dart" or "lob" or "drill" or "snake" or "spit" or "arc" or "drag" or "tide";
        bool earth=path is "raise" or "sprout" or "sink" or "roll";
        bool physical=path is "hook" or "cleave" or "charge" or "flurry" or "lunge" or "bite" or "slam";
        c.Beats(born+lead*.46f,born+go,hit+.09f,hit+hold+.42f);
        // Original client touches are accents, only when the specific
        // material and direction are a match. Avoid a misleading heal or hit.
        if(!support&&travels&&native!=100&&finish is "coal" or "cold" or "arc" or "night"){
            Kits.Sound(this,native,"cast",c.Clock.Real(born+go),-15);
            Kits.Sound(this,native,"impact",c.Clock.Real(hit),-10);
        }
        if(!support&&physical&&finish is "stone" or "iron" or "sand")
            Kits.Sound(this,100,"cast",c.Clock.Real(hit-.22f),-13);
        var face=HcCam(c);var side=new Vector3(-face.Y,face.X,0);
        var (p,d,left)=HcFrame(c);
        Vector3 hand=p+d*.66f;
        if(travels&&!proc){
            var charge=c.Stage(born,c.Centre);
            HcCharge(charge,c,hand,mid,hot,go);
        }
        if(earth&&!support&&!proc)Quake(c,born+lead*.24f,.045f,.13f);
        if(key=="book:Ember")BurnLane(c,mid,hot);
        int index=0;
        foreach(int m in c.Marks){
            var world=Places[m];
            var floor=W(world-c.Centre);
            var chest=HcChest(c,m);
            var anchor=chest+face*(physical?.77f:.46f);
            if(support&&!travels&&!earth)anchor+=side*(index%2==0?.72f:-.72f)+SZ*.19f;
            float scale=size*(c.Marks.Length>1?.79f:1);
            if(drawing!=null)scale*=slot==1?1.24f:slot==2?1.14f:1.09f;
            if(physical)scale*=drawing==null?1.28f:1.04f;
            if(drawing!=null&&physical)anchor-=SZ*.24f;
            if(key=="catalog:Sea Giant:1:Anchor Blow"&&drawing!=null)anchor+=side*.51f+face*.56f;
            if(key=="book:Edmund"&&drawing!=null)anchor=chest-face*.47f;
            if(key=="book:Isarn"&&drawing!=null)anchor=chest-face*.39f;
            Vector3 ground=floor;
            if(earth){
                var open=K9Open(world,1.7f,-K9Dir(c));
                ground=W(open-c.Centre);
                var below=c.Stage(born,open);
                Ground(below,Vector3.Zero,scale*3.25f,mid,hot,finish=="brine",lead+hold+.31f);
            }
            var f=c.Stage(born,c.Centre);
            Vector3 source=hand;
            if(proc||m==c.Who.Id)source=anchor+side*1.33f+SZ*.36f;
            float sign=index++%2==0?1:-1;
            Vector3 PathAt(float u){
                float crest=MathF.Sin(MathF.PI*u);
                Vector3 aim=source.Lerp(anchor,u);
                Vector3 start=anchor-d*1.34f+SZ*.39f;
                return path switch{
                    "dart"=>source.Lerp(anchor,u*u)+SZ*.23f*crest,
                    "spit"=>aim+SZ*crest*.86f+left*(.34f*crest*sign),
                    "lob"=>aim+SZ*(1.48f*crest),
                    "arc"=>aim+left*(1.63f*sign*crest)+SZ*.69f*crest,
                    "snake"=>aim+left*(.72f*crest*MathF.Sin(8*u))+SZ*(crest*.51f),
                    "drill"=>aim+crest*(left*MathF.Sin(15*u)+SZ*MathF.Cos(15*u))*.29f,
                    "drag"=>anchor.Lerp(source,u)+SZ*crest*.55f,
                    "tide"=>aim with{Z=.39f+u*.47f+crest*.26f},
                    "lift" when key=="book:Isarn"&&drawing!=null=>anchor+SZ*(u-.46f),
                    "lift"=>floor+SZ*(.25f+u*1.21f)+face*.45f,
                    "raise"=>ground+SZ*(-1.28f+(u<.075f?0:2.25f*Math.Min(1,u*2.9f))),
                    "sprout"=>ground+SZ*(.04f+u*.87f),
                    "sink"=>ground+SZ*(1.3f-u*u*1.06f),
                    "roll"=>ground+SZ*.78f+d*(u-1)*2.4f,
                    "fall"=>anchor+SZ*(1-u*u)*1.38f+side*.61f*(1-u),
                    "wheel"=>anchor+side*(u-.5f)*1.24f,
                    "fan"=>anchor+face*.24f-SZ*.28f+SZ*.58f*u,
                    "drape"=>anchor+SZ*(1-u)*.92f-side*.39f,
                    "weld"=>anchor+Yard(u),
                    "orbit"=>anchor+side*.88f*MathF.Cos(5*u)+face*.63f*MathF.Sin(5*u),
                    "pulse"=>anchor+SZ*.13f*crest,
                    "clamp"=>anchor+face*.14f+SZ*(1-u)*.45f,
                    "split"=>anchor+side*1.2f*sign*(1-u),
                    "sweep"=>anchor+side*(u-.5f)*2.44f+SZ*.32f*crest,
                    "slam"=>anchor+SZ*(1-u*u)*1.38f,
                    "hook"=>anchor+side*(1-u)*1.06f+SZ*.76f*crest,
                    "cleave"=>anchor+side*(.65f-u)*1.78f+SZ*(.6f-u)*1.43f,
                    "bite"=>anchor-d*(1-u)*.77f+SZ*.36f*crest,
                    "flurry"=>anchor+side*MathF.Sin(9*u)*.54f+SZ*(1-u)*.53f,
                    "lunge"=>start.Lerp(anchor,u*u),
                    "charge"=>floor+SZ*.62f+d*2.37f*(u-1),
                    _=>throw new InvalidDataException("Unknown sculpt path "+path)
                };
            }
            Vector3 Yard(float u)=>face*.26f+SZ*.17f*MathF.Sin(2*MathF.PI*u);
            float move=earth||path is "orbit" or "lift" or "weld"?.1f*lead:go;
            float stop=lead+(travels?.058f:hold*.81f);
            var carrier=HcRide(f,"Assembled "+primary,PathAt,0,move,lead-move);
            var origin=carrier.Origin;
            float spin=path switch{
                "wheel"=>6.28f,"drill"=>9.42f,"roll"=>-5.04f,"flurry"=>2.94f,"sweep"=>-1.7f,
                "arc"=>1.74f,"snake"=>-2.6f,"hook"=>2.14f,"cleave"=>-.96f,"fall"=>1.36f,
                "drape" when key=="book:Edmund"=>0,
                "fan"=>.75f,"drape"=>-.44f,"clamp"=>-.71f,"orbit"=>3.14f,"split"=>-1.57f,_=>0};
            carrier.Animate=(p,t)=>{
                float u=Math.Clamp((t-move)/(lead-move),0,1);
                float leave=Math.Clamp((t-lead)/hold,0,1);
                float scalePulse=path switch{"sprout"=>.1f+.9f*u,"weld"=>1.23f-.29f*u,"pulse"=>1+.21f*MathF.Sin(t*15),
                    "clamp"=>1.54f-.8f*u,"fan"=>.55f+u*.58f,"sink"=>1.19f-.59f*u,_=>1};
                p.Node.Basis=new Basis(face,spin*u).Scaled(Vector3.One*(scalePulse*(1-leave*.72f)));
                if(earth)p.Node.Position-=SZ*(leave*1.27f);
                else if(path=="lift")p.Node.Position+=SZ*leave*.51f;
            };
            HcLamp(carrier,c,mid,slot==1?2.2f:3.8f,index>1?1.1f:2.24f,.1f,lead+.08f);
            if(drawing==null)Carve(f,carrier,primary,false,face,side,dark,mid,hot,stageStart,lead,stop,scale);
            else DrawForms(f,carrier,drawing,face,side,dark,mid,hot,move,lead,stop,scale);
            if(key=="book:Pickles"){
                // Two complete wheels leave their axles at contact. They
                // inherit momentum, bounce once and then roll apart.
                foreach(int s in new[]{-1,1}){
                    var axle=(side*s*.66f-SZ*.62f+face*.42f)*scale;
                    var hub=On(f.Hub("Axle",origin+axle),carrier);
                    Carve(f,hub,"wheel",true,face,side,mid,hot,hot,stageStart+.07f,lead,lead-.035f,scale*.64f);
                    var start=PathAt(1)+axle;
                    Vector3 Bounce(float u){
                        float b=u<.61f?MathF.Sin(u/.61f*MathF.PI):.39f*MathF.Sin((u-.61f)/.39f*MathF.PI);
                        return start+side*s*u*1.76f+face*u*.63f+SZ*(b*1.19f+u*.16f);
                    }
                    var wheel=HcRide(f,"Loose rim",Bounce,lead-.044f,lead,.72f);
                    wheel.Animate=(p,t)=>p.Node.Basis=new Basis(face,s*t*11.7f);
                    Carve(f,wheel,"wheel",true,face,side,mid,hot,hot,lead-.11f,lead+.41f,lead+.74f,scale*.73f);
                    Brief(f.Floor("Rut",Bounce(.61f) with {Z=.105f},.98f,mid,Surface.Fracture,.84f),lead+.43f,.27f);
                }
            }else if(drawing==null)Carve(f,carrier,secondary,true,face,side,mid,dark.Lerp(hot,.46f),hot,stageStart+.067f,lead,stop,scale);
            var heart=HcGrow(On(f.Light("Core light",origin,scale*.98f,hot,Surface.Spark,.58f),carrier),.17f,.16f,stop);
            heart.Sparks=(hot,travels?29:13,.78f,slot==1?.69f:.96f);
            if(travels||physical){
                HcWake(f,"Material wake",PathAt,move,lead-move,travels?16:7,scale*.71f,mid,dark);
                for(int j=0;j<5;j++){
                    float at=.18f+j*.157f;
                    var point=PathAt(at);
                    var landing=point with{Z=.07f};landing+=left*(.4f*MathF.Sin(j*9.3f));
                    var flake=f.Limb("Spent fragment",point,point+SZ*(.14f+.03f*j),.084f,mid,Surface.Mint,kind:Shape.Cone);
                    Sculpt.Arc(flake,point,landing,.28f,8);
                    Brief(flake,move+at*(lead-move),.51f);
                }
            }
            var residue=f.Floor("Residue",floor+SZ*.108f,scale*3.35f,mid,support?Surface.Wave:earth?Surface.Fracture:Surface.Stud,.78f);
            Brief(residue,lead-.045f,hold+.31f,.24f);
            var impact=world+Vector3.Up*SpEyes(m)*.56f+(Camera.Position-world).Normalized()*.55f;
            if(!support&&travels&&finish is "coal" or "cold" or "arc" or "night")
                Kits.Particles(this,native,"impact",finish switch{"coal"=>3,"cold"=>2,_=>0},5,impact,c.Clock.Real(hit),c.K,c.Tone);
            if(!support&&physical&&finish is "stone" or "iron" or "sand")
                Kits.Particles(this,100,"cast",0,5,world+Vector3.Up*.1f,c.Clock.Real(hit),c.K,c.Tone);
            var pulse=c.Stage(hit-.033f,impact);
            if(!support)HcBurst(c,impact,hit,weight*7,slot==1?4:10);
            Brief(pulse.Light("Contact",Vector3.Zero,scale*(support?1.66f:3.25f),hot,support?Surface.Corona:Surface.Starburst,.92f),0,.32f,.41f);
            FinishStroke(pulse,finish,side,scale,mid,hot,support);
            if(!support){
                HcLamp(pulse.Hub("Strike lamp",SZ*.31f),c,hot,2.8f,1.94f,.01f,.27f);
                Brief(pulse.Ovoid("Hot center",Vector3.Zero,SZ,.59f*scale,.89f*scale,hot,Surface.Plain,.92f),.03f,.23f,.63f);
                for(int strike=1;strike<hits;strike++){
                    float beat=hit+strike*.168f,flip=strike%2==0?1:-1;
                    var echo=c.Stage(beat-.104f,impact);
                    if(key=="book:Gervais"){
                        var high=SZ*(strike*.53f-.19f);
                        var bell=Brief(echo.Floor("Compression",high,3.34f+.44f*strike,hot,Surface.Wave,.96f),.065f,.47f,.07f);
                        bell.Travel=SZ*.53f;
                        Brief(echo.Light("Pressure crest",high,1.94f,mid,Surface.Corona,.9f),.115f,.36f,.1f);
                        Quake(c,beat,.064f+.031f*strike,.109f);
                        continue;
                    }
                    if(key=="book:Slag"){
                        var hub=echo.Hub("Second bite",side*.32f);
                        Carve(echo,hub,"jaw2",false,face,side,dark,mid,hot,0,.108f,.39f,scale*.89f);
                        Carve(echo,hub,"fang6",true,face,side,mid,dark,hot,0,.108f,.38f,scale*.87f);
                        HcBurst(c,impact,beat,.89f,7);
                        continue;
                    }
                    var axis=(side*flip+SZ*.71f).Normalized();
                    var slash=echo.Limb("Returning cut",axis*.93f,axis*1.68f,.15f,mid,Surface.Mint,kind:Shape.Cone);
                    slash.Travel=-axis*1.71f;
                    Brief(slash,0,.205f);
                    Brief(echo.Light("Strike "+(strike+1),Vector3.Zero,scale*2.17f,hot,Surface.Starburst,.97f),.09f,.24f);
                    HcBurst(c,impact,beat,.72f,5);
                    if(index==1)Quake(c,beat,weight*.53f,.105f);
                }
            }
            if(contact!=null){
                var release=pulse.Hub("Release",Vector3.Zero);
                release.Animate=(p,t)=>{
                    float u=Math.Clamp(t/.48f,0,1);
                    p.Node.Basis=new Basis(face,(support?-.49f:.53f)*u).Scaled(Vector3.One*(.42f+.89f*u));
                    p.Node.Position+=SZ*((support?.64f:.22f)*u);
                };
                DrawForms(pulse,release,contact,face,side,dark,mid,hot,.03f,.21f,.55f,scale);
            }
            else for(int j=0;j<(slot==1?5:9);j++){
                float a=j*2.39996f;
                var r=side*MathF.Cos(a)+SZ*MathF.Sin(a);
                var splinter=pulse.Limb("Afterglint",r*.14f,r*(.37f+.08f*(j%4)),.08f,hot,Surface.Plain,.89f,Shape.Cone);
                splinter.Travel=support?SZ*.89f+r*.35f:r*(1.13f*scale);
                Brief(splinter,j*.013f,.36f+.038f*(j%3),.25f);
            }
        }
        return born+go;
    }
}
