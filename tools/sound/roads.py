"""Prepare regional dialogue, codas and physical sound cues from local recordings."""
from muster import read, OUT, RATE
from ritual import filt
import numpy as np
import wave


def render(name, samples, gain):
    # Match short-term energy rather than matching one peak.
    windows = samples[:len(samples)//2400*2400].reshape(-1,4800)
    peak = np.sqrt(np.max(np.mean(windows**2,axis=1)))
    pcm = .81*np.tanh(samples * (10**(gain/20)/max(peak,.001))/.81)
    with wave.open(str(OUT / ('road-'+name+'.wav')), 'wb') as target:
        target.setparams((2,2,RATE,0,'NONE',''))
        target.writeframes((pcm*32767).astype('<i2').tobytes())


def dialogue(region, line, take=None):
    """Match the sustained level of Mara's existing codas. Keep quiet consonants."""
    name = (f'road-home-{region}-{line}' if region > 10 else
            f'road-{region}' if line == 7 else f'road-{region}-{line}')
    source = read(take or name)
    voice = filt(source.mean(axis=1, keepdims=True), 64, 10300).ravel()
    # Measure ten millisecond blocks before trimming. Keep the breath into a line
    # and the release of the last syllable. Never remove internal pauses.
    frames = len(voice) // 480
    rms = np.sqrt((voice[:frames*480].reshape(-1,480)**2).mean(axis=1))
    active = np.flatnonzero(rms > max(.00004, rms.max()*.006))
    if len(active) < 25:
        raise ValueError(f'Empty reading {name}')
    start = max(0, (active[0]-6)*480)
    stop = min(len(voice), (active[-1]+12)*480)
    voice = voice[start:stop]
    voice[:240] *= np.linspace(0,1,240)
    voice[-480:] *= np.linspace(1,0,480)
    windows = voice[:len(voice)//2400*2400].reshape(-1,2400)
    levels = np.sqrt((windows**2).mean(axis=1))
    rms = np.sqrt(np.mean(levels[levels>levels.max()*.06]**2))
    gain = min(10**(-21.2/20)/rms, 10**(-12/20)/levels.max())
    # Mono speech at 24 kHz keeps a four-line scene small on phones.
    pcm = .87*np.tanh(voice[::2]*gain/.87)
    with wave.open(str(OUT / (name+'.wav')), 'wb') as target:
        target.setparams((1,2,RATE//2,0,'NONE',''))
        target.writeframes((pcm*32767).astype('<i2').tobytes())
    print(name,round(len(voice)/RATE,2),round(20*np.log10(rms*gain),1))
    read.cache_clear()


def conversations():
    # Elwynn pickups follow in open_hand.py. Its opening uses the original
    # Tom and Mara lines for the shoe, the greeting and the safe return.
    for line in [0,1,4]:
        dialogue(1,line)
    for region in range(2,11):
        for line in range(8):
            dialogue(region,line,f'path-{region}-{line}')
    for region in range(11,41):
        for line in range(8):
            dialogue(region,line,f'home-{region}-{line}')


if __name__ == '__main__':
    conversations()
    # The two notes heard at the loft match Nell's call in the original stem.
    with wave.open(str(OUT/'muster-memory-foley.wav'),'rb') as source:
        source.setpos(round(86.55*RATE))
        sample = np.frombuffer(source.readframes(round(2.1*RATE)),'<i2').reshape(-1,2)/32768.
        sample[:960] *= np.linspace(0,1,960)[:,None]
        sample[-8500:] *= np.linspace(1,0,8500)[:,None]
        render('reply',sample,-22)
    # A knuckle on a hollow board. Keep the transient clear of the words.
    t=np.arange(int(RATE*.225))/RATE
    modes=sum(g*np.cos(2*np.pi*f*t)*np.exp(-d*t)
              for f,g,d in [(158,1,33),(295,.57,47),(448,.67,58),(836,.38,85),(1280,.16,110)])
    tap=(modes+np.random.default_rng(17).normal(size=len(t))*.45*np.exp(-193*t))*np.minimum(1,t*3100)
    render('knock',np.column_stack((tap,np.roll(tap,11)*.89)),-19)
    for source in ['mail-1','leaf-1','cloth-1','bow-2','edge-3','heal-1','foot-1',
                   'foot-3','muster-quay','gust-1','fire-3','ward-2']:
        render(source,read(source),-21)
