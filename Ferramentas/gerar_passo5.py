from PIL import Image, ImageDraw, ImageFilter
import math, os
os.makedirs('p5',exist_ok=True)

def glow_under(im,col,blur,amount):
    a=im.split()[3].filter(ImageFilter.GaussianBlur(blur))
    out=Image.new('RGBA',im.size,(0,0,0,0))
    out.alpha_composite(Image.merge('RGBA',[Image.new('L',im.size,v) for v in col]+[a.point(lambda v:min(255,int(v*amount)))]))
    out.alpha_composite(im); return out

# ---------------- criatura corrompida: quadros 128px, chão em y=120 ----------------
def criatura(nome,bob=0,sq=0,st=0,legs=(0,0,0,0),eye=(255,90,110),eyeh=1.0,glow=0.45,mouth=0,shake=0,droop=0):
    S=4; N=128*S; G=120
    im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    cx=64+shake; top=G-58+bob+sq*10+droop*5; bot=G-12+bob
    w=40+sq*7+st*10; h=bot-top
    cy=(top+bot)/2
    body=(26,16,34); body2=(44,28,58); rim=(86,54,104)
    # pernas
    for i,(lx) in enumerate((-24,-9,9,24)):
        ly=legs[i]
        x=cx+lx*(1+st*0.25)
        d.line([(x*S,(bot-6)*S),((x+ (3 if lx>0 else -3))*S,(G-2-ly)*S)],fill=body,width=6*S)
        d.ellipse([(x-5+(3 if lx>0 else -3))*S,(G-6-ly)*S,(x+7+(3 if lx>0 else -3))*S,(G-ly)*S],fill=body)
    # espinhos nas costas
    for (ox,ln,lean) in ((-26,20,-10),(-13,28,-5),(1,32,0),(14,26,6),(27,18,11)):
        bx=cx+ox*(1+st*0.2); by=top+8+abs(ox)*0.28
        d.polygon([((bx-7)*S,(by+8)*S),((bx+lean-droop*4)*S,(by-ln+droop*8)*S),((bx+7)*S,(by+8)*S)],fill=body)
        d.polygon([((bx)*S,(by+8)*S),((bx+lean-droop*4)*S,(by-ln+droop*8)*S),((bx+7)*S,(by+8)*S)],fill=body2)
        tx=bx+lean-droop*4; ty=by-ln+droop*8
        d.polygon([(tx*S,ty*S),((tx-2.5)*S,(ty+8)*S),((tx+2.5)*S,(ty+8)*S)],fill=(214,62,84))
    # corpo
    d.ellipse([(cx-w)*S,top*S,(cx+w)*S,bot*S],fill=body)
    d.ellipse([(cx-w+5)*S,(top+4)*S,(cx+w-9)*S,(bot-9)*S],fill=body2)
    d.ellipse([(cx-w+12)*S,(top+12)*S,(cx+w-4)*S,(bot-2)*S],fill=body)
    d.arc([(cx-w)*S,top*S,(cx+w)*S,bot*S],200,340,fill=rim,width=2*S)
    # veios de corrupção
    for (x0,y0,x1,y1) in ((-20,6,-10,16),(-10,16,-14,26),(-2,2,4,14)):
        d.line([((cx+x0)*S,(cy+y0)*S),((cx+x1)*S,(cy+y1)*S)],fill=(194,54,74),width=int(1.6*S))
    # olhos (olhando para a direita)
    L=Image.new('RGBA',(N,N),(0,0,0,0)); dl=ImageDraw.Draw(L)
    for ex in (10,27):
        x=cx+ex*(1+st*0.15); y=cy-4+droop*3
        dl.polygon([((x-7)*S,(y-5*eyeh)*S),((x+7)*S,(y-1*eyeh)*S),((x+6)*S,(y+4*eyeh)*S),((x-6)*S,(y+3*eyeh)*S)],fill=eye)
    if mouth:
        mx=cx+20; my=cy+13
        dl.polygon([((mx-14)*S,(my-3)*S),((mx+16)*S,(my-1)*S),((mx+2)*S,(my+4+mouth*7)*S)],fill=(255,120,90))
    im=im.resize((128,128),Image.LANCZOS); L=L.resize((128,128),Image.LANCZOS)
    out=glow_under(im,(194,54,74),5,glow)
    out.alpha_composite(glow_under(L,eye,4,1.2))
    out.save('p5/criatura_'+nome+'.png')

for i in range(4):
    ph=i/4*2*math.pi; s=math.sin(ph)
    criatura('walk_%d'%i,bob=-abs(s)*2,legs=(max(0,s)*6,max(0,-s)*6,max(0,s)*6,max(0,-s)*6))
criatura('tele_0',sq=1,shake=-2,eye=(255,200,120),eyeh=1.3,glow=1.3)
criatura('tele_1',sq=1,shake=2,eye=(255,230,160),eyeh=1.4,glow=1.6)
criatura('lunge_0',st=1,sq=0.2,mouth=1,eye=(255,220,150),eyeh=1.2,glow=1.0,legs=(5,2,5,2))
criatura('rest_0',droop=1,sq=0.5,eye=(150,70,90),eyeh=0.45,glow=0.2)
criatura('rest_1',droop=1,sq=0.42,bob=-1,eye=(150,70,90),eyeh=0.45,glow=0.2)

# ---------------- corte da lâmina ----------------
def corte():
    S=4; T=160; N=T*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)   # 160 px: margem para o arco não ser cortado
    c=(56*S,80*S)
    def arc(r_out,r_in,a0,a1,col,off=0):
        pts=[]
        for i in range(61):
            a=math.radians(a0+(a1-a0)*i/60); pts.append((c[0]+math.cos(a)*r_out,c[1]+math.sin(a)*r_out))
        for i in range(61):
            a=math.radians(a1-(a1-a0)*i/60); t=abs((i/60)-0.5)*2
            r=r_in+(r_out-r_in)*t**1.3
            pts.append((c[0]+off+math.cos(a)*r,c[1]+math.sin(a)*r))
        d.polygon(pts,fill=col)
    arc(78*S,50*S,-72,72,(150,226,166,255))
    arc(76*S,62*S,-66,66,(232,255,214,255))
    arc(75*S,70*S,-56,56,(255,255,255,255))
    im=im.resize((T,T),Image.LANCZOS)
    glow_under(im,(160,240,170),7,0.9).save('p5/corte.png')

def anel():
    S=4; N=128*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.ellipse([6*S,6*S,122*S,122*S],outline=(255,236,170),width=3*S)
    im=im.resize((128,128),Image.LANCZOS); glow_under(im,(232,198,106),5,1.2).save('p5/anel.png')

def alerta():
    S=4; N=64*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.polygon([(32*S,4*S),(60*S,32*S),(32*S,60*S),(4*S,32*S)],fill=(40,10,20,235),outline=(255,90,110))
    d.line([(32*S,4*S),(60*S,32*S),(32*S,60*S),(4*S,32*S),(32*S,4*S)],fill=(255,90,110),width=3*S)
    d.rounded_rectangle([28*S,16*S,36*S,38*S],radius=3*S,fill=(255,220,200))
    d.ellipse([28*S,42*S,36*S,50*S],fill=(255,220,200))
    im=im.resize((64,64),Image.LANCZOS); glow_under(im,(255,90,110),4,0.9).save('p5/alerta.png')

def lamina():
    S=4; W=96*S; H=128*S; im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    # base de raiz
    d.line([(30*S,124*S),(46*S,104*S)],fill=(60,120,80),width=7*S); d.line([(66*S,124*S),(50*S,104*S)],fill=(60,120,80),width=7*S)
    d.line([(48*S,124*S),(48*S,100*S)],fill=(70,140,92),width=8*S)
    # lâmina em forma de folha
    pts=[]
    for i in range(41):
        t=i/40; y=100-t*86; wv=11*math.sin(t*math.pi)**0.7*(1-0.35*t); x=48+7*math.sin(t*2.2)
        pts.append(((x-wv)*S,y*S))
    for i in range(41):
        t=1-i/40; y=100-t*86; wv=11*math.sin(t*math.pi)**0.7*(1-0.35*t); x=48+7*math.sin(t*2.2)
        pts.append(((x+wv)*S,y*S))
    d.polygon(pts,fill=(170,236,180))
    sp=[((48+7*math.sin(t*2.2))*S,(100-t*86)*S) for t in [i/40 for i in range(41)]]
    d.line(sp,fill=(255,255,240),width=3*S,joint='curve')
    im=im.resize((96,128),Image.LANCZOS); glow_under(im,(180,255,190),8,1.1).save('p5/lamina.png')

corte(); anel(); alerta(); lamina()
pv=Image.new('RGB',(1180,300),(14,18,44))
x=6
for n in ('walk_0','walk_1','walk_2','walk_3','tele_0','tele_1','lunge_0','rest_0'):
    im=Image.open('p5/criatura_'+n+'.png'); pv.paste(im,(x,10),im); x+=132
x=10
for n in ('corte','anel','alerta','lamina'):
    im=Image.open('p5/'+n+'.png'); pv.paste(im,(x,160),im); x+=150
nl=Image.open('out/nilo_idle_0.png').resize((128,128)); pv.paste(nl,(700,160),nl)
ct=Image.open('p5/corte.png').resize((205,205)); pv.paste(ct,(760,120),ct)
pv.save('p5_previa.png')
