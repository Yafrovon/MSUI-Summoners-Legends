using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
namespace ScrollsAndSlots;

// A review aid. For every solid in a cast it reports when and where the body meets the turf, so a missing
// ground is found by measuring rather than by catching it in a still.
public partial class Valley
{
    static readonly bool ProbeGround=OS.GetCmdlineUserArgs().Contains("--probe-ground");
    static void Probe(string key,Casting c)
    {
        int n=0;
        foreach(var stage in c.Stages){
            var told=new List<Action>();
            foreach(var p in stage.Pieces){
                int id=n++;var before=p.Animate;Vector3[]? points=null;MeshInstance3D? body=null;bool skip=false;
                var log=new List<(float T,Vector3 Lo,Vector3 Hi)>();
                p.Animate=(q,l)=>{
                    before?.Invoke(q,l);if(Sculpt.Asking||skip||!q.Node.Visible)return;
                    if(points==null){
                        body=q.Node.GetChildren().OfType<MeshInstance3D>().FirstOrDefault();var file=(body?.MaterialOverride as ShaderMaterial)?.Shader?.ResourcePath.GetFile();
                        if(body==null||file is null or "sculpt_glow.gdshader" or "sculpt_mask.gdshader" or "sick_fog.gdshader" or "living_ink.gdshader" or "blade_wake.gdshader"){skip=body!=null;return;}
                        var all=body.Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();int step=Math.Max(1,all.Length/240);points=all.Where((_,i)=>i%step==0).ToArray();
                    }
                    if(!body!.Visible)return;
                    Vector3 lo=new(1e6f,1e6f,1e6f),hi=-lo;var at=body.GlobalTransform;foreach(var v in points){var w=at*v;lo=lo.Min(w);hi=hi.Max(w);}
                    log.Add((l+q.StartAt+stage.Offset,lo,hi));
                };
                told.Add(()=>{
                    if(log.Count==0)return;float most=log.Max(s=>(s.Hi-s.Lo).Length());if(most<.3f)return;
                    static string Say((float T,Vector3 Lo,Vector3 Hi) s)=>FormattableString.Invariant($"{s.T:0.00} {(s.Lo.X+s.Hi.X)/2:0.00} {(s.Lo.Z+s.Hi.Z)/2:0.00} {(s.Hi.X-s.Lo.X)/2:0.00} {(s.Hi.Z-s.Lo.Z)/2:0.00} {s.Lo.Y:0.00} {s.Hi.Y:0.00}");
                    var firm=log.Where(s=>(s.Hi-s.Lo).Length()>most*.5f).ToList();var low=firm.Where(s=>s.Lo.Y<.16f).ToList();
                    GD.Print($"GP {key}|{id}|{p.Name}|{(p.Parent==null?"root":p.Parent.Name)}|{log[0].T:0.00}|{log[^1].T:0.00}|{Say(firm[0])}|{Say(firm[^1])}|{(low.Count==0?"":Say(low[0]))}|{(low.Count==0?"":Say(low[^1]))}|{low.Count}/{log.Count}");
                });
            }
            stage.TreeExiting+=()=>{foreach(var t in told)t();};
        }
    }
}
