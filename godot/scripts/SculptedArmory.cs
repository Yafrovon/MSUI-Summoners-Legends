using Godot;
using War;
using static ScrollsAndSlots.Sculpt;

namespace ScrollsAndSlots;

public partial class Valley
{
    // Only replace the main hand when a technique actually fills that socket.
    // Times are local to the grip stage, so the exchange follows its clock.
    static Sculptor WithGrip(string key,Sculptor action)
    {
        (float draw,float back)=key switch{
            "kind:0:0"=>(.101f,1.419f),
            "kind:0"=>(.187f,1.933f),
            "kind:0:2:Execute"=>(.102f,1.961f),
            "kind:65:0"=>(.193f,1.277f),
            "kind:65:1:Rip"=>(.176f,1.524f),
            "book:Oggra"=>(.191f,1.676f),
            "kind:76:0"=>(.179f,1.549f),
            "book:Kalthos"=>(.211f,2.251f),
            "book:Belrak"=>(.223f,2.155f),
            "kind:93:0"=>(.213f,.804f),
            "kind:93:1:Bash"=>(.261f,1.291f),
            "kind:93:1:Dig"=>(.195f,1.052f),
            "book:Bork"=>(.216f,1.471f),
            _=>(0,0)
        };
        if(draw==0)return action;
        return action with {Build=(v,c)=>{
            float release=action.Build(v,c);
            var grip=c.Stages.First(f=>f.Rig!=null);
            grip.Lasts(back+.213f);
            if(key=="kind:93:0"){
                var light=grip.Light("Recover grip",default,1.878f,LionGold,Surface.Spark,.921f);
                Sculpt.Brief(light,.763f,.291f);
            }
            if(v.weapons.ContainsKey(c.Who.Id))v.RogueExchange(grip,c,draw,back);
            return release;
        }};
    }

    // QA probe. Exercise the same rig callbacks and real equipped attachment
    // twice on one fighter. Exit first during the draw, then after recovery.
    public void CheckGripRestore(Fighter owner,string key)
    {
        if(!weapons.TryGetValue(owner.Id,out var item)||!item.Visible)
            throw new InvalidDataException(key+" no equipped main hand before the cast");
        var scale=item.Scale;
        for(int i=0;i<2;i++){
            var cast=NewCasting(owner,[owner.Id],BookTiming(key),1);
            cast.Beats(.3f,.5f,1.78f,2.78f);
            var grip=DrillFloor(cast,2.78f);
            RogueExchange(grip,cast,.18f,1.12f);
            AddChild(grip);
            grip.Rig!(grip,.537f);
            if(item.Visible)throw new InvalidDataException(key+" double weapon");
            if(i==1){
                grip.Rig!(grip,1.423f);
                if(!item.Visible||!item.Scale.IsEqualApprox(scale))
                    throw new InvalidDataException(key+" weapon missing on second retreat");
            }
            RemoveChild(grip);
            grip.QueueFree();
            if(!item.Visible||!item.Scale.IsEqualApprox(scale))
                throw new InvalidDataException(key+" failed to restore equipped weapon");
        }
        GD.Print("GRIP RESTORED ",key);
    }
}
