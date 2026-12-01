# ELEGIA - logotipo do jogo (título com raízes, folhas e brilho de Seiva)
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops
import math, numpy as np
F = 'fontes/'   # pasta com as fontes Cinzel e EB Garamond
W, H = 2000, 900
S = 2
big = Image.new('L', (W * S, H * S), 0); d = ImageDraw.Draw(big)
fonte = ImageFont.truetype(F + 'CinzelDecorative-Bold.ttf', 250 * S)
txt = 'ELEGIA'
bb = d.textbbox((0, 0), txt, font=fonte)
tx = (W * S - (bb[2] - bb[0])) / 2 - bb[0]; ty = 190 * S - bb[1]
d.text((tx, ty), txt, font=fonte, fill=255)
mask = big.resize((W, H), Image.LANCZOS)
top = int((ty + bb[1]) / S); bot = int((ty + bb[3]) / S)

# preenchimento: dourado claro no alto, verde-Seiva luminoso embaixo
grad = np.zeros((H, W, 3))
for y in range(H):
    t = np.clip((y - top) / max(1, bot - top), 0, 1)
    c1 = np.array([255, 244, 214]); c2 = np.array([226, 196, 128]); c3 = np.array([150, 236, 190])
    c = c1 + (c2 - c1) * min(1, t / 0.55) if t < 0.55 else c2 + (c3 - c2) * (t - 0.55) / 0.45
    grad[y, :] = c
preench = Image.fromarray(grad.astype('uint8')).convert('RGBA'); preench.putalpha(mask)

# borda escura gravada e brilho em volta
borda = mask.filter(ImageFilter.MaxFilter(7))
contorno = Image.new('RGBA', (W, H), (26, 18, 40, 255)); contorno.putalpha(borda)
brilho = mask.filter(ImageFilter.MaxFilter(9)).filter(ImageFilter.GaussianBlur(26))
halo = Image.new('RGBA', (W, H), (150, 255, 200, 0)); halo.putalpha(brilho.point(lambda v: int(v * 0.7)))
halo2 = Image.new('RGBA', (W, H), (255, 220, 150, 0)); halo2.putalpha(mask.filter(ImageFilter.GaussianBlur(60)).point(lambda v: int(v * 0.55)))
# brilho fino no topo de cada letra
realce = ImageChops.subtract(mask, ImageChops.offset(mask, 0, 4)).filter(ImageFilter.GaussianBlur(1))
luz = Image.new('RGBA', (W, H), (255, 255, 245, 0)); luz.putalpha(realce.point(lambda v: int(v * 0.8)))

# raízes e folhas sob o título
orn = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0)); do = ImageDraw.Draw(orn)
cy = (bot + 42) * S; cx = W * S / 2
def ramo(sentido):
    pts = []
    for k in range(60):
        t = k / 59
        x = cx + sentido * (40 + t * 560) * S
        y = cy + math.sin(t * 7) * 14 * S * (1 - t * 0.5) - t * t * 30 * S
        pts.append((x, y))
    for i in range(len(pts) - 1):
        w = int((7 - 6 * i / 59) * S) + 1
        do.line([pts[i], pts[i + 1]], fill=(226, 196, 128, 255), width=w)
    for k in range(4, 58, 7):
        x, y = pts[k]; t = k / 59
        lado = 1 if (k // 7) % 2 else -1
        ln = (34 - 20 * t) * S
        ang = math.radians(-50 * lado - sentido * 20)
        ex = x + sentido * math.cos(ang) * ln * 0.6; ey = y + math.sin(ang) * ln
        do.polygon([(x, y), (ex + sentido * 10 * S, (y + ey) / 2), (ex, ey), (ex - sentido * 6 * S, (y + ey) / 2)], fill=(150, 236, 190, 255))
ramo(1); ramo(-1)
# semente luminosa no centro
do.ellipse([cx - 22 * S, cy - 26 * S, cx + 22 * S, cy + 26 * S], fill=(200, 255, 220, 255))
do.ellipse([cx - 11 * S, cy - 14 * S, cx + 11 * S, cy + 10 * S], fill=(255, 255, 245, 255))
orn = orn.resize((W, H), Image.LANCZOS)
orn_brilho = Image.new('RGBA', (W, H), (150, 255, 200, 0)); orn_brilho.putalpha(orn.split()[3].filter(ImageFilter.GaussianBlur(14)).point(lambda v: int(v * 0.8)))

# subtítulo
sub = Image.new('RGBA', (W, H), (0, 0, 0, 0)); ds = ImageDraw.Draw(sub)
fs = ImageFont.truetype(F + 'Cinzel-Medium.ttf', 52)
texto = 'O   Ú L T I M O   F L O R E S C E R'
sb = ds.textbbox((0, 0), texto, font=fs)
ds.text(((W - (sb[2] - sb[0])) / 2 - sb[0], cy / S + 52), texto, font=fs, fill=(214, 206, 255, 255))
sub_brilho = Image.new('RGBA', (W, H), (170, 160, 255, 0)); sub_brilho.putalpha(sub.split()[3].filter(ImageFilter.GaussianBlur(10)).point(lambda v: int(v * 0.6)))

out = Image.new('RGBA', (W, H), (0, 0, 0, 0))
for c in (halo2, halo, orn_brilho, orn, sub_brilho, sub, contorno, preench, luz): out.alpha_composite(c)
# apaga suavemente perto das bordas, para o brilho nunca terminar num corte reto
import numpy as _np
a = _np.array(out, _np.float32)
yy, xx = _np.mgrid[0:H, 0:W]
borda = _np.minimum(_np.minimum(xx, W - 1 - xx), _np.minimum(yy, H - 1 - yy))
a[..., 3] *= _np.clip(borda / 90.0, 0, 1)
out = Image.fromarray(a.astype('uint8'), 'RGBA')
out = out.crop(out.getbbox())
out.save('p15/logo_elegia.png')
prev = Image.new('RGBA', out.size, (10, 12, 30, 255)); prev.alpha_composite(out)
prev.convert('RGB').resize((out.width // 2, out.height // 2)).save('p15_logo_previa.png')
print(out.size)
