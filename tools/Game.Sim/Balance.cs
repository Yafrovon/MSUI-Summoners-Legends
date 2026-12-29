using War;

internal static class Balance
{
    public static int Audit(double seconds)
    {
        // A fixed, explicitly declared time model lets us compare drop tables
        // before replacing the timing input with physical device measurements.
        const int histories=10000,limit=12000;
        foreach(var (area,slot,stat) in new[]{(1,2,Stat.Speed),(3,4,Stat.Damage),(4,6,Stat.Accuracy)}){
            var t=Depths.Visit(area,12);
            var times=new List<int>();var epic=new List<int>();var usable=new List<int>();
            for(int i=0;i<histories;i++){
                int gold=14000;
                for(int run=1;run<=limit;run++){
                    ulong seed=(ulong)i*100000UL+(uint)run;
                    if(new ScrollsAndSlots.Game.Core.DeterministicRng(seed^0x876245UL).NextInt(100)<5)continue;
                    gold+=220+t.Level*36;
                    var g=Glyph.Drop(t,1,seed);
                    if(usable.Count==i && g.Stars>=5 && g.Slot==slot && g.Main==stat)usable.Add(run);
                    if(g.Slot!=slot||g.Main!=stat||g.Stars<6||gold<g.Cost(12))continue;
                    g.Enhance(12,ref gold);
                    int Value(Stat s)=>g.Lines.FirstOrDefault(l=>l.Stat==s)?.Value??0;
                    if(slot==2 && g.Lines.Count(l=>l.Stat is Stat.Health or Stat.Defense or Stat.Attack or Stat.Accuracy)<3)continue;
                    if(slot==4 && (Value(Stat.Speed)<10||Value(Stat.Crit)==0))continue;
                    if(slot==6 && (Value(Stat.Speed)<10||Value(Stat.Health)==0))continue;
                    if(times.Count==i)times.Add(run);
                    if(g.Grade>=Grade.Epic){epic.Add(run);break;}
                }
                foreach(var series in new[]{times,epic,usable})if(series.Count==i)series.Add(limit+1);
            }
            void Report(string label,List<int> values){
                values.Sort();
                string Hours(int n)=>n>limit?"censored":$"{n*seconds/3600:F2}h";
                Console.WriteLine($"{t.Set} {slot} {label} n={histories} p50={values[4999]} attempts / {Hours(values[4999])} p90={Hours(values[8999])} 4h={values.Count(v=>v<=limit&&v*seconds<=14400)/100.0:F2}% censored={values.Count(v=>v>limit)}");
            }
            Report("usable",usable);Report("target",times);Report("epic+",epic);
        }
        var p=Profile.Start(124);
        int rare=0;
        p.ArcaneScrolls=100000;
        for(int i=0;i<100000;i++)if(p.Summon(ScrollKind.Arcane).Stars==5)rare++;
        Console.WriteLine($"Natural five-star {rare}/100000");
        return 0;
    }
}
