from PIL import Image, ImageDraw, ImageFilter
import math, os
os.makedirs('p4',exist_ok=True)

def glow_under(im,col,blur,amount):
    a=im.split()[3].filter(ImageFilter.GaussianBlur(blur))
    out=Image.new('RGBA',im.size,(0,0,0,0))
    out.alpha_composite(Image.merge('RGBA',[Image.new('L',im.size,v) for v in col]+[a.point(lambda v:int(v*amount))]))
    out.alpha_composite(im); return out

def folha(cheia):
    S=4; N=64*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    pts=[]
    for i in range(60):
        t=i/60*2*math.pi
        x=math.sin(t)*17*(1-0.25*math.cos(t)); y=-math.cos(t)*24
        a=math.radians(35); pts.append(((32+x*math.cos(a)-y*math.sin(a))*S,(32+x*math.sin(a)+y*math.cos(a))*S))
    if cheia:
        d.polygon(pts,fill=(70,160,100)); 
        d.line([(19*S,46*S),(45*S,16*S)],fill=(150,226,166),width=int(1.6*S))
        for k in (0.3,0.55,0.8):
            x=19+(45-19)*k; y=46+(16-46)*k
            d.line([(x*S,y*S),((x+7)*S,(y+1)*S)],fill=(120,204,142),width=S); d.line([(x*S,y*S),((x-1)*S,(y-8)*S)],fill=(120,204,142),width=S)
        d.line(pts+[pts[0]],fill=(18,48,36),width=int(1.6*S),joint='curve')
        im=im.resize((64,64),Image.LANCZOS); im=glow_under(im,(232,198,106),4,0.55)
    else:
        d.polygon(pts,fill=(20,26,48,200)); d.line(pts+[pts[0]],fill=(70,80,120),width=int(1.6*S),joint='curve')
        im=im.resize((64,64),Image.LANCZOS)
    im.save('p4/vida_cheia.png' if cheia else 'p4/vida_vazia.png')

def seiva():
    S=4; N=64*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.polygon([(32*S,8*S),(48*S,32*S),(32*S,56*S),(16*S,32*S)],fill=(255,243,196))
    d.polygon([(32*S,8*S),(32*S,56*S),(16*S,32*S)],fill=(232,198,106))
    d.polygon([(32*S,14*S),(38*S,30*S),(32*S,34*S)],fill=(255,255,255))
    im=im.resize((64,64),Image.LANCZOS); glow_under(im,(232,198,106),6,0.8).save('p4/seiva.png')

def espinhos():
    S=4; W=64*S; H=40*S; im=Image.new('RGBA',(W*3,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    for k in range(3):
        for (bx,w,h,lean) in ((6,13,30,2),(20,11,22,-2),(31,14,36,1),(45,12,26,-3),(57,12,31,2)):
            x=(bx+k*64)*S
            d.polygon([(x-w/2*S,H),(x+lean*S,H-h*S),(x+w/2*S,H)],fill=(18,12,22))
            d.polygon([(x-w/6*S,H),(x+lean*S,H-h*S),(x+w/2*S,H)],fill=(34,22,40))
            tx=x+lean*S; ty=H-h*S
            d.polygon([(tx,ty),(tx-2.2*S+lean*0.2*S,ty+8*S),(tx+2.6*S,ty+8*S)],fill=(214,62,84))
    im=im.crop((W,0,2*W,H)).resize((64,40),Image.LANCZOS)
    glow_under(im,(194,54,74),3,0.45).save('p4/espinhos.png')

def santuario():
    S=4; N=256*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    st=(52,54,84); sd=(34,36,60); sl=(78,82,120)
    G=248  # chão
    # base
    d.rounded_rectangle([40*S,(G-14)*S,216*S,G*S],radius=5*S,fill=sd)
    d.rounded_rectangle([52*S,(G-26)*S,204*S,(G-12)*S],radius=5*S,fill=st)
    # pilares
    for x0 in (62,170):
        d.rounded_rectangle([x0*S,90*S,(x0+24)*S,(G-24)*S],radius=6*S,fill=st)
        d.rectangle([(x0+16)*S,96*S,(x0+24)*S,(G-26)*S],fill=sd)
        d.line([((x0+5)*S,110*S),((x0+5)*S,(G-40)*S)],fill=sl,width=2*S)
        for yy in (120,150,180): d.line([((x0+10)*S,yy*S),((x0+18)*S,(yy+4)*S)],fill=sd,width=2*S)
    # arco
    d.pieslice([56*S,40*S,200*S,170*S],180,360,fill=st)
    d.pieslice([82*S,66*S,174*S,160*S],180,360,fill=(0,0,0,0))
    d.rectangle([82*S,100*S,174*S,170*S],fill=(0,0,0,0))
    d.arc([60*S,44*S,196*S,166*S],180,360,fill=sl,width=3*S)
    # runas
    for (x,y) in ((128,52),(96,66),(160,66)):
        d.ellipse([(x-4)*S,(y-4)*S,(x+4)*S,(y+4)*S],outline=(190,186,255),width=2*S)
    # musgo
    for (x,y,w) in ((60,88,30),(168,88,30),(50,G-28,60),(150,G-28,56)):
        d.rounded_rectangle([x*S,y*S,(x+w)*S,(y+7)*S],radius=3*S,fill=(56,134,88))
        d.rounded_rectangle([(x+2)*S,y*S,(x+w-2)*S,(y+2.5)*S],radius=1*S,fill=(104,186,126))
    base=im.resize((256,256),Image.LANCZOS)
    # raiz luminosa
    L=Image.new('RGBA',(N,N),(0,0,0,0)); dl=ImageDraw.Draw(L)
    pts=[(128+10*math.sin(t*3.2)*(1-t*0.3),(G-26)-t*104) for t in [i/40 for i in range(41)]]
    dl.line([(x*S,y*S) for x,y in pts],fill=(120,96,60),width=7*S,joint='curve')
    dl.line([(x*S,y*S) for x,y in pts],fill=(255,236,170),width=3*S,joint='curve')
    ex,ey=pts[-1]
    for (ang,ln) in ((-40,16),(40,15),(0,12)):
        a=math.radians(ang-90); dl.line([(ex*S,ey*S),((ex+math.cos(a)*ln)*S,(ey+math.sin(a)*ln)*S)],fill=(255,236,170),width=3*S)
    dl.ellipse([(ex-5)*S,(ey-19)*S,(ex+5)*S,(ey-9)*S],fill=(255,250,220))
    L=L.resize((256,256),Image.LANCZOS)
    L=glow_under(L,(232,198,106),8,0.9)
    out=Image.new('RGBA',(256,256),(0,0,0,0)); out.alpha_composite(base); out.alpha_composite(L)
    out.save('p4/santuario.png')

def tecla(letra,nome):
    S=4; N=64*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.rounded_rectangle([8*S,8*S,56*S,56*S],radius=12*S,fill=(12,14,31,230),outline=(232,198,106),width=3*S)
    c=(255,243,196); w=5*S
    if letra=='E':
        d.line([(24*S,19*S),(24*S,45*S)],fill=c,width=w)
        for y in (19,32,45): d.line([(22*S,y*S),((42 if y!=32 else 38)*S,y*S)],fill=c,width=w)
    im.resize((64,64),Image.LANCZOS).save('p4/'+nome)

folha(True); folha(False); seiva(); espinhos(); santuario(); tecla('E','dica_e.png')
pv=Image.new('RGB',(700,330),(14,18,44))
x=10
for n in ('vida_cheia','vida_vazia','seiva','dica_e','espinhos'):
    im=Image.open('p4/'+n+'.png'); pv.paste(im,(x,10),im); x+=80
s=Image.open('p4/santuario.png'); pv.paste(s,(420,60),s)
e=Image.open('p4/espinhos.png')
for i in range(4): pv.paste(e,(20+i*64,200),e)
pv.save('p4_previa.png')
