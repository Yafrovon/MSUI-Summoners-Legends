using Godot;
using War;
namespace ScrollsAndSlots;

public partial class WarGame
{
    Stall stall;
    bool marketFromCircle;
    long displayedMinute;
    string purchased="";
    void OpenMarket(bool fromCircle)
    {
        marketFromCircle=fromCircle;stall=Stall.Hourly;purchased="";
        ShowShop();
    }
    void ExitMarket(){if(marketFromCircle)Summon();else Home();}
    void UpdateShop()
    {
        if(displayedMinute!=Minute){purchased="";ShowShop();}
    }
    static string Countdown(Stall stall,long at)
    {
        long remain=Profile.MarketReset(stall,at)-at;
        return (remain>=1440?$"{remain/1440}d  ":"")+(remain>=60?$"{remain/60%24}h  ":"")+$"{remain%60}m";
    }
    static string Purpose(Reward r)=>r.Kind switch{
        RewardKind.Trainer=>"Train a skill without a duplicate",
        RewardKind.Stone=>"Evolve an ally at the level cap",
        RewardKind.Shard=>$"Awaken a {r.School} ally",
        RewardKind.Normal=>"Call 1–3 star allies",RewardKind.Lunar=>"Call 3–5 star Light or Dark allies",
        _=>"Summon Fire, Water or Wind"};
    int Owned(Reward r)=>r.Kind switch{
        RewardKind.Trainer=>p.Trainers,RewardKind.Stone=>p.Essence,RewardKind.Shard=>p.Shards[(int)r.School],
        RewardKind.Normal=>p.NormalScrolls,RewardKind.Lunar=>p.Moon,_=>p.ArcaneScrolls};

    void ShowShop()
    {
        Reset("shop");Header("Merchant’s hall",marketFromCircle?Summon:null);
        displayedMinute=Minute;
        for(int i=0;i<3;i++){
            var tab=(Stall)i;
            IconButton(new[]{"mark-gold","mark-trophy","mark-fusion"}[i],
                new[]{"Hourly shop","Weekly shop","Packs"}[i],31+233*i,104,218,58,
                ()=>{stall=tab;purchased="";ShowShop();},stall==tab,size:20);
        }
        Text("Restocks in   "+Countdown(stall,displayedMinute),763,106,485,54,22,Gold,true);
        var stock=Profile.Market(stall,displayedMinute);
        foreach(var item in stock){
            bool pack=stall==Stall.Packs;
            int x=31+item.Slot%3*411,y=189+item.Slot/3*214;
            int h=pack?413:199;
            bool sold=p.Sold(item),lunar=item.Items.Any(r=>r.Kind is RewardKind.Lunar or RewardKind.Arcane);
            var target=Button("",x,y,395,h,()=>ViewOffer(item));
            Color metal=lunar?Gold:item.Piece!=null?Quality(item.Piece):new("9e8051");
            target.AddThemeStyleboxOverride("normal",Style(new(lunar?"211b34":"091a29"),metal,1,7));
            Wash(x+3,y+3,389,126,lunar?"66377787":"2c536b99","10172700");
            Trim(x+6,y+6,383,h-12,lunar?36:21);
            if(pack){
                Text(item.Name,x+14,y+21,367,44,29,Gold,true);
                JewelLine(x+197,y+78,149);
                int distance=item.Items.Length==5?46:67;
                for(int i=0;i<item.Items.Length;i++){
                    int row=y+98+i*distance;
                    var r=item.Items[i];
                    int size=distance-6;
                    RewardArt(r,x+37,row,size);
                    Text(r.Label,x+118,row,262,size,21,r.Kind==RewardKind.Shard?Tint(r.School):Cream);
                }
                if(item.Items.Length<4)Text("All items included",x+16,y+298,363,33,18,Dim,true);
            }else if(item.Piece is {} g){
                ImageAt(GlyphIcon(g.Set),x+26,y+27,80,80);
                Text(g.Set.ToString(),x+125,y+18,257,38,25,Quality(g));
                Text($"{g.Grade}   •   Slot {g.Slot}",x+126,y+55,251,30,17,Cream);
                Text($"{g.Main.Label()}  +{g.Value}",x+126,y+88,247,33,20,Gold);
                StarRow(x+66-(g.Stars-1)*9,y+123,g.Stars,7.5f);
            }else{
                var r=item.Items[0];
                RewardArt(r,x+25,y+31,82);
                Text(r.Label,x+121,y+14,255,42,23,lunar?Gold:Cream);
                Text(Purpose(r),x+122,y+53,252,50,17,Dim).AutowrapMode=TextServer.AutowrapMode.WordSmart;
                Text($"In storage    {Owned(r):N0}",x+122,y+104,251,29,17,Aqua);
            }
            Fill(x+19,y+h-59,357,1,metal.Darkened(.4f));
            if(sold){
                Fill(x+4,y+4,387,h-66,new("06122088"));
                Text("Sold out",x+14,y+h-55,367,45,21,Dim,true);
            }else{
                ImageAt("mark-gold",x+27,y+h-49,32,32);
                Text($"{item.Price:N0} gold",x+72,y+h-54,180,43,20,p.Gold>=item.Price?Gold:new("ffa089"));
                Text("Inspect   ›",x+259,y+h-55,116,45,18,Cream,true);
            }
        }
        Text(purchased!=""?purchased:stall==Stall.Hourly?"One purchase per slot each hour. Stock changes on the hour.":
            "One purchase per offer each week. Restocks Monday at 00:00 UTC.",39,625,962,59,19,purchased!=""?Green:Dim);
        Button("Glyph bag",1038,623,210,59,()=>OpenGear(ShowShop),size:19);
    }

    void ViewOffer(Offer item)
    {
        Reset("offer");MenuPaper();
        Button("‹  Shop",22,14,132,50,ShowShop);
        Text(stall==Stall.Packs?"Weekly pack":"Offer details",183,12,549,55,31,Gold);
        Resources();
        Inlay(142,117,996,553);
        Text(item.Name,174,139,932,57,34,Gold,true);
        JewelLine(640,208,411);
        int count=item.Items.Length;
        if(item.Piece is {} g){
            ImageAt(GlyphIcon(g.Set),228,251,123,123);
            StarRow(290-(g.Stars-1)*12,405,g.Stars,10);
            Text($"{g.Grade}    •    Slot {g.Slot}",400,246,345,45,25,Quality(g));
            Text($"{g.Main.Label()}  +{g.Value}",400,295,334,48,29,Gold);
            Text($"At +15     {g.Main.Label()} +{g.ValueAt(15)}",400,347,360,42,21,Cream);
            Text($"{g.Set.Pieces()} pieces   •   {Book.SetBenefits[(int)g.Set]}",400,394,389,42,19,Aqua);
            Substats(g,742,255,362,44);
        }else{
            for(int i=0;i<count;i++){
                var r=item.Items[i];
                int stride=Math.Min(85,248/count),y=229+(247-stride*count)/2+i*stride;
                RewardArt(r,212,y,stride-6);
                Text(r.Label,313,y,276,stride-6,21,r.Kind==RewardKind.Lunar?Gold:Cream);
                Text(Purpose(r),592,y,356,stride-6,17,Dim);
                Text($"{Owned(r)}  ›  {Owned(r)+r.Count}",950,y,133,stride-6,21,Green,true);
            }
        }
        bool full=item.Piece!=null&&p.Bag.Count>=p.Storage;
        bool sold=p.Sold(item);
        string status=sold?"Already purchased this rotation":full?"Glyph bag full. Free a slot before buying.":
            p.Gold<item.Price?$"You need {item.Price-p.Gold:N0} more gold":$"Gold after purchase    {p.Gold-item.Price:N0}";
        Text(status,184,481,912,49,22,sold||full||p.Gold<item.Price?Dim:Gold,true);
        Button("Cancel",240,561,291,66,ShowShop);
        IconButton("mark-gold",$"Buy for {item.Price:N0} gold",553,561,474,66,()=>{
            try{
                var receipt=p.Buy(item.Stall,item.Slot,item.Period,Minute);
                Save();EventSound("coin",-6);
                purchased=$"Purchased   •   {receipt.Name}      /      {receipt.Price:N0} gold spent";
            }catch(InvalidOperationException ex){purchased=ex.Message;}
            ShowShop();
        },true,!sold&&!full&&p.Gold>=item.Price,22);
    }
}
