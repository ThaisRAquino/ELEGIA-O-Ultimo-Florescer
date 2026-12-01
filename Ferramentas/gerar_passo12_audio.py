# ELEGIA - áudio do Capítulo III: Visão dos Ecos, orbe do chefe, trilha da cidade e batalha final
from base import *

save('sfx/eco.wav', mix((0, sweep(300, 900, 0.5, 'sine') * env(0.5, a=0.08, curve=1.5)),
                        (0.05, 0.5 * sweep(450, 1350, 0.5, 'sine') * env(0.5, a=0.1, curve=1.8)),
                        (0.1, 0.4 * bell(1760, 1.0, 0.3)), (0.22, 0.3 * bell(2349, 1.0, 0.3))), 0.5)
save('sfx/eco_fim.wav', mix((0, sweep(900, 320, 0.35, 'sine') * env(0.35, a=0.02, curve=2.5)),
                            (0, 0.2 * bp(noise(0.3), 800, 3000) * env(0.3, curve=4))), 0.4)
save('sfx/orbe.wav', mix((0, sweep(700, 220, 0.25, 'tri') * env(0.25, curve=3)),
                         (0, 0.4 * lp(noise(0.2), 2000) * env(0.2, curve=6))), 0.5)
save('sfx/fala.wav', mix((0, 0.5 * bell(659.25, 0.6, 0.2)), (0.08, 0.4 * bell(987.77, 0.6, 0.2))), 0.4)

def cidade():
    L = 48.0; buf = np.zeros(int(L * SR))
    # mi menor, com sexta maior (dórico): melancólico, mas com calor
    acordes = [('E3', ['G3', 'B3', 'E4']), ('A2', ['A3', 'C4', 'E4']), ('C3', ['G3', 'C4', 'E4']), ('D3', ['F3', 'A3', 'D4']),
               ('E3', ['G3', 'B3', 'E4']), ('A2', ['A3', 'C4', 'E4']), ('G2', ['G3', 'B3', 'D4']), ('B3', ['F3', 'A3', 'D4'])]
    N.setdefault('B3', 246.94)
    for i, (baixo, notas) in enumerate(acordes):
        at = i * 6.0
        add_wrap(buf, at, 0.45 * pad(N[baixo], 7.5))
        for n in notas: add_wrap(buf, at, 0.17 * pad(N[n], 7.5))
    # tambor grave e lento, como passos em pedra
    bumbo = lp(sweep(110, 45, 0.5, 'sine') * env(0.5, curve=4), 600)
    for b in range(int(L / 1.5)):
        add_wrap(buf, b * 1.5, (0.55 if b % 2 == 0 else 0.3) * bumbo)
    # tema do Nilo em sinos, na voz da cidade
    mel = np.zeros_like(buf)
    for i, n in enumerate(TEMA):
        add_wrap(mel, i * 3.0 + 0.75, 0.45 * bell(N[n] * 0.5 * 2, 3.0, 0.4))
        if i % 2: add_wrap(mel, i * 3.0 + 2.25, 0.18 * bell(N[n] * 2, 2.0, 0.3))
    buf += mel
    y = buf + 0.35 * np.roll(lp(buf, 2500), int(0.41 * SR)) + 0.2 * np.roll(lp(buf, 1800), int(0.9 * SR))
    save('musica/cidade.wav', y, 0.6)
    lay = np.zeros(int(L * SR))
    for i in range(int(L / 0.75)):
        ac = acordes[int(i * 0.75 // 6) % 8][1]
        add_wrap(lay, i * 0.75, 0.28 * bell(N[ac[i % 3]] * 2, 1.5, 0.15))
    for i, n in enumerate(TEMA):
        t = t_(2.9); f = N[n] * 2
        fl = np.sin(2 * np.pi * f * t + 0.25 * np.sin(2 * np.pi * 5.2 * t)) * np.minimum(1, t / 0.35) * np.minimum(1, (2.9 - t) / 0.7)
        add_wrap(lay, i * 3.0, 0.2 * lp(fl, 3000))
    y = lay + 0.4 * np.roll(lp(lay, 3000), int(0.41 * SR)) + 0.25 * np.roll(lp(lay, 2500), int(0.9 * SR))
    save('musica/cidade_camada.wav', y, 0.45)
cidade()

def chefe_final():
    bpm = 144.0; beat = 60 / bpm; bars = 16; L = bars * 4 * beat; n = int(L * SR)
    drums = np.zeros(n); bass = np.zeros(n); harm = np.zeros(n); lead = np.zeros(n)
    raizes = ['E3', 'E3', 'C3', 'D3', 'E3', 'E3', 'A2', 'B3'] * 2
    N.setdefault('B3', 246.94)
    terca = {'E3': 1.189, 'C3': 1.26, 'D3': 1.26, 'A2': 1.189, 'B3': 1.26}
    kick = mix((0, sweep(160, 38, 0.24, 'sine') * env(0.24, curve=4.2)), (0, 0.3 * lp(noise(0.03), 3000) * env(0.03, curve=5)))
    snare = mix((0, bp(noise(0.2), 1200, 7000) * env(0.2, curve=6)), (0, 0.5 * sweep(220, 160, 0.12, 'sine') * env(0.12, curve=7)))
    hat = hp(noise(0.05), 7000) * env(0.05, curve=7)
    for b in range(bars):
        f = N[raizes[b]] / 2; t0 = b * 4 * beat
        for k in (0, 1.5, 2, 3, 3.5):
            add_wrap(drums, t0 + k * beat, 1.0 * kick)
        for k in (1, 3): add_wrap(drums, t0 + k * beat, 0.75 * snare)
        if b % 4 == 3:
            for k in (3.25, 3.5, 3.75): add_wrap(drums, t0 + k * beat, 0.55 * snare)
        for k in range(8): add_wrap(drums, t0 + k * 0.5 * beat, (0.28 if k % 2 else 0.16) * hat)
        for s in range(16):
            ff = f * (2 if s % 4 == 2 else 1); d = beat * 0.25
            x = lp(sweep(ff, ff, d, 'saw') + 0.6 * sweep(ff * 1.006, ff * 1.006, d, 'square'), 600 + 250 * (s % 2)) * env(d, a=0.003, curve=2.2)
            add_wrap(bass, t0 + s * d, 0.62 * x)
        for (k, dur) in ((0, 0.7), (1.5, 0.45), (2.5, 0.45), (3, 0.9)):
            d = dur * beat; t = t_(d); e = np.minimum(1, t / 0.01) * np.exp(-2.2 * t / d)
            x = sum(sum(2 * ((f * 4 * m * (1 + dt) * t) % 1) - 1 for dt in (0, 0.007, -0.007)) for m in (1, terca[raizes[b]], 1.498))
            add_wrap(harm, t0 + k * beat, 0.07 * lp(x, 2600) * e)
    seq = TEMA * 2
    for i, nm in enumerate(seq):
        d = beat * 1.9; t = t_(d); f = N[nm] * 2 * 1.122   # um tom acima do Arauto
        vib = 0.012 * np.sin(2 * np.pi * 5.5 * t) * np.minimum(1, t / 0.2)
        ph = 2 * np.pi * np.cumsum(f * (1 + vib)) / SR
        x = lp(0.6 * np.sign(np.sin(ph)) + 0.5 * (2 * ((ph / (2 * np.pi)) % 1) - 1), 3200) * np.minimum(1, t / 0.015) * np.exp(-1.6 * t / d)
        add_wrap(lead, i * 2 * beat, 0.34 * x)
    lead = lead + 0.3 * np.roll(lead, int(0.75 * beat * SR))
    y = 1.0 * drums + 0.9 * bass + 1.0 * harm + 0.9 * lead
    y = np.tanh(1.7 * y / np.max(np.abs(y)))
    save('musica/chefe_final.wav', y, 0.95)
chefe_final()
print('ok')
