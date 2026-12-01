# ELEGIA - áudio do Capítulo II: efeitos novos e a trilha das Cavernas do Silêncio
from base import *

save('sfx/impulso.wav', mix((0, sweep(420, 1250, 0.2, 'sine') * env(0.2, a=0.01, curve=2.2)),
                            (0, 0.45 * bp(noise(0.24), 1800, 8000) * env(0.24, a=0.02, curve=4)),
                            (0.05, 0.5 * bell(1568, 0.4, 0.2))), 0.5)
save('sfx/estilhaco.wav', mix((0, sweep(1900, 700, 0.18, 'tri') * env(0.18, curve=4)),
                              (0, 0.5 * hp(noise(0.12), 4000) * env(0.12, curve=8))), 0.45)
save('sfx/cristal.wav', mix(*([(0, hp(noise(0.3), 3000) * env(0.3, curve=7))] +
                              [(0.02 + i * 0.045, 0.5 * bell(f, 0.5, 0.4)) for i, f in enumerate([2093, 2637, 1760, 3136, 2349])])), 0.55)

def cavernas():
    L = 48.0; buf = np.zeros(int(L * SR))
    # ré menor, lento e vazio: um bordão grave e acordes abertos
    acordes = [('D3', ['A3', 'D4', 'F4']), ('D3', ['A3', 'C4', 'E4']), ('F2', ['F3', 'C4', 'A4']), ('G2', ['G3', 'D4', 'G4']),
               ('D3', ['A3', 'D4', 'F4']), ('C3', ['G3', 'C4', 'E4']), ('F2', ['F3', 'A3', 'C4']), ('A2', ['E3', 'A3', 'E4'])]
    for i, (baixo, notas) in enumerate(acordes):
        at = i * 6.0
        add_wrap(buf, at, 0.55 * pad(N[baixo] / 2, 7.5))
        add_wrap(buf, at, 0.3 * pad(N[baixo], 7.5))
        for n in notas: add_wrap(buf, at, 0.13 * pad(N[n], 7.5))
    # o tema do Nilo, mais lento e uma oitava acima, como gotas em cristal
    gotas = np.zeros_like(buf)
    for i, n in enumerate(TEMA[:8]):
        add_wrap(gotas, i * 6.0 + 1.5, 0.42 * bell(N[n] * 2, 4.0, 0.35))
        add_wrap(gotas, i * 6.0 + 4.1, 0.2 * bell(N[n] * 4, 2.6, 0.3))
    r = np.random.default_rng(11)
    for k in range(22):
        f = N[r.choice(['D5', 'A4', 'E5', 'A5', 'G5'])] * 2
        add_wrap(gotas, float(r.uniform(0, L)), 0.1 * bell(f, 1.2, 0.5))
    buf += gotas
    y = buf + 0.45 * np.roll(lp(buf, 2600), int(0.37 * SR)) + 0.32 * np.roll(lp(buf, 2000), int(0.83 * SR)) + 0.2 * np.roll(lp(buf, 1500), int(1.31 * SR))
    save('musica/cavernas.wav', y, 0.6)
    # camada que entra quando as cavernas voltam a brilhar
    lay = np.zeros(int(L * SR))
    for i in range(int(L / 1.5)):
        ac = acordes[int(i * 1.5 // 6) % 8][1]
        add_wrap(lay, i * 1.5, 0.3 * bell(N[ac[i % 3]] * 2, 2.2, 0.2))
        add_wrap(lay, i * 1.5 + 0.75, 0.16 * bell(N[ac[(i + 1) % 3]] * 4, 1.6, 0.2))
    y = lay + 0.4 * np.roll(lp(lay, 3000), int(0.37 * SR)) + 0.25 * np.roll(lp(lay, 2500), int(0.83 * SR))
    save('musica/cavernas_camada.wav', y, 0.45)
cavernas()
print('ok')
