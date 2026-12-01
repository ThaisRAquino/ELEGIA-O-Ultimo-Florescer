# ELEGIA - arte do Capítulo II, As Cavernas do Silêncio (gerada por código)
from PIL import Image, ImageDraw, ImageFilter
import math, random, os, colorsys
os.makedirs('p11', exist_ok=True)
S = 4
CY = (120, 232, 240); CY2 = (62, 150, 190); DEEP = (18, 44, 66); ROCK = (14, 26, 40); COR = (224, 70, 96)

def glow_under(im, col, blur, amount):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur))
    out = Image.new('RGBA', im.size, (0, 0, 0, 0))
    out.alpha_composite(Image.merge('RGBA', [Image.new('L', im.size, v) for v in col] + [a.point(lambda v: min(255, int(v * amount)))]))
    out.alpha_composite(im); return out

def down(im, n): return im.resize((n if isinstance(n, tuple) else (n, n)), Image.LANCZOS)

def recolor(src, dst, hue=0.52, sat=1.0, val=1.0, moss_hue=0.5):
    im = Image.open(src).convert('RGBA'); px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
            verde = 0.22 < h < 0.48 and s > 0.25
            if verde: h2, s2, v2 = moss_hue, min(1, s * 0.75), min(1, v * 1.25)
            else: h2, s2, v2 = hue, min(1, s * sat + 0.12), min(1, v * val)
            r, g, b = colorsys.hsv_to_rgb(h2, s2, v2)
            px[x, y] = (int(r * 255), int(g * 255), int(b * 255), a)
    im.save(dst)

recolor('cen/terra.png', 'p11/cav_terra.png', hue=0.56, val=0.95)
recolor('cen/plataforma.png', 'p11/cav_plataforma.png', hue=0.56, val=1.0)
recolor('p9/rocha.png', 'p11/cav_rocha.png', hue=0.57, val=0.9)

def cristal(d, x, base, h, w, lean, c1, c2, c3):
    tip = (x + lean, base - h)
    d.polygon([((x - w) * S, base * S), (tip[0] * S, tip[1] * S), ((x + w) * S, base * S)], fill=c1)
    d.polygon([(x * S, base * S), (tip[0] * S, tip[1] * S), ((x + w) * S, base * S)], fill=c2)
    d.line([(tip[0] * S, tip[1] * S), ((x - w * 0.2) * S, base * S)], fill=c3, width=max(1, int(0.8 * S)))

# ---------- espinhos de cristal (64x64 tileável, base embaixo) ----------
def espinhos():
    im = Image.new('RGBA', (64 * S, 64 * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for (x, h, w, lean) in ((6, 30, 6, -2), (17, 46, 8, 1), (30, 36, 7, -1), (42, 50, 8, 2), (55, 32, 7, 0), (64, 24, 5, 0), (0, 24, 5, 0)):
        cristal(d, x, 64, h, w, lean, (150, 236, 244), (70, 170, 205), (235, 255, 255))
    im = down(im, 64); glow_under(im, CY, 3, 0.5).save('p11/espinhos_cristal.png')
espinhos()

# ---------- cristais decorativos (pivô embaixo) ----------
def deco(nome, lista, W=128, H=160):
    im = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for (x, h, w, lean) in lista:
        cristal(d, x, H - 6, h, w, lean, (112, 214, 232), (50, 130, 176), (225, 252, 255))
    d.ellipse([(W * 0.18) * S, (H - 14) * S, (W * 0.82) * S, (H - 1) * S], fill=ROCK)
    im = down(im, (W, H)); glow_under(im, CY, 7, 0.6).save('p11/' + nome)
deco('cristal_deco_0.png', ((40, 70, 12, -8), (64, 120, 16, 2), (88, 84, 13, 9), (54, 46, 9, -3), (76, 40, 8, 4)))
deco('cristal_deco_1.png', ((48, 60, 11, -6), (72, 92, 14, 5), (92, 44, 9, 8), (34, 36, 8, -6)))

# ---------- registro dos Cristalinos (pivô embaixo, 128x160) ----------
def registro():
    W, H = 128, 160
    im = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    pts = [(38, H - 8), (34, 60), (64, 14), (94, 60), (90, H - 8)]
    d.polygon([(x * S, y * S) for x, y in pts], fill=(30, 62, 92))
    d.polygon([(64 * S, 14 * S), (94 * S, 60 * S), (90 * S, (H - 8) * S), (64 * S, (H - 8) * S)], fill=(22, 46, 72))
    d.line([(x * S, y * S) for x, y in pts + [pts[0]]], fill=(96, 190, 220), width=int(1.6 * S))
    d.line([(64 * S, 14 * S), (64 * S, (H - 8) * S)], fill=(60, 130, 170), width=S)
    for i, y in enumerate((70, 84, 98, 112, 126)):
        w = (16, 22, 12, 20, 14)[i]
        d.line([((64 - w) * S, y * S), ((64 + w) * S, y * S)], fill=(170, 246, 252), width=int(2.2 * S))
        d.ellipse([(64 - w - 5) * S, (y - 2) * S, (64 - w - 1) * S, (y + 2) * S], fill=(170, 246, 252))
    d.ellipse([22 * S, (H - 14) * S, 106 * S, (H - 1) * S], fill=ROCK)
    im = down(im, (W, H)); glow_under(im, CY, 6, 0.45).save('p11/registro.png')
registro()

# ---------- semente do Impulso Vital (128) ----------
def semente():
    N = 128; im = Image.new('RGBA', (N * S, N * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for sgn in (-1, 1):
        d.polygon([((64 + sgn * 8) * S, 60 * S), ((64 + sgn * 50) * S, 34 * S), ((64 + sgn * 40) * S, 62 * S), ((64 + sgn * 46) * S, 78 * S), ((64 + sgn * 10) * S, 74 * S)], fill=(150, 236, 244, 210))
        d.line([((64 + sgn * 8) * S, 62 * S), ((64 + sgn * 48) * S, 36 * S)], fill=(240, 255, 255), width=S)
    d.ellipse([46 * S, 40 * S, 82 * S, 96 * S], fill=(70, 190, 150))
    d.ellipse([52 * S, 46 * S, 78 * S, 86 * S], fill=(160, 255, 190))
    d.ellipse([57 * S, 52 * S, 68 * S, 68 * S], fill=(240, 255, 245))
    d.polygon([(64 * S, 22 * S), (58 * S, 44 * S), (70 * S, 44 * S)], fill=(160, 255, 190))
    im = down(im, N); glow_under(im, (140, 255, 220), 9, 0.8).save('p11/semente_impulso.png')
semente()

# ---------- anel do impulso (128, visto de lado, achatado) ----------
def anel():
    N = 128; im = Image.new('RGBA', (N * S, N * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([10 * S, 46 * S, 118 * S, 82 * S], outline=(190, 255, 235, 255), width=5 * S)
    d.ellipse([26 * S, 54 * S, 102 * S, 74 * S], outline=(150, 240, 255, 150), width=2 * S)
    im = down(im, N); glow_under(im, (140, 255, 220), 6, 0.7).save('p11/anel_impulso.png')
anel()

# ---------- Sentinela de Cristal (128, pivô no centro) ----------
def sentinela(nome, ang=0.0, raio=40, olho=1.0, brilho=0.45, bob=0, corolho=COR):
    N = 128; im = Image.new('RGBA', (N * S, N * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cx, cy = 64, 64 + bob
    # estilhaços em órbita
    for k in range(4):
        a = ang + k * math.pi / 2
        x = cx + math.cos(a) * raio; y = cy + math.sin(a) * raio * 0.55
        d.polygon([(x * S, (y - 10) * S), ((x + 5) * S, y * S), (x * S, (y + 10) * S), ((x - 5) * S, y * S)], fill=(96, 60, 120) if math.sin(a) < 0 else (150, 96, 170))
    # corpo: cristal escurecido pela Corrupção
    corpo = [(cx, cy - 38), (cx + 24, cy - 8), (cx + 16, cy + 30), (cx, cy + 40), (cx - 16, cy + 30), (cx - 24, cy - 8)]
    d.polygon([(x * S, y * S) for x, y in corpo], fill=(40, 30, 66))
    d.polygon([(cx * S, (cy - 38) * S), ((cx + 24) * S, (cy - 8) * S), ((cx + 16) * S, (cy + 30) * S), (cx * S, (cy + 40) * S)], fill=(28, 20, 48))
    d.line([(x * S, y * S) for x, y in corpo + [corpo[0]]], fill=(120, 190, 220), width=int(1.6 * S))
    d.line([(cx * S, (cy - 38) * S), (cx * S, (cy + 40) * S)], fill=(70, 110, 150), width=S)
    for (x0, y0, x1, y1) in ((-14, 14, -6, 24), (8, 16, 12, 28), (-4, -26, 2, -16)):
        d.line([((cx + x0) * S, (cy + y0) * S), ((cx + x1) * S, (cy + y1) * S)], fill=corolho, width=int(1.6 * S))
    # olho
    r = 9 * olho
    d.ellipse([(cx - r - 3) * S, (cy - 4 - r - 3) * S, (cx + r + 3) * S, (cy - 4 + r + 3) * S], fill=(16, 10, 28))
    d.ellipse([(cx - r) * S, (cy - 4 - r) * S, (cx + r) * S, (cy - 4 + r) * S], fill=corolho)
    d.ellipse([(cx - r * 0.4) * S, (cy - 4 - r * 0.4) * S, (cx + r * 0.4) * S, (cy - 4 + r * 0.4) * S], fill=(255, 226, 232))
    im = down(im, N); glow_under(im, corolho, 8, brilho).save('p11/' + nome)
for i in range(4):
    sentinela('sentinela_idle_%d.png' % i, ang=i * math.pi / 8, bob=(0, -2, 0, 2)[i])
sentinela('sentinela_carga_0.png', ang=0.3, raio=26, olho=1.35, brilho=0.9, corolho=(255, 110, 130))
sentinela('sentinela_carga_1.png', ang=1.1, raio=18, olho=1.6, brilho=1.2, corolho=(255, 150, 160))

# ---------- estilhaço (64, aponta para a direita) ----------
def estilhaco():
    N = 64; im = Image.new('RGBA', (N * S, N * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(8 * S, 32 * S), (30 * S, 24 * S), (58 * S, 32 * S), (30 * S, 40 * S)], fill=(255, 120, 140))
    d.polygon([(8 * S, 32 * S), (30 * S, 24 * S), (58 * S, 32 * S)], fill=(255, 196, 204))
    im = down(im, N); glow_under(im, COR, 5, 1.0).save('p11/estilhaco.png')
estilhaco()

# ---------- fundos da caverna (tileáveis na horizontal, pivô embaixo) ----------
def fundo(nome, W, H, seed, cor_rocha, cor_c1, cor_c2, n_col, n_cri, alpha, glow):
    random.seed(seed)
    im = Image.new('RGBA', (W * S // 2, H * S // 2), (0, 0, 0, 0)); d = ImageDraw.Draw(im); k = S / 2
    def poly(pts, fill):
        for off in (-W, 0, W):
            d.polygon([((x + off) * k, y * k) for x, y in pts], fill=fill)
    # estalagmites (de baixo) e estalactites (de cima)
    for i in range(n_col):
        x = (i + random.random() * 0.6) * W / n_col; w = random.uniform(40, 110); h = random.uniform(H * 0.25, H * 0.6)
        poly([(x - w, H), (x - w * 0.35, H - h * 0.7), (x, H - h), (x + w * 0.4, H - h * 0.6), (x + w, H)], cor_rocha)
        x2 = x + W / n_col / 2; w2 = random.uniform(30, 90); h2 = random.uniform(H * 0.15, H * 0.45)
        poly([(x2 - w2, 0), (x2 - w2 * 0.3, h2 * 0.7), (x2, h2), (x2 + w2 * 0.35, h2 * 0.6), (x2 + w2, 0)], cor_rocha)
    poly([(0, H), (0, H - 46), (W, H - 46), (W, H)], cor_rocha)
    poly([(0, 0), (0, 40), (W, 40), (W, 0)], cor_rocha)
    base = down(im, (W, H)); base.putalpha(base.split()[3].point(lambda v: int(v * alpha)))
    # cristais luminosos
    cr = Image.new('RGBA', (W * S // 2, H * S // 2), (0, 0, 0, 0)); d = ImageDraw.Draw(cr)
    for i in range(n_cri):
        x = random.uniform(0, W); y = H - random.uniform(40, H * 0.5); h = random.uniform(26, 80); w = h * random.uniform(0.14, 0.22); lean = random.uniform(-10, 10)
        for off in (-W, 0, W):
            d.polygon([((x - w + off) * k, y * k), ((x + lean + off) * k, (y - h) * k), ((x + w + off) * k, y * k)], fill=cor_c1)
            d.polygon([((x + off) * k, y * k), ((x + lean + off) * k, (y - h) * k), ((x + w + off) * k, y * k)], fill=cor_c2)
    cr = down(cr, (W, H))
    # brilho que respeita a emenda
    larg = Image.new('RGBA', (W * 3, H), (0, 0, 0, 0))
    for j in range(3): larg.alpha_composite(cr, (j * W, 0))
    larg = glow_under(larg, CY, glow, 0.55).crop((W, 0, 2 * W, H))
    base.alpha_composite(larg); base.save('p11/' + nome)
fundo('cav_fundo_longe.png', 1024, 640, 7, (12, 30, 50), (40, 110, 140), (26, 80, 112), 6, 16, 0.9, 10)
fundo('cav_fundo_perto.png', 1024, 640, 21, (8, 18, 32), (86, 190, 214), (44, 124, 160), 4, 9, 1.0, 8)

# ---------- prévia ----------
nomes = ['cav_terra.png', 'cav_plataforma.png', 'cav_rocha.png', 'espinhos_cristal.png', 'cristal_deco_0.png', 'cristal_deco_1.png', 'registro.png',
         'semente_impulso.png', 'anel_impulso.png', 'sentinela_idle_0.png', 'sentinela_idle_2.png', 'sentinela_carga_0.png', 'sentinela_carga_1.png', 'estilhaco.png']
prev = Image.new('RGBA', (1400, 900), (10, 18, 30, 255))
lg = Image.open('p11/cav_fundo_longe.png').resize((700, 437)); pt = Image.open('p11/cav_fundo_perto.png').resize((700, 437))
prev.alpha_composite(lg, (0, 460)); prev.alpha_composite(pt, (0, 460)); prev.alpha_composite(lg, (700, 460)); prev.alpha_composite(pt, (700, 460))
x = 10; y = 10
for n in nomes:
    im = Image.open('p11/' + n).convert('RGBA'); im = im.resize((im.width * 160 // max(im.size), im.height * 160 // max(im.size)))
    if x + im.width > 1390: x = 10; y += 180
    prev.alpha_composite(im, (x, y)); x += im.width + 14
prev.convert('RGB').save('p11_previa.png')
