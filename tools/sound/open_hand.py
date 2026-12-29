"""The Open Hand. Mix local one-take performances, reused material and new cues."""
from pathlib import Path
import wave
import numpy as np
from muster import read, OUT, RATE, ROOT
from ritual import filt
from roads import render
from shutil import copyfile

source = ROOT / '_work/vineyard-sfx/first-cut'
at = [39.9,50.4,59.65,67.15,74.45,129.8,136.9,141.83,149.85,158.8,165.25,169.14,172.1,179.25,182.85,191.34,202.9,197.08,211.84,217.18,224.48,230.38,234.37,245.18,0.42,4.38,10.44,15.28,19.41,25.45]


def mix(part, seconds):
    tracks = [np.zeros((seconds*RATE, 2), dtype=np.float32) for _ in range(3)]
    def put(bus, pcm, start, gain=None, edge=.008, tail=.09, pan=0):
        start=round(start*RATE)
        samples=pcm[:max(0, len(tracks[bus])-start)].copy()
        if not len(samples): return
        if gain is not None:
            level=np.sqrt(np.mean(samples[:len(samples)//2400*2400].reshape(-1,4800)**2,axis=1))
            active=level[level>.06*level.max()]
            factor=10**(gain/20)/max(.00001, level.max())
            if bus==0:factor=min(factor*1.34,10**(-21/20)/np.sqrt(np.mean(active**2)))
            samples*=factor*np.sqrt([1-pan,1+pan])
        a=min(len(samples),round(edge*RATE))
        b=min(len(samples),round(tail*RATE))
        samples[:a]*=np.linspace(0,1,a)[:,None]
        samples[-b:]*=np.linspace(1,0,b)[:,None]
        tracks[bus][start:start+len(samples)] += samples
    def layer(bus,a,b,to,db=0,fade=.28):
        with wave.open(str(source/('muster-memory-'+['voice','score','foley'][bus]+'.wav'))) as w:
            w.setpos(round(a*RATE))
            pcm=np.frombuffer(w.readframes(round((b-a)*RATE)),'<i2').reshape(-1,2)/32768.
        put(bus,pcm*10**(db/20),to,None,fade,fade)
    def fx(name,start,db,rate=1,pan=0,seconds=9):
        pcm=read(name)
        x=np.arange(0,len(pcm)-1,rate)[:round(seconds*RATE)]
        put(2,np.stack([np.interp(x,np.arange(len(pcm)),ch) for ch in pcm.T],1),start,db,.012,.16,pan)
    def voice(i):
        pcm=filt(read('ash-'+str(i)),65,14400)
        put(0,pcm,at[i],-15,.005,.037)
        for n in range(1,5):
            put(0,pcm,at[i]+.074*n,-32-3*n,.012,.09,.6*(-1)**n)
    if part=='memory':
        for bus in range(3):
            layer(bus,0,39.54 if bus==0 else 40.3,0)
            layer(bus,47.15 if bus==0 else 46.8,98.1,78.65 if bus==0 else 78.3)
        for i in range(24):voice(i)
        for a,b,t in [(176,188,39.24),(202,214,50),(35,47,60.34),(47,55,71.4),
                      (98,128,129.04),(155,161,158.3),(118,131,170.3),(91,105,181.8),
                      (155,161,194.3),(120,126,200.5),(177,203,224.9)]:
            layer(1,a,b,t,-1.7,1.22)
        fx('gust-1',40,-27,.51)
        fx('mail-1',49.8,-29,.66)
        fx('fire-3',51,-32,.64)
        fx('cloth-2',60,-28)
        fx('flutter-2',69.7,-23,.76,-.35)
        fx('flutter-1',72.4,-24,1,.45)
        layer(2,132,148.5,128.3,-5,.8)
        fx('muster-host',136.7,-28,.89,-.3)
        fx('wolf-call-1',142.1,-25,.9,.32)
        fx('rush-snarl-2',143.82,-20,.69,-.2)
        fx('muster-overrun',146.1,-24)
        layer(2,157.1,165.56,149.46,-1,.4)
        fx('gust-1',156.78,-25,.52)
        fx('flutter-2',157.57,-17,.66,-.52)
        fx('flutter-1',159.41,-24,1,.54)
        fx('muster-host',162.66,-32,.77)
        fx('steel-2',165.57,-25)
        fx('fire-2',168.47,-28,.62)
        fx('ritual-undertow-1',171.94,-22,.78)
        fx('curse-2',176.9,-21,.72)
        fx('muster-overrun',179.94,-23,.81,.09,3.1)
        fx('ritual-rift-1',180.18,-16,.83)
        fx('rumble-2',181.1,-20,.53)
        fx('muster-host',186.1,-27,.64)
        fx('rush-snarl-4',189.04,-16,.51,.2)
        fx('claw-2',190.5,-19,.58)
        fx('fire-1',191.83,-24,.58)
        fx('curse-4',196.4,-26,.57)
        fx('hide-1',200.1,-17,.5)
        fx('rumble-2',200.25,-21,.64)
        fx('rush-snarl-1',202.9,-23,.46,-.2)
        fx('ward-2',206.32,-13,.72)
        fx('rush-hit-2',206.88,-13,.78,.22)
        tracks[2][round(207.25*RATE):round(207.42*RATE)]*=np.linspace(1,0,round(.17*RATE))[:,None]
        tracks[2][round(207.42*RATE):]=0
        layer(2,169.1,179.32,210.48,-4)
        layer(2,165.8,168.95,219.32,-2)
        fx('gust-1',223.5,-33,.52)
        fx('leaf-1',234,-29,.66)
        fx('cloth-1',244.1,-30)
        fx('muster-host',248.62,-28,1.19,.32,2.3)
    else:
        for i in range(24,30):voice(i)
        layer(1,99,116,0,-4)
        layer(1,40,54,15,-2)
        for j in range(9):fx('steel-'+str(1+j%3),1.01+j*3.24,-32,.91,.52)
        fx('ward-2',2.83,-25,1.06)
        fx('heal-1',5.19,-24)
        fx('leaf-3',11.34,-29)
        fx('summon-1',14.76,-22,.83)
        fx('bloom-1',17.63,-23)
        fx('wolf-answer-1',18.25,-22,.71)
        fx('gust-1',24.5,-28)
    for y,tag in zip(tracks,['voice','score','foley']):
        y[-24000:] *= np.linspace(1,0,24000)[:,None]
        y[:] = .87*np.tanh(y/.87)
        with wave.open(str(OUT/f'muster-{part}-{tag}.wav'),'wb') as w:
            w.setparams((2,2,RATE,0,'NONE',''))
            w.writeframes((y*32767).astype('<i2').tobytes())
    print(part,'mixed peak',abs(sum(tracks)).max())


if __name__=='__main__':
    if not all((source/f'muster-{part}-{tag}.wav').is_file() for part in ['memory','1'] for tag in ['voice','score','foley']):
        import muster
        source.mkdir(parents=True,exist_ok=True)
        muster.OUT=source
        muster.mix(0,237)
        muster.mix(1,14)
    for tag in ['voice','score','foley']:
        key=f'muster-1-{tag}.wav'
        copyfile(source/key,OUT/key)
    mix('memory',251)
    mix('2',29)
    for i in range(30,34):render('call-'+str(i-27),read('ash-'+str(i)),-15)
    for i in range(2):render(f'1-{2+i}',read('shoe-'+str(i)),-15)
    for i in range(35,38):render(['1-5','1-6','1'][i-35],read('ash-'+str(i)),-15)
