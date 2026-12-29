using Godot;
namespace ScrollsAndSlots;
public sealed partial class Media
{
    // Both the living body and the shatter pieces use geoset 0. Only the
    // first pair follows the hands at Attachment_21 and Attachment_22.
    static void SelectEarthWardenBody(string key,Node3D root)
    {
        if(key is not ("171" or "8550" or "11712"))return;
        var parts=root.FindChildren("*","MeshInstance3D",true,false).OfType<MeshInstance3D>().ToArray();
        if(parts.Length!=4)return;
        var ordered=new MeshInstance3D[4];
        string[] ids=["_b000_","_b001_","_b002_","_b003_"];
        int[] indices=[2016,240,2016,552];
        foreach(var part in parts){
            using var shape=part.Mesh;
            if(shape.GetSurfaceCount()!=1)return;
            using var mat=part.GetActiveMaterial(0);
            if(mat==null)return;
            int slot=Array.FindIndex(ids,id=>mat.ResourceName.Contains(id,StringComparison.Ordinal));
            if(slot<0||ordered[slot]!=null||shape is not ArrayMesh arrays||arrays.SurfaceGetArrayIndexLen(0)!=indices[slot])return;
            ordered[slot]=part;
        }

        var player=root.FindChildren("*","AnimationPlayer",true,false).OfType<AnimationPlayer>().FirstOrDefault();
        if(player==null)return;
        // Use the active clip's position after blending. The outgoing clip
        // can still write its last visibility key during a revival crossfade.
        bool shattered=false;
        var death=new StringName("Death");
        for(int i=0;i<4;i++){
            ordered[i].Visible=i<2;
            ordered[i].SetMeta("warden_part",i);
        }
        player.MixerApplied+=()=>{
            // AssignedAnimation remains set on the paused corpse pose.
            bool debris=player.AssignedAnimation==death
                &&player.CurrentAnimationPosition>=.873;
            if(debris==shattered)return;
            shattered=debris;
            for(int i=0;i<4;i++)ordered[i].Visible=debris==(i>=2);
        };
    }
}
