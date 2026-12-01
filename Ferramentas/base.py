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

