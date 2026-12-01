import numpy as np, wave
from gerar_audio import *

def chefe_batalha():
    bpm=132.0; beat=60/bpm; bars=16; L=bars*4*beat; n=int(L*SR)
    drums=np.zeros(n); bass=np.zeros(n); harm=np.zeros(n); lead=np.zeros(n)
    raizes=['A2','A2','F2','G2','A2','A2','D3','E3']*2
    terca={'A2':1.189,'F2':1.26,'G2':1.26,'D3':1.189,'E3':1.26}   # menor ou maior
    kick=mix((0,sweep(150,40,0.26,'sine')*env(0.26,curve=4.2)),(0,0.3*lp(noise(0.03),3000)*env(0.03,curve=5)))
    snare=mix((0,bp(noise(0.2),1200,7000)*env(0.2,curve=6)),(0,0.5*sweep(210,160,0.12,'sine')*env(0.12,curve=7)))
    hat=hp(noise(0.05),7000)*env(0.05,curve=7)
    for b in range(bars):
        f=N[raizes[b]]; t0=b*4*beat
        for k in range(4):
            add_wrap(drums,t0+k*beat,1.0*kick)
            if k in (1,3): add_wrap(drums,t0+k*beat,0.7*snare)
        if b%4==3:
            for k in (3.25,3.5,3.75): add_wrap(drums,t0+k*beat,0.55*snare)   # virada
        for k in range(8):
            add_wrap(drums,t0+k*0.5*beat,(0.28 if k%2 else 0.16)*hat)
        # baixo em semicolcheias com salto de oitava
        for s in range(16):
            ff=f*(2 if s%4==2 else 1)
            d=beat*0.25
            x=lp(sweep(ff,ff,d,'saw')+0.6*sweep(ff*1.006,ff*1.006,d,'square'),650+250*(s%2))*env(d,a=0.003,curve=2.2)
            add_wrap(bass,t0+s*d,0.6*x)
        # acordes em ritmo sincopado
        for (k,dur) in ((0,0.7),(1.5,0.45),(2.5,0.45),(3,0.9)):
            d=dur*beat; t=t_(d); e=np.minimum(1,t/0.01)*np.exp(-2.2*t/d)
            x=sum(sum(2*((f*2*m*(1+dt)*t)%1)-1 for dt in (0,0.007,-0.007)) for m in (1,terca[raizes[b]],1.498))
            add_wrap(harm,t0+k*beat,0.07*lp(x,2600)*e)
    # o tema do Nilo, agora rápido e em tom de combate
    seq=TEMA*2
    for i,nm in enumerate(seq):
        d=beat*1.9; t=t_(d); f=N[nm]*2
        vib=0.012*np.sin(2*np.pi*5.5*t)*np.minimum(1,t/0.2)
        ph=2*np.pi*np.cumsum(f*(1+vib))/SR
        x=lp(0.6*np.sign(np.sin(ph))+0.5*(2*((ph/(2*np.pi))%1)-1),3200)*np.minimum(1,t/0.015)*np.exp(-1.6*t/d)
        add_wrap(lead,i*2*beat,0.34*x)
    lead=lead+0.3*np.roll(lead,int(0.75*beat*SR))
    y=1.0*drums+0.9*bass+1.0*harm+0.9*lead
    y=np.tanh(1.7*y/np.max(np.abs(y)))     # compressão suave: mais presença
    save('musica/chefe.wav',y,0.95)
    x=y/np.max(np.abs(y))*0.95
    print('chefe', round(L,2),'s rms',round(float(np.sqrt((x**2).mean())),3), 'emenda', round(float(abs(x[0]-x[-1])),3))
chefe_batalha()
