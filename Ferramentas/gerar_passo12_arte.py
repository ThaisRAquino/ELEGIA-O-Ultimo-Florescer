# ELEGIA - arte do Capítulo III, A Cidade das Raízes (gerada por código)
from PIL import Image, ImageDraw, ImageFilter
import math, random, os, colorsys
os.makedirs('p12', exist_ok=True)
S = 4
AMBAR = (255, 196, 120); ECO = (178, 160, 255); COR = (226, 70, 110)

def glow_under(im, col, blur, amount):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur))
    out = Image.new('RGBA', im.size, (0, 0, 0, 0))
    out.alpha_composite(Image.merge('RGBA', [Image.new('L', im.size, v) for v in col] + [a.point(lambda v: min(255, int(v * amount)))]))
    out.alpha_composite(im); return out

def down(im, n): return im.resize((n if isinstance(n, tuple) else (n, n)), Image.LANCZOS)

def recolor(src, dst, hue, sat, val, moss_hue, moss_sat=0.6):
    im = Image.open(src).convert('RGBA'); px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
            if 0.22 < h < 0.48 and s > 0.25: h2, s2, v2 = moss_hue, min(1, s * moss_sat), min(1, v * 1.1)
            else: h2, s2, v2 = hue, min(1, s * sat + 0.18), min(1, v * val + 0.05)
            r, g, b = colorsys.hsv_to_rgb(h2, s2, v2)
            px[x, y] = (int(r * 255), int(g * 255), int(b * 255), a)
    im.save(dst)

# pedra de arenito das ruínas, com musgo dourado
recolor('cen/terra.png', 'p12/rui_terra.png', 0.07, 0.9, 1.15, 0.17)
recolor('cen/plataforma.png', 'p12/rui_plataforma.png', 0.07, 0.9, 1.2, 0.17)
recolor('p9/rocha.png', 'p12/rui_rocha.png', 0.06, 0.8, 1.05, 0.17)

# ---------- plataforma de eco (128x40, tileável) ----------
def plataforma_eco():
    W, H = 128, 40
    im = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([0, 6 * S, W * S, 30 * S], radius=5 * S, fill=(150, 130, 255, 150))
    d.rounded_rectangle([0, 6 * S, W * S, 12 * S], radius=3 * S, fill=(225, 215, 255, 220))
    for x in range(8, W, 24):
        d.line([(x * S, 14 * S), ((x + 10) * S, 26 * S)], fill=(235, 228, 255, 170), width=S)
        d.ellipse([(x + 12) * S, 17 * S, (x + 15) * S, 20 * S], fill=(255, 255, 255, 200))
    im = down(im, (W, H)); glow_under(im, ECO, 4, 0.7).save('p12/plataforma_eco.png')
plataforma_eco()

# ---------- coluna partida (64x256, pivô embaixo) ----------
def coluna(nome, altura, quebra):
    W, H = 64, 256
    im = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    pedra = (150, 116, 84); sombra = (104, 78, 60); luz = (196, 160, 116)
    top = H - altura
    d.rectangle([6 * S, (H - 14) * S, 58 * S, H * S], fill=sombra)
    d.rectangle([10 * S, (H - 20) * S, 54 * S, (H - 12) * S], fill=pedra)
    pts = [(14, H - 20), (14, top + 10), (24, top + 2 + quebra), (34, top + 8), (42, top), (50, top + 6), (50, H - 20)]
    d.polygon([(x * S, y * S) for x, y in pts], fill=pedra)
    d.polygon([(38 * S, (H - 20) * S), (38 * S, (top + 4) * S), (42 * S, top * S), (50 * S, (top + 6) * S), (50 * S, (H - 20) * S)], fill=sombra)
    for x in (20, 27, 34):
        d.line([(x * S, (top + 14) * S), (x * S, (H - 24) * S)], fill=luz, width=int(1.5 * S))
    # raiz enrolada na coluna
    for k in range(int(altura / 60)):
        y = H - 40 - k * 60
        d.arc([10 * S, (y - 12) * S, 54 * S, (y + 8) * S], 200, 340, fill=(84, 116, 70), width=3 * S)
    im = down(im, (W, H)); glow_under(im, (255, 190, 110), 3, 0.2).save('p12/' + nome)
coluna('coluna_0.png', 220, 6); coluna('coluna_1.png', 140, -4)

# ---------- Veyra (128x192, pivô embaixo) ----------
def veyra():
    W, H = 128, 192
    im = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    G = H - 6; cx = 60
    manto = (92, 62, 58); manto2 = (126, 86, 72); raiz = (78, 116, 70)
    # cajado com lanterna
    d.line([((cx + 26) * S, (G) * S), ((cx + 30) * S, (G - 138) * S)], fill=(90, 66, 48), width=4 * S)
    d.ellipse([(cx + 22) * S, (G - 160) * S, (cx + 40) * S, (G - 136) * S], fill=(255, 210, 130))
    d.ellipse([(cx + 26) * S, (G - 154) * S, (cx + 36) * S, (G - 142) * S], fill=(255, 245, 214))
    d.arc([(cx + 20) * S, (G - 164) * S, (cx + 42) * S, (G - 132) * S], 0, 360, fill=(120, 90, 60), width=2 * S)
    # manto longo
    d.polygon([((cx - 30) * S, G * S), ((cx - 16) * S, (G - 104) * S), (cx * S, (G - 120) * S), ((cx + 16) * S, (G - 104) * S), ((cx + 28) * S, G * S)], fill=manto)
    d.polygon([(cx * S, (G - 120) * S), ((cx + 16) * S, (G - 104) * S), ((cx + 28) * S, G * S), ((cx + 4) * S, G * S)], fill=manto2)
    for k in range(5):
        y = G - 18 - k * 20
        d.line([((cx - 24 + k * 2) * S, y * S), ((cx + 22 - k * 2) * S, (y - 8) * S)], fill=raiz, width=2 * S)
    # braço segurando o cajado
    d.line([((cx + 8) * S, (G - 92) * S), ((cx + 28) * S, (G - 96) * S)], fill=manto2, width=7 * S)
    # capuz e rosto
    d.ellipse([(cx - 20) * S, (G - 150) * S, (cx + 20) * S, (G - 108) * S], fill=manto)
    d.ellipse([(cx - 13) * S, (G - 140) * S, (cx + 13) * S, (G - 112) * S], fill=(40, 28, 30))
    d.ellipse([(cx - 7) * S, (G - 130) * S, (cx - 2) * S, (G - 125) * S], fill=(255, 214, 140))
    d.ellipse([(cx + 3) * S, (G - 130) * S, (cx + 8) * S, (G - 125) * S], fill=(255, 214, 140))
    # folhas no capuz
    for (ox, oy, a) in ((-16, -146, -30), (14, -148, 30), (0, -154, 0)):
        x, y = cx + ox, G + oy
        r = math.radians(a)
        d.polygon([(x * S, y * S), ((x + 10 * math.sin(r) - 4) * S, (y - 12) * S), ((x + 10 * math.sin(r) + 4) * S, (y - 12) * S)], fill=(110, 170, 96))
    im = down(im, (W, H)); glow_under(im, AMBAR, 6, 0.35).save('p12/veyra.png')
veyra()

# ---------- O Eco Errante (chefe, 272x272, pivô no centro) ----------
def errante(nome, bob=0, bracos=0.0, olho=1.0, brilho=0.5, esticar=0.0, cair=0.0, cor=COR):
    N = 272; im = Image.new('RGBA', (N * S, N * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)   # 272: margem para a coroa e o brilho
    cx, cy = 136, 136 + bob + cair * 18
    h = 1 + esticar
    corpo = (46, 30, 62); corpo2 = (66, 42, 86); raiz = (100, 50, 84)
    # trapos flutuando embaixo
    for k in range(7):
        x = cx - 36 + k * 12
        comp = 40 + (k % 3) * 12 - cair * 10
        d.polygon([((x - 7) * S, (cy + 20) * S), ((x + 7) * S, (cy + 20) * S), ((x + 3 + (k % 2) * 4) * S, (cy + 20 + comp * h) * S)], fill=corpo)
    # braços de raiz
    for sgn in (-1, 1):
        ang = math.radians(-20 - bracos * 70) if sgn > 0 else math.radians(200 + bracos * 70)
        ombro = (cx + sgn * 26, cy - 28)
        cot = (ombro[0] + math.cos(ang) * 30, ombro[1] + math.sin(ang) * 30 + (1 - bracos) * 26 + cair * 12)
        mao = (cot[0] + sgn * 10, cot[1] + (12 if bracos < 0.5 else -18))
        d.line([(ombro[0] * S, ombro[1] * S), (cot[0] * S, cot[1] * S), (mao[0] * S, mao[1] * S)], fill=raiz, width=7 * S)
        for f in (-1, 0, 1):
            d.line([(mao[0] * S, mao[1] * S), ((mao[0] + sgn * 8 + f * 4) * S, (mao[1] + 9 * (1 if bracos < 0.5 else -1) + f * 3) * S)], fill=raiz, width=3 * S)
    # tronco/manto
    d.polygon([((cx - 34) * S, (cy + 26) * S), ((cx - 22) * S, (cy - 44 * h) * S), ((cx + 22) * S, (cy - 44 * h) * S), ((cx + 34) * S, (cy + 26) * S)], fill=corpo)
    d.polygon([(cx * S, (cy - 44 * h) * S), ((cx + 22) * S, (cy - 44 * h) * S), ((cx + 34) * S, (cy + 26) * S), ((cx + 4) * S, (cy + 26) * S)], fill=corpo2)
    for (x0, y0, x1, y1) in ((-18, -20, -8, 4), (-8, 4, -14, 20), (10, -30, 16, -6), (16, -6, 10, 14)):
        d.line([((cx + x0) * S, (cy + y0) * S), ((cx + x1) * S, (cy + y1) * S)], fill=cor, width=2 * S)
    # coroa de galhos
    top = cy - 44 * h - 30
    for (ox, ln, lean) in ((-22, 34, -14), (-10, 46, -5), (0, 54, 0), (10, 46, 6), (22, 34, 14)):
        d.line([((cx + ox * 0.6) * S, (top + 26) * S), ((cx + ox + lean) * S, (top + 26 - ln) * S)], fill=raiz, width=4 * S)
    # máscara
    d.ellipse([(cx - 22) * S, (top - 4) * S, (cx + 22) * S, (top + 40) * S], fill=(214, 196, 170))
    d.ellipse([(cx - 22) * S, (top - 4) * S, (cx + 22) * S, (top + 40) * S], outline=(120, 96, 80), width=2 * S)
    d.line([(cx * S, (top - 2) * S), ((cx - 4) * S, (top + 16) * S), ((cx + 2) * S, (top + 30) * S)], fill=(120, 96, 80), width=S)
    r = 5 * olho
    for ox in (-9, 9):
        d.ellipse([(cx + ox - r - 2) * S, (top + 14 - r - 2) * S, (cx + ox + r + 2) * S, (top + 14 + r + 2) * S], fill=(20, 10, 24))
        d.ellipse([(cx + ox - r) * S, (top + 14 - r) * S, (cx + ox + r) * S, (top + 14 + r) * S], fill=cor)
    im = down(im, N); glow_under(im, cor, 10, brilho).save('p12/' + nome)
for i in range(4): errante('errante_idle_%d.png' % i, bob=(0, -3, -4, -2)[i], bracos=0.1)
errante('errante_tele_0.png', bracos=0.8, olho=1.3, brilho=0.9)
errante('errante_tele_1.png', bracos=1.0, olho=1.6, brilho=1.2, bob=-3, cor=(255, 110, 140))
errante('errante_dive_0.png', bracos=0.5, olho=1.4, brilho=1.0, esticar=0.25)
errante('errante_stun_0.png', bracos=0.0, olho=0.6, brilho=0.2, cair=1.0, cor=(150, 70, 100))
errante('errante_stun_1.png', bracos=0.0, olho=0.5, brilho=0.15, cair=1.1, bob=2, cor=(150, 70, 100))

# ---------- orbe corrompido (64) ----------
def orbe():
    N = 64; im = Image.new('RGBA', (N * S, N * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([18 * S, 18 * S, 46 * S, 46 * S], fill=(200, 60, 110))
    d.ellipse([24 * S, 22 * S, 40 * S, 38 * S], fill=(255, 170, 200))
    d.ellipse([28 * S, 25 * S, 34 * S, 31 * S], fill=(255, 245, 250))
    im = down(im, N); glow_under(im, COR, 6, 1.0).save('p12/orbe.png')
orbe()

# ---------- olho dos ecos: ícone da habilidade (128) ----------
def olho_eco():
    N = 128; im = Image.new('RGBA', (N * S, N * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.polygon([(14 * S, 64 * S), (64 * S, 30 * S), (114 * S, 64 * S), (64 * S, 98 * S)], fill=(150, 130, 255))
    d.ellipse([40 * S, 40 * S, 88 * S, 88 * S], fill=(230, 224, 255))
    d.ellipse([52 * S, 52 * S, 76 * S, 76 * S], fill=(90, 70, 200))
    d.ellipse([58 * S, 56 * S, 66 * S, 64 * S], fill=(255, 255, 255))
    im = down(im, N); glow_under(im, ECO, 8, 0.8).save('p12/olho_eco.png')
olho_eco()

# ---------- fundos: ruínas ao entardecer (1024x640, tileáveis) ----------
def ceu():
    W, H = 64, 512
    im = Image.new('RGBA', (W, H))
    for y in range(H):
        t = y / H
        c1 = (40, 28, 70); c2 = (150, 80, 90); c3 = (236, 150, 96)
        c = tuple(int(c1[i] + (c2[i] - c1[i]) * min(1, t / 0.6)) if t < 0.6 else int(c2[i] + (c3[i] - c2[i]) * (t - 0.6) / 0.4) for i in range(3))
        for x in range(W): im.putpixel((x, y), c + (255,))
    im.save('p12/ceu_ruinas.png')
ceu()

def ruinas(nome, W, H, seed, cor, n, alt, raizes, glow):
    random.seed(seed)
    k = S / 2
    im = Image.new('RGBA', (int(W * k), int(H * k)), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    def rect(x0, y0, x1, y1):
        for off in (-W, 0, W): d.rectangle([(x0 + off) * k, y0 * k, (x1 + off) * k, y1 * k], fill=cor)
    def poly(pts):
        for off in (-W, 0, W): d.polygon([((x + off) * k, y * k) for x, y in pts], fill=cor)
    rect(0, H - 40, W, H)
    for i in range(n):
        x = (i + random.random() * 0.5) * W / n; w = random.uniform(50, 120); h = random.uniform(alt[0], alt[1])
        tipo = random.choice(['torre', 'arco', 'coluna', 'torre'])
        if tipo == 'torre':
            rect(x, H - h, x + w, H)
            for j in range(4): rect(x + j * w / 4, H - h - 14, x + j * w / 4 + w / 8, H - h)
            # quebrada no topo
            poly([(x + w * 0.5, H - h - 14), (x + w, H - h - 40), (x + w, H - h - 14)])
        elif tipo == 'arco':
            rect(x, H - h, x + 24, H); rect(x + w + 30, H - h, x + w + 54, H)
            for a in range(0, 181, 6):
                r = math.radians(a); cxa = x + 12 + (w + 30) / 2
                rect(cxa - math.cos(r) * (w + 30) / 2 - 12, H - h - math.sin(r) * 40 - 12, cxa - math.cos(r) * (w + 30) / 2 + 12, H - h - math.sin(r) * 40 + 12)
        else:
            rect(x, H - h * 0.7, x + 22, H)
    base = Image.new('RGBA', im.size, (0, 0, 0, 0)); base.alpha_composite(im)
    if raizes:
        d2 = ImageDraw.Draw(base)
        for i in range(raizes):
            x = random.uniform(0, W); amp = random.uniform(25, 60); fase = random.uniform(0, 6.28)
            larg = random.uniform(16, 30)
            for t in range(0, H + 4, 3):
                px = x + math.sin(t / 140 + fase) * amp
                r = larg * (0.6 + 0.4 * t / H) / 2
                for off in (-W, 0, W):
                    d2.ellipse([(px + off - r) * k, (t - r) * k, (px + off + r) * k, (t + r) * k], fill=cor)
    base = down(base, (W, H))
    if glow:
        janelas = Image.new('RGBA', (W, H), (0, 0, 0, 0)); dj = ImageDraw.Draw(janelas)
        for i in range(glow):
            x = random.uniform(0, W); y = random.uniform(H * 0.45, H - 60)
            if base.getpixel((int(x) % W, int(y)))[3] > 200:
                dj.rectangle([x, y, x + 4, y + 7], fill=(255, 196, 120, 255))
        larg = Image.new('RGBA', (W * 3, H), (0, 0, 0, 0))
        for j in range(3): larg.alpha_composite(janelas, (j * W, 0))
        janelas = glow_under(larg, AMBAR, 4, 0.8).crop((W, 0, 2 * W, H))
        base.alpha_composite(janelas)
    base.save('p12/' + nome)
ruinas('rui_fundo_longe.png', 1024, 640, 3, (88, 52, 78, 255), 7, (200, 420), 3, 20)
ruinas('rui_fundo_perto.png', 1024, 640, 17, (44, 26, 44, 255), 5, (120, 300), 2, 0)

# ---------- prévia ----------
prev = Image.new('RGBA', (1400, 900), (20, 14, 28, 255))
ceu_im = Image.open('p12/ceu_ruinas.png').resize((1400, 437))
prev.alpha_composite(ceu_im, (0, 460))
for nm in ('rui_fundo_longe.png', 'rui_fundo_perto.png'):
    im = Image.open('p12/' + nm).resize((700, 437)); prev.alpha_composite(im, (0, 460)); prev.alpha_composite(im, (700, 460))
nomes = ['rui_terra.png', 'rui_plataforma.png', 'rui_rocha.png', 'plataforma_eco.png', 'coluna_0.png', 'coluna_1.png', 'veyra.png', 'errante_idle_0.png',
         'errante_tele_1.png', 'errante_dive_0.png', 'errante_stun_0.png', 'orbe.png', 'olho_eco.png']
x = 10; y = 10
for n in nomes:
    im = Image.open('p12/' + n).convert('RGBA'); im = im.resize((max(1, im.width * 170 // max(im.size)), max(1, im.height * 170 // max(im.size))))
    if x + im.width > 1390: x = 10; y += 190
    prev.alpha_composite(im, (x, y)); x += im.width + 14
prev.convert('RGB').save('p12_previa.png')
print('ok')
