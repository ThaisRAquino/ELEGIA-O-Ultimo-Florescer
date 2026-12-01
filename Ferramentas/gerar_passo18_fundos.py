# ELEGIA - prepara os fundos pintados (passo 16) para o jogo:
# 1) emenda as bordas esquerda/direita para repetir sem corte;
# 2) preenche abaixo da linha do chão com a cor da base, para não aparecer o fim do desenho ao descer.
import numpy as np, json
from PIL import Image
CHAO = 660
cores = {}
for n in ['bosque', 'cavernas', 'ruinas']:
    for i in range(1, 5):
        im = np.array(Image.open(f'p16/{n}_camada{i}.png')).astype(np.float32)
        H, W, _ = im.shape
        # emenda: mistura 96 px de cada lado com o lado oposto
        dif = np.abs(im[:, 0] - im[:, -1]).mean()
        B = 32 if dif > 3 else 0
        esq = im[:, :B].copy(); dir_ = im[:, W - B:].copy()
        for k in range(B):
            t = (k + 0.5) / B  # 0 na borda
            m = 0.5 * (1 - t)
            im[:, k] = esq[:, k] * (1 - m) + dir_[:, k] * m
            im[:, W - 1 - k] = dir_[:, B - 1 - k] * (1 - m) + esq[:, B - 1 - k] * m
        # cor da base: média dos pixels opacos logo acima do chão
        faixa = im[CHAO - 30:CHAO]
        opac = faixa[..., 3] > 200
        if opac.sum() > 50:
            cor = faixa[opac][:, :3].mean(0)
            # da linha do chão para baixo: a cor de cada coluna vai virando a cor da base
            col = im[CHAO - 4:CHAO].mean(0)  # (W,4)
            for y in range(CHAO, H):
                t = min(1.0, (y - CHAO) / 40.0)
                linha = col * (1 - t) + np.concatenate([cor, [255.0]])[None, :] * t
                linha[:, 3] = np.maximum(linha[:, 3], 255 * min(1, (y - CHAO) / 6 + 0.0)) if col[:, 3].mean() > 150 else linha[:, 3]
                im[y] = linha
            cores[f'{n}{i}'] = [round(float(c) / 255, 3) for c in cor]
        Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).save(f'p18/{n}_camada{i}.png')
    Image.open(f'p16/ceu_{n}.png').save(f'p18/ceu_{n}.png')
Image.new('RGBA', (8, 8), (255, 255, 255, 255)).save('p18/base.png')
print(json.dumps(cores, indent=0))
