using Godot;

namespace ScrollsAndSlots;

public partial class WarGame
{
    readonly List<AudioStreamPlayer> sounds=[];

    // Short precomputed mono voices avoid loading and decoding samples on a hit.
    void PrepareSound()
    {
        if(Pilot){PrepareScore();return;}
        if(tour!="showcase"&&(qa||AudioServer.GetDriverName()=="Dummy"))return;
        const int rate=22050;
        var noise=new Random(384);
        foreach(int hz in new[]{91,440,220,660,138,523}){
            int count=hz==523?rate*3/4:rate/3;
            byte[] pcm=new byte[count*2];
            double phase=0,wind=0;
            for(int i=0;i<count;i++){
                double t=i/(double)rate,u=i/(double)count;
                double decay=Math.Exp(-5*u)*Math.Min(1,t*500)*(1-u);
                phase+=Math.Tau*hz*(hz==523?1:1+1.7*Math.Exp(-30*t))/rate;
                wind=.74*wind+.26*(2*noise.NextDouble()-1);
                double voice=hz switch {
                    523=>Math.Sin(phase)+.7*Math.Sin(phase*1.25)+.6*Math.Sin(phase*1.5),
                    91=>Math.Sin(phase)+2.6*wind,
                    220=>.5*Math.Sin(phase)+2*wind,
                    138=>Math.Sin(phase+.8*Math.Sin(phase*2.05))+wind,
                    _=>Math.Sin(phase)+.45*Math.Sin(phase*2.01)+.24*Math.Sin(phase*3.9)
                };
                short sample=(short)Math.Clamp(voice*decay*11800,-32767,32767);
                pcm[2*i]=(byte)sample;pcm[2*i+1]=(byte)(sample>>8);
            }
            var player=new AudioStreamPlayer{Stream=new AudioStreamWav{
                Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=rate,Data=pcm}};
            AddChild(player);sounds.Add(player);
        }
    }
    void Cue(int key,bool strong)
    {
        if(!p.Sound||key>=sounds.Count)return;
        var sound=sounds[key];
        sound.VolumeDb=strong?-11:-16;
        sound.PitchScale=strong?.91f:1.12f;
        sound.Play();
    }
}
