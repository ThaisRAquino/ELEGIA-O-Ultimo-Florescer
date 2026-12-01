from PIL import Image, ImageDraw, ImageFilter, ImageChops
import math, os
S=8; F=128; OUT=256; GROUND=122.0; CX=64.0
MARG=16   # margem em volta do desenho: nada encosta na borda (pivô passa a ser (0,5; 22/160))
C=dict(base=(58,138,92),dark=(33,92,66),light=(104,186,126),vein=(128,204,146),face=(13,20,30),hood=(24,70,52),
       eye=(255,236,170),core=(255,243,196),leg=(46,66,80),legb=(32,48,60),sleeve=(30,84,60),stem=(122,200,140),leaf=(156,226,166),
       outline=(8,16,20),halo=(232,198,106))

def catmull(P,n=14,closed=True):
    out=[];L=len(P)
    rng=range(L) if closed else range(L-1)
    for i in rng:
        p0=P[(i-1)%L] if closed or i>0 else P[i]; p1=P[i]; p2=P[(i+1)%L]; p3=P[(i+2)%L] if closed or i+2<L else P[i+1]
        for k in range(n):
            t=k/n;t2=t*t;t3=t2*t
            out.append(tuple(0.5*((2*p1[j])+(-p0[j]+p2[j])*t+(2*p0[j]-5*p1[j]+4*p2[j]-p3[j])*t2+(-p0[j]+3*p1[j]-3*p2[j]+p3[j])*t3) for j in (0,1)))
    if not closed: out.append(P[-1])
    return out

class Pose:
    def __init__(s,**k):
        s.dx=0;s.bob=0;s.sx=1;s.sy=1;s.lean=0
        s.footA=(4,0);s.footB=(-5,0)      # (x rel. centro, altura acima do chão) A=frente
        s.hem_dx=0;s.hem_dy=0;s.hem_phase=0
        s.sprout=0;s.sprout_y=0;s.blink=False;s.look=(0,0);s.eye_open=1
        s.armF=None;s.armB=None;s.shF=(14,-23);s.shB=(-10,-23);s.blade=None
        s.__dict__.update(k)

def render(p):
    W=(F+2*MARG)*S
    ox=CX+MARG+p.dx; oy=97.0+MARG+p.bob
    a=math.radians(p.lean); ca,sa=math.cos(a),math.sin(a)
    def T(pt,off=(0,0)):
        x=pt[0]*p.sx; y=pt[1]*p.sy
        return ((ox+x*ca-y*sa+off[0])*S,(oy+x*sa+y*ca+off[1])*S)
    def TP(pts,off=(0,0)): return [T(q,off) for q in pts]
    def Fr(pt): return (pt[0]*S,pt[1]*S)
    img=Image.new('RGBA',(W,W),(0,0,0,0))
    def layer(): return Image.new('RGBA',(W,W),(0,0,0,0))
    def capsule(d,a_,b_,w,col):
        d.line([a_,b_],fill=col,width=int(w*S)); r=w*S/2
        for q in (a_,b_): d.ellipse([q[0]-r,q[1]-r,q[0]+r,q[1]+r],fill=col)
    def ell(d,c,rx,ry,col,rot=0,tf=True):
        pts=[]
        for i in range(40):
            t=i/40*2*math.pi; x=rx*math.cos(t); y=ry*math.sin(t)
            r=math.radians(rot); pts.append((c[0]+x*math.cos(r)-y*math.sin(r),c[1]+x*math.sin(r)+y*math.cos(r)))
        d.polygon(TP(pts) if tf else [Fr(q) for q in pts],fill=col)

    # ---- braço e pernas de trás
    L=layer(); d=ImageDraw.Draw(L)
    if p.armB: 
        sh=T(p.shB); h=T(p.armB); capsule(d,sh,h,4.6,C['sleeve']); r=2.5*S; d.ellipse([h[0]-r,h[1]-r,h[0]+r,h[1]+r],fill=C['legb'])
    for (foot,hipx,col) in ((p.footB,-6,C['legb']),(p.footA,5,C['leg'])):
        hip=T((hipx,-5)); ank=Fr((CX+MARG+p.dx+foot[0],GROUND+MARG-3-foot[1]))
        capsule(d,hip,ank,5.6,col)
        fx,fy=CX+MARG+p.dx+foot[0]+2.2,GROUND+MARG-2.4-foot[1]
        tilt=-18 if foot[1]>2 else 0
        ell(d,(fx,fy),4.8,2.5,col,rot=tilt,tf=False)
    img.alpha_composite(L)

    # ---- manto
    body=[(1,-72),(11,-64),(20,-50),(25,-32),(25,-14),(21,-1),(8,2),(-8,2),(-22,-1),(-27,-14),(-26,-32),(-20,-50),(-9,-64)]
    poly=catmull(body)
    tips=[]
    for i,bx in enumerate((-19,-9.5,0,9.5,18)):
        sw=math.sin(p.hem_phase+i*1.3)*1.6
        tips.append([(bx-6.2,-3),(bx+6.2,-3),(bx+p.hem_dx+sw+ (bx*0.05*p.hem_dy*-1), 10+p.hem_dy+abs(sw)*0.5)])
    def mask(off=(0,0)):
        m=Image.new('L',(W,W),0); dm=ImageDraw.Draw(m)
        dm.polygon(TP(poly,off),fill=255)
        for t in tips: dm.polygon(TP(t,off),fill=255)
        return m
    M=mask()
    Lb=Image.new('RGBA',(W,W),C['dark']+(255,))
    base=Image.new('RGBA',(W,W),C['base']+(255,))
    Lb.paste(base,(0,0),ImageChops.multiply(M,mask((5,-4))))
    lightm=ImageChops.subtract(M,mask((-3.2,2.2)))
    Lb.paste(Image.new('RGBA',(W,W),C['light']+(255,)),(0,0),lightm.filter(ImageFilter.GaussianBlur(S*0.6)))
    # nervuras
    Lv=layer(); dv=ImageDraw.Draw(Lv)
    spine=catmull([(0,-66),(-3,-52),(-9,-30),(-10,-12),(-8,0)],closed=False)
    dv.line(TP(spine),fill=C['vein']+(150,),width=int(1.5*S),joint='curve')
    for (y0,dxv) in ((-22,1),(-12,1),(-22,-1),(-12,-1),(-2,-1)):
        x0=-9.5
        dv.line(TP([(x0,y0),(x0+dxv*9,y0-6)]),fill=C['vein']+(110,),width=int(1.1*S))
    Lb.alpha_composite(Lv)
    Lb.putalpha(M)
    img.alpha_composite(Lb)

    # ---- rosto
    L=layer(); d=ImageDraw.Draw(L)
    ell(d,(8,-40),15.6,13.2,C['hood'])
    ell(d,(8.6,-40),13.6,11.4,C['face'])
    img.alpha_composite(L)
    Le=layer(); d=ImageDraw.Draw(Le)
    lx,ly=p.look
    ry=0.7 if p.blink else 3.9*p.eye_open
    for ex in (4.2,14.2):
        ell(d,(ex+lx,-40.5+ly),2.8,ry,C['eye'])
    ell(d,(10,-17),2.6,3.6,C['core'])
    glow=Le.filter(ImageFilter.GaussianBlur(S*2.4))
    r,g,b,al=glow.split(); glow=Image.merge('RGBA',(r,g,b,al.point(lambda v:min(255,int(v*1.5)))))
    img.alpha_composite(glow); img.alpha_composite(Le)
    if not p.blink:
        L=layer(); d=ImageDraw.Draw(L)
        for ex in (4.2,14.2): ell(d,(ex+lx+0.7,-41.6+ly),0.9,1.2,(255,255,255))
        img.alpha_composite(L)

    # ---- broto
    L=layer(); d=ImageDraw.Draw(L)
    end=(-3+p.sprout,-85+p.sprout_y)
    stem=catmull([(1,-70),(0.5,-77),(end[0]*0.6,-82+p.sprout_y*0.6),end],closed=False)
    d.line(TP(stem),fill=C['stem'],width=int(2.2*S),joint='curve')
    ang=math.degrees(math.atan2(p.sprout_y-3,p.sprout+0.001))*0.0
    ell(d,(end[0]+5.2,end[1]-2.2),5.4,2.5,C['leaf'],rot=-28+p.sprout*2)
    ell(d,(end[0]-5.0,end[1]-1.0),4.8,2.3,C['stem'],rot=24+p.sprout*2)
    img.alpha_composite(L)
    Lg=layer(); d=ImageDraw.Draw(Lg); ell(d,(end[0],end[1]-0.5),1.9,1.9,C['core'])
    img.alpha_composite(Lg.filter(ImageFilter.GaussianBlur(S*1.6))); img.alpha_composite(Lg)

    # ---- Lâmina de Seiva na mão da frente
    if p.blade and p.armF:
        ang,ln=p.blade; a2=math.radians(ang); ux,uy=math.cos(a2),math.sin(a2); nx,ny=-uy,ux
        hx0,hy0=p.armF
        pts=[]; core=[]
        for i in range(21):
            t=i/20; wv=4.6*math.sin(t*math.pi)**0.6*(1-0.45*t); pts.append((hx0+ux*ln*t+nx*wv,hy0+uy*ln*t+ny*wv))
        for i in range(21):
            t=1-i/20; wv=4.6*math.sin(t*math.pi)**0.6*(1-0.45*t); pts.append((hx0+ux*ln*t-nx*wv,hy0+uy*ln*t-ny*wv))
        Lb2=layer(); d=ImageDraw.Draw(Lb2)
        d.polygon(TP(pts),fill=(170,236,180))
        d.line(TP([(hx0+ux*ln*t,hy0+uy*ln*t) for t in (0.05,0.5,0.95)]),fill=(255,255,240),width=int(1.6*S))
        g2=Lb2.filter(ImageFilter.GaussianBlur(S*2.2)); r_,g_,b_,a_=g2.split()
        img.alpha_composite(Image.merge('RGBA',(r_,g_,b_,a_.point(lambda v:min(255,int(v*1.4))))))
        img.alpha_composite(Lb2)

    # ---- braço da frente
    if p.armF:
        L=layer(); d=ImageDraw.Draw(L)
        sh=T(p.shF); h=T(p.armF); capsule(d,sh,h,4.8,C['sleeve']); r=2.6*S; d.ellipse([h[0]-r,h[1]-r,h[0]+r,h[1]+r],fill=C['leg'])
        img.alpha_composite(L)

    # ---- contorno e halo
    al=img.split()[3]
    dil=al.filter(ImageFilter.MaxFilter(int(1.1*S)*2+1)).filter(ImageFilter.GaussianBlur(S*0.25))
    out=Image.new('RGBA',(W,W),(0,0,0,0))
    halo=al.filter(ImageFilter.GaussianBlur(S*5))
    out.alpha_composite(Image.merge('RGBA',[Image.new('L',(W,W),v) for v in C['halo']]+[halo.point(lambda v:int(v*0.30))]))
    out.alpha_composite(Image.merge('RGBA',[Image.new('L',(W,W),v) for v in C['outline']]+[dil.point(lambda v:int(v*0.92))]))
    out.alpha_composite(img)
    T2=OUT*(F+2*MARG)//F
    return out.resize((T2,T2),Image.LANCZOS)

def frames():
    A={}
    tau=2*math.pi
    A['idle']=[Pose(bob=-1.4*math.sin(i/6*tau)*0.5-0.7, sy=1+0.012*math.sin(i/6*tau), sprout=1.2*math.sin(i/6*tau+1), hem_phase=i/6*tau, blink=(i==4)) for i in range(6)]
    def cyc(n,amp,lift,lean,bob,hem,spr,arm):
        out=[]
        for i in range(n):
            ph=i/n*tau
            fa=(2+amp*math.cos(ph), max(0,math.sin(ph))*lift)
            fb=(-2+amp*math.cos(ph+math.pi), max(0,math.sin(ph+math.pi))*lift)
            out.append(Pose(lean=lean,bob=-abs(math.sin(ph))*bob,dx=-lean*0.35,footA=fa,footB=fb,hem_dx=hem+1.5*math.sin(ph*2),hem_phase=ph*2,
                            sprout=spr+1.0*math.sin(ph*2),sprout_y=abs(spr)*0.25,look=(0.8,0),
                            # braços nas laterais: o da frente na borda externa do manto, o de trás atrás do corpo
                            shF=(20,-21),shB=(-19,-21),
                            armF=(27+arm*0.2-arm*math.cos(ph),-6-abs(math.cos(ph))*arm*0.3) if arm else None,
                            armB=(-27-arm*0.2+arm*math.cos(ph),-6-abs(math.cos(ph))*arm*0.3) if arm else None))
        return out
    A['walk']=cyc(8,8,5,4,1.6,-2,-1.5,5)
    A['run']=cyc(8,13,9,13,3,-7,-6,10)
    A['jump']=[Pose(sy=1.07,sx=0.95,bob=-2,lean=5,footA=(7,7-i),footB=(-8,3+i),hem_dy=3+i,hem_dx=-3,sprout=-4,sprout_y=4,look=(0.6,-1.4),armF=(29,-46-i),armB=(-25,-42+i),shF=(21,-30),shB=(-21,-30),hem_phase=i) for i in range(2)]
    A['fall']=[Pose(sy=1.03,sx=0.98,bob=-1,lean=-2,footA=(9,3+i),footB=(-9,5-i),hem_dy=-9-i,hem_dx=0,sprout=2-i,sprout_y=-5,look=(0.4,1.6),eye_open=1.12,armF=(32,-48+i),armB=(-30,-48-i),shF=(21,-30),shB=(-21,-30),hem_phase=i*2) for i in range(2)]
    cl=[]
    for i in range(4):
        ph=i/4*tau; s=math.sin(ph)
        cl.append(Pose(bob=-1-abs(s)*1.2,lean=-1.5*s,footA=(6,3+4*max(0,s)),footB=(-6,3+4*max(0,-s)),look=(0,-2.2),hem_phase=ph,sprout=1.2*s,
                       armF=(25,-58-5*s),armB=(-23,-58+5*s),shF=(21,-32),shB=(-21,-32)))
    A['climb']=cl
    sf=(20,-28)
    A['atk1']=[Pose(lean=-4,armF=(21,-50),shF=sf,blade=(-62,30),footA=(5,0),footB=(-6,0),look=(0.8,-0.6)),
               Pose(lean=10,dx=2,armF=(29,-27),shF=sf,blade=(18,27),footA=(9,0),footB=(-8,0),hem_dx=-3,look=(1,0)),
               Pose(lean=8,dx=2,armF=(28,-10),shF=sf,blade=(68,30),footA=(9,0),footB=(-8,0),hem_dx=-2,look=(1,0.6))]
    A['atk2']=[Pose(lean=7,dx=2,armF=(27,-8),shF=sf,blade=(70,30),footA=(8,0),footB=(-7,0),look=(1,0.6)),
               Pose(lean=9,dx=3,armF=(29,-30),shF=sf,blade=(-8,27),footA=(10,0),footB=(-8,0),hem_dx=-3,look=(1,0)),
               Pose(lean=4,dx=2,armF=(23,-52),shF=sf,blade=(-66,30),footA=(8,0),footB=(-7,0),hem_dx=-2,look=(0.8,-0.8))]
    A['atk3']=[Pose(lean=-9,sy=1.04,bob=-2,armF=(24,-60),shF=(21,-32),blade=(-104,30),footA=(3,0),footB=(-8,0),look=(0.8,-0.4),sprout=3),
               Pose(lean=16,dx=2,armF=(30,-28),shF=sf,blade=(4,27),footA=(13,0),footB=(-11,0),hem_dx=-6,sprout=-5,look=(1.2,0),eye_open=1.1),
               Pose(lean=16,dx=5,armF=(31,-8),shF=sf,blade=(62,34),footA=(13,0),footB=(-11,0),hem_dx=-5,sprout=-4,look=(1.2,0.6))]
    A['dodge']=[Pose(lean=26,sx=1.08,sy=0.9,dx=-2,bob=3,footA=(-4,2+i),footB=(-15,5-i),hem_dx=-10,hem_dy=-2,sprout=-9,sprout_y=4,look=(1.4,0.4),
                     armF=(26,-14),armB=(-20,-10),shF=(18,-26),shB=(-14,-24),hem_phase=i*2) for i in range(2)]
    return A

if __name__=='__main__':
    os.makedirs('out',exist_ok=True)
    A=frames(); rows=[]
    import sys
    so=sys.argv[1:]
    for name,ps in A.items():
        if so and name not in so: continue
        ims=[render(p) for p in ps]
        for i,im in enumerate(ims): im.save(f'out/nilo_{name}_{i}.png')
        rows.append(ims)
    wmax=max(len(r) for r in rows)
    T2=OUT*(F+2*MARG)//F
    sheet=Image.new('RGBA',(wmax*T2,len(rows)*T2),(12,14,31,255))
    for y,r in enumerate(rows):
        for x,im in enumerate(r): sheet.alpha_composite(im,(x*T2,y*T2))
    sheet.convert('RGB').save('contact.png')
    print({k:len(v) for k,v in A.items()})
