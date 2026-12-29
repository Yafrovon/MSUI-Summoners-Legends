namespace War;

public enum Aim { Enemy, Enemies, Ally, Party, Fallen, Self }

// A preview has no RNG and never advances the clock. Recheck on release, even
// when a previously drawn button survives until the end of a frame.
public sealed partial class Battle
{
    static Fighter? ForcedVictim(Fighter actor, IEnumerable<Fighter> foes) =>
        (actor.Has(Aura.Provoke) ? foes.FirstOrDefault(f=>f.Id==actor.Taunter) : null)
        ?? foes.FirstOrDefault(f=>f.Has(Aura.Threat));

    public (Aim Scope, Fighter[] Targets) Preview(int slot)
    {
        var a=Actor;
        if(Finished||Cleared||a.Enemy||a.Disabled||!a.Can(slot))return (Aim.Enemy,[]);
        if(a.Helps(slot)){
            var party=Fighters.Where(x=>!x.Enemy&&x.Alive).ToArray();
            if(slot==2&&a.Signature==Technique.Revive){
                var fallen=Fighters.Where(x=>!x.Enemy&&!x.Alive).ToArray();
                if(fallen.Length>0)return (Aim.Fallen,fallen);
            }
            if(party.Length==1)return (Aim.Self,party);
            if(slot==1&&a.Second==Technique.Aegis)return (Aim.Ally,party.Where(f=>f!=a).ToArray());
            if(slot==2&&a.Signature==Technique.SoulWard)return (Aim.Ally,party);
            return (Aim.Party,party);
        }
        var foes=Fighters.Where(x=>x.Enemy&&x.Alive).ToArray();
        bool single=slot switch {
            0=>true,
            1=>a.Second is Technique.Pounce or Technique.Bash or Technique.Strip or Technique.Rip
                or Technique.Drain or Technique.Dazzle or Technique.Brand,
            2=>a.Signature.Single()||a.Signature==Technique.Frenzy,
            _=>false
        };
        if(!single)return (Aim.Enemies,foes);
        return (Aim.Enemy,ForcedVictim(a,foes) is {} forced?[forced]:foes);
    }

    public ActionLog Confirm(int actor,int slot,int target)
    {
        if(actor!=Actor.Id||!Preview(slot).Targets.Any(f=>f.Id==target))
            throw new InvalidOperationException("Select a marked target.");
        return Act(slot,target);
    }
}
