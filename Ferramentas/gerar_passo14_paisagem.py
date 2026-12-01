# ELEGIA - paisagem: detalhes de chão, camada da frente, névoa e raios de luz (gerados por código)
from PIL import Image, ImageDraw, ImageFilter
import math, random, os
S = 4
os.makedirs('p14', exist_ok=True)

def glow_under(im, col, blur, amount):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur))
    out = Image.new('RGBA', im.size, (0, 0, 0, 0))
    out.alpha_composite(Image.merge('RGBA', [Image.new('L', im.size, v) for v in col] + [a.point(lambda v: min(255, int(v * amount)))]))
    out.alpha_composite(im); return out

def novo(w, h): im = Image.new('RGBA', (w * S, h * S), (0, 0, 0, 0)); return im, ImageDraw.Draw(im)
def fim(im, w, h): return im.resize((w, h), Image.LANCZOS)

# ---------- tufos de grama (64x48, base embaixo) ----------
def tufo(nome, c1, c2, seed, n=9):
    R = random.Random(seed); W, H = 64, 48
    im, d = novo(W, H)
    for i in range(n):
        x = R.uniform(10, 54); h = R.uniform(14, 40); lean = R.uniform(-10, 10); w = R.uniform(2.5, 4.5)
        cor = c1 if i % 2 else c2
        d.polygon([((x - w) * S, H * S), ((x + lean) * S, (H - h) * S), ((x + w) * S, H * S)], fill=cor)
    fim(im, W, H).save('p14/' + nome)
tufo('tufo_bosque_0.png', (46, 104, 74), (66, 138, 92), 1)
tufo('tufo_bosque_1.png', (40, 92, 70), (58, 124, 86), 2, 6)
tufo('tufo_ruinas_0.png', (150, 128, 60), (188, 160, 76), 3)
tufo('tufo_ruinas_1.png', (128, 112, 56), (170, 146, 70), 4, 6)

# ---------- cogumelos que brilham (64x48) ----------
def cogumelo(nome, chapeu, brilho, seed):
    R = random.Random(seed); W, H = 64, 48
    im, d = novo(W, H)
    for (x, h, r) in ((22, 22, 9), (38, 30, 12), (50, 14, 6)):
        x += R.uniform(-2, 2)
        d.rectangle([(x - 2) * S, (H - h) * S, (x + 2) * S, H * S], fill=(196, 196, 214))
        d.pieslice([(x - r) * S, (H - h - r) * S, (x + r) * S, (H - h + r) * S], 180, 360, fill=chapeu)
        for k in range(3):
            px = x + R.uniform(-r * 0.6, r * 0.6); py = H - h - R.uniform(2, r * 0.6)
            d.ellipse([(px - 1.4) * S, (py - 1.4) * S, (px + 1.4) * S, (py + 1.4) * S], fill=(240, 240, 255))
    glow_under(fim(im, W, H), brilho, 4, 0.8).save('p14/' + nome)
cogumelo('cogumelo_0.png', (110, 150, 255), (120, 160, 255), 5)
cogumelo('cogumelo_1.png', (110, 240, 170), (110, 240, 170), 6)

# ---------- flores (48x40) ----------
def flor(nome, petala, centro, seed):
    R = random.Random(seed); W, H = 48, 40
    im, d = novo(W, H)
    for (x, h) in ((14, 22), (26, 30), (36, 18)):
        d.line([(x * S, H * S), ((x + R.uniform(-3, 3)) * S, (H - h) * S)], fill=(60, 120, 76), width=int(1.6 * S))
        cx, cy = x, H - h
        for a in range(5):
            ang = a * 1.2566 + R.uniform(0, 0.4)
            d.ellipse([(cx + math.cos(ang) * 4 - 3) * S, (cy + math.sin(ang) * 4 - 3) * S, (cx + math.cos(ang) * 4 + 3) * S, (cy + math.sin(ang) * 4 + 3) * S], fill=petala)
        d.ellipse([(cx - 2) * S, (cy - 2) * S, (cx + 2) * S, (cy + 2) * S], fill=centro)
    glow_under(fim(im, W, H), petala, 3, 0.4).save('p14/' + nome)
flor('flor_bosque.png', (190, 176, 255), (255, 236, 160), 7)
flor('flor_ruinas.png', (255, 170, 120), (255, 240, 190), 8)

# ---------- pedrinhas e entulho (64x32) ----------
def pedras(nome, cor, luz, seed, n=5):
    R = random.Random(seed); W, H = 64, 32
    im, d = novo(W, H)
    for i in range(n):
        x = R.uniform(10, 54); w = R.uniform(4, 11); h = R.uniform(4, 9)
        d.ellipse([(x - w) * S, (H - h * 1.6) * S, (x + w) * S, (H + 2) * S], fill=cor)
        d.arc([(x - w) * S, (H - h * 1.6) * S, (x + w) * S, (H + 2) * S], 200, 300, fill=luz, width=int(1.4 * S))
    fim(im, W, H).save('p14/' + nome)
pedras('pedrinhas_caverna.png', (34, 56, 76), (90, 150, 180), 9)
def entulho(nome, seed):
    R = random.Random(seed); W, H = 64, 40
    im, d = novo(W, H)
    for i in range(4):
        x = R.uniform(10, 50); w = R.uniform(7, 14); h = R.uniform(6, 14); ang = R.uniform(-0.3, 0.3)
        pts = [(x - w, H), (x - w + 2, H - h), (x + w - 3, H - h - ang * 10), (x + w, H)]
        d.polygon([(px * S, py * S) for px, py in pts], fill=(150, 116, 84))
        d.line([((x - w + 2) * S, (H - h) * S), ((x + w - 3) * S, (H - h - ang * 10) * S)], fill=(200, 164, 118), width=int(1.6 * S))
    fim(im, W, H).save('p14/' + nome)
entulho('entulho_0.png', 10); entulho('entulho_1.png', 11)

# ---------- cristais pequenos (48x48) ----------
def cristalzinho(nome, seed):
    R = random.Random(seed); W, H = 48, 48
    im, d = novo(W, H)
    for (x, h, w) in ((16, 22, 5), (26, 34, 6), (35, 18, 4)):
        x += R.uniform(-2, 2); lean = R.uniform(-4, 4)
        d.polygon([((x - w) * S, H * S), ((x + lean) * S, (H - h) * S), ((x + w) * S, H * S)], fill=(130, 226, 240))
        d.polygon([(x * S, H * S), ((x + lean) * S, (H - h) * S), ((x + w) * S, H * S)], fill=(62, 150, 192))
    glow_under(fim(im, W, H), (120, 232, 240), 4, 0.7).save('p14/' + nome)
cristalzinho('cristalzinho_0.png', 12); cristalzinho('cristalzinho_1.png', 13)

# ---------- camada da frente (1024x256, tileável, base embaixo) ----------
def frente(nome, tipo, cor, seed):
    R = random.Random(seed); W, H = 1024, 256; k = 2
    im = Image.new('RGBA', (W * k, H * k), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    def poly(pts):
        for off in (-W, 0, W): d.polygon([((x + off) * k, y * k) for x, y in pts], fill=cor)
    poly([(0, H), (0, H - 30), (W, H - 30), (W, H)])
    if tipo == 'bosque':
        for i in range(22):
            x = R.uniform(0, W); h = R.uniform(60, 200); w = R.uniform(14, 34)
            for j in range(R.randint(3, 6)):   # samambaias: folhas em leque
                ang = math.radians(R.uniform(-60, 60)); ln = h * R.uniform(0.6, 1)
                ex = x + math.sin(ang) * ln; ey = H - 30 - math.cos(ang) * ln
                poly([(x - 4, H - 28), (ex, ey), (x + 4, H - 28)])
                for t in range(1, 6):
                    fx = x + (ex - x) * t / 6; fy = H - 30 + (ey - (H - 30)) * t / 6
                    poly([(fx, fy), (fx + w * 0.5 * math.cos(ang), fy + w * 0.3), (fx + 2, fy + 4)])
                    poly([(fx, fy), (fx - w * 0.5 * math.cos(ang), fy + w * 0.3), (fx - 2, fy + 4)])
    elif tipo == 'caverna':
        for i in range(14):
            x = R.uniform(0, W); h = R.uniform(60, 190); w = R.uniform(20, 46)
            poly([(x - w, H - 28), (x - w * 0.3, H - h * 0.7), (x, H - h), (x + w * 0.35, H - h * 0.6), (x + w, H - 28)])
    else:
        for i in range(10):
            x = R.uniform(0, W); h = R.uniform(40, 120); w = R.uniform(40, 90)
            poly([(x - w, H - 28), (x - w * 0.7, H - h), (x + w * 0.2, H - h - 14), (x + w * 0.8, H - h * 0.8), (x + w, H - 28)])
        for i in range(16):   # grama alta
            x = R.uniform(0, W)
            for j in range(5):
                ang = math.radians(R.uniform(-30, 30)); ln = R.uniform(50, 120)
                poly([(x - 3, H - 28), (x + math.sin(ang) * ln, H - 30 - math.cos(ang) * ln), (x + 3, H - 28)])
    im.resize((W, H), Image.LANCZOS).save('p14/' + nome)
frente('frente_bosque.png', 'bosque', (6, 8, 18, 255), 20)
frente('frente_caverna.png', 'caverna', (4, 10, 18, 255), 21)
frente('frente_ruinas.png', 'ruinas', (22, 12, 22, 255), 22)

# ---------- névoa (512x128, tileável) e raio de luz (128x512) ----------
W, H = 512, 128
nev = Image.new('L', (W, H), 0); dn = ImageDraw.Draw(nev)
R = random.Random(30)
for i in range(40):
    x = R.uniform(0, W); y = R.uniform(H * 0.35, H * 0.9); rx = R.uniform(40, 110); ry = R.uniform(14, 30)
    for off in (-W, 0, W): dn.ellipse([x + off - rx, y - ry, x + off + rx, y + ry], fill=R.randint(90, 170))
nev = nev.filter(ImageFilter.GaussianBlur(14))
grad = Image.new('L', (W, H)); gp = grad.load()
for y in range(H):
    for x in range(W): gp[x, y] = int(255 * min(1, y / (H * 0.5)) * min(1, (H - y) / (H * 0.2)))
alpha = Image.fromarray(__import__('numpy').minimum(__import__('numpy').array(nev), __import__('numpy').array(grad)).astype('uint8'))
Image.merge('RGBA', [Image.new('L', (W, H), 255)] * 3 + [alpha]).save('p14/nevoa.png')

W, H = 128, 512
raio = Image.new('L', (W, H), 0); rp = raio.load()
for y in range(H):
    for x in range(W):
        cx = W / 2 + (y / H - 0.5) * 30
        v = max(0, 1 - abs(x - cx) / (W * 0.45)) ** 1.6 * min(1, y / (H * 0.15)) * (1 - y / H) ** 0.8
        rp[x, y] = int(255 * v)
raio = raio.filter(ImageFilter.GaussianBlur(4))
Image.merge('RGBA', [Image.new('L', (W, H), 255)] * 3 + [raio]).save('p14/raio_luz.png')

# ---------- prévia ----------
prev = Image.new('RGBA', (1400, 760), (14, 16, 32, 255))
x = 10
for n in ['tufo_bosque_0.png', 'tufo_bosque_1.png', 'cogumelo_0.png', 'cogumelo_1.png', 'flor_bosque.png', 'tufo_ruinas_0.png', 'tufo_ruinas_1.png',
          'flor_ruinas.png', 'entulho_0.png', 'entulho_1.png', 'pedrinhas_caverna.png', 'cristalzinho_0.png', 'cristalzinho_1.png']:
    im = Image.open('p14/' + n).convert('RGBA'); im = im.resize((im.width * 2, im.height * 2))
    prev.alpha_composite(im, (x, 120 - im.height)); x += im.width + 8
for i, n in enumerate(['frente_bosque.png', 'frente_caverna.png', 'frente_ruinas.png']):
    bg = Image.new('RGBA', (1024, 256), [(40, 50, 100, 255), (20, 60, 90, 255), (150, 80, 90, 255)][i])
    bg.alpha_composite(Image.open('p14/' + n)); prev.alpha_composite(bg.resize((680, 170)), (10 + (i % 2) * 700, 140 + (i // 2) * 190))
nv = Image.open('p14/nevoa.png').resize((680, 170)); bgn = Image.new('RGBA', (680, 170), (30, 40, 80, 255)); bgn.alpha_composite(nv)
prev.alpha_composite(bgn, (710, 330))
rl = Image.open('p14/raio_luz.png').resize((128, 230)); bgr = Image.new('RGBA', (128, 230), (30, 40, 80, 255)); bgr.alpha_composite(rl)
prev.alpha_composite(bgr, (10, 520))
prev.convert('RGB').save('p14_previa.png')
print('ok')
