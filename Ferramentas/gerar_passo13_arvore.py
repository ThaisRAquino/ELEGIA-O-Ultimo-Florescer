# ELEGIA - polimento: nova Árvore Primordial (fundo do Capítulo I)
# Versão com margem: o desenho é o mesmo, mas a imagem é maior (1024 x 1032) para a copa, o brilho e as raízes não serem cortados.
from PIL import Image, ImageDraw, ImageFilter
import math, random
S = 2; W = 768 * S; H = 768 * S
MX = 128 * S; MY = 200 * S; CW = W + 2 * MX; CH = H + MY + 64 * S   # margens: lados, em cima, embaixo

class _Desl:
    """ImageDraw que desloca todas as coordenadas pela margem."""
    def __init__(s, im): s.d = ImageDraw.Draw(im)
    def _p(s, xy):
        if len(xy) == 4 and not isinstance(xy[0], (tuple, list)):
            return [xy[0] + MX, xy[1] + MY, xy[2] + MX, xy[3] + MY]
        return [(p[0] + MX, p[1] + MY) for p in xy]
    def line(s, xy, **k): s.d.line(s._p(xy), **k)
    def polygon(s, xy, **k): s.d.polygon(s._p(xy), **k)
    def ellipse(s, xy, **k): s.d.ellipse(s._p(xy), **k)
    def arc(s, xy, a0, a1, **k): s.d.arc(s._p(xy), a0, a1, **k)
R = random.Random(7)
cx = W / 2
tronco = (34, 38, 80); copa = (40, 44, 92); borda = (86, 88, 168)

im = Image.new('RGBA', (CW, CH), (0, 0, 0, 0)); d = _Desl(im)
# raízes abertas na base
for (dx, ang) in ((-1, 200), (-1, 215), (1, -20), (1, -35), (-1, 190), (1, -10)):
    x0 = cx + dx * 40 * S; y0 = H * 0.86
    pts = []
    for k in range(14):
        t = k / 13
        x = x0 + dx * t * R.uniform(150, 260) * S
        y = y0 + t * t * 120 * S + math.sin(t * 5) * 6 * S
        pts.append((x, y))
    for i in range(len(pts) - 1):
        w = int((26 - 22 * i / 13) * S)
        d.line([pts[i], pts[i + 1]], fill=tronco, width=max(2, w))
# tronco que se alarga embaixo, levemente torcido
pts_e = []; pts_d = []
for k in range(41):
    t = k / 40; y = H * 0.38 + t * (H * 0.62)
    larg = (34 + 70 * t ** 2.2) * S
    off = math.sin(t * 3.2) * 14 * S
    pts_e.append((cx - larg + off, y)); pts_d.append((cx + larg + off, y))
d.polygon(pts_e + pts_d[::-1], fill=tronco)
# galhos principais
for (dx, dy, w) in ((-230, -150, 22), (240, -170, 22), (-130, -230, 16), (140, -240, 16), (-300, -60, 14), (300, -80, 14)):
    d.line([(cx, H * 0.46), (cx + dx * S * 0.6, H * 0.46 + dy * S * 0.6), (cx + dx * S, H * 0.46 + dy * S)], fill=tronco, width=w * S, joint='curve')
# copa: muitos aglomerados de folhas
centros = []
for i in range(70):
    a = R.uniform(0, 6.28); r = R.uniform(0, 1) ** 0.55
    ex = cx + math.cos(a) * r * 330 * S; ey = H * 0.26 + math.sin(a) * r * 165 * S
    rr = R.uniform(48, 92) * S
    centros.append((ex, ey, rr))
for ex, ey, rr in centros:
    d.ellipse([ex - rr, ey - rr * 0.8, ex + rr, ey + rr * 0.8], fill=copa)
# borda iluminada (luz da Seiva vinda de cima)
luzb = Image.new('RGBA', (CW, CH), (0, 0, 0, 0)); dl = _Desl(luzb)
for ex, ey, rr in centros:
    dl.arc([ex - rr, ey - rr * 0.8, ex + rr, ey + rr * 0.8], 200, 330, fill=borda + (200,), width=4 * S)
mask = im.split()[3]
luzb.putalpha(Image.composite(luzb.split()[3], Image.new('L', (CW, CH), 0), mask))
im.alpha_composite(luzb)
# folhas que brilham (pontos bioluminescentes)
pontos = Image.new('RGBA', (CW, CH), (0, 0, 0, 0)); dp = _Desl(pontos)
for i in range(260):
    ex, ey, rr = R.choice(centros)
    a = R.uniform(0, 6.28); r = R.uniform(0, 0.9)
    x = ex + math.cos(a) * rr * r; y = ey + math.sin(a) * rr * 0.8 * r
    if mask.getpixel((int(x + MX), int(y + MY))) < 200: continue
    c = R.choice([(186, 176, 255), (160, 255, 200), (220, 210, 255)])
    s = R.uniform(2, 5) * S
    dp.ellipse([x - s, y - s, x + s, y + s], fill=c + (230,))
# veios de Seiva no tronco
veios = Image.new('RGBA', (CW, CH), (0, 0, 0, 0)); dv = _Desl(veios)
for off in (-30, -8, 14, 34):
    pts = [(cx + off * S * (0.6 + 0.8 * (y - H * 0.4) / (H * 0.6)) + 9 * S * math.sin(y / 70.0 + off), y) for y in range(int(H * 0.40), int(H * 0.95), 6)]
    dv.line(pts, fill=(170, 160, 255, 210), width=3 * S, joint='curve')
brilho = Image.alpha_composite(pontos, veios).filter(ImageFilter.GaussianBlur(8 * S))
# halo atrás da copa
halo = Image.new('RGBA', (CW, CH), (0, 0, 0, 0)); dh = _Desl(halo)
dh.ellipse([cx - 380 * S, H * 0.26 - 270 * S, cx + 380 * S, H * 0.26 + 270 * S], fill=(142, 139, 240, 95))
halo = halo.filter(ImageFilter.GaussianBlur(90 * S))
out = Image.new('RGBA', (CW, CH), (0, 0, 0, 0))
for camada in (halo, im, brilho, brilho, pontos, veios): out.alpha_composite(camada)
out = out.resize((CW // S, CH // S), Image.LANCZOS)
out.save('p13/arvore_primordial.png')
prev = Image.new('RGBA', out.size, (12, 14, 31, 255)); prev.alpha_composite(out)
prev.convert('RGB').resize((out.size[0] // 2, out.size[1] // 2)).save('p13_previa.png')
print('ok')
