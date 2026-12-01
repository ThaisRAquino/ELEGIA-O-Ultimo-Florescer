# ELEGIA - ponta da raiz escalável: o cipó afina e termina num broto, em vez de um corte reto
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
tile = Image.open('raiz.png').convert('RGBA')          # 64x64, repete na vertical
W, H = tile.width, 56
OX = (W - 40) / 2                                       # o broto foi desenhado para 40 px: centraliza
S = 4
# pega o pedaço de cima do cipó e afina para cima
base = tile.crop((0, 64 - 40, W, 64))                   # emenda com o topo do tile
a = np.array(base).astype(np.float32)
for y in range(40):
    t = y / 39.0                                         # 0 em cima, 1 embaixo
    meia = 4 + (W / 2 - 4) * (t ** 0.8)                  # metade da largura visível (embaixo, a largura toda)
    for x in range(W):
        dx = abs(x + 0.5 - W / 2)
        k = np.clip((meia - dx) / 2.0, 0, 1)
        a[y, x, 3] *= k * np.clip(t * 1.6, 0, 1) ** 0.5
ponta = Image.new('RGBA', (W, H), (0, 0, 0, 0))
ponta.alpha_composite(Image.fromarray(a.astype(np.uint8)), (0, H - 40))
# broto: duas folhinhas e um caule curvo saindo do topo
big = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0)); d = ImageDraw.Draw(big)
verde = (96, 186, 112, 255); claro = (150, 226, 150, 255); caule = (70, 150, 90, 255)
X = lambda v: (v + OX) * S
d.line([(X(20), 22 * S), (X(19), 14 * S), (X(22), 6 * S)], fill=caule, width=3 * S, joint='curve')
d.ellipse([X(22), 4 * S, X(31), 10 * S], fill=verde)
d.ellipse([X(9), 10 * S, X(18), 16 * S], fill=verde)
d.line([(X(23), 7 * S), (X(30), 7 * S)], fill=claro, width=S)
d.line([(X(10), 13 * S), (X(17), 13 * S)], fill=claro, width=S)
broto = big.resize((W, H), Image.LANCZOS)
broto_glow = broto.split()[3].filter(ImageFilter.GaussianBlur(2))
glow = Image.merge('RGBA', [Image.new('L', (W, H), v) for v in (150, 240, 160)] + [broto_glow.point(lambda v: int(v * 0.5))])
out = Image.new('RGBA', (W, H), (0, 0, 0, 0))
out.alpha_composite(glow); out.alpha_composite(ponta); out.alpha_composite(broto)
out.save('p19/raiz_ponta.png')
prev = Image.new('RGBA', (W * 4, (H + 64 * 2) * 4), (30, 34, 70, 255))
col = Image.new('RGBA', (W, H + 128), (0, 0, 0, 0)); col.alpha_composite(out, (0, 0)); col.alpha_composite(tile, (0, H)); col.alpha_composite(tile, (0, H + 64))
prev.alpha_composite(col.resize((W * 4, (H + 128) * 4), Image.NEAREST))
prev.save('p19_previa.png')
