using System;
using System.Linq;
namespace ScrollsAndSlots;

// The second half of the lead's casts. Each keeps its forms, motion, timing and sound. Where its bodies meet the turf
// they are given ground of their own, and a body that still looked like a plain prop is given a power in its material.
public partial class Valley
{
    static void InstallKindled()
    {
        var before=Worked.Keys.Concat(Turfs.Keys).ToHashSet();
        KindleMarches();KindleWilds();KindleHalls();KindleHeights();
        foreach(var key in BookEffects.Keys.ToArray()){
            string bare=Bare(key);if(before.Contains(bare)||key.StartsWith("kind:",StringComparison.Ordinal)||key.StartsWith("rule:",StringComparison.Ordinal)||key.StartsWith("basic:",StringComparison.Ordinal))continue;
            bool worked=Worked.TryGetValue(bare,out var parts),opened=Turfs.TryGetValue(bare,out var turfs);if(!worked&&!opened)continue;
            var plain=BookEffects[key];
            BookEffects[key]=plain with{Build=(v,c)=>{
                float release=plain.Build(v,c);if(worked||BareMatter)v.Kindle(key,c,parts??[]);
                // The probes already wrap every cast and open its ground themselves.
                if(opened&&!BareMatter&&!PlainTurf&&!ListMatter&&!ProbeGround)v.OpenGround(key,c,turfs!);
                return release;
            }};
        }
    }
    /// <summary>As Enchant, but a part's name that ends in $ is meant whole.</summary>
    void Kindle(string key,Casting c,Matter[] parts)
    {
        var kept=new System.Collections.Generic.HashSet<Piece>();int seed=0;
        foreach(var stage in c.Stages)foreach(var p in stage.Pieces){
            if(parts.FirstOrDefault(m=>Names(m.Part,p.Name)) is not {} work)continue;
            Infuse(p,work,ContactOf(key),++seed);
            for(var up=p;up!=null;up=up.Parent)kept.Add(up);
        }
        foreach(var m in parts)if(!c.Stages.Any(s=>s.Pieces.Any(p=>Names(m.Part,p.Name))))Godot.GD.Print($"MATTER MISSING {key} {m.Part}");
        if(!BareMatter)return;
        foreach(var stage in c.Stages)foreach(var p in stage.Pieces.Where(p=>!kept.Contains(p)))p.Animate=(q,_)=>q.Node.Visible=false;
    }
}
