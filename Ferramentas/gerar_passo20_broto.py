# Broto Vital com margem: o brilho verde some suavemente antes da borda da imagem
from PIL import Image, ImageDraw, ImageFilter
import math, numpy as np
S=8; N=64*S
im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
d.line([(32*S,56*S),(32*S,36*S)],fill=(86,170,110),width=3*S)
for side in (-1,1):
    pts=[]
    for i in range(40):
        t=i/40*2*math.pi; x=math.cos(t)*12; y=math.sin(t)*6; a=math.radians(-35*side)
        pts.append(((32+side*10+x*math.cos(a)-y*math.sin(a))*S,(40+x*math.sin(a)+y*math.cos(a))*S))
    d.polygon(pts,fill=(104,196,130))
pts=[]
for i in range(60):
    t=i/60*2*math.pi; pts.append(((32+math.sin(t)*9*(1-0.2*math.cos(t)))*S,(22-math.cos(t)*13)*S))
d.polygon(pts,fill=(190,250,205)); d.ellipse([28*S,16*S,32*S,24*S],fill=(255,255,255))
core=im.resize((96,96),Image.LANCZOS)          # mesmo tamanho de antes (96 px a 128 px/unidade)
T=160; M=(T-96)//2
base=Image.new('RGBA',(T,T),(0,0,0,0)); base.alpha_composite(core,(M,M))
a=np.array(base.split()[3].filter(ImageFilter.GaussianBlur(9))).astype(float)
yy,xx=np.mgrid[0:T,0:T]; borda=np.minimum(np.minimum(xx,yy),np.minimum(T-1-xx,T-1-yy))
jan=np.clip(borda/18.0,0,1); jan=jan*jan*(3-2*jan)     # zera o brilho perto da borda, sem degrau
a=np.clip(a*1.0*jan,0,255).astype('uint8')
out=Image.new('RGBA',(T,T),(0,0,0,0))
out.alpha_composite(Image.merge('RGBA',[Image.new('L',(T,T),v) for v in (150,255,180)]+[Image.fromarray(a)]))
out.alpha_composite(base)
out.save('../Assets/Sprites/Cenario/broto_vital.png')
al=np.array(out)[...,3]; print(out.size,'bordas:',al[0].max(),al[-1].max(),al[:,0].max(),al[:,-1].max())
