# ELEGIA - cenários pintados em camadas (inspirados na atmosfera de Ori e Hollow Knight, arte original)
# Cada capítulo tem 4 camadas de fundo, da mais distante (clara, desfocada, enevoada) à mais próxima (escura, nítida).
import numpy as np, math, random, os
from PIL import Image, ImageDraw, ImageFilter, ImageChops
os.makedirs('p16', exist_ok=True)
W, H = 1536, 768
CHAO = int(H * 0.86)      # linha do chão no desenho

SS = 3   # desenha em resolução 3x maior e reduz no fim: bordas suaves, sem serrilhado

class _Desenho:
    """ImageDraw que trabalha em coordenadas normais mas desenha na máscara ampliada."""
    def __init__(s, m): s.d = ImageDraw.Draw(m)
    def _p(s, xy):
        if len(xy) == 4 and not isinstance(xy[0], (tuple, list)): return [v * SS for v in xy]
        return [(p[0] * SS, p[1] * SS) for p in xy]
    def polygon(s, xy, **k): s.d.polygon(s._p(xy), **k)
    def ellipse(s, xy, **k): s.d.ellipse(s._p(xy), **k)
    def rectangle(s, xy, **k): s.d.rectangle(s._p(xy), **k)
    def arc(s, xy, a0, a1, fill=255, width=1): s.d.arc(s._p(xy), a0, a1, fill=fill, width=max(1, int(round(width * SS))))
    def line(s, xy, fill=255, width=1, **k):
        pts = s._p(xy); w = max(1, int(round(width * SS)))
        s.d.line(pts, fill=fill, width=w)
        r = w / 2.0
        for (x, y) in pts: s.d.ellipse([x - r, y - r, x + r, y + r], fill=fill)   # juntas redondas: sem frestas entre os pedaços

def nova(): m = Image.new('L', (W * 3 * SS, H * SS), 0); return m, _Desenho(m)
def recorta(m): return m.crop((W * SS, 0, 2 * W * SS, H * SS)).resize((W, H), Image.LANCZOS)   # fica com o meio: emenda perfeita

def tronco(d, x, base, topo, larg, curva, raizes=True, galhos=0, R=random):
    pts_e, pts_d = [], []
    for k in range(41):
        t = k / 40; y = base - (base - topo) * t
        w = larg * (1 + 1.6 * (1 - t) ** 6) * (1 - 0.35 * t)
        off = math.sin(t * 3 + curva) * larg * 0.6
        pts_e.append((x - w / 2 + off, y)); pts_d.append((x + w / 2 + off, y))
    for dx in (0, W, 2 * W):
        d.polygon([(a + dx, b) for a, b in pts_e + pts_d[::-1]], fill=255)
        if raizes:
            for s in (-1, 1):
                for j in range(2):
                    rx = x + dx + s * larg * (0.6 + j * 0.5)
                    d.polygon([(x + dx + s * larg * 0.2, base - larg * 1.2), (rx + s * larg * (1.2 + j), base + 6), (rx - s * larg * 0.2, base + 6)], fill=255)
    for g in range(galhos):
        t = R.uniform(0.35, 0.8); y = base - (base - topo) * t; s = R.choice((-1, 1))
        # o galho nasce de dentro do tronco, acompanhando a curva dele
        off = math.sin(t * 3 + curva) * larg * 0.6
        x0 = x + off                                                    # começa no meio do tronco (bem preso a ele)
        larg_g = larg * 0.42
        for dx in (0, W, 2 * W):                                        # base arredondada, escondida dentro do tronco
            d.ellipse([x0 - larg_g * 0.6 + dx, y - larg_g * 0.6, x0 + larg_g * 0.6 + dx, y + larg_g * 0.6], fill=255)
        galho(d, x0, y, s, R.uniform(larg * 2.2, larg * 4.0), larg_g, R, 2)

def galho(d, x, y, s, comp, larg, R, nivel):
    ang = math.radians(R.uniform(20, 50)); curva = R.uniform(-0.8, 0.8)
    pts = []
    for k in range(13):
        t = k / 12
        a = ang + curva * t
        pts.append((x + s * math.cos(a) * comp * t, y - math.sin(a) * comp * t))
    for i in range(12):
        w = max(1.5, larg * (1 - i / 12))
        for dx in (0, W, 2 * W):
            d.line([(pts[i][0] + dx, pts[i][1]), (pts[i + 1][0] + dx, pts[i + 1][1])], fill=255, width=int(w))
    if nivel > 0:
        for k in (5, 9):
            # o galho filho nasce com a espessura do pai naquele ponto: a junção não fica fina demais
            galho(d, pts[k][0], pts[k][1], s * R.choice((1, 1, -1)), comp * 0.45, max(larg * 0.55, larg * (1 - k / 12) * 0.9), R, nivel - 1)

def raiz_curva(d, x, base, s, comp, larg, R):
    pts = []
    for k in range(17):
        t = k / 16
        pts.append((x + s * comp * t, base - larg * 2.2 * (1 - t) ** 2 + math.sin(t * 5) * 4))
    for i in range(16):
        w = max(2, larg * (1 - i / 16))
        for dx in (0, W, 2 * W):
            d.line([(pts[i][0] + dx, pts[i][1]), (pts[i + 1][0] + dx, pts[i + 1][1])], fill=255, width=int(w))

def copa(d, cx, cy, rx, ry, n, R):
    for i in range(n):
        a = R.uniform(0, 6.28); r = R.uniform(0, 1) ** 0.6
        x = cx + math.cos(a) * rx * r; y = cy + math.sin(a) * ry * r; s = R.uniform(0.35, 0.7) * min(rx, ry)
        for dx in (0, W, 2 * W): d.ellipse([x - s + dx, y - s * 0.8, x + s + dx, y + s * 0.8], fill=255)

def cipos(d, x0, x1, y0, n, comp, R):
    for i in range(n):
        x = R.uniform(x0, x1); ln = R.uniform(comp * 0.4, comp)
        pts = [(x + math.sin(t / 18 + i) * 6, y0 + t) for t in range(0, int(ln), 6)]
        for dx in (0, W, 2 * W): d.line([(a + dx, b) for a, b in pts], fill=255, width=R.randint(2, 4))

def pinta(mask, topo, base, borda=None, forca_borda=0.0, desfoque=0, nevoa=None, nevoa_forca=0.0):
    """Preenche a silhueta com degradê vertical, borda iluminada por cima e névoa clara embaixo."""
    m = np.array(mask, dtype=np.float32) / 255
    y = np.linspace(0, 1, H)[:, None]
    cor = np.array(topo, np.float32)[None, None] * (1 - y[..., None]) + np.array(base, np.float32)[None, None] * y[..., None]
    cor = np.broadcast_to(cor, (H, W, 3)).copy()
    if borda is not None and forca_borda > 0:
        m_img = Image.fromarray((m * 255).astype('uint8'))
        aresta = ImageChops.subtract(m_img, ImageChops.offset(m_img, 3, 5)).filter(ImageFilter.GaussianBlur(2.5))
        e = np.array(aresta, np.float32)[..., None] / 255 * forca_borda
        cor = cor * (1 - e) + np.array(borda, np.float32) * e
    if nevoa is not None:
        f = np.clip((y - 0.55) / 0.35, 0, 1)[..., None] * nevoa_forca
        cor = cor * (1 - f) + np.array(nevoa, np.float32) * f
    m = m * np.clip(y * H / 40.0, 0, 1)   # some suave na borda de cima
    rgba = np.dstack([np.clip(cor, 0, 255), m * 255]).astype('uint8')
    img = Image.fromarray(rgba, 'RGBA')
    if desfoque: img = desfoca(img, desfoque)
    return img

def desfoca(img, r):
    # desfoque sem escurecer as bordas (pré-multiplica pelo alfa)
    a = np.array(img, np.float32) / 255
    pm = a.copy(); pm[..., :3] *= a[..., 3:4]
    lado = np.concatenate([pm, pm, pm], axis=1)
    bl = np.array(Image.fromarray((lado * 255).astype('uint8'), 'RGBA').filter(ImageFilter.GaussianBlur(r)), np.float32)[:, W:2 * W] / 255
    out = bl.copy(); al = np.maximum(bl[..., 3:4], 1e-4); out[..., :3] = bl[..., :3] / al
    return Image.fromarray((np.clip(out, 0, 1) * 255).astype('uint8'), 'RGBA')

def brilhos(img, pontos, cor, raio, R, mascara=None):
    """Pontos de luz (flores, cristais, janelas) com halo."""
    camada = Image.new('RGBA', (W * 3, H), (0, 0, 0, 0)); d = ImageDraw.Draw(camada)
    for (x, y) in pontos:
        if mascara is not None and mascara.getpixel((int(x) % W, int(y))) < 128: continue
        s = R.uniform(raio * 0.5, raio)
        for dx in (0, W, 2 * W): d.ellipse([x - s + dx, y - s, x + s + dx, y + s], fill=cor + (255,))
    halo = camada.filter(ImageFilter.GaussianBlur(raio * 3))
    halo = halo.crop((W, 0, 2 * W, H)); nucleo = camada.crop((W, 0, 2 * W, H))
    out = img.copy(); out.alpha_composite(halo); out.alpha_composite(halo); out.alpha_composite(nucleo)
    return out

def salva(img, nome): img.save('p16/' + nome)

# ======================= BOSQUE =======================
def bosque():
    R = random.Random(1); camadas = []
    # 1. distante: troncos finos e altos, copa contínua, muito enevoado
    m, d = nova()
    for i in range(14): x = W + i * W / 14 + R.uniform(-30, 30); tronco(d, x, CHAO, 40, R.uniform(18, 30), R.uniform(0, 6), False, 0, R)
    copa(d, W * 1.5, 70, W * 0.75, 110, 120, R)
    l1 = pinta(recorta(m), (70, 92, 160), (58, 84, 150), (160, 190, 255), 0.6, 7, (120, 150, 220), 0.55)
    # 2. médio-distante: troncos com galhos e cipós
    m, d = nova()
    for i in range(8): x = W + i * W / 8 + R.uniform(-60, 60); tronco(d, x, CHAO + 4, 0, R.uniform(34, 52), R.uniform(0, 6), True, 3, R)
    copa(d, W * 1.5, 30, W * 0.8, 90, 90, R)
    cipos(d, W, 2 * W, 60, 40, 300, R)
    mm = recorta(m)
    l2 = pinta(mm, (44, 62, 122), (36, 56, 110), (130, 180, 255), 0.85, 3, (90, 130, 200), 0.45)
    l2 = brilhos(l2, [(R.uniform(W, 2 * W), R.uniform(CHAO - 30, CHAO)) for _ in range(30)], (140, 220, 255), 3, R)
    # 3. médio: troncos grandes com raízes, flores luminosas na base
    m, d = nova()
    for i in range(4):
        x = W + i * W / 4 + R.uniform(-80, 80); tronco(d, x, CHAO + 8, -40, R.uniform(55, 80), R.uniform(0, 6), True, 4, R)
        for s_ in (-1, 1): raiz_curva(d, x, CHAO + 10, s_, R.uniform(140, 240), 20, R)
    cipos(d, W, 2 * W, 0, 30, 380, R)
    mm = recorta(m)
    l3 = pinta(mm, (26, 36, 78), (20, 30, 66), (110, 210, 230), 1.0, 1)
    l3 = brilhos(l3, [(R.uniform(W, 2 * W), R.uniform(CHAO - 20, CHAO + 4)) for _ in range(46)], (160, 255, 200), 5, R)
    l3 = brilhos(l3, [(R.uniform(W, 2 * W), R.uniform(80, CHAO - 80)) for _ in range(40)], (150, 170, 255), 2.2, R, mm)
    # 4. próximo: raízes arqueadas e samambaias escuras nas laterais
    m, d = nova()
    for i in range(2):
        x = W + i * W / 2 + R.uniform(-60, 60); tronco(d, x, CHAO + 10, -60, R.uniform(70, 95), R.uniform(0, 6), True, 2, R)
        for s_ in (-1, 1): raiz_curva(d, x, CHAO + 12, s_, R.uniform(200, 320), 26, R)
    cipos(d, W, 2 * W, 0, 18, 260, R)
    l4 = pinta(recorta(m), (12, 16, 36), (10, 14, 30), (90, 160, 210), 0.7, 0)
    return [l1, l2, l3, l4], ((14, 18, 44), (40, 60, 120), (90, 120, 190))

# ======================= CAVERNAS =======================
def cristais_em(d, x, base, n, alt, R):
    for k in range(n):
        h = R.uniform(alt * 0.4, alt); w = h * R.uniform(0.16, 0.26); lean = R.uniform(-0.3, 0.3) * h; px = x + R.uniform(-alt * 0.5, alt * 0.5)
        for dx in (0, W, 2 * W): d.polygon([(px - w + dx, base), (px + lean + dx, base - h), (px + w + dx, base)], fill=255)

def cavernas():
    R = random.Random(2)
    def estalactites(d, n, alt, R, de_cima=True):
        for i in range(n):
            x = W + i * W / n + R.uniform(-40, 40); h = R.uniform(alt * 0.4, alt); w = R.uniform(30, 90)
            for dx in (0, W, 2 * W):
                if de_cima: d.polygon([(x - w + dx, 0), (x + dx + R.uniform(-10, 10), h), (x + w + dx, 0)], fill=255)
                else: d.polygon([(x - w + dx, CHAO + 10), (x + dx, CHAO - h), (x + w + dx, CHAO + 10)], fill=255)
    m, d = nova()
    for dx in (0, W, 2 * W): d.rectangle([dx, 0, dx + W, 60], fill=255)
    estalactites(d, 16, 260, R); estalactites(d, 14, 300, R, False)
    l1 = pinta(recorta(m), (40, 88, 120), (36, 80, 112), (120, 220, 255), 0.6, 7, (80, 150, 180), 0.5)
    m, d = nova()
    estalactites(d, 10, 340, R)
    for i in range(7): cristais_em(d, W + i * W / 7 + R.uniform(-60, 60), CHAO + 6, 6, 260, R)
    mm = recorta(m)
    l2 = pinta(mm, (26, 66, 96), (22, 58, 86), (120, 230, 255), 0.9, 3, (60, 130, 160), 0.4)
    l2 = brilhos(l2, [(R.uniform(W, 2 * W), R.uniform(CHAO - 220, CHAO)) for _ in range(60)], (150, 240, 255), 2.5, R, mm)
    m, d = nova()
    for i in range(4):
        x = W + i * W / 4 + R.uniform(-80, 80); larg = R.uniform(50, 90)
        pe, pd = [], []
        for k in range(31):
            t = k / 30; y = H * t
            w = larg * (0.55 + 0.6 * abs(t - 0.45) ** 1.2 * 2) * (1 + 0.12 * math.sin(t * 17 + i))
            pe.append((x - w + math.sin(t * 6 + i) * 10, y)); pd.append((x + w + math.sin(t * 6 + i) * 10, y))
        for dx in (0, W, 2 * W): d.polygon([(a + dx, b) for a, b in pe + pd[::-1]], fill=255)
    for i in range(5): cristais_em(d, W + i * W / 5 + R.uniform(-60, 60), CHAO + 8, 4, 200, R)
    mm = recorta(m)
    l3 = pinta(mm, (14, 36, 58), (12, 30, 50), (100, 220, 240), 1.0, 1)
    l3 = brilhos(l3, [(R.uniform(W, 2 * W), R.uniform(CHAO - 160, CHAO)) for _ in range(50)], (160, 250, 255), 3, R, mm)
    m, d = nova()
    estalactites(d, 6, 220, R)
    for dx in (0, W, 2 * W): d.rectangle([dx, 0, dx + W, 26], fill=255)
    l4 = pinta(recorta(m), (6, 14, 24), (6, 14, 24), (80, 180, 210), 0.6, 0)
    return [l1, l2, l3, l4], ((6, 14, 24), (16, 40, 60), (40, 90, 110))

# ======================= RUÍNAS =======================
def ruinas():
    R = random.Random(3)
    def torres(d, n, hmin, hmax, wmin, wmax, R, janelas=None):
        for i in range(n):
            x = W + i * W / n + R.uniform(-40, 40); h = R.uniform(hmin, hmax); w = R.uniform(wmin, wmax)
            for dx in (0, W, 2 * W):
                d.rectangle([x - w / 2 + dx, CHAO - h, x + w / 2 + dx, CHAO + 10], fill=255)
                d.polygon([(x - w / 2 - 6 + dx, CHAO - h), (x + dx, CHAO - h - w * 1.3), (x + w / 2 + 6 + dx, CHAO - h)], fill=255)
                for j in range(3):   # ameias
                    d.rectangle([x - w / 2 + j * w / 3 + dx, CHAO - h - 8, x - w / 2 + j * w / 3 + w / 6 + dx, CHAO - h], fill=255)
            if janelas is not None:
                for j in range(R.randint(1, 4)): janelas.append((x + R.uniform(-w / 3, w / 3), CHAO - R.uniform(h * 0.2, h * 0.9)))
    def raiz_gigante(d, R):
        x = W + R.uniform(0, W); amp = R.uniform(40, 90); larg = R.uniform(30, 60); fase = R.uniform(0, 6)
        for t in range(0, H + 10, 4):
            px = x + math.sin(t / 150 + fase) * amp; r = larg * (0.5 + 0.5 * t / H)
            for dx in (-W, 0, W): d.ellipse([px - r + dx, t - r, px + r + dx, t + r], fill=255)
    m, d = nova(); jan = []
    torres(d, 9, 200, 520, 40, 90, R)
    l1 = pinta(recorta(m), (196, 128, 136), (170, 104, 120), (255, 210, 170), 0.6, 6, (240, 170, 140), 0.55)
    m, d = nova(); jan = []
    torres(d, 7, 160, 420, 60, 120, R, jan)
    for i in range(2): raiz_gigante(d, R)
    mm = recorta(m)
    l2 = pinta(mm, (140, 82, 110), (118, 66, 96), (255, 190, 140), 0.85, 3, (200, 120, 120), 0.4)
    l2 = brilhos(l2, [(x - W if x > 2 * W else x, y) for (x, y) in jan], (255, 200, 130), 3, R)
    m, d = nova()
    for i in range(3):
        x = W + i * W / 3 + R.uniform(-80, 80); r = R.uniform(150, 240)
        for dx in (0, W, 2 * W):
            # colunas com a mesma largura do arco, alinhadas a ele (antes ficavam deslocadas)
            d.rectangle([x - r + dx, CHAO - r * 1.1, x - r + 36 + dx, CHAO + 10], fill=255)
            d.rectangle([x + r - 36 + dx, CHAO - r * 1.1, x + r + dx, CHAO + 10], fill=255)
            d.arc([x - r + dx, CHAO - r * 1.6, x + r + dx, CHAO - r * 0.6], 180, 360, fill=255, width=36)
            # capitel: um bloco um pouco mais largo onde o arco encontra a coluna
            d.rectangle([x - r - 8 + dx, CHAO - r * 1.1 - 6, x - r + 44 + dx, CHAO - r * 1.1 + 14], fill=255)
            d.rectangle([x + r - 44 + dx, CHAO - r * 1.1 - 6, x + r + 8 + dx, CHAO - r * 1.1 + 14], fill=255)
    for i in range(2): raiz_gigante(d, R)
    l3 = pinta(recorta(m), (84, 42, 72), (70, 34, 62), (255, 170, 110), 1.0, 1)
    m, d = nova()
    for i in range(3):
        x = W + i * W / 3 + R.uniform(-100, 100); w = R.uniform(50, 80); h = R.uniform(300, 600)
        for dx in (0, W, 2 * W):
            d.rectangle([x - w / 2 + dx, CHAO - h, x + w / 2 + dx, CHAO + 10], fill=255)
            d.rectangle([x - w / 2 - 14 + dx, CHAO - 26, x + w / 2 + 14 + dx, CHAO + 10], fill=255)
            d.rectangle([x - w / 2 - 10 + dx, CHAO - h - 18, x + w / 2 + 10 + dx, CHAO - h], fill=255)
            d.polygon([(x - w / 2 - 10 + dx, CHAO - h - 18), (x - w / 4 + dx, CHAO - h - 50), (x + w / 5 + dx, CHAO - h - 30), (x + w / 2 + 10 + dx, CHAO - h - 18)], fill=255)
    raiz_gigante(d, R)
    l4 = pinta(recorta(m), (30, 14, 30), (26, 12, 26), (255, 150, 100), 0.7, 0)
    return [l1, l2, l3, l4], ((40, 26, 64), (150, 80, 96), (240, 150, 100))

def ceu_com_luz(nome, cores, luz, pos):
    A, B = 512, 512
    y = np.linspace(0, 1, B)[:, None, None]
    c0, c1, c2 = [np.array(c, np.float32) for c in cores]
    grad = np.where(y < 0.6, c0 * (1 - y / 0.6) + c1 * (y / 0.6), c1 * (1 - (y - 0.6) / 0.4) + c2 * ((y - 0.6) / 0.4))
    grad = np.broadcast_to(grad, (B, A, 3)).copy()
    yy, xx = np.mgrid[0:B, 0:A]
    dist = np.sqrt(((xx - pos[0] * A) / A) ** 2 + ((yy - pos[1] * B) / B * 1.2) ** 2)
    f = np.clip(1 - dist / 0.55, 0, 1) ** 2.2
    grad = grad * (1 - f[..., None] * 0.75) + np.array(luz, np.float32) * f[..., None] * 0.75
    Image.fromarray(np.clip(grad, 0, 255).astype('uint8')).save('p16/ceu_' + nome + '.png')
    return Image.open('p16/ceu_' + nome + '.png').convert('RGBA').resize((W, H), Image.LANCZOS)

LUZES = {'bosque': ((190, 220, 255), (0.62, 0.42)), 'cavernas': ((120, 230, 255), (0.5, 0.55)), 'ruinas': ((255, 210, 150), (0.7, 0.62))}

# ---------- salvar camadas e montar prévias ----------
nilo = Image.open('out/nilo_idle_0.png').convert('RGBA') if os.path.exists('out/nilo_idle_0.png') else None
for nome, func in (('bosque', bosque), ('cavernas', cavernas), ('ruinas', ruinas)):
    camadas, ceu = func()
    for i, c in enumerate(camadas): salva(c, '%s_camada%d.png' % (nome, i + 1))
    luz, pos = LUZES[nome]
    prev = ceu_com_luz(nome, ceu, luz, pos)
    for c in camadas: prev.alpha_composite(c)
    chao = Image.new('RGBA', (W, H - CHAO), {'bosque': (20, 26, 40, 255), 'cavernas': (14, 30, 42, 255), 'ruinas': (52, 36, 30, 255)}[nome])
    prev.alpha_composite(chao, (0, CHAO))
    if nilo:
        n = nilo.resize((int(nilo.width * 0.42), int(nilo.height * 0.42)), Image.LANCZOS)
        prev.alpha_composite(n, (300, CHAO - n.height + 4))
    prev.convert('RGB').resize((W // 2, H // 2), Image.LANCZOS).save('p16_previa_%s.png' % nome)
print('ok')
