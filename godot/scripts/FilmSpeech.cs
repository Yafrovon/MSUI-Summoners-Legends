using Godot;

namespace ScrollsAndSlots;

// A small performance layer on the original human rigs. The modifier runs
// after the skeletal clip. Godot restores the input pose after rendering.
public partial class FilmSpeech:SkeletonModifier3D
{
    int head=-1,jaw=-1;
    public float Open,Pitch,Yaw;
    public override void _Ready(){
        var rig=GetSkeleton();
        for(int i=0;i<rig.GetBoneCount();i++){
            var name=rig.GetBoneName(i);
            if(name.EndsWith("_k6"))head=i;
            if(name.EndsWith("_k7"))jaw=i;
        }
    }
    public override void _ProcessModificationWithDelta(double delta){
        var rig=GetSkeleton();
        if(head>=0)rig.SetBonePoseRotation(head,rig.GetBonePoseRotation(head)*
            new Quaternion(Vector3.Up,Yaw)*new Quaternion(Vector3.Back,Pitch));
        if(jaw>=0&&Open>.001f)
            rig.SetBonePoseRotation(jaw,rig.GetBonePoseRotation(jaw)*new Quaternion(Vector3.Back,-.174f*Open));
    }

    public static float[] Envelope(AudioStreamWav wav){
        if(wav.Format!=AudioStreamWav.FormatEnum.Format16Bits)return [];
        var data=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,short>(wav.Data.AsSpan());
        int width=wav.MixRate*(wav.Stereo?2:1)/30;
        var energy=new float[data.Length/width];
        for(int i=0;i<energy.Length;i++){
            double power=0;
            foreach(double value in data.Slice(i*width,width))power+=value*value;
            energy[i]=Math.Clamp(((float)Math.Sqrt(power/width)-225)/4650,0,1);
        }
        return energy;
    }
}
