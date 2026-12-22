#!/usr/bin/env python3
"""Original, nonverbal source-filter sound synthesis for After the Fall.
No samples, voice recordings or third-party audio. Needs Python 3 + NumPy.
Every clip is one-shot, mono 24 kHz, signed 16-bit PCM, with deterministic seeds.
"""
from pathlib import Path
import math
import wave
import hashlib
import json
import numpy as np

RATE=24000
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Assets/_Project/Resources/Art/Audio/Infected'
# duration seconds, fundamental range, formants, voice fraction, dB peak
FAMILIES={
    'idle':(.99,1.55,(69,94),(320,880,2170),.34,-12.0),
    'listen':(.46,.75,(96,126),(400,1120,2700),.14,-14.0),
    'noticed':(.62,.96,(86,130),(460,1190,2450),.57,-7.8),
    'pursuit':(.93,1.32,(74,111),(540,1320,2360),.64,-8.0),
    'attack':(.46,.76,(89,145),(670,1660,2780),.76,-4.1),
    'hurt':(.35,.56,(113,176),(660,1540,2830),.57,-6.0),
    'collapse':(.87,1.28,(61,95),(350,910,1990),.46,-9.0),
    'caller':(1.32,1.82,(92,143),(560,1190,2400),.76,-4.6),
    'shamble':(.28,.45,(0,0),(0,0,0),0,-16.0),
    'feeding':(.72,1.12,(0,0),(0,0,0),0,-14.0),
}
def band(x,lo,hi):
    hz=np.fft.rfftfreq(x.size,1/RATE)
    # Smooth spectral edges avoid metallic filter ringing.
    high=1-np.exp(-(hz/max(1,lo))**4)
    low=np.exp(-(hz/max(1,hi))**4)
    return np.fft.irfft(np.fft.rfft(x)*high*low,n=x.size)
def formants(x,fs,breathy):
    hz=np.fft.rfftfreq(x.size,1/RATE)
    response=.065*np.exp(-(hz/5900)**2)
    for f,width,gain in zip(fs,(170,280,520),(1.0,.67,.24)):
        response+=gain*np.exp(-.5*((hz-f)/(width*(1+.5*breathy)))**2)
    response*= (1-np.exp(-(hz/95)**2)) * np.exp(-(hz/6100)**4)
    return np.fft.irfft(np.fft.rfft(x)*response,n=x.size)
def unit(x):
    return x/(np.sqrt(np.mean(x*x))+1e-9)
def shaped_noise(rng,n,lo,hi):
    return unit(band(rng.normal(size=n),lo,hi))
def bell(u,center,width):
    return np.exp(-.5*((u-center)/width)**2)
def curve(u,knots):
    return np.interp(u,np.linspace(0,1,len(knots)),knots)
def render(kind,variant):
    rng=np.random.default_rng(391811+list(FAMILIES).index(kind)*1907+variant*101)
    d0,d1,(low,high),fs,voice,peak=FAMILIES[kind]
    duration=np.linspace(d0,d1,3)[variant-1] + rng.uniform(-.018,.018)
    n=round(duration*RATE); t=np.arange(n)/RATE; u=t/duration
    if kind=='shamble':
        # Dry sole scuff, a dull first contact and tiny loose-grit tail.
        scrape=shaped_noise(rng,n,340,4500)*bell(u,.37,.19)
        grit=shaped_noise(rng,n,900,6800)*bell(u,.54,.2)
        foot=shaped_noise(rng,n,55,450)*bell(u,.17,.055)
        grain=np.clip(.55+.45*np.sin(2*np.pi*(26+variant*7)*t+rng.uniform(0,6)),.02,1)
        raw=.44*scrape*grain+.14*grit+.54*foot
    elif kind=='feeding':
        # Original fictional close-range broken breath/fabric movement,
        # three uneven contact pulses, entirely procedural and nonverbal.
        low=shaped_noise(rng,n,65,740);air=shaped_noise(rng,n,240,3100)
        rustle=shaped_noise(rng,n,700,4300)
        centers=(.18,.46,.79)
        slow=sum((.48+.18*rng.random())*bell(u,c+rng.uniform(-.035,.035),.10) for c in centers)
        taps=sum(bell(u,c+.045,.026) for c in centers)
        jitter=np.clip(.85+.14*np.sin(2*np.pi*(12+variant*3)*t),.15,1)
        raw=.53*low*slow+.33*air*slow*jitter+.16*rustle*taps
    else:
        # Natural irregular coarse glottal pulse with voiced fry, breath turbulence,
        # independent pitch/air envelopes and a pair of drifting vocal cavities.
        f0=rng.uniform(low,high)
        contours={
          'idle':[.98,.92,1.06,.92,.71],
          'listen':[1.06,1.03,.97,.92,.72],
          'noticed':[.76,1.03,1.17,1.03,.67],
          'pursuit':[.95,1.14,.85,1.11,.79],
          'attack':[1.05,1.26,1.08,.84,.63],
          'hurt':[1.24,1.14,.97,.77,.59],
          'collapse':[1.02,.88,.75,.61,.47],
          'caller':[.67,.94,1.16,1.02,.73],
        }
        jitter=shaped_noise(rng,n,8,36)
        pitch=f0*curve(u,contours[kind])*(1+.035*jitter+.022*np.sin(t*(34+variant*3)))
        phase=np.cumsum(np.maximum(36,pitch))/RATE
        cycle=np.mod(phase,1)
        pulse=np.exp(-.5*((cycle-.19)/.075)**2)-.58*np.exp(-.5*((cycle-.41)/.13)**2)
        fry=(.78+.22*np.cos(np.pi*np.floor(phase)))*(1+.12*np.sin(phase*2*np.pi*.41))
        voiced=unit(band(pulse*fry,45,4600))
        air=shaped_noise(rng,n,120,4900)
        gravel=shaped_noise(rng,n,170,2600)
        creak=shaped_noise(rng,n,65,770)
        # Formant positions drift downward with exhalation and vary per individual.
        start=np.array(fs)*rng.uniform(.88,1.15,3)
        end=start*np.array([rng.uniform(.77,.94),rng.uniform(.9,1.07),rng.uniform(.9,1.04)])
        mouth=curve(u,[0,.2,.72,1])
        voiced0=unit(formants(.84*voiced+.16*gravel,start,0.18))
        voiced1=unit(formants(.79*voiced+.21*gravel,end,.30))
        chord=voiced0*(1-mouth)+voiced1*mouth
        turbulence=unit(formants(.78*air+.22*gravel,start,1.0))
        pulse_am=np.clip(.82+.13*np.sin(phase*2*np.pi*.51)+.08*jitter,.38,1.22)
        # Envelopes intentionally asymmetric and state-specific.
        if kind=='idle':
            vocal=bell(u,.45,.22); breath=bell(u,.25,.13)+.7*bell(u,.79,.16)
        elif kind=='listen':
            vocal=.46*bell(u,.31,.12);breath=bell(u,.29,.09)+.49*bell(u,.64,.18)
        elif kind=='noticed':
            vocal=bell(u,.41,.17)+.30*bell(u,.72,.14);breath=.65*bell(u,.14,.08)+.44*bell(u,.67,.18)
        elif kind=='pursuit':
            vocal=.81*bell(u,.22,.105)+bell(u,.56,.14)+.44*bell(u,.83,.13);breath=.88*bell(u,.08,.075)+.64*bell(u,.40,.09)+.67*bell(u,.84,.12)
        elif kind=='attack':
            vocal=bell(u,.26,.16)+.32*bell(u,.58,.16);breath=.86*bell(u,.15,.09)+.53*bell(u,.52,.2)
        elif kind=='hurt':
            vocal=bell(u,.18,.11)+.36*bell(u,.52,.14);breath=bell(u,.25,.15)+.29*bell(u,.79,.13)
        elif kind=='collapse':
            vocal=bell(u,.22,.14)+.5*bell(u,.47,.12)+.21*bell(u,.76,.11);breath=.52*bell(u,.26,.1)+.73*bell(u,.65,.18)
        else:
            vocal=.67*bell(u,.26,.18)+bell(u,.52,.19)+.39*bell(u,.80,.13);breath=.46*bell(u,.11,.08)+.55*bell(u,.86,.12)
        voiced_gate=voice*vocal*pulse_am
        breath_gate=(1-voice*.62)*breath
        raw=voiced_gate*chord+breath_gate*turbulence+.14*vocal*creak
        # Small simultaneous dry-mouth transient, per family rather than a
        # repeated stock effect; collapse adds a short dull fabric/body contact.
        if kind in ('noticed','attack','hurt'):
            raw+=.13*shaped_noise(rng,n,800,5200)*bell(u,.075,.025)
        if kind=='collapse':
            raw+=.19*shaped_noise(rng,n,100,1250)*bell(u,.82,.05)
        if kind=='caller':
            raw+=.12*unit(formants(voiced, start*.78,.14))*vocal
    raw=band(raw,52,7100)
    # Smooth gain staging, no DC, click, clipping, hard limiter or post echo.
    raw=np.tanh(raw*.71)
    raw-=np.mean(raw)
    fadein=min(round(.022*RATE),n//5); fadeout=min(round(.065*RATE),n//4)
    raw[:fadein]*=np.sin(np.linspace(0,np.pi/2,fadein))**2
    raw[-fadeout:]*=np.cos(np.linspace(0,np.pi/2,fadeout))**2
    raw*=10**(peak/20)/(np.max(np.abs(raw))+1e-9)
    return np.rint(raw*32767).astype('<i2')
def main():
    OUT.mkdir(parents=True,exist_ok=True)
    summary=[]
    for fam in FAMILIES:
        for take in (1,2,3):
            pcm=render(fam,take); name=f'{fam}_{take:02}.wav';path=OUT/name
            with wave.open(str(path),'wb') as f:
                f.setnchannels(1);f.setsampwidth(2);f.setframerate(RATE);f.writeframes(pcm.tobytes())
            # Verify independently from decoded PCM, not the pre-quantized float.
            with wave.open(str(path),'rb') as f:
                assert (f.getnchannels(),f.getsampwidth(),f.getframerate())==(1,2,RATE)
                d=np.frombuffer(f.readframes(f.getnframes()),dtype='<i2').astype(float)/32768
            pk=20*math.log10(np.max(np.abs(d)));rms=20*math.log10(np.sqrt(np.mean(d*d)))
            assert d[0]==0 and d[-1]==0 and np.max(np.abs(d))<.65 and abs(d.mean())<.007
            summary.append(dict(file=name,seconds=round(len(d)/RATE,3),peak_dbfs=round(pk,2),
                 rms_dbfs=round(rms,2),sha256=hashlib.sha256(path.read_bytes()).hexdigest()))
    print(json.dumps(summary,indent=2))
if __name__=='__main__': main()
