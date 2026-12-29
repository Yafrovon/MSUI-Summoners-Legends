using Godot;
using War;
namespace ScrollsAndSlots;

// Study fixtures for Agent Three's families. Each states what the rule needs to be true before the cast.
public partial class WarGame
{
    static readonly HashSet<string> ThreePassives=["book:Mord","book:Bryn","book:Rusk","book:Cairn","book:Orin","book:Slate","book:Ixi","book:Nelra","book:Zephi","book:Aven","book:Vusk",
        "book:Luxis","book:Rune","book:Vint","book:Lazuli","book:Noct","book:Knell","book:Rook","book:Grist","book:Cair","book:Varn"];
    bool ThreeSkipped(string key)=>ThreePassives.Contains(key)&&Arg("condition")=="off";
    static string ThreeFamily(string caption)=>caption.Split("   /")[0];
    // Once per film slot, straight after the body appears.
    void ThreeOutfit(string caption,int kind)
    {
        int id=fight!.Fighters.First(f=>!f.Enemy&&f.Kind==kind).Id;
        switch(ThreeFamily(caption)){
            case "Troll Headhunter":valley.ThreeHuntingSpear(id);break;
            // The packed model also draws three spare figures that belong to its death effect.
            case "Ethereal":valley.ThreeUndress(id,"Mesh2","Mesh3","Mesh4");break;
            case "Goblin Sapper":valley.ThreeDyeCrest(id);break;
            case "Wisp":valley.ThreeKindle(id);break;
            case "Bone Golem":valley.ThreeUpright(id);break;
        }
    }
    // Just before the cast. May replace the marks when the rule chooses its own recipient.
    void ThreeFixture(string key,string caption,Fighter caster,ref int[] marks)
    {
        var foes=fight!.Fighters.Where(f=>f.Enemy&&f.Alive).ToArray();
        var allies=fight.Fighters.Where(f=>!f.Enemy&&f.Alive).ToArray();
        var state=Arg("condition");
        var study=new Valley.ThreeCase(state,Arg("awakened")=="yes",foes.Select(f=>f.Id).ToArray(),allies.Select(f=>f.Id).ToArray(),caster.Id);
        int marks0=marks[0];
        switch(ThreeFamily(caption)){
            case "Troll Headhunter":
                study.Hosts=state=="off"?[]:state=="resist"?[foes[0].Id]:study.Foes;
                if(key=="book:Maza"){
                    allies[^1].Hp=Math.Max(1,allies[^1].Max/4);
                    study.Pick=allies.MinBy(a=>(float)a.Hp/a.Max)!.Id;
                }
                if(key=="book:Ruljin")foes[0].Hp=Math.Max(1,foes[0].Max/(state=="off"?1:4));
                break;
            case "Water Elemental":
                // Unhurt allies overflow. The rule's second recipient is the lowest other ally.
                foreach(var a in allies)a.Hp=state=="off"?Math.Max(1,a.Max/3):(int)(a.Max*.9f);
                var other=allies.Last(a=>a.Id!=marks0);
                if(key is "book:Rill" or "book:Soro")other.Hp=Math.Max(1,other.Max/4);
                study.Pick=key=="book:Etris"?-1:other.Id;
                if(key=="book:Neru"){var saved=allies.First(a=>a.Id==marks0);saved.Hp=(int)(saved.Max*(state=="off"?.7f:.2f));}
                break;
            case "Gryphon":
                // A blow is on its way to the lifted ally unless the turn stays quiet. With nobody else left the Gryphon keeps it.
                if(key.StartsWith("book:")&&state=="resist"){
                    // They only leave the stage. A shared line for this kind still looks up a second living ally.
                    foreach(var a in allies.Where(a=>a.Id!=caster.Id))valley.ThreeAbsent(a.Id);
                    study=study with{Allies=[caster.Id]};marks=[caster.Id];
                }
                break;
            case "Infernal":
                // Off means the Infernal has no plate left. Cindor needs something to heal, and Mord answers the anchor.
                if(key=="book:Cindor")caster.Hp=Math.Max(1,(int)(caster.Max*.3f));
                if(key=="book:Mord"){marks=[foes[0].Id];if(state=="resist")foes[0].Hp=Math.Max(1,foes[0].Max/10);}
                break;
            case "Ogre Magus":
                // Off leaves one foe standing, so the echo has nobody and pays the caster instead. Bad Temper has no trouble to pass on.
                if(state=="off"&&key.StartsWith("book:")){
                    foreach(var gone in foes.Where(o=>o.Id!=marks0)){gone.Hp=0;valley.ThreeAbsent(gone.Id);}
                    study=study with{Foes=[marks0]};
                }
                else study=study with{Foes=[marks0,..study.Foes.Where(o=>o!=marks0)]};
                if(key=="book:Moggu")caster.Hp=Math.Max(1,(int)(caster.Max*.4f));
                break;
            case "Centaur Windcaller":
                // The first mark gives the longer bar. Alone (off, or resist for Mereh, whose off is a small trade) only the shield is left.
                if(key.StartsWith("book:")&&state==(key=="book:Mereh"?"resist":"off")){
                    foreach(var a in allies.Where(a=>a.Id!=caster.Id)){a.Hp=0;valley.ThreeAbsent(a.Id);}
                    study=study with{Allies=[caster.Id]};marks=[caster.Id];
                }
                else if(marks.Length>1){int m0=marks[0],m1=marks[1];study.Pick=allies.Where(a=>a.Id==m0||a.Id==m1).MinBy(a=>a.Speed)!.Id;}
                break;
            case "Dragonhawk":
                // Off: nobody takes a bonus turn while the road lies open. Resist, for Ember only: the runner has crossed before.
                if(key=="book:Lyren"){var weak=allies.First(a=>a.Id!=caster.Id);weak.Hp=Math.Max(1,(int)(weak.Max*.25f));study.Pick=weak.Id;}
                break;
            case "Great Stag":
                // Off: nobody was healed since the last book, so nothing is remembered. Resist, for Halo only: the ally starts above thirty percent.
                if(key.StartsWith("book:")){
                    foreach(var a in allies)a.Hp=Math.Max(1,(int)(a.Max*.6f));var least=key=="book:Halo"?allies.First(a=>a.Id==marks0):allies.First(a=>a.Id!=caster.Id);
                    least.Hp=Math.Max(1,(int)(least.Max*(key=="book:Halo"&&state=="resist"?.5f:.18f)));study.Pick=least.Id;}
                break;
            case "Mountain Ram":
                // The books answer the first direct blow. Resist, for Rusk only: the ram was already below half health when it came.
                if(key.StartsWith("book:")){
                    marks=key switch{"book:Bryn" or "book:Slate"=>[foes[0].Id],"book:Orin"=>allies.Where(a=>a.Id!=caster.Id).Select(a=>a.Id).ToArray(),_=>[caster.Id]};
                    if(key=="book:Rusk")caster.Hp=Math.Max(1,(int)(caster.Max*(state=="resist"?.22f:.6f)));}
                break;
            case "Nether Ray":
                // The books answer a foe gaining haste. Resist: the haste is not removed. For Vusk it is, and resist means the bearer no longer leads.
                if(key.StartsWith("book:")){
                    marks=key switch{"book:Ixi" when state!="resist"=>[foes[0].Id],"book:Vusk"=>[foes[0].Id],"book:Zephi" or "book:Aven" when state!="resist"=>allies.Select(a=>a.Id).ToArray(),_=>[caster.Id]};
                    var pick=key=="book:Aven"?allies.First(a=>a.Id!=caster.Id):allies.Where(a=>a.Id!=caster.Id).MinBy(a=>a.Speed)!;if(key=="book:Aven")pick.Hp=Math.Max(1,(int)(pick.Max*.3f));study.Pick=pick.Id;}
                break;
            case "Pterrordax":
                // Prey is the last foe to have moved. Off: this foe is not prey. Resist, for Krax only: the prey is already below half health.
                study=study with{Foes=[marks0,..study.Foes.Where(o=>o!=marks0)]};
                if(key=="book:Arin"){var weak=allies.First(a=>a.Id!=caster.Id);weak.Hp=Math.Max(1,(int)(weak.Max*.3f));study.Pick=weak.Id;}
                break;
            case "Troll Witch Doctor":
                // Off: no curse comes while the mask waits. Everybody has something to mend.
                foreach(var a in allies)a.Hp=Math.Max(1,(int)(a.Max*(key.StartsWith("book:")&&a.Id!=marks0?.7f:.35f)));
                break;
            case "Wisp":
                // Off: no control comes before the orbit ends. Improved, for Dew only: the unused orbit still pays a smaller shield.
                foreach(var a in allies)a.Hp=Math.Max(1,(int)(a.Max*.4f));
                break;
            case "Arcane Devourer":
                // The books answer a foe whose own skill takes turns off its rest. Resist, for Noct only: the weakest ally is above thirty percent.
                if(key.StartsWith("book:")){
                    foreach(var a in allies)a.Hp=Math.Max(1,(int)(a.Max*.62f));var weak=allies.First(a=>a.Id!=caster.Id);weak.Hp=Math.Max(1,(int)(weak.Max*(key=="book:Noct"&&state!="resist"?.18f:.45f)));study.Pick=weak.Id;
                    marks=key switch{"book:Rune"=>[foes[0].Id],"book:Noct"=>[weak.Id],_=>allies.Select(a=>a.Id).ToArray()};}
                break;
            case "Bone Golem":
                // One foe strikes three times in one action. The third blow sets the book off.
                if(key.StartsWith("book:")){caster.Hp=Math.Max(1,(int)(caster.Max*.5f));study.Pick=allies.Where(a=>a.Id!=caster.Id).MinBy(a=>a.Speed)!.Id;
                    marks=key switch{"book:Knell" or "book:Varn"=>[foes[0].Id],"book:Rook"=>allies.Where(a=>a.Id!=caster.Id).Select(a=>a.Id).ToArray(),_=>[caster.Id]};}
                break;
            case "Dwarf Shieldbreaker":
                // Off: the foe has no shield to break, so there is only the plain blow. Salvage goes to the weakest ally.
                if(key.StartsWith("book:")){var weak=allies.First(a=>a.Id!=caster.Id);weak.Hp=Math.Max(1,(int)(weak.Max*.25f));study.Pick=weak.Id;}
                break;
            case "Necromancer":
                // Books: the wolf fell most recently and lies where it dropped. Off: everyone is alive.
                if(key.StartsWith("book:")){
                    if(key=="book:Nyrell")caster.Hp=Math.Max(1,(int)(caster.Max*.62f));
                    if(state!="off"){var lost=allies.Last(a=>a.Id!=caster.Id);lost.Hp=0;valley.FallenPose(lost.Id);study=study with{Allies=study.Allies.Where(a=>a!=lost.Id).ToArray()};study.Pick=lost.Id;}
                }
                break;
            case "Tauren Spiritwalker":
                // Books: two linked allies. Base: a direct heal is shared. Off: nothing comes. Resist: one killing blow is split and breaks the link.
                // Huran is the other way round: base is the killing blow and resist the shared heal.
                foreach(var a in allies)a.Hp=Math.Max(1,(int)(a.Max*.4f));
                break;
            case "Void Terror":
                // Books: both foes turn on the same ally. Off: they choose different ones. Resist: there is only one foe.
                if(key.StartsWith("book:")){
                    if(state=="resist"){foreach(var gone in foes.Where(o=>o.Id!=marks0)){gone.Hp=0;valley.ThreeAbsent(gone.Id);}study=study with{Foes=[marks0]};marks=[marks0];}
                    else study=study with{Foes=[marks0,..study.Foes.Where(o=>o!=marks0)]};
                    if(key=="book:Azel")caster.Hp=Math.Max(1,(int)(caster.Max*.34f));}
                break;
            case "Silithid Drone":
                // Base: three charges are stored. Off: none are.
                if(key=="book:Luma")caster.Hp=Math.Max(1,(int)(caster.Max*.34f));
                break;
            case "Skeletal Mage":
                // Base: an ally's shield was broken since the last turn. Off: none was.
                study.Pick=allies.Last(a=>a.Id!=caster.Id).Id;
                if(key=="book:Hesh")caster.Hp=Math.Max(1,(int)(caster.Max*.42f));
                break;
            case "Sporeling":
                // Base: the seeded ally uses its basic. Resist: another skill. Off: it does not act. Improved shows the late harvest for Cap and Sprig.
                if(key.StartsWith("book:")){
                    foreach(var a in allies)a.Hp=Math.Max(1,(int)(a.Max*.6f));
                    allies.First(a=>a.Id==marks0).Hp=Math.Max(1,(int)(allies.First(a=>a.Id==marks0).Max*(key=="book:Cap"?.18f:.3f)));
                    var frail=allies.Where(a=>a.Id!=marks0&&a.Id!=caster.Id).DefaultIfEmpty(caster).First();frail.Hp=Math.Max(1,(int)(frail.Max*.22f));study.Pick=frail.Id;
                }
                break;
            case "Magnataur":
                // Books: a foe's skill lands once on this ally and follows up at once. Off: no follow-up comes.
                if(key.StartsWith("book:")){study.Pick=allies.First(a=>a.Id!=caster.Id).Id;if(key=="book:Hroth")caster.Hp=Math.Max(1,(int)(caster.Max*.5f));}
                break;
            case "Tuskarr":
                // Books: the marked ally carries two debuffs. Off: it carries none, so there is nothing to haul.
                if(key.StartsWith("book:")){study.Pick=marks0;if(key=="book:Anuk")allies.First(a=>a.Id==marks0).Hp=Math.Max(1,(int)(allies.First(a=>a.Id==marks0).Max*.5f));}
                break;
            case "Mammoth":
                // Books: a foe strikes the first ward and the mammoth takes its share. Off: nobody is struck before its next turn. Resist: it is provoked, which ends the guard.
                if(key.StartsWith("book:")){foreach(var a in allies)a.Hp=Math.Max(1,(int)(a.Max*.6f));study.Pick=marks0;}
                break;
            case "Gnome Tinker":
                // Gadgets go off on the bearer's next basic. The slowest other ally takes the relayed tick.
                study.Hosts=state=="off"?[]:study.Allies;
                study.Pick=allies.Where(a=>a.Id!=marks0).MinBy(a=>a.Speed)?.Id??-1;
                break;
            case "Frost Wyrm":
                // Hosts are foes already slowed. The heal has something to mend.
                study.Hosts=state=="off"?[]:study.Foes;
                if(key=="book:Vorga")caster.Hp=Math.Max(1,(int)(caster.Max*.6f));
                break;
            case "Ethereal":
                // The recipient on release: weakest, thinnest or fastest of the others.
                study.Pick=allies.Last(a=>a.Id!=marks0).Id;
                if(key=="book:Zahir")allies.First(a=>a.Id==study.Pick).Hp/=4;
                break;
        }
        valley.ThreeStudy=study;
    }
}
