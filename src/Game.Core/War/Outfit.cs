namespace War;

public sealed partial class Profile
{
    // Evaluate the whole kit, including set thresholds and diminishing critical chance.
    // Locked pieces stay put. Other allies and saved builds never donate a glyph.
    public Glyph[] Recommend(int id){
        var ally=Unit(id);
        var spare=Bag.Where(g=>g.Owner==0&&!g.Locked&&!g.Favorite&&!Builds.Values.Any(v=>v.Contains(g.Id))).ToArray();
        var kit=Worn(id).OrderBy(g=>g.Slot).ToArray();
        bool support=ally.Family.Role=="Healer"||Book.Archetypes[ally.Kind][(int)ally.School]==Build.Protector;
        double Score(Glyph[] gear){
            var f=Fighter.Create(ally,gear);
            double damage=ally.Family.Role=="Healer"?f.RecoveryPool(f):
                (.4*f.Strength(0)+.6*f.Strength(2))*(1+Math.Min(100,f.Crit)*f.Damage/10000.0);
            double bulk=f.Max*(1+f.Def/800.0);
            double value=Math.Log(damage)*(support?.55:.82)+Math.Log(bulk)*(support?.82:.35)
                +Math.Log(f.Speed)*(support?1.3:1.05);
            value+=Math.Min(f.Accuracy,85)*(f.Build==Build.Controller||ally.Family.Role=="Hex"?.004:.0007)+Math.Min(f.Resist,100)*.0005;
            foreach(var (set,n) in f.Sets)value+=n*(set switch{
                Set.Sanctuary or Set.Frenzy=>.13,Set.Dominion or Set.Aegis=>.09,
                Set.Bloodthirst or Set.Retribution=>.07,_=>0});
            return value;
        }
        double best=Score(kit);
        void Consider(Glyph[] candidate){
            var score=Score(candidate);
            if(score>best+.00001){best=score;kit=candidate;}
        }
        for(int pass=0;pass<2;pass++){
            for(int slot=1;slot<=6;slot++){
                if(kit.Any(g=>g.Slot==slot&&g.Locked))continue;
                var other=kit.Where(g=>g.Slot!=slot).ToArray();
                foreach(var g in spare.Where(g=>g.Slot==slot))Consider([..other,g]);
            }
            // Also try complete sets which may be weaker one piece at a time.
            foreach(var group in spare.GroupBy(g=>g.Set)){
                var pieces=group.Where(g=>!kit.Any(k=>k.Slot==g.Slot&&(k.Locked||k.Set==g.Set)))
                    .GroupBy(g=>g.Slot).Select(slot=>slot.MaxBy(g=>Score([..kit.Where(k=>k.Slot!=g.Slot),g]))!)
                    .OrderByDescending(g=>Score([..kit.Where(k=>k.Slot!=g.Slot),g])).ToArray();
                int size=group.Key.Pieces();
                for(int n=size-kit.Count(g=>g.Set==group.Key)%size;n<=pieces.Length;n+=size){
                    var additions=pieces.Take(n).ToArray();
                    Consider([..kit.Where(k=>!additions.Any(g=>k.Slot==g.Slot)),..additions]);
                }
            }
        }
        return kit.OrderBy(g=>g.Slot).ToArray();
    }
}
