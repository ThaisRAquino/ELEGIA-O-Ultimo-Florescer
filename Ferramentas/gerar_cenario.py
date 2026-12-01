from PIL import Image, ImageDraw, ImageFilter, ImageChops
import math, random, os
os.makedirs('cen',exist_ok=True)
R=random.Random(7)

# ---------- terra.png : bloco 9-slice, 128px = 2 unidades, borda 32px ----------
def terra():
    S=4; P=64*S; W=128*S
    cen=Image.new('RGB',(P,P),(34,29,46)); d=ImageDraw.Draw(cen)
    def wrap_ell(x,y,rx,ry,col):
        for ox in (-P,0,P):
            for oy in (-P,0,P):
                d.ellipse([x+ox-rx,y+oy-ry,x+ox+rx,y+oy+ry],fill=col)
    for _ in range(26):
        x,y=R.uniform(0,P),R.uniform(0,P); r=R.uniform(3,9)*S/2
        wrap_ell(x,y,r*1.3,r,R.choice([(42,36,56),(28,24,39),(46,40,62),(30,26,42)]))
    for _ in range(7):
        x,y=R.uniform(0,P),R.uniform(0,P); r=R.uniform(4,7)*S/2
        wrap_ell(x,y,r*1.4,r,(52,47,70)); wrap_ell(x-r*0.2,y-r*0.25,r*0.9,r*0.55,(64,58,84))
    for _ in range(40):
        x,y=R.uniform(0,P),R.uniform(0,P); wrap_ell(x,y,S*0.7,S*0.7,R.choice([(58,52,78),(24,20,34)]))
    im=Image.new('RGBA',(W,W))
    for i in range(2):
        for j in range(2): im.paste(cen,(i*P,j*P))
    # bordas escuras
    sh=Image.new('L',(W,W),0); ds=ImageDraw.Draw(sh)
    ds.rectangle([0,0,W,W],outline=255,width=5*S)
    sh=sh.filter(ImageFilter.GaussianBlur(5*S))
    im=Image.composite(Image.new('RGBA',(W,W),(16,13,24,255)),im,sh.point(lambda v:int(v*0.8)))
    # musgo no topo (período 64px)
    d=ImageDraw.Draw(im)
    def moss_y(x): 
        t=(x/P)*2*math.pi
        return (11+2.2*math.sin(t*2)+1.6*math.sin(t*5+1)+1.0*math.sin(t*3+2))*S
    pts=[(0,0)]+[(x,moss_y(x)) for x in range(0,W+1,4)]+[(W,0)]
    d.polygon(pts,fill=(38,96,66))
    pts=[(0,0)]+[(x,moss_y(x)-4.5*S) for x in range(0,W+1,4)]+[(W,0)]
    d.polygon(pts,fill=(56,134,88))
    pts=[(0,0)]+[(x,2.2*S+0.8*S*math.sin(x/P*2*math.pi*4)) for x in range(0,W+1,4)]+[(W,0)]
    d.polygon(pts,fill=(104,186,126))
    # gotas de musgo pendentes
    for k in range(2):
        for bx,ln in ((9,7),(27,4),(41,9),(55,5)):
            x=(bx+k*64)*S; y0=moss_y(x)-S
            d.rounded_rectangle([x-1.6*S,y0,x+1.6*S,y0+ln*S],radius=int(1.6*S),fill=(38,96,66))
    # florzinhas
    for k in range(2):
        for bx,col in ((18,(232,198,106)),(48,(190,160,255))):
            x=(bx+k*64)*S; d.ellipse([x-1.3*S,3.5*S,x+1.3*S,6.1*S],fill=col)
    im=im.resize((128,128),Image.LANCZOS)
    # cantos arredondados
    m=Image.new('L',(128*4,128*4),0); ImageDraw.Draw(m).rounded_rectangle([0,0,511,511],radius=20,fill=255)
    im.putalpha(m.resize((128,128),Image.LANCZOS))
    im.save('cen/terra.png')

# ---------- plataforma.png : 192x40, 3-slice horizontal, 64 ppu ----------
def plataforma():
    S=4; W=192*S; H=40*S
    im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.rounded_rectangle([0,2*S,W-1,30*S],radius=10*S,fill=(40,33,52))
    d.rounded_rectangle([3*S,14*S,W-3*S,28*S],radius=7*S,fill=(28,23,38))
    for x in range(8,192,16):
        d.line([(x*S,16*S),((x+5)*S,27*S)],fill=(48,41,62),width=S)
    # raízes pendentes
    for bx,ln in ((20,9),(52,6),(84,10),(108,7),(140,9),(172,6)):
        d.line([(bx*S,28*S),((bx+2)*S,(28+ln)*S)],fill=(40,33,52),width=int(1.6*S))
    def my(x): return (9+1.6*math.sin(x/(64*S)*2*math.pi*2)+1.2*math.sin(x/(64*S)*2*math.pi*5+1))*S
    d.polygon([(4*S,3*S)]+[(x,my(x)+3*S) for x in range(4*S,W-4*S,4)]+[(W-4*S,3*S)],fill=(38,96,66))
    d.rounded_rectangle([1*S,0,W-1*S,8*S],radius=4*S,fill=(56,134,88))
    d.rounded_rectangle([3*S,0,W-3*S,2.4*S],radius=int(1.2*S),fill=(104,186,126))
    im.resize((192,40),Image.LANCZOS).save('cen/plataforma.png')

# ---------- raiz.png : 64x64, repete na vertical (largura com folga: as folhas não encostam na borda) ----------
def raiz():
    S=4; W=64*S; H=64*S
    im=Image.new('RGBA',(W,H*3),(0,0,0,0)); d=ImageDraw.Draw(im)
    def cx(y): return W/2+5*S*math.sin(y/H*2*math.pi)
    for (w,col) in ((11,(20,52,40)),(8,(44,104,70)),(4,(70,150,96))):
        pts=[(cx(y)+(0 if w>4 else -1.5*S),y) for y in range(0,H*3,4)]
        d.line(pts,fill=col,width=int(w*S),joint='curve')
    pts=[(cx(y)+1.2*S,y) for y in range(0,H*3,4)]
    d.line(pts,fill=(232,198,106),width=int(1.3*S),joint='curve')
    for k in range(3):
        for (yy,side) in ((12,1),(44,-1)):
            y=k*H+yy*S; x=cx(y)+side*5*S
            pts=[]
            for i in range(30):
                t=i/30*2*math.pi; ex=7.5*S*math.cos(t); ey=3.2*S*math.sin(t); a=math.radians(-28*side)
                pts.append((x+side*6*S+ex*math.cos(a)-ey*math.sin(a), y+ex*math.sin(a)+ey*math.cos(a)))
            d.polygon(pts,fill=(86,170,110)); 
            d.line([(x,y),(x+side*11*S,y-3*S*side*0+(-3*S))],fill=(120,200,140),width=S)
    im=im.crop((0,H,W,2*H))
    glow=im.filter(ImageFilter.GaussianBlur(3*S))
    out=Image.new('RGBA',(W,H),(0,0,0,0)); 
    r,g,b,a=glow.split(); out.alpha_composite(Image.merge('RGBA',(r.point(lambda v:232),g.point(lambda v:198),b.point(lambda v:106),a.point(lambda v:int(v*0.35)))))
    out.alpha_composite(im)
    out.resize((64,64),Image.LANCZOS).save('cen/raiz.png')

# ---------- fundo ----------
def ceu():
    im=Image.new('RGB',(8,256)); 
    top=(8,10,30); mid=(20,28,62); bot=(30,58,72)
    for y in range(256):
        t=y/255
        c=[top[i]+(mid[i]-top[i])*min(1,t/0.6) if t<0.6 else mid[i]+(bot[i]-mid[i])*(t-0.6)/0.4 for i in range(3)]
        for x in range(8): im.putpixel((x,y),tuple(int(v) for v in c))
    im.save('cen/ceu.png')

def arvores(nome,col,n,hmin,hmax,wmin,wmax,seed,W=1024,H=512,haze=None):
    R2=random.Random(seed); S=2
    im=Image.new('RGBA',(W*S,H*S),(0,0,0,0)); d=ImageDraw.Draw(im)
    for i in range(n):
        x=(i+R2.uniform(0.15,0.85))*W/n*S; w=R2.uniform(wmin,wmax)*S; h=R2.uniform(hmin,hmax)*S
        for ox in (-W*S,0,W*S):
            d.polygon([(x+ox-w*0.7,H*S),(x+ox-w*0.42,H*S-h*0.75),(x+ox-w*0.3,H*S-h),(x+ox+w*0.3,H*S-h),(x+ox+w*0.42,H*S-h*0.75),(x+ox+w*0.7,H*S)],fill=col)
            for k in range(7):
                a=R2.uniform(0,6.28); rr=R2.uniform(1.6,3.2)*w; 
                ex=x+ox+math.cos(a)*w*2.2; ey=H*S-h+math.sin(a)*w*1.2-w
                d.ellipse([ex-rr,ey-rr*0.8,ex+rr,ey+rr*0.8],fill=col)
            # galhos
            d.line([(x+ox,H*S-h*0.6),(x+ox+w*2.2,H*S-h*0.85)],fill=col,width=int(w*0.3))
            d.line([(x+ox,H*S-h*0.45),(x+ox-w*2.0,H*S-h*0.7)],fill=col,width=int(w*0.25))
    im=im.resize((W,H),Image.LANCZOS)
    im.save('cen/'+nome+'.png')

def primordial():
    S=2; W=768*S; H=768*S
    im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    col=(18,24,54)
    cx=W/2
    d.polygon([(cx-90*S,H),(cx-50*S,H*0.62),(cx-34*S,H*0.36),(cx+34*S,H*0.36),(cx+50*S,H*0.62),(cx+96*S,H)],fill=col)
    R3=random.Random(3)
    for i in range(46):
        a=R3.uniform(0,6.28); r=R3.uniform(0,1)**0.6
        ex=cx+math.cos(a)*r*300*S; ey=H*0.30+math.sin(a)*r*150*S; rr=R3.uniform(50,95)*S
        d.ellipse([ex-rr,ey-rr*0.8,ex+rr,ey+rr*0.8],fill=col)
    for (dx,dy) in ((-150,-60),(160,-70),(-80,-120),(90,-130)):
        d.line([(cx,H*0.42),(cx+dx*S,H*0.42+dy*S)],fill=col,width=18*S)
    # veios de Seiva
    L=Image.new('RGBA',(W,H),(0,0,0,0)); dl=ImageDraw.Draw(L)
    for off in (-22,0,20):
        pts=[(cx+off*S+10*S*math.sin(y/60.0+off),y) for y in range(int(H*0.40),H,8)]
        dl.line(pts,fill=(170,160,255,200),width=3*S,joint='curve')
    g=L.filter(ImageFilter.GaussianBlur(10*S))
    halo=Image.new('RGBA',(W,H),(0,0,0,0)); dh=ImageDraw.Draw(halo)
    dh.ellipse([cx-330*S,H*0.30-250*S,cx+330*S,H*0.30+250*S],fill=(142,139,240,70))
    halo=halo.filter(ImageFilter.GaussianBlur(90*S))
    out=Image.new('RGBA',(W,H),(0,0,0,0)); out.alpha_composite(halo); out.alpha_composite(im); out.alpha_composite(g); out.alpha_composite(L)
    out.resize((768,768),Image.LANCZOS).save('cen/arvore_primordial.png')

def brilho():
    N=64; im=Image.new('RGBA',(N,N),(0,0,0,0))
    for y in range(N):
        for x in range(N):
            r=math.hypot(x-31.5,y-31.5)/31.5
            a=max(0,1-r); im.putpixel((x,y),(255,255,255,int(255*a*a)))
    im.save('cen/brilho.png')

def dica():
    S=4; N=64*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.rounded_rectangle([8*S,8*S,56*S,56*S],radius=12*S,fill=(12,14,31,230),outline=(232,198,106),width=3*S)
    d.polygon([(32*S,18*S),(46*S,34*S),(37*S,34*S),(37*S,46*S),(27*S,46*S),(27*S,34*S),(18*S,34*S)],fill=(255,243,196))
    im.resize((64,64),Image.LANCZOS).save('cen/dica_subir.png')

terra(); plataforma(); raiz(); ceu()
arvores('arvores_longe',(20,28,62),9,220,400,14,24,11)
arvores('arvores_perto',(13,18,42),5,330,500,26,44,23)
primordial(); brilho(); dica()

# prévia
pv=Image.new('RGB',(1280,720),(8,10,30))
c=Image.open('cen/ceu.png').resize((1280,720)); pv.paste(c)
p=Image.open('cen/arvore_primordial.png'); pv.paste(p,(600,-40),p)
a=Image.open('cen/arvores_longe.png'); 
for x in (0,1024): pv.paste(a,(x-100,208),a)
a=Image.open('cen/arvores_perto.png')
for x in (0,1024): pv.paste(a,(x-300,208),a)
t=Image.open('cen/terra.png')
def block(x0,y0,wu,hu):
    w,h=int(wu*64),int(hu*64)
    b=Image.new('RGBA',(w,h))
    for yy in range(0,h,64):
        for xx in range(0,w,64): b.paste(t.crop((32,32,96,96)),(xx,yy))
    for xx in range(0,w,64): b.paste(t.crop((32,0,96,32)),(xx,0)); b.paste(t.crop((32,96,96,128)),(xx,h-32))
    for yy in range(0,h,64): b.paste(t.crop((0,32,32,96)),(0,yy)); b.paste(t.crop((96,32,128,96)),(w-32,yy))
    b.paste(t.crop((0,0,32,32)),(0,0)); b.paste(t.crop((96,0,128,32)),(w-32,0)); b.paste(t.crop((0,96,32,128)),(0,h-32)); b.paste(t.crop((96,96,128,128)),(w-32,h-32))
    pv.paste(b,(x0,y0),b)
block(0,560,12,3); block(840,560,7,3); block(880,304,5,4)
pl=Image.open('cen/plataforma.png'); pv.paste(pl,(300,400),pl)
rz=Image.open('cen/raiz.png')
for yy in range(240,560,64): pv.paste(rz,(840,yy),rz)
n=Image.open('out/nilo_idle_0.png').resize((82,82)); pv.paste(n,(180,560-78),n)
dc=Image.open('cen/dica_subir.png').resize((36,36)); pv.paste(dc,(790,470),dc)
pv.save('previa.png')
