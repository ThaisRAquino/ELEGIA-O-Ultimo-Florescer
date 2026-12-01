# ELEGIA - ponta da raiz escalável (relatório 3): o cipó continua a mesma curva do trecho de baixo,
# afina aos poucos e termina, sem corte, num broto com duas folhinhas.
from PIL import Image, ImageDraw, ImageFilter
import math, numpy as np
S = 4; W = 64; H = 56; HT = H + 64                    # desenha a ponta + um trecho inteiro embaixo (só para o brilho emendar)
def cx(yy):                                           # mesma linha central do raiz.png (yy=H é o topo do trecho)
    return 32 + 5 * math.sin((yy - H) / 64 * 2 * math.pi)
TOPO = 15.0                                           # onde o cipó termina e começa o caule do broto
def fat(yy):                                          # largura: 1 embaixo, afinando até ~25% no topo
    t = min(1.0, max(0.0, (yy - TOPO) / (H - TOPO)))
    return 0.22 + 0.78 * t ** 0.75
im = Image.new('RGBA', (W * S, HT * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
def faixa(w, col, off, de=TOPO, alfa=None):
    yy = de
    while yy <= HT + 1:
        f = fat(yy); r = w / 2 * f * S
        x = (cx(yy) + off * f) * S; y = yy * S
        c = col if alfa is None else col[:3] + (int(255 * alfa(yy)),)
        d.ellipse([x - r, y - r, x + r, y + r], fill=c)
        yy += 0.2
faixa(11, (20, 52, 40, 255), 0)
faixa(8, (44, 104, 70, 255), 0)
faixa(4, (70, 150, 96, 255), -1.5)
# a linha dourada some antes do topo
lin = Image.new('RGBA', im.size, (0, 0, 0, 0)); d2 = ImageDraw.Draw(lin)
yy = TOPO + 8
while yy <= HT + 1:
    f = fat(yy); r = 1.3 / 2 * S * max(f, 0.6); x = (cx(yy) + 1.2 * f) * S; y = yy * S
    a = int(255 * min(1.0, (yy - TOPO - 8) / 14))
    d2.ellipse([x - r, y - r, x + r, y + r], fill=(232, 198, 106, a)); yy += 0.2
im.alpha_composite(lin)
def folha(yy, side, esc):
    x = cx(yy) + side * 5 * fat(yy); pts = []
    for i in range(30):
        t = i / 30 * 2 * math.pi; ex = 7.5 * esc * math.cos(t); ey = 3.2 * esc * math.sin(t); a = math.radians(-28 * side)
        pts.append(((x + side * 6 * esc + ex * math.cos(a) - ey * math.sin(a)) * S, (yy + ex * math.sin(a) + ey * math.cos(a)) * S))
    d.polygon(pts, fill=(86, 170, 110, 255))
    d.line([(x * S, yy * S), ((x + side * 11 * esc) * S, (yy - 3 * esc) * S)], fill=(120, 200, 140, 255), width=S)
for k in range(2):                                    # folhas do trecho de baixo (iguais ao raiz.png)
    folha(H + 12 + 64 * k, 1, 1.0); folha(H + 44 + 64 * k, -1, 1.0)
folha(H - 20, -1, 0.85)                               # próxima folha da sequência, já menor
# caule do broto: continua a curva a partir do topo do cipó e sobe fino
x0 = cx(TOPO); pts = [(x0 + 0.4 * math.sin(i / 10 * 2.2) - i * 0.12, TOPO - i * 0.9) for i in range(11)]
r = 11 / 2 * fat(TOPO)
for (px, py) in pts:
    for (w, col) in ((r * 2, (20, 52, 40, 255)), (r * 2 - 2.2, (70, 150, 96, 255))):
        rr = w / 2 * S; d.ellipse([px * S - rr, py * S - rr, px * S + rr, py * S + rr], fill=col)
tx, ty = pts[-1]
verde = (96, 186, 112, 255); claro = (150, 226, 150, 255)
def broto_folha(cxf, cyf, ang, comp):
    p = []
    for i in range(40):
        t = i / 40 * 2 * math.pi; ex = comp * math.cos(t); ey = comp * 0.38 * math.sin(t); a = math.radians(ang)
        p.append(((cxf + ex * math.cos(a) - ey * math.sin(a)) * S, (cyf + ex * math.sin(a) + ey * math.cos(a)) * S))
    d.polygon(p, fill=verde)
    a = math.radians(ang)
    d.line([((cxf - comp * 0.7 * math.cos(a)) * S, (cyf - comp * 0.7 * math.sin(a)) * S), ((cxf + comp * 0.7 * math.cos(a)) * S, (cyf + comp * 0.7 * math.sin(a)) * S)], fill=claro, width=S)
broto_folha(tx + 4.6, ty - 1.6, -24, 4.8)
broto_folha(tx - 4.4, ty + 0.4, 22, 4.4)
# brilho dourado igual ao do trecho + um verde suave no broto
glow = im.filter(ImageFilter.GaussianBlur(3 * S))
out = Image.new('RGBA', im.size, (0, 0, 0, 0))
r_, g_, b_, a_ = glow.split()
out.alpha_composite(Image.merge('RGBA', (r_.point(lambda v: 232), g_.point(lambda v: 198), b_.point(lambda v: 106), a_.point(lambda v: int(v * 0.35)))))
out.alpha_composite(im)
out = out.crop((0, 0, W * S, H * S)).resize((W, H), Image.LANCZOS)
a = np.array(out); a[0, :, 3] = 0; a[:, 0, 3] = 0; a[:, -1, 3] = 0
Image.fromarray(a).save('../Assets/Sprites/Cenario/raiz_ponta.png')
print('ok', Image.fromarray(a).size)
