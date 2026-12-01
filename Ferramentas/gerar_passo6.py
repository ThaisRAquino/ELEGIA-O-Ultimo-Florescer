from PIL import Image, ImageDraw, ImageFilter
import math, os
os.makedirs('p6',exist_ok=True)

def glow_under(im,col,blur,amount):
    a=im.split()[3].filter(ImageFilter.GaussianBlur(blur))
    out=Image.new('RGBA',im.size,(0,0,0,0))
    out.alpha_composite(Image.merge('RGBA',[Image.new('L',im.size,v) for v in col]+[a.point(lambda v:min(255,int(v*amount)))]))
    out.alpha_composite(im); return out

BARK=(30,20,30); BARK2=(54,38,50); RIM=(104,72,92); MOSS=(44,92,66); RED=(214,62,84)

def arauto(nome,L=0,sq=0,shake=0,eye=(255,90,110),eyeh=1.0,glow=0.5,core=1.0,arms='down',stars=False,mouth=0,fist_glow=0):
    S=3; N=256*S; G=244
    im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    X=lambda x:(x+shake)*S; Y=lambda y:y*S
    def P(pts): return [(X(x),Y(y)) for x,y in pts]
    hx=1.4*L
    # braço de trás
    def arm(sx,sy,fx,fy,col,w=22):
        d.line(P([(sx,sy),((sx+fx)/2+ (8 if fx>sx else -8),(sy+fy)/2),(fx,fy)]),fill=col,width=w*S,joint='curve')
        d.ellipse([X(fx-15),Y(fy-12),X(fx+15),Y(fy+10)],fill=col)
    if arms=='down': fl=(54,234); fr=(206,234)
    elif arms=='back': fl=(40,200); fr=(176,214)
    elif arms=='up': fl=(46,70+sq); fr=(214,66+sq)
    elif arms=='slam': fl=(60,238); fr=(214,238)
    arm(74+L,132+sq,fl[0],fl[1],(22,14,22))
    # pernas
    for lx in (92,164):
        d.rounded_rectangle([X(lx-16),Y(196+sq*0.4),X(lx+16),Y(G)],radius=8*S,fill=(22,14,22))
    # corpo
    body=[(72,238),(58,172+sq),(64+L,116+sq),(100+L,84+sq),(152+L,82+sq),(192+L,114+sq),(200,172+sq),(186,238)]
    d.polygon(P(body),fill=BARK)
    d.polygon(P([(84,226),(74,172+sq),(80+L,124+sq),(108+L,98+sq),(140+L,98+sq),(120+L*0.5,170+sq),(128,226)]),fill=BARK2)
    d.line(P(body[1:7]),fill=RIM,width=3*S,joint='curve')
    # placas de casca
    for (x0,y0,x1,y1) in ((150,120,180,150),(140,170,176,200),(96,186,120,214)):
        d.line(P([(x0+L*0.6,y0+sq),(x1+L*0.4,y1+sq*0.6)]),fill=(18,12,18),width=3*S)
    # musgo nos ombros: o que restou do guardião
    for (x,y,w) in ((66+L,112+sq,34),(150+L,84+sq,38)):
        d.rounded_rectangle([X(x),Y(y-3),X(x+w),Y(y+7)],radius=4*S,fill=MOSS)
    # galhada de raízes
    def antler(bx,by,tx,ty,side):
        d.line(P([(bx,by),((bx+tx)/2+side*6,(by+ty)/2+6),(tx,ty)]),fill=BARK,width=9*S,joint='curve')
        mx,my=(bx+tx)/2+side*3,(by+ty)/2+3
        d.line(P([(mx,my),(mx+side*22,my-20)]),fill=BARK,width=6*S)
        d.line(P([(tx,ty),(tx-side*8,ty-18)]),fill=BARK,width=5*S); d.line(P([(tx,ty),(tx+side*16,ty-10)]),fill=BARK,width=5*S)
        for (ex,ey) in ((mx+side*22,my-20),(tx-side*8,ty-18),(tx+side*16,ty-10)):
            d.ellipse([X(ex-3),Y(ey-3),X(ex+3),Y(ey+3)],fill=RED)
    antler(134+hx,108+sq,108+hx,52+sq*0.6,-1); antler(170+hx,106+sq,202+hx,48+sq*0.6,1)
    # cabeça
    d.ellipse([X(118+hx),Y(100+sq),X(190+hx),Y(158+sq)],fill=(20,13,20))
    d.arc([X(118+hx),Y(100+sq),X(190+hx),Y(158+sq)],190,350,fill=RIM,width=3*S)
    # braço da frente
    arm(190+L,132+sq,fr[0],fr[1],BARK)
    d.line(P([(190+L,132+sq),((190+L+fr[0])/2+8,(132+sq+fr[1])/2)]),fill=BARK2,width=8*S)
    im=im.resize((256,256),Image.LANCZOS)
    # luzes
    Lr=Image.new('RGBA',(N,N),(0,0,0,0)); dl=ImageDraw.Draw(Lr)
    for ex in (140,166):
        x=ex+hx; y=128+sq
        dl.polygon(P([(x-9,y-6*eyeh),(x+9,y-1*eyeh),(x+8,y+5*eyeh),(x-8,y+4*eyeh)]),fill=eye)
    if mouth: dl.polygon(P([(140+hx,142+sq),(178+hx,144+sq),(160+hx,150+sq+mouth*8)]),fill=(255,140,90))
    cr=13*core
    cxp,cyp=112+L*0.6,162+sq
    dl.ellipse([X(cxp-cr),Y(cyp-cr),X(cxp+cr),Y(cyp+cr)],fill=tuple(int(c*(0.45+0.55*core)) for c in (255,90,110)))
    for a in (20,95,160,230,300):
        r=math.radians(a); dl.line(P([(cxp+math.cos(r)*cr,cyp+math.sin(r)*cr),(cxp+math.cos(r)*(cr+18),cyp+math.sin(r)*(cr+18))]),fill=(194,54,74),width=2*S)
    if fist_glow:
        f=fl if fist_glow==1 else fr
        dl.ellipse([X(f[0]-18),Y(f[1]-6),X(f[0]+18),Y(f[1]+12)],fill=(255,120,110))
    if stars:
        for i in range(4):
            a=i/4*2*math.pi+stars; x=154+hx+math.cos(a)*40; y=80+sq+math.sin(a)*10
            dl.polygon(P([(x,y-6),(x+2,y-2),(x+6,y),(x+2,y+2),(x,y+6),(x-2,y+2),(x-6,y),(x-2,y-2)]),fill=(255,236,170))
    Lr=Lr.resize((256,256),Image.LANCZOS)
    out=glow_under(im,(194,54,74),7,glow)
    out.alpha_composite(glow_under(Lr,(255,120,110),6,1.1))
    out.save('p6/arauto_'+nome+'.png')

arauto('sleep_0',sq=14,eye=(90,40,54),eyeh=0.2,glow=0.15,core=0.5)
arauto('idle_0'); arauto('idle_1',sq=3)
arauto('chargetele_0',L=-12,shake=-3,eye=(255,210,130),eyeh=1.4,glow=1.2,arms='back')
arauto('chargetele_1',L=-12,shake=3,eye=(255,235,170),eyeh=1.5,glow=1.5,arms='back')
arauto('charge_0',L=24,sq=4,eye=(255,220,150),eyeh=1.2,glow=0.9,arms='back',mouth=1)
arauto('stun_0',sq=10,L=6,eye=(190,170,90),eyeh=0.5,glow=0.2,core=0.6,stars=0.3)
arauto('stun_1',sq=11,L=6,eye=(190,170,90),eyeh=0.5,glow=0.2,core=0.6,stars=1.1)
arauto('jumptele_0',sq=18,eye=(255,210,130),eyeh=1.3,glow=1.1,arms='slam')
arauto('jump_0',sq=-12,eye=(255,220,150),eyeh=1.2,glow=0.9,arms='up')
arauto('roottele_0',L=8,sq=9,eye=(255,210,130),eyeh=1.3,glow=1.1,arms='slam',fist_glow=1)
arauto('roottele_1',L=8,sq=9,eye=(255,235,170),eyeh=1.4,glow=1.4,arms='slam',fist_glow=2)
arauto('phase_0',L=-6,sq=-8,shake=-3,eye=(255,240,190),eyeh=1.6,glow=1.9,core=1.3,arms='up',mouth=1.4)
arauto('phase_1',L=-6,sq=-8,shake=3,eye=(255,240,190),eyeh=1.6,glow=2.2,core=1.4,arms='up',mouth=1.6)

def raiz_ataque():
    S=4; W=64*S; H=140*S; im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    for (bx,w,h,lean) in ((14,16,90,-4),(46,16,104,5),(30,22,132,1)):
        d.polygon([((bx-w/2)*S,H),((bx+lean)*S,H-h*S),((bx+w/2)*S,H)],fill=(22,14,22))
        d.polygon([((bx-w/6)*S,H),((bx+lean)*S,H-h*S),((bx+w/2)*S,H)],fill=(46,30,44))
        tx=(bx+lean)*S; ty=H-h*S
        d.polygon([(tx,ty),(tx-3*S,ty+14*S),(tx+3.5*S,ty+14*S)],fill=RED)
        d.line([((bx)*S,H-8*S),((bx+lean*0.6)*S,H-h*0.55*S)],fill=(194,54,74),width=int(1.5*S))
    im=im.resize((64,140),Image.LANCZOS); glow_under(im,(194,54,74),4,0.7).save('p6/raiz_ataque.png')

def marca():
    S=4; W=96*S; H=32*S; im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.ellipse([6*S,14*S,90*S,30*S],fill=(255,90,110,220))
    d.ellipse([24*S,18*S,72*S,28*S],fill=(255,220,200,255))
    im=im.resize((96,32),Image.LANCZOS).filter(ImageFilter.GaussianBlur(1.5)); glow_under(im,(255,90,110),5,1.3).save('p6/marca.png')

def onda():
    S=4; W=64*S; H=64*S; im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.polygon([(4*S,H),(40*S,10*S),(60*S,H)],fill=(120,30,50))
    d.polygon([(18*S,H),(42*S,22*S),(56*S,H)],fill=(214,62,84))
    d.polygon([(30*S,H),(44*S,36*S),(52*S,H)],fill=(255,170,150))
    im=im.resize((64,64),Image.LANCZOS); glow_under(im,(255,90,110),5,1.0).save('p6/onda.png')

def portao():
    S=4; W=64*S; H=64*S; im=Image.new('RGBA',(W,H*3),(0,0,0,0)); d=ImageDraw.Draw(im)
    for (ox,amp,w,col,ph) in ((18,7,16,(20,13,20),0),(44,8,18,(28,18,28),2.1),(32,10,12,(40,26,38),4.0)):
        pts=[((ox+amp*math.sin(y/(64*S)*2*math.pi+ph))*S,y) for y in range(0,H*3,4)]
        d.line(pts,fill=col,width=w*S,joint='curve')
    pts=[((32+10*math.sin(y/(64*S)*2*math.pi+4.0))*S,y) for y in range(0,H*3,4)]
    d.line(pts,fill=(194,54,74),width=2*S,joint='curve')
    for k in range(3):
        for (yy,x,side) in ((10,10,-1),(30,54,1),(50,12,-1)):
            y=k*H+yy*S
            d.polygon([(x*S,y-5*S),((x+side*-1+side*12)*S,y),(x*S,y+5*S)],fill=(28,18,28))
            d.ellipse([(x+side*10-2)*S,y-2*S,(x+side*10+2)*S,y+2*S],fill=RED)
    im=im.crop((0,H,W,2*H)).resize((64,64),Image.LANCZOS); glow_under(im,(194,54,74),3,0.4).save('p6/portao.png')

raiz_ataque(); marca(); onda(); portao()
names=['sleep_0','idle_0','chargetele_0','charge_0','stun_0','jumptele_0','jump_0','roottele_0','phase_0']
pv=Image.new('RGB',(len(names)*200,330),(14,18,44))
for i,n in enumerate(names):
    im=Image.open('p6/arauto_'+n+'.png').resize((200,200)); pv.paste(im,(i*200,0),im)
x=20
for n in ('raiz_ataque','marca','onda','portao'):
    im=Image.open('p6/'+n+'.png'); pv.paste(im,(x,190),im); x+=130
nl=Image.open('out/nilo_idle_0.png').resize((100,100)); pv.paste(nl,(600,222),nl)
pv.save('p6_previa.png')
