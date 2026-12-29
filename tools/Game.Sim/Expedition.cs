using War;

internal static class Expedition
{
    // Exercise the public game rules using only obtained resources. No seeded
    // max-level heroes or inventory grants. This is a route smoke test.
    public static int Play()
    {
        var p=Profile.Start(534);
        for(int i=0;i<6;i++)p.Summon(ScrollKind.Arcane);
        int[] team=[1,2,3,..p.Units.Skip(3).OrderByDescending(u=>u.Stars).Take(2).Select(u=>u.Id)];
        int losses=0,total=0,farms=0;
        void Grow()
        {
            foreach(int id in team){
                var a=p.Unit(id);
                if(a.Stars<6&&a.Level==10*a.Stars&&p.Essence>=a.Stars*3)p.Evolve(a);
            }
            for(int i=0;i<p.Journey().Length;i++)p.Claim(i);
            foreach(var a in team.Select(p.Unit).OrderByDescending(a=>a.Family.Role is "Hunter" or "Mage")){
                while(p.Trainers>0&&a.Training<6)p.Train(a,null);
            }
        }
        bool Win(Trip t)
        {
            Grow();
            var b=p.Begin(t,team.Take(t.Count).ToArray());
            while(!b.Finished){
                if(b.Cleared)b.NextWave();
                else b.Act();
            }
            total+=b.Turns;
            var r=p.Settle(b);
            if(!r.Win){losses++;return false;}
            if(r.GlyphId>0){
                var g=p.Item(r.GlyphId);
                int Score(Glyph item)=>item.Stars*4+(int)item.Grade+(item.Main==Stat.Speed?8:0)+
                    (item.Main==Stat.Attack?4:0)+(item.Main==Stat.Health?3:0);
                int owner=team.OrderBy(id=>p.Worn(id).FirstOrDefault(i=>i.Slot==g.Slot) is {} current?Score(current):0).First();
                var old=p.Worn(owner).FirstOrDefault(i=>i.Slot==g.Slot);
                if(old==null || Score(old)<Score(g)){
                    p.Equip(g.Id,owner);
                    int goal=g.Stars>=4?15:6;
                    if(p.Gold>=g.Cost(goal))g.Enhance(goal,ref p.Gold);
                }
                if(p.Bag.Count>=100)p.Bag.RemoveAll(i=>i.Owner==0);
            }
            return true;
        }
        for(int tier=0;tier<3;tier++){
            for(int i=0;i<Book.Regions.Length*7;i++){
                var t=new Trip(Mode.Campaign,i/7,1+i%7,tier);
                bool cleared=Win(t);
                if(!cleared && i>=14){
                    for(int j=0;j<48&&!cleared;j++){
                        int area=(j/4+j%4)%4;
                        var farm=new Trip(Mode.Dungeon,area);
                        while(farm.Floor<12&&p.Wins.Contains(farm.Key))farm=farm with {Tier=farm.Tier+1};
                        if(j%4==3&&farm.Floor>1)farm=farm with{Tier=farm.Tier-1};
                        if(Win(farm))farms++;
                        if(j%4==3){
                            // Change the lead and which allies enter short-party stages.
                            team=[..team.Skip(1),team[0]];
                            if(j>=11)foreach(var id in team){
                                foreach(var g in p.Recommend(id))if(g.Owner==0)p.Equip(g.Id,id);
                                foreach(var g in p.Worn(id))
                                    if(g.Level<15&&g.Cost(15)<=p.Gold)g.Enhance(15,ref p.Gold);
                            }
                            cleared=Win(t);
                        }
                    }
                }
                if(!cleared){
                    Console.WriteLine($"Loss on {t.Title} at {t.Level}, progress {string.Join('/',p.Progress)}, party {string.Join(',',team.Select(id=>p.Unit(id).Level))}");
                    return 1;
                }
                if(i==14&&tier==0){
                    foreach(var school in team.Select(id=>p.Unit(id).School).Distinct()){
                        foreach(var ally in team.Select(p.Unit).Where(a=>a.School==school)){
                            while(p.Shards[(int)school]<5)if(!Win(new(Mode.Sanctuary,(int)school)))return 2;
                            p.Awaken(ally);
                        }
                    }
                }
                if((i+1)%7==0)p=Profiles.Decode(Profiles.Encode(p));
            }
            Console.WriteLine($"Tier {tier} cleared. Party {string.Join(',',team.Select(id=>p.Unit(id).Level))}");
        }
        Console.WriteLine($"CAMPAIGN PASS {p.Battles} wins, {losses} losses, {farms} dungeon clears, {total} actions.");
        return 0;
    }
}
