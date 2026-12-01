# ELEGIA - espinhos mais ameaçadores: espinhos negros da Corrupção com pontas em brasa
# e cristais corrompidos (vermelho-magenta), 128x80 px (1 x 0,625 unidade a 128 px/unidade)
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
W, H = 128, 80
S = 4  # supersample

def espinhos(nome, corpo, borda, ponta, brilho, cristal=False, seed=1):
    rng = np.random.default_rng(seed)
    big = Image.new('RGBA', (W*S, H*S), (0,0,0,0))
    glow = Image.new('RGBA', (W*S, H*S), (0,0,0,0))
    d = ImageDraw.Draw(big); g = ImageDraw.Draw(glow)
    # brilho vermelho na base (calor da Corrupção)
    for i in range(18):
        a = int(110 * (1 - i/18))
        g.rectangle([0, (H - 10 - i)*S, W*S, H*S], fill=brilho[:3] + (a,))
    xs = [8, 24, 40, 56, 72, 88, 104, 120]
    alturas = [52, 66, 48, 72, 56, 68, 46, 62] if not cristal else [58, 70, 50, 74, 54, 66, 52, 64]
    for x, h in zip(xs, alturas):
        larg = rng.uniform(9, 12)
        top = H - h
        incl = rng.uniform(-3, 3)
        poly = [((x - larg) * S, H * S), ((x + larg) * S, H * S), ((x + incl) * S, top * S)]
        d.polygon(poly, fill=corpo)
        # luz numa face
        d.polygon([((x + incl) * S, top * S), ((x + larg*0.15) * S, H * S), ((x + larg) * S, H * S)], fill=borda)
        if cristal:
            d.line([((x + incl) * S, top * S), ((x + incl*0.3) * S, (H - 4) * S)], fill=(255, 210, 230, 200), width=S)
        # ponta em brasa
        L = 15 if not cristal else 12
        k = L / h
        tip = [((x + incl) * S, top * S),
               ((x + incl + (-larg - incl) * k) * S, (top + L) * S),
               ((x + incl + (larg - incl) * k) * S, (top + L) * S)]
        d.polygon(tip, fill=ponta)
        g.ellipse([(x + incl - 6) * S, (top - 5) * S, (x + incl + 6) * S, (top + 9) * S], fill=brilho[:3] + (170,))
    glow = glow.filter(ImageFilter.GaussianBlur(5 * S))
    out = Image.alpha_composite(glow, big)
    # contorno escuro para destacar do cenário
    a = np.array(out)
    al = a[..., 3]
    from scipy.ndimage import binary_dilation
    corpo_m = np.array(big)[..., 3] > 0
    cont = binary_dilation(corpo_m, iterations=2*S//2) & ~corpo_m
    a[cont] = [12, 4, 10, 255]
    out = Image.fromarray(a).resize((W, H), Image.LANCZOS)
    out.save('p17/' + nome)
    return out

a = espinhos('espinhos.png', (28, 14, 30, 255), (58, 30, 56, 255), (255, 70, 60, 255), (255, 40, 40, 255), seed=3)
b = espinhos('espinhos_cristal.png', (120, 24, 70, 255), (220, 70, 130, 255), (255, 120, 150, 255), (255, 40, 90, 255), cristal=True, seed=5)
prev = Image.new('RGBA', (560, 200), (36, 38, 58, 255))
prev.alpha_composite(a.resize((256, 160)), (10, 20)); prev.alpha_composite(b.resize((256, 160)), (290, 20))
prev.save('p17_previa.png')
