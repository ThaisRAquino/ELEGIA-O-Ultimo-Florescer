import numpy as np, wave, os
from scipy.signal import lfilter, butter
SR=44100
os.makedirs('sfx',exist_ok=True); os.makedirs('musica',exist_ok=True)
rng=np.random.default_rng(5)

def save(path,x,peak=0.85):
    x=np.asarray(x,dtype=np.float64); m=np.max(np.abs(x))
    if m>0: x=x/m*peak
    with wave.open(path,'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((x*32767).astype(np.int16).tobytes())

def t_(d): return np.arange(int(SR*d))/SR
def env(d,a=0.005,r=None,curve=3.0):
    n=int(SR*d); e=np.ones(n); na=max(1,int(SR*a)); e[:na]=np.linspace(0,1,na)
    tt=np.arange(n)/n; return e*np.exp(-curve*tt) if r is None else e*np.clip(1-(tt-(1-r))/r,0,1)
def sweep(f0,f1,d,shape='sine',exp=True):
    t=t_(d); k=t/d
    f=f0*(f1/f0)**k if exp else f0+(f1-f0)*k
    ph=2*np.pi*np.cumsum(f)/SR
    if shape=='sine': return np.sin(ph)
    if shape=='tri': return 2/np.pi*np.arcsin(np.sin(ph))
    if shape=='saw': return 2*((ph/(2*np.pi))%1)-1
    if shape=='square': return np.sign(np.sin(ph))
def lp(x,fc,order=2): b,a=butter(order,fc/(SR/2)); return lfilter(b,a,x)
def hp(x,fc,order=2): b,a=butter(order,fc/(SR/2),'high'); return lfilter(b,a,x)
def bp(x,f1,f2): b,a=butter(2,[f1/(SR/2),f2/(SR/2)],'band'); return lfilter(b,a,x)
def noise(d): return rng.uniform(-1,1,int(SR*d))
def mix(*parts):
    n=max(len(p[1])+int(p[0]*SR) for p in parts); out=np.zeros(n)
    for (at,x) in parts:
        i=int(at*SR); out[i:i+len(x)]+=x
    return out
def bell(f,d,bright=0.3):
    t=t_(d); return (np.sin(2*np.pi*f*t)+bright*np.sin(2*np.pi*f*2.01*t)*np.exp(-6*t)+0.15*np.sin(2*np.pi*f*3.0*t)*np.exp(-9*t))*np.exp(-3.2*t/d*1.6)*np.minimum(1,t/0.004)

# ------------------------- efeitos -------------------------
save('sfx/pulo.wav', sweep(330,640,0.14,'tri')*env(0.14,curve=2.5)+0.25*lp(noise(0.14),2500)*env(0.14,curve=8),0.55)
save('sfx/esquiva.wav', bp(noise(0.22),700,5000)*env(0.22,a=0.02,curve=3.5)*(0.6+0.4*sweep(3,9,0.22)) ,0.5)
save('sfx/corte.wav', mix((0,bp(noise(0.16),1500,9000)*env(0.16,a=0.01,curve=5)),(0,0.5*sweep(1400,500,0.14,'sine')*env(0.14,curve=5))),0.6)
save('sfx/acerto.wav', mix((0,sweep(220,70,0.14,'square')*env(0.14,curve=6)*0.6),(0,lp(noise(0.1),3500)*env(0.1,curve=9)),(0,0.4*sweep(1500,800,0.08)*env(0.08,curve=8))),0.7)
save('sfx/coleta.wav', mix((0,bell(988,0.35)),(0.07,bell(1318,0.4)),(0.14,0.7*bell(1976,0.45))),0.55)
save('sfx/dano.wav', mix((0,sweep(260,70,0.32,'saw')*env(0.32,curve=4)),(0,0.6*lp(noise(0.2),1800)*env(0.2,curve=7))),0.7)
save('sfx/morte.wav', mix((0,sweep(330,55,1.3,'tri')*env(1.3,a=0.02,curve=2.2)),(0,0.5*sweep(220,40,1.3,'sine')*env(1.3,curve=1.6)),(0.1,0.25*lp(noise(1.0),900)*env(1.0,curve=3))),0.7)
save('sfx/absorver.wav', mix((0,sweep(260,560,0.38,'sine')*env(0.38,a=0.04,curve=1.8)),(0,0.5*sweep(390,840,0.38,'sine')*env(0.38,a=0.06,curve=2.2)),(0,0.2*bp(noise(0.38),2000,7000)*env(0.38,a=0.1,curve=3))),0.5)
save('sfx/cura.wav', mix((0,bell(392,0.6)),(0.12,bell(523,0.6)),(0.24,bell(784,0.9))),0.55)
save('sfx/santuario.wav', mix((0,bell(261.6,1.6,0.2)),(0.18,bell(392,1.6,0.2)),(0.36,bell(523.3,1.8,0.2)),(0.54,0.8*bell(784,2.0,0.2))),0.6)
save('sfx/lamina.wav', mix((0,sweep(500,2400,0.5,'sine')*env(0.5,a=0.05,curve=2)*0.5),(0.2,bell(880,1.0)),(0.32,bell(1318,1.2)),(0,0.3*bp(noise(0.6),3000,9000)*env(0.6,a=0.2,curve=3))),0.6)
save('sfx/alerta.wav', mix((0,sweep(720,760,0.09,'square')*env(0.09,curve=2)*0.5),(0.12,sweep(880,930,0.12,'square')*env(0.12,curve=2)*0.5)),0.4)
save('sfx/purificar.wav', mix((0,bell(523,0.5)),(0.09,bell(659,0.5)),(0.18,bell(784,0.8)),(0,0.3*lp(noise(0.25),2500)*env(0.25,curve=7))),0.55)
save('sfx/impacto.wav', mix((0,sweep(130,36,0.5,'sine')*env(0.5,curve=3.5)),(0,0.7*lp(noise(0.3),700)*env(0.3,curve=6))),0.85)
rg=lp(sweep(150,58,1.2,'saw')+sweep(157,61,1.2,'saw')+0.6*noise(1.2),900)*env(1.2,a=0.08,curve=1.6)*(0.7+0.3*np.sin(2*np.pi*23*t_(1.2)))
save('sfx/rugido.wav', rg,0.8)
save('sfx/vitoria.wav', mix(*[(i*0.2,bell(f,2.6,0.25)) for i,f in enumerate([261.6,329.6,392,523.3,659.3,784])]),0.6)
save('sfx/portao.wav', mix((0,lp(sweep(90,45,0.9,'saw'),500)*env(0.9,a=0.05,curve=2)),(0,0.5*lp(noise(0.9),600)*env(0.9,a=0.1,curve=2.5))),0.7)

# ------------------------- música -------------------------
def reverb(x,mixv=0.3):
    out=x.copy()
    for (d,g) in ((0.089,0.5),(0.127,0.42),(0.173,0.36),(0.211,0.3)):
        n=int(d*SR); y=np.zeros_like(x); b=np.zeros(n+1); b[0]=1; a=np.zeros(n+1); a[0]=1; a[n]=-g
        y=lfilter(b,a,np.concatenate([x,np.zeros(0)])); out+=mixv*np.roll(lp(y,3500),n)*0.5
    return out
def add_wrap(buf,at,x):
    i=int(at*SR)%len(buf); n=len(x)
    while n>0:
        k=min(n,len(buf)-i); buf[i:i+k]+=x[len(x)-n:len(x)-n+k]; n-=k; i=0
def pad(f,d):
    t=t_(d); e=np.minimum(1,t/1.6)*np.minimum(1,(d-t)/1.8)
    s=sum(np.sin(2*np.pi*f*(1+dt)*t+ph) for dt,ph in ((0,0),(0.004,1.1),(-0.004,2.3)))/3
    s+=0.25*(2/np.pi*np.arcsin(np.sin(2*np.pi*f*2*t)))*np.minimum(1,t/2.5)
    return lp(s*e,1800)
A=220.0
N={'A2':110,'C3':130.81,'D3':146.83,'E3':164.81,'F2':87.31,'G2':98,'F3':174.61,'G3':196,'A3':220,'B3':246.94,'C4':261.63,'D4':293.66,'E4':329.63,'F4':349.23,'G4':392,'A4':440,'B4':493.88,'C5':523.25,'D5':587.33,'E5':659.25,'G5':783.99,'A5':880}
# tema do Nilo (o mesmo desenho melódico do protótipo)
TEMA=['A3','D4','G4','E4','A4','D4','C5','G4','C4','E4','A4','G4','D4','A3','E4','C4']

def bosque():
    L=48.0; buf=np.zeros(int(L*SR))
    acordes=[('A2',['A3','C4','E4']),('F2',['F3','A3','C4']),('C3',['G3','C4','E4']),('G2',['G3','B3','D4']),
             ('A2',['A3','C4','E4']),('F2',['F3','A3','C4']),('D3',['F3','A3','D4']),('E3',['G3','B3','E4'])]
    for i,(baixo,notas) in enumerate(acordes):
        at=i*6.0
        add_wrap(buf,at,0.5*pad(N[baixo],7.5))
        for n in notas: add_wrap(buf,at,0.22*pad(N[n],7.5))
    mel=np.zeros_like(buf)
    for i,n in enumerate(TEMA):
        add_wrap(mel,i*3.0+0.0,0.5*bell(N[n],3.2,0.25))
        if i%4==2: add_wrap(mel,i*3.0+1.5,0.22*bell(N[n]*2,2.4,0.2))
    buf+=mel
    y=buf+0.35*np.roll(lp(buf,2500),int(0.31*SR))+0.22*np.roll(lp(buf,2000),int(0.67*SR))
    save('musica/bosque.wav',y,0.6)
    # camada do florescer: mesma duração, entra quando o bosque revive
    lay=np.zeros(int(L*SR))
    arp=['E5','C5','A4','C5','G5','E5','C5','E5']
    for i in range(int(L/0.75)):
        ac=acordes[int(i*0.75//6)%8][1]
        n=N[ac[i%3]]*2
        add_wrap(lay,i*0.75,0.3*bell(n,1.4,0.15))
    for i,n in enumerate(TEMA):
        t=t_(2.9); f=N[n]*2
        fl=np.sin(2*np.pi*f*t+0.25*np.sin(2*np.pi*5.2*t))*np.minimum(1,t/0.35)*np.minimum(1,(2.9-t)/0.7)
        add_wrap(lay,i*3.0,0.2*lp(fl,3000))
    y=lay+0.4*np.roll(lp(lay,3000),int(0.31*SR))+0.25*np.roll(lp(lay,2500),int(0.67*SR))
    save('musica/bosque_florescer.wav',y,0.45)

def chefe():
    bpm=104.0; beat=60/bpm; bars=16; L=bars*4*beat; buf=np.zeros(int(L*SR))
    raizes=['A2','A2','F2','G2','A2','A2','D3','E3']*2
    for b in range(bars):
        f=N[raizes[b]]
        for s in range(8):
            at=(b*4+s*0.5)*beat
            d=beat*0.5
            x=lp(sweep(f,f,d,'saw')+sweep(f*1.005,f*1.005,d,'saw'),500+300*(s%2))*env(d,a=0.004,curve=2.5)
            add_wrap(buf,at,0.5*x)
        for k in (0,1.5,2,3.5):
            add_wrap(buf,(b*4+k)*beat,0.9*sweep(120,42,0.22,'sine')*env(0.22,curve=4.5))
        for k in (1,3):
            add_wrap(buf,(b*4+k)*beat,0.3*bp(noise(0.14),1500,6000)*env(0.14,curve=7))
        # cordas tensas
        t=t_(4*beat); e=np.minimum(1,t/0.4)*np.minimum(1,(4*beat-t)/0.5)
        for mult in (2,2.4 if b%4<2 else 2.25,3):
            add_wrap(buf,b*4*beat,0.11*lp(sum(2*((f*mult*(1+dt)*t)%1)-1 for dt in (0,0.006,-0.006)),1600)*e)
    # o tema do Nilo, mais rápido e em registro grave
    for i,n in enumerate(TEMA*2):
        add_wrap(buf,i*2*beat,0.34*bell(N[n],1.4,0.5))
    y=buf+0.2*np.roll(lp(buf,2500),int(0.19*SR))
    save('musica/chefe.wav',y,0.6)

bosque(); chefe()
import glob
for f in sorted(glob.glob('sfx/*.wav')+glob.glob('musica/*.wav')):
    w=wave.open(f); print(f, round(w.getnframes()/SR,2),'s', os.path.getsize(f)//1024,'KB')
