from PIL import Image, ImageDraw, ImageFilter
import math, os
os.makedirs('p9',exist_ok=True)
def glow_under(im,col,blur,amount):
    a=im.split()[3].filter(ImageFilter.GaussianBlur(blur))
    out=Image.new('RGBA',im.size,(0,0,0,0))
    out.alpha_composite(Image.merge('RGBA',[Image.new('L',im.size,v) for v in col]+[a.point(lambda v:min(255,int(v*amount)))]))
    out.alpha_composite(im); return out
ST=(52,54,84); SD=(34,36,60); SL=(84,88,128); MOSS=(56,134,88); MOSSL=(104,186,126)

def altar():
    S=4; N=128*S; G=120; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.rounded_rectangle([16*S,(G-12)*S,112*S,G*S],radius=4*S,fill=SD)
    d.rounded_rectangle([28*S,(G-26)*S,100*S,(G-10)*S],radius=4*S,fill=ST)
    d.polygon([(40*S,(G-26)*S),(48*S,(G-58)*S),(80*S,(G-58)*S),(88*S,(G-26)*S)],fill=ST)
    d.polygon([(64*S,(G-26)*S),(64*S,(G-58)*S),(80*S,(G-58)*S),(88*S,(G-26)*S)],fill=SD)
    d.rounded_rectangle([40*S,(G-66)*S,88*S,(G-56)*S],radius=3*S,fill=SL)
    for (x,y,w) in ((28,G-28,26),(74,G-28,26),(16,G-14,30)):
        d.rounded_rectangle([x*S,y*S,(x+w)*S,(y+6)*S],radius=3*S,fill=MOSS); d.rounded_rectangle([(x+2)*S,y*S,(x+w-2)*S,(y+2)*S],radius=1*S,fill=MOSSL)
    for y in (G-48,G-38): d.ellipse([(60)*S,(y-3)*S,(68)*S,(y+5)*S],outline=(190,186,255),width=2*S)
    base=im.resize((128,128),Image.LANCZOS)
    L=Image.new('RGBA',(N,N),(0,0,0,0)); dl=ImageDraw.Draw(L)
    dl.ellipse([50*S,(G-96)*S,78*S,(G-68)*S],outline=(200,196,255),width=3*S)
    dl.ellipse([59*S,(G-87)*S,69*S,(G-77)*S],fill=(230,228,255))
    L=glow_under(L.resize((128,128),Image.LANCZOS),(142,139,240),6,1.0)
    out=Image.new('RGBA',(128,128),(0,0,0,0)); out.alpha_composite(base); out.alpha_composite(L); out.save('p9/altar.png')

def pedra():
    S=4; W=96*S; H=128*S; G=122; im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.polygon([(22*S,G*S),(26*S,40*S),(44*S,18*S),(66*S,30*S),(76*S,G*S)],fill=ST)
    d.polygon([(50*S,G*S),(48*S,20*S),(66*S,30*S),(76*S,G*S)],fill=SD)
    d.line([(26*S,40*S),(44*S,18*S),(66*S,30*S)],fill=SL,width=2*S)
    d.rounded_rectangle([16*S,(G-8)*S,82*S,(G+2)*S],radius=4*S,fill=MOSS); d.rounded_rectangle([18*S,(G-8)*S,80*S,(G-5)*S],radius=1*S,fill=MOSSL)
    base=im.resize((96,128),Image.LANCZOS)
    L=Image.new('RGBA',(W,H),(0,0,0,0)); dl=ImageDraw.Draw(L)
    c=(190,186,255)
    dl.line([(48*S,44*S),(48*S,96*S)],fill=c,width=3*S); dl.line([(36*S,60*S),(60*S,60*S)],fill=c,width=3*S)
    dl.arc([34*S,70*S,62*S,98*S],20,160,fill=c,width=3*S); dl.ellipse([44*S,34*S,52*S,42*S],fill=c)
    L=glow_under(L.resize((96,128),Image.LANCZOS),(142,139,240),5,1.0)
    out=Image.new('RGBA',(96,128),(0,0,0,0)); out.alpha_composite(base); out.alpha_composite(L); out.save('p9/pedra_memoria.png')

def auren():
    S=4; W=128*S; H=192*S; G=184; im=Image.new('RGBA',(W,H),(0,0,0,0)); d=ImageDraw.Draw(im)
    robe=(44,46,84); robe2=(30,32,62); rim=(96,100,160)
    # cajado
    d.line([(100*S,G*S),(98*S,40*S)],fill=(74,62,60),width=4*S)
    # manto alto
    pts=[(34,G),(30,120),(40,70),(58,36),(72,34),(88,68),(94,120),(92,G)]
    d.polygon([(x*S,y*S) for x,y in pts],fill=robe)
    d.polygon([(64*S,G*S),(64*S,36*S),(72*S,34*S),(88*S,68*S),(94*S,120*S),(92*S,G*S)],fill=robe2)
    d.line([(34*S,G*S),(30*S,120*S),(40*S,70*S),(58*S,36*S)],fill=rim,width=2*S,joint='curve')
    for x in (44,56,70,82): d.line([(x*S,(G-2)*S),((x+ (2 if x<64 else -2))*S,128*S)],fill=(24,26,52),width=2*S)
    # capuz e rosto
    d.ellipse([44*S,40*S,88*S,84*S],fill=robe); d.ellipse([50*S,48*S,84*S,82*S],fill=(12,14,30))
    # bordado
    d.line([(40*S,150*S),(88*S,150*S)],fill=(142,139,240),width=2*S)
    for x in range(44,88,8): d.ellipse([(x-1.5)*S,(156)*S,(x+1.5)*S,(159)*S],fill=(142,139,240))
    base=im.resize((128,192),Image.LANCZOS)
    L=Image.new('RGBA',(W,H),(0,0,0,0)); dl=ImageDraw.Draw(L)
    for ex in (60,74): dl.ellipse([(ex-3)*S,62*S,(ex+3)*S,69*S],fill=(200,196,255))
    dl.ellipse([90*S,26*S,106*S,42*S],fill=(230,228,255)); dl.ellipse([86*S,22*S,110*S,46*S],outline=(190,186,255),width=2*S)
    L=glow_under(L.resize((128,192),Image.LANCZOS),(142,139,240),6,1.1)
    out=glow_under(base,(142,139,240),8,0.25); out.alpha_composite(L); out.save('p9/auren.png')

def broto():
    S=8; N=64*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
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
    im=im.resize((64,64),Image.LANCZOS); glow_under(im,(150,255,180),6,1.0).save('p9/broto_vital.png')

def luminoso():
    S=4; N=128*S; im=Image.new('RGBA',(N,N),(0,0,0,0)); d=ImageDraw.Draw(im)
    d.polygon([(64*S,22*S),(86*S,54*S),(76*S,100*S),(52*S,98*S),(42*S,52*S)],fill=(233,232,255))
    d.polygon([(64*S,22*S),(64*S,99*S),(52*S,98*S),(42*S,52*S)],fill=(190,186,255))
    d.polygon([(64*S,22*S),(86*S,54*S),(64*S,60*S)],fill=(255,255,255))
    im=im.resize((128,128),Image.LANCZOS)
    out=glow_under(im,(142,139,240),14,1.3); out=glow_under(out,(255,255,255),4,0.5); out.save('p9/fragmento_luminoso.png')

altar(); pedra(); auren(); broto(); luminoso()
pv=Image.new('RGB',(720,230),(14,18,44)); x=10
for n in ('altar','pedra_memoria','auren','broto_vital','fragmento_luminoso'):
    im=Image.open('p9/'+n+'.png'); pv.paste(im,(x,225-im.size[1]),im); x+=im.size[0]+20
nl=Image.open('out/nilo_idle_0.png').resize((102,102)); pv.paste(nl,(600,125),nl)
pv.save('p9_previa.png')
