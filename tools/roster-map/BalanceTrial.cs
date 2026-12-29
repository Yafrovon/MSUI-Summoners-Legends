using System.Text.Json;
using War;

// Each round uses the same two allies and three opponents for every candidate.
// Reverse sides to average initiative ties, AI differences and targeting order.
static class BalanceTrial {
    static Fighter Unit(int index,int id)=>Fighter.Create(new Ally{
        Id=id,Kind=index/5,School=(School)(index%5),Level=60,Stars=6,Awakened=true},[]);
    public static void Run(int rounds,int seed) {
        int count=Book.Families.Length*5;
        var rng=new Random(seed);
        var draws=Enumerable.Range(0,rounds).Select(_=>Enumerable.Range(0,5).Select(_=>rng.Next(count)).ToArray()).ToArray();
        var results=new object[count];
        Parallel.For(0,count,new ParallelOptions{MaxDegreeOfParallelism=6},i=>{
            int wins=0,ties=0,moves=0,dealt=0,healed=0,absorbed=0,turns=0;
            for(int r=0;r<rounds;r++)foreach(int side in new[]{1,-1}){
                var row=draws[r];
                var f=Unit(i,side*3);
                Fighter[] left=[Unit(row[0],side),Unit(row[1],2*side),f];
                Fighter[] right=[Unit(row[2],-side),Unit(row[3],-side*2),Unit(row[4],-side*3)];
                var fight=new Battle(new(Mode.Arena),side>0?left:right,(ulong)(4019+r*493),side>0?right:left);
                while(!fight.Finished&&!fight.Cleared&&fight.Turns<180)fight.Act();
                if(left.Any(u=>u.Alive)&&!right.Any(u=>u.Alive))wins++;
                else if(right.Any(u=>u.Alive)==left.Any(u=>u.Alive))ties++;
                moves+=f.Actions;dealt+=f.Dealt;healed+=f.Recovered;absorbed+=f.Absorbed;turns+=fight.Turns;
            }
            results[i]=new {member=i,games=2*rounds,wins,ties,moves,dealt,healed,absorbed,turns};
        });
        Console.WriteLine(JsonSerializer.Serialize(results));
    }
}
