"""Offline stereo scores for the ally ceremonies. Uses local takes, no synthesis service."""
from pathlib import Path
import wave
import numpy as np
from ritual import render, RATE, index, filt

ROOT = Path(__file__).resolve().parents[2]
RAW = ROOT / '_work/vineyard-sfx/raw'
OUT = ROOT / '_work/war-media'


def compose():
    # Share the sound of magic and struck gold with the scrolls. Build fresh
    # arrangements with space between impacts. No parchment or duplicate rolls.
    bank = {name: np.frombuffer(data, '<i2').reshape(-1, 2)/32768.
            for name, data in render(RAW)}

    def add(key, at, level, rate=1., length=None, pan=0., reverse=False, cut=0., fade=.13):
        if key not in bank:
            path = RAW / (key+'.wav')
            with wave.open(str(path), 'rb') as take:
                assert take.getparams()[:3] == (2, 2, RATE)
                data = take.readframes(min(take.getnframes(), path.stat().st_size//4))
            bank[key] = filt(np.frombuffer(data,'<i2').reshape(-1,2)/32768., 55, 15500)
        y = bank[key]
        if reverse:
            y = y[::-1]
        start = index(at)
        n = min(len(mix)-start, index(length) if length else len(mix))
        x = np.arange(index(cut),len(y)-1,rate)[:n]
        axis = np.arange(len(y))
        signal = np.column_stack([np.interp(x,axis,c) for c in y.T])
        t = np.arange(len(x))/RATE
        signal *= np.clip(np.minimum(t/.004,(t[-1]-t)/fade),0,1)[:,None]
        window = index(.045)
        loudest = np.sqrt(np.square(signal[:len(x)//window*window]).reshape(-1,window*2).mean(1).max())
        if loudest < .0001:
            raise ValueError(key)
        signal *= 10**(level/20) / loudest
        mix[start:start+len(x)] += signal * np.sqrt([1-pan,1+pan])

    def write(name):
        pcm = .94*np.tanh(mix/.94)
        peak = np.abs(pcm).max()
        rms = np.sqrt((pcm**2).mean())
        print(name,round(len(pcm)/RATE,2),'peak',round(20*np.log10(peak),1),'rms',round(20*np.log10(rms),1))
        with wave.open(str(OUT/('growth-'+name+'.wav')),'wb') as w:
            w.setparams((2,2,RATE,0,'NONE',''))
            w.writeframes((pcm*32767).astype('<i2').tobytes())

    for element,source in zip(('fire','water','wind','light','dark'),
                              ('ember-1','tide-1','gust-1','light-3','warp-1')):
        mix = np.zeros((index(6.53),2))
        add('cloth-1',.02,-26,.89,.65)
        add('ward-2',.15,-29,.74,1.1)
        for i,pitch in enumerate((1,1.123,1.26,1.498,2)):
            add('gem-3',.39+.145*i,-30+i*.7,pitch,.47,(i-2)*.29)
        add('surge',1.12,-20,1.,2.71,fade=.26)
        add(source,1.32,-24,.91,2.33,-.25,fade=.46)
        add(source,2.62,-27,1.19,1.13,.33,fade=.31)
        add('gust-4',3.32,-23,1.1,.58,reverse=True)
        add('dawn',4.04,-12,.998,2.46,fade=.44)
        add(source,4.09,-22,1.26,1.32)
        add('rock-4',4.66,-18,1.1,.44)
        add('mail-1',4.68,-26,1.12,.69)
        add('bloom-1',5.51,-25,1.16,.99,fade=.22)
        add('rank-3',5.53,-26,1.,.95,fade=.2)
        write('awaken-'+element)
    for last in (False,True):
        mix = np.zeros((index(4.54 if last else 3.83),2))
        add('gear-1',.02,-25,.91,.67)
        add('rock-4',.23,-24,1.32,.63)
        add('forge-2',.46,-25,1.3,.42)
        add('breach',.72,-21,1.,1.52)
        hit = 3.25 if last else 2.49
        if last:
            add('surge',1.65,-20,1.,1.36,cut=1.44,fade=.23)
        add('gust-1',hit-.46,-22,1.3,.41)
        add('star-final',hit-.026,-12,.97)
        add('arrival',hit+.012,-18 if last else -22,1.,1.24,fade=.38)
        add('forge-2',hit+.015,-25,1.2,.32)
        write('crown' if last else 'evolve')
    for last in (False,True):
        mix = np.zeros((index(2.36),2))
        add('equip-2',.035,-23,1.03,.46)
        add('cloth-1',.35,-22,.91,.46)
        add('edge-1',.71,-21,1.09,.34)
        add('hit-1',1.04,-17,.88,.56)
        add('star' if not last else 'star-final',1.025,-18,1.1)
        add('rank-3',1.24,-24,1.23,.96)
        if last:
            add('bloom-1',1.38,-22,1.15,.9)
        write('master' if last else 'train')


if __name__ == '__main__':
    compose()
