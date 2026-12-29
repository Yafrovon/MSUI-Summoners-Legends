using Godot;
using War;

namespace ScrollsAndSlots;

public partial class WarGame
{
    readonly Dictionary<string,AudioStreamWav> score=[];
    readonly List<AudioStreamPlayer> voices=[];
    AudioStreamPlayer? breeze;
    bool silentDriver;
    int nextVoice;
    bool useRecordings;
    bool HasReviews=>recordings.Count>0||bank!=null;
    readonly Dictionary<(string Key,int Speed,bool Wide),AudioStreamWav> recordings=[];
    int strikeSpeed=1;

    // These WAVs are local preview media. A checkout without the complete
    // pack can still run every encounter with the original procedural score.
    void LoadRecordings()
    {
        if(bank!=null){useRecordings=Arg("mix")!="original";return;}
        string folder=OS.HasFeature("editor")
            ?ProjectSettings.GlobalizePath("res://../builds/vineyard/SpellAudio")
            :Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!,"SpellAudio");
        if(!Directory.Exists(folder))return;
        (string Key,string File,bool Signature)[] spells=[
            ("Worldsplitter","axe",true),("Howl","wolf",false),("Spark","spark",false),
            ("Life Current","tide",true),("Moon rush","rush",true)];
        foreach(var (key,file,signature) in spells)
        for(int speed=1;speed<=3;speed++)
        foreach(string part in signature?new[]{"rise","wide","hit"}:new[]{"rise","hit"}){
            string path=Path.Combine(folder,$"{file}-{speed}-{part}.wav");
            var wav=File.Exists(path)?AudioStreamWav.LoadFromFile(path):null;
            if(wav==null||wav.GetLength()<.05){
                GD.PushWarning("Incomplete five-spell preview. Check "+path);
                foreach(var sample in recordings.Values)sample.Dispose();
                recordings.Clear();return;
            }
            recordings.Add((key+(part=="hit"?".hit":".rise"),speed,part=="wide"),wav);
        }
        useRecordings=Arg("mix")!="original";
        GD.Print($"VINEYARD AUDIO files={recordings.Count} enabled={useRecordings}");
    }

    void SpellSound(string name,int speed,bool wide=false,float lead=0)
    {
        if(!useRecordings||!recordings.TryGetValue((name,speed,wide),out var wav)){
            SoundAt(name,lead);return;
        }
        if(tour=="vineyard")GD.Print($"SFX {frames} {name} speed={speed} wide={wide}");
        if(silentDriver||!p.Sound)return;
        var player=voices[nextVoice++%voices.Count];
        player.Stream=wav;
        player.PitchScale=1;
        player.VolumeDb=0;
        player.Play();
    }

    void OutdoorSound(bool enabled)
    {
        if(breeze==null||silentDriver)return;
        if(enabled&&p.Sound){
            if(!breeze.Playing)breeze.Play();
        }else breeze.Stop();
    }

    static string? VoiceKey(Fighter f,ActionLog log)=>log.Name is "Poison" or "Controlled"?null:
        f.Kind switch{
            0 or 4 or 6 or 22=>log.Name,
            3=>log.Skill switch{0=>"Flint",1 when f.Second==Technique.Pounce=>"Hide",_=>log.Name},
            _ when f.Family.Name=="Ancient Protector"=>log.Skill==0?"Twigs":log.Name,
            _=>null
        };

    void SoundAt(string name,float duration=0)
    {
        if(duration>0&&name.EndsWith(".rise")&&duration<.63f)
            name+=duration<.34f?".fast":".short";
        if(silentDriver||!p.Sound||!score.TryGetValue(name,out var clip))return;
        var player=voices[nextVoice++%voices.Count];
        player.Stream=clip;
        // The wind-up is fitted to the action. The impact always starts on
        // contact, with only a slight pitch lift in accelerated play.
        player.PitchScale=duration>0?(float)clip.GetLength()/duration:1+.055f*(p.Speed-1);
        player.VolumeDb=name switch{"steps"=>-9,"fall"=>-7,"entrance"=>-4,_=>name.Contains(".rise")?-6:-3};
        player.Play();
    }

    void ReleaseScore()
    {
        if(IsInstanceValid(breeze)){breeze!.Stop();breeze.Stream=null;breeze=null;}
        foreach(var voice in voices)if(IsInstanceValid(voice)){voice.Stop();voice.Stream=null;}
        foreach(var clip in score.Values)clip.Dispose();
        foreach(var clip in recordings.Values)clip.Dispose();
        recordings.Clear();
        score.Clear();voices.Clear();
    }

    // Authoring primitives, rendered once before a review battle. Frequencies
    // in Hz, timing in seconds. Each layer has its own envelope and stereo pan.
    sealed class Foley(double length,int seed,double tempo=1)
    {
        const int Rate=32000;
        readonly Random random=new(seed);
        readonly float[] mix=new float[(int)(length*Rate/tempo)*2];

        void Layer(double start,double span,double amp,double pan,double attack,double decay,Func<double,double,double> sample)
        {
            int first=(int)(start*Rate/tempo),n=Math.Min((int)(span*Rate/tempo),mix.Length/2-first);
            for(int i=0;i<n;i++){
                double u=(double)i/n,t=(double)i/Rate;
                double env=Math.Min(1,t*tempo/attack)*Math.Exp(-decay*u)*Math.Min(1,(n-i)/360.0);
                double v=sample(t,u)*env*amp;
                mix[2*(first+i)]+=(float)(v*(1-pan));
                mix[2*(first+i)+1]+=(float)(v*(1+pan));
            }
        }

        public void Tone(double start,double span,double hz,double end,double amp,double pan=0,double attack=.003,double decay=4.6,double grit=0)
        {
            double phase=0;
            Layer(start,span,amp,pan,attack,decay,(t,u)=>{
                phase+=Math.Tau*(end+(hz-end)*Math.Exp(-5*u))/Rate;
                return Math.Sin(phase+grit*Math.Sin(2.06*phase))+.16*Math.Sin(phase*2.01);
            });
        }

        // Moving band of air or granular friction. Two one-pole filters
        // remove the DC and hiss of unshaped white noise.
        public void Air(double start,double span,double from,double to,double amp,double pan=0,double attack=.004,double decay=4)
        {
            double low=0,high=0;
            Layer(start,span,amp,pan,attack,decay,(t,u)=>{
                double noise=random.NextDouble()*2-1;
                double f=Math.Min(.98,Math.Tau*(from+(to-from)*u)/Rate);
                low+=f*(noise-low);high+=f*.16*(low-high);
                return (low-high)/Math.Sqrt(f);
            });
        }

        public void Bell(double at,double pitch,double gain,double pan=0){
            Tone(at,.88,pitch*1.006,pitch,gain,pan);
            Tone(at,.49,pitch*2.72,pitch*2.71,.46*gain,-pan);
            Tone(at,.24,pitch*4.16,pitch*4.1,.22*gain,pan);
        }
        public void Blow(double at,double pitch,double gain){
            Tone(at,.41,pitch*1.43,pitch,gain*.81,0,.001,6,.31);
            Air(at,.32,830,140,gain*.83);
            Air(at,.085,4600,850,gain*.47,.12,.001);
        }
        public void Stones(double at,int count,double gain){
            for(int i=0;i<count;i++){
                double k=random.NextDouble(),pan=random.NextDouble()-.5;
                double time=at+i*.035+k*.049;
                Tone(time,.075,190+930*k,178+925*k,gain*(1-.66*k),pan,.001,6,1.7);
                Air(time,.06,1900,760,gain*.76,pan,.001);
            }
        }
        public void Drops(double at,int count,double gain){
            for(int i=0;i<count;i++){
                double k=random.NextDouble(),hz=305+800*k;
                Tone(at+i*.051+k*.035,.082,hz,hz*1.45,gain*(1-k*.53),random.NextDouble()-.5,.002,5,.08);
                Air(at+i*.051,.14,3500,690,gain*.45,random.NextDouble()-.5);
            }
        }
        public void Wolf(double at,double span,double pitch,double gain,double pan=0){
            double phase=0;
            Layer(at,span,gain,pan,.13,1.35,(t,u)=>{
                double hz=pitch*(1+.22*Math.Sin(Math.PI*Math.Pow(u,.52))+.013*Math.Sin(34*t)-.12*u+.014*random.NextDouble());
                phase+=Math.Tau*hz/Rate;
                return Math.Pow(1-u,.4)*(Math.Sin(phase)+.38*Math.Sin(phase*2)+.17*Math.Sin(phase*3)+.1*Math.Sin(phase*5));
            });
            Air(at,span,pitch*4,pitch*2,gain*.45,pan,.08,1.8);
        }
        public void Step(double at,double pan,double gain){
            double k=random.NextDouble();
            Air(at,.12,260+k*100,55,gain,pan,.008,5);
            Air(at+.011,.175,1220,130,gain*.41,pan,.008,3.7);
            Tone(at,.083,92+22*k,81+21*k,gain*.28,pan,.006);
            for(int i=0;i<6;i++)
                Air(at+.09*random.NextDouble(),.046,2900,650,gain*(.08+random.NextDouble()*.15),pan,.002);
        }

        public AudioStreamWav Render(){
            byte[] data=new byte[mix.Length*2];
            for(int i=0;i<mix.Length;i++){
                // Asymmetric early reflections across the two channels.
                int echo=i-((i&1)==0?2511:3421);
                if(echo>=0)mix[i]+=.19f*mix[echo];
                short v=(short)(Math.Tanh(mix[i]*1.28)*24000);
                data[i*2]=(byte)v;data[i*2+1]=(byte)(v>>8);
            }
            return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=Rate,Stereo=true,Data=data};
        }
    }

    void PrepareScore()
    {
        // A fixed-step run can finish faster than the dummy audio thread
        // drains its playback queue. Movie Maker has its own audio clock.
        silentDriver=AudioServer.GetDriverName()=="Dummy"&&string.IsNullOrEmpty(Engine.GetWriteMoviePath());
        for(int i=0;i<8;i++){
            var player=new AudioStreamPlayer();
            AddChild(player);voices.Add(player);
        }
        void Make(string key,double seconds,Action<Foley> write,double tempo=1){
            var track=new Foley(seconds,733+score.Count,tempo);
            write(track);score.Add(key,track.Render());
        }
        void Cast(string name,Action<Foley> charge,Action<Foley> hit){
            Make(name+".rise",1,charge);Make(name+".hit",1.15,hit);
            // Shorten event spacing and envelopes without raising the register
            // by an octave or more at 2x and 3x.
            Make(name+".rise.short",1,charge,2);
            Make(name+".rise.fast",1,charge,3.5);
        }

        // The pauldron splits with a short, uneven ring. The much heavier
        // axe opens a second fault through the ground after the first blow.
        Cast("Sunder",s=>{
            s.Air(.06,.26,3300,850,.19,-.2);s.Tone(.08,.29,817,626,.11);
            s.Air(.49,.51,350,3900,.92,.15,.42,.4);
        },s=>{
            s.Blow(0,97,.74);s.Bell(.008,756,.38,.18);s.Bell(.032,1087,.21,-.22);s.Stones(.13,4,.19);
        });
        Cast("Rally",s=>{
            s.Air(0,.79,980,220,.6,-.2,.38,1.4);
            s.Tone(.09,.56,165,196,.36,0,.09,1,.41);s.Tone(.52,.48,282,294,.41,.21,.08,1,.46);
        },s=>{
            s.Blow(0,135,.62);s.Air(.017,.29,2700,620,.53);
            s.Bell(.06,392,.3,-.25);s.Bell(.15,494,.22);s.Bell(.23,587,.28,.25);
        });
        Cast("Worldsplitter",s=>{
            s.Tone(.01,.98,38,94,.57,0,.72,.35,1.1);s.Stones(.08,10,.25);
            s.Bell(.24,339,.33,-.22);s.Air(.45,.55,164,2400,1,.48,.46,.2);
        },s=>{
            s.Blow(0,52,1.24);s.Bell(.009,310,.34);s.Air(.01,.97,700,90,.87,-.14);
            s.Blow(.19,73,.68);s.Stones(.075,18,.36);s.Tone(.22,.9,80,39,.42);
        });
        Cast("Fang",s=>{
            s.Tone(0,.47,143,75,.43,0,.07,2,2.9);s.Air(0,.59,420,210,.47);
            s.Air(.61,.38,560,2200,.71,-.11,.25,1.05);
        },s=>{
            s.Blow(0,132,.74);s.Air(.012,.13,3600,920,.56);s.Tone(.044,.19,365,142,.37,.13,.003,5,2.9);
        });
        Cast("Howl",s=>{
            s.Wolf(0,.92,332,.51,-.17);s.Wolf(.42,.58,444,.26,.34);
        },s=>{
            s.Wolf(0,.84,295,.32,.37);s.Wolf(.055,.94,395,.29,-.33);s.Bell(.01,786,.25);
        });
        Cast("Moon rush",s=>{
            s.Wolf(0,.72,202,.56);s.Air(.31,.69,146,1500,.73,-.23,.5,.35);
            for(int i=0;i<4;i++)s.Blow(.41+i*.131,103-i*8,.3);
        },s=>{
            s.Blow(0,70,.89);s.Air(.02,.61,2900,210,.72,-.28);s.Air(.115,.43,3600,320,.51,.26);
            s.Wolf(.08,.84,171,.26,.28);
        });
        Cast("Spark",s=>{
            s.Drops(.08,6,.31);s.Tone(.28,.68,234,682,.24,0,.2,1);
            s.Air(.51,.49,650,2100,.51,.24,.39,.41);
        },s=>{
            s.Tone(0,.13,960,142,.68);s.Air(.01,.46,2900,430,.61);s.Drops(.013,9,.28);
        });
        Cast("Mend",s=>{
            s.Drops(.01,9,.22);s.Tone(.03,.94,324,392,.28,.13,.38,1.3);
            s.Bell(.37,784,.25,-.17);s.Bell(.6,988,.21,.17);
        },s=>{
            s.Drops(0,8,.33);s.Bell(.01,587,.31,-.27);s.Bell(.13,784,.29);s.Bell(.24,1174,.23,.3);
            s.Air(0,.91,2800,1200,.17,0,.13,2.3);
        });
        Cast("Rain song",s=>{
            s.Air(.02,.91,1700,180,.48,0,.48,1.1);s.Drops(.12,11,.21);
            s.Tone(.18,.82,175,220,.46,-.23,.23,1,.6);s.Tone(.47,.53,307,330,.39,.14,.19,.81,.38);
        },s=>{
            s.Tone(0,1.13,427,440,.36,-.12,.02,2.8);s.Bell(.01,659,.37);s.Bell(.14,880,.27,.26);
            s.Drops(.04,17,.18);s.Air(.015,1.1,4900,1550,.36,.13,.22,2.65);
        });

        Cast("Rend",s=>{
            for(int i=0;i<3;i++)s.Bell(.13+i*.09,1060+i*182,.14,i*.25-.25);
            s.Air(.48,.52,680,4800,.76,-.19,.42,.36);
        },s=>{
            for(int i=0;i<3;i++)s.Air(.036*i,.19,4800,510,.68,i*.32-.32);
            s.Blow(.015,121,.52);s.Tone(.05,.24,1430,617,.28);
        });
        Cast("Pounce",s=>{
            s.Air(.21,.45,730,170,.64,.1,.16,1.46);s.Air(.67,.33,140,1060,.83,0,.26,.2);
        },s=>{s.Blow(0,69,.94);s.Stones(.03,12,.29);});
        Cast("Shiv",s=>{
            s.Bell(.11,1784,.16);s.Air(.49,.45,640,3000,.57,-.34,.37,.43);
        },s=>{
            s.Blow(0,165,.49);s.Bell(0,1882,.29);s.Blow(.116,143,.56);s.Bell(.13,2210,.21,.23);
        });
        Cast("Pickpocket",s=>{
            s.Air(.04,.57,1000,240,.38);s.Tone(.36,.54,225,1020,.21,.19,.18,2);s.Bell(.63,1661,.23);
        },s=>{
            s.Air(0,.32,3700,280,.52);for(int i=0;i<6;i++)s.Bell(.071*i,1350+(i*719%950),.19,.32-i*.11);
        });
        Cast("Backstab",s=>{
            s.Blow(.095,120,.51);s.Air(.16,.71,320,1420,.52,-.23,.17,2.1);
            s.Stones(.29,6,.13);s.Air(.7,.3,220,4500,.7,.37,.21,.4);
        },s=>{
            s.Blow(0,87,.73);s.Bell(0,1031,.31,-.31);s.Air(.11,.22,4100,380,.63,.37);s.Blow(.15,122,.6);
        });
        Cast("Crosscut",s=>{
            for(int i=0;i<4;i++){s.Blow(.21+i*.17,265+i*29,.31);s.Stones(.21+i*.17,2,.19);}
        },s=>{
            s.Blow(0,110,.73);for(int i=0;i<8;i++)s.Bell(.038*i,937+i*151,.21,i*.11-.42);
        });
        Cast("Cutlass Fall",s=>{
            s.Tone(.03,.47,84,217,.3,.2,.05,1,3);s.Stones(.1,9,.18);
            s.Air(.52,.48,3200,230,.92,0,.39,.41);s.Tone(.65,.35,1010,215,.27);
        },s=>{s.Blow(0,64,1);s.Bell(.01,407,.47);s.Bell(.067,603,.27,.32);s.Stones(.18,5,.21);});
        Cast("Flint",s=>{s.Stones(.17,6,.19);s.Air(.6,.4,450,2100,.69,0,.34,.6);},
            s=>{s.Blow(0,89,.85);s.Stones(.01,7,.36);});
        Cast("Twigs",s=>{s.Air(.12,.7,1100,1800,.38);s.Stones(.52,8,.17);},
            s=>{s.Blow(0,132,.55);s.Stones(0,5,.43);s.Air(.09,.35,3340,750,.57);});
        Cast("Sheltering Bough",s=>{
            s.Tone(.06,.81,175,106,.28,-.31,.15,2,2.15);s.Air(.03,.9,250,2250,.47,.24,.45,1.35);
        },s=>{s.Blow(0,112,.55);s.Bell(.09,352,.24);s.Air(.07,.85,3200,630,.33,-.37,.045,3);});
        Cast("Deep Roots",s=>{
            s.Tone(.11,.87,49,83,.43,0,.28,1.1,1.36);s.Stones(.27,18,.33);
        },s=>{s.Blow(0,56,.78);s.Blow(.16,76,.52);s.Air(.16,.67,1440,80,.62);s.Stones(.12,10,.29);});
        Cast("Heartwood Seed",s=>{
            s.Tone(.1,.86,218,294,.34,.2,.28,1.8);s.Bell(.34,588,.24);s.Air(.26,.72,310,2200,.34,0,.32,1.1);
        },s=>{s.Step(0,0,.64);s.Bell(.04,440,.32,.19);s.Bell(.22,660,.35,-.19);s.Bell(.38,880,.22);});
        Cast("Life Current",s=>{
            s.Drops(.03,13,.27);s.Air(.11,.84,170,2290,.48,.33,.36,1.1);s.Tone(.2,.8,196,392,.28,0,.33,.71);
        },s=>{s.Air(0,.93,3200,180,.37);s.Drops(.07,13,.26);s.Bell(0,494,.37);s.Bell(.12,740,.22);s.Bell(.18,988,.24);});
        Cast("Rip Current",s=>{s.Air(.03,.96,1350,680,.65,-.29,.54,1);s.Drops(.24,11,.17);},
            s=>{s.Air(0,.71,1150,235,.61,.27);s.Bell(.02,523,.26);s.Drops(.1,6,.34);});
        Cast("Hide",s=>{s.Air(.12,.4,880,310,.71);s.Air(.55,.45,138,1630,.6,.27,.34,1);},
            s=>{for(int i=0;i<4;i++)s.Blow(.064*i,103+i*27,.54);});
        Cast("Hamstring",s=>{s.Bell(.24,427,.25);s.Air(.53,.46,580,3480,.62,.35,.31,.44);},
            s=>{s.Blow(0,92,.72);s.Air(.09,.27,3110,170,.64,-.34);s.Blow(.16,72,.61);});
        Cast("Bone Picker",s=>{
            s.Stones(.07,11,.29);s.Tone(.31,.65,102,72,.32,0,.21,1.42,2.76);s.Air(.65,.35,210,1710,.64,.07,.24,.9);
        },s=>{s.Blow(0,79,.87);s.Stones(.01,9,.39);s.Tone(.06,.53,228,172,.28,.21,.004,5,1.51);});
        Cast("Alpha Call",s=>{s.Stones(.1,12,.25);s.Wolf(.32,.64,270,.43);},
            s=>{s.Blow(0,86,.73);s.Wolf(.05,.54,330,.31,-.33);s.Bell(.19,482,.25);});
        Cast("Pack Ambush",s=>{s.Air(.06,.61,1970,260,.67);s.Wolf(.27,.71,140,.43);},
            s=>{s.Blow(0,120,.67);s.Blow(.14,97,.61);s.Air(.23,.56,2450,130,.78);s.Blow(.32,77,.5);});
        Make("bastion",.85,s=>{s.Bell(0,282,.42);s.Bell(.13,423,.31);});
        Make("select",.16,s=>{s.Air(0,.07,1930,770,.19);s.Bell(.002,664,.085);});
        Make("fall",.85,s=>{s.Step(.01,-.16,.88);s.Blow(.046,64,.63);s.Air(.08,.67,1480,142,.46);s.Stones(.1,4,.17);});
        Make("steps",2.54,s=>{
            for(int i=0;i<10;i++){
                double at=.12+.231*i+.015*Math.Sin(2.315*i);
                s.Step(at,-.38,i%2==0?.55:.46);
                s.Step(at+.063+.021*Math.Cos(i),.32,.33);
                s.Step(at+.138,.21,i%3==1?.18:.31);
            }
            s.Air(.06,2.4,820,200,.14,-.1,.43,1.65);
        });
        Make("entrance",2.15,s=>{
            s.Blow(.01,48,1);s.Tone(.03,1.86,84,65,.53,-.17,.2,2.5,.84);
            s.Wolf(.31,1.17,123,.44,.22);s.Blow(.85,71,.66);
        });
        Make("victory",2.3,s=>{
            foreach(var (time,hz) in new[]{(0,294),(.16,370),(.33,440),(.62,587),(.65,740),(.68,880)}){
                s.Bell(time,hz,.32);s.Tone(time,1.5,hz*.497,hz*.5,.25,0,.048,3,.24);
            }
            s.Air(0,1.4,1100,3700,.24,.21,.42,3);
        });
        Make("orchard",11,s=>{
            s.Air(0,11,440,195,.33,.35,3.5,.91);
            s.Air(.55,8.7,140,950,.26,-.41,4,1.1);
            s.Air(4.15,6.85,1210,190,.16,.1,1.6,1.75);
            for(int i=0;i<3;i++){
                s.Tone(.88+.138*i,.12,1780,2540+i*42,.061,-.54,.023,2.82);
                s.Tone(6.11+.231*i,.19,2850-i*94,1820,.049,.6,.042,2.83);
            }
        });
        var ambience=score["orchard"];
        ambience.LoopMode=AudioStreamWav.LoopModeEnum.Forward;
        ambience.LoopEnd=ambience.MixRate*11;
        breeze=new AudioStreamPlayer{Stream=ambience,VolumeDb=-19};
        AddChild(breeze);
        LoadRecordings();
    }
}
