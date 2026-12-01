# ELEGIA – O Último Florescer

> “Nem tudo que morre desaparece. Algumas coisas permanecem vivas porque alguém se recusa a deixá-las partir.”

Jogo de plataforma 2D feito na **Unity 6** com **C#**, criado para o projeto da disciplina de Game Development da UniFECAF.

Nilo, uma pequena criatura feita de folhas e luz, desperta sem memórias num bosque esquecido. Ele atravessa três regiões de Elarion tomadas pela Corrupção para descobrir o que é e por que a Árvore Primordial está chamando por ele.

![Menu inicial](docs/prints/01_menu.png)

---

## Sumário

- [História](#história)
- [Como jogar](#como-jogar)
- [Controles](#controles)
- [Mecânicas](#mecânicas)
- [Fases e progressão de dificuldade](#fases-e-progressão-de-dificuldade)
- [Interface e feedback](#interface-e-feedback)
- [Arte e áudio](#arte-e-áudio)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Como abrir o projeto na Unity](#como-abrir-o-projeto-na-unity)
- [Requisitos da disciplina](#requisitos-da-disciplina)
- [Créditos](#créditos)

---

## História

Elarion nasceu ao redor da **Árvore Primordial**. Dentro dela corre a **Seiva**, a energia que sustenta a vida e guarda as memórias de tudo o que toca. Quatro povos cresceram à sua sombra: os Silvestres, os Cristalinos, os Errantes e os Celestes.

Os Errantes aprenderam a extrair a Seiva para prolongar a vida e guardar memórias em máquinas. A extração enfraqueceu a Árvore até o colapso conhecido como **Grande Ruptura**: as raízes enlouqueceram, florestas foram tomadas por raízes negras e as criaturas perderam as memórias. Os sobreviventes chamaram isso de **Corrupção**.

Nilo é um fragmento da própria Árvore. Ele absorve a Seiva sem ser corrompido e, ao longo da jornada, encontra Auren, o Guardião das Memórias, e Veyra, a última dos Errantes. Aos poucos ele descobre que a Corrupção não é uma doença: é a Árvore tentando recuperar o que perdeu.

## Como jogar

1. Baixe o arquivo **ELEGIA_Windows.zip** (na página de *Releases* deste repositório ou no link da entrega).
2. Extraia a pasta inteira.
3. Abra **ELEGIA.exe**.

O jogo roda em Windows 10/11 (64 bits). Também funciona com controle de Xbox ou compatível. O progresso é salvo automaticamente ao descansar nos Santuários de Raízes e ao chegar em cada capítulo.

## Controles

As teclas podem ser trocadas no menu **Controles** (no menu inicial ou na pausa).

| Ação | Teclado | Mouse | Controle |
| --- | --- | --- | --- |
| Andar | A / D ou setas | — | Analógico ou direcional |
| Escalar raízes | W / S ou setas | — | Analógico ou direcional |
| Pular (no ar, de novo: Impulso Vital) | Espaço | — | A |
| Correr (segurar) | Shift esquerdo | — | RT |
| Esquiva (dash) | Ctrl esquerdo | Botão direito | B |
| Atacar (combo de 3 golpes) | J | Botão esquerdo | X |
| Onda de Seiva | R | Botão do meio | Y |
| Absorver Seiva / interagir | E | — | RB |
| Curar (segurar parado) | Q | — | LB |
| Visão dos Ecos | F | — | LT |
| Mapa | M ou Tab | — | Select |
| Pausa | Esc | — | Start |
| Ligar/desligar o som | N | — | — |

## Mecânicas

**Movimento**
- Andar e correr com aceleração suave, pulo com altura variável (soltar o botão cedo faz um pulo curto), tolerância ao sair da borda (*coyote time*) e ao apertar antes de tocar o chão (*jump buffer*).
- Queda um pouco mais lenta, para dar tempo de mirar a plataforma.
- Escalada em raízes, com salto lateral a partir delas.
- Esquiva rápida que atravessa ataques.

**Combate**
- **Lâmina de Seiva:** combo de três cortes. Cada acerto empurra os inimigos comuns para trás e interrompe o ataque deles.
- **Onda de Seiva:** projétil que atravessa inimigos e gasta Seiva.

**Habilidades ganhas na jornada** (cada uma mostra uma tela explicando o que faz e qual botão usar)
- Lâmina de Seiva (Capítulo I), Onda de Seiva (ao derrotar o Arauto), Impulso Vital: segundo salto no ar (Capítulo II), Visão dos Ecos: revela pontes e memórias do passado por alguns segundos (Capítulo III).

**Seiva e cura**
- Fragmentos de Seiva são coletáveis; a Absorção puxa os que estão perto.
- Segurar o botão de cura parado gasta 3 de Seiva e devolve uma folha de vida, com um anel de luz que se fecha em volta do Nilo.

**Exploração**
- Mapa interligado em estilo metroidvania, com áreas que só abrem depois de ganhar uma habilidade.
- Pedras de Memória contam a história de Elarion; Brotos Vitais aumentam a vida máxima.
- Santuários de Raízes recuperam a vida, salvam o progresso e viram o ponto de retorno ao morrer.

## Fases e progressão de dificuldade

O jogo tem **três capítulos**, cada um dividido em áreas (as fases), que passam sozinhos de um para o outro com uma narrativa entre eles. Cada capítulo cobra as habilidades aprendidas antes.

| Capítulo | Áreas | O que ensina e cobra | Chefe |
| --- | --- | --- | --- |
| I – O Bosque Esquecido | Clareira do Despertar, Santuário das Raízes, Raízes Profundas, Copas Antigas, Guarda do Arauto, Raiz Pulsante | Andar, pular, escalar, atacar, curar, usar o altar de Seiva | O Arauto |
| II – As Cavernas do Silêncio | Descida dos Ecos, Galeria dos Cristais, Passagem Funda, Mirante de Cristal, Câmara dos Registros | Impulso Vital, fossos sem fundo, Sentinelas de Cristal que atiram de longe | — |
| III – A Cidade das Raízes | Portal das Ruínas, Avenida Partida, Torre dos Ecos, Praça do Santuário, Salão do Errante, Coração das Ruínas | Visão dos Ecos com tempo limitado, plataformas que somem, combate com todas as habilidades | O Eco Errante |

| Capítulo I | Capítulo II | Capítulo III |
| --- | --- | --- |
| ![Capítulo I](docs/prints/03_capitulo1.png) | ![Capítulo II](docs/prints/05_capitulo2.png) | ![Capítulo III](docs/prints/07_capitulo3.png) |

## Interface e feedback

- **HUD:** folhas de vida, quantidade de Seiva, memórias encontradas, barra de vida do chefe, nome de cada área ao entrar nela.
- **Feedback visual:** partículas ao coletar, acertar, levar dano e curar; tremor de câmera nos impactos; espinhos com brilho vermelho; inimigos piscando ao serem atingidos.
- **Feedback sonoro:** efeitos para pulo, golpe, acerto, dano, coleta, cura, esquiva, habilidades e chefes.
- **Telas:** menu inicial com logotipo, pausa, mapa, troca de teclas, narrativa com texto letra a letra, tela de habilidade nova e transição com escurecimento entre as fases.

![HUD e combate](docs/prints/04_combate.png)

## Arte e áudio

- Personagens, inimigos, cenários, efeitos, músicas e sons foram **criados especialmente para este projeto**, gerados por código (Python) com os scripts da pasta `Ferramentas/`.
- Fundos em 4 camadas com efeito de profundidade (*parallax*), iluminação 2D da URP (luzes pontuais na Seiva, cristais e santuários) e pós-processamento (Bloom e Vignette) por capítulo.
- Animações do Nilo e dos inimigos feitas com o Animator da Unity (parado, andar, correr, pular, cair, escalar, golpes, esquiva, dano).
- Trilha dinâmica: cada capítulo tem sua música, com uma camada extra que entra durante a exploração e uma música própria nas lutas contra os chefes.

## Estrutura do projeto

```
ELEGIA/
├── Assets/
│   ├── Scenes/        Menu, Capitulo1, Capitulo2, Capitulo3
│   ├── Scripts/
│   │   ├── Player/    movimento, combate, vida, Seiva, Visão dos Ecos
│   │   ├── Inimigos/  criatura, sentinela, chefes (Arauto, Eco Errante)
│   │   ├── Mundo/     santuários, coletáveis, perigos, plataformas de eco, NPCs
│   │   ├── UI/        HUD, menus, mapa, narrativa, tela de controles
│   │   ├── Sistema/   salvamento, comandos (teclado/mouse/controle), transições
│   │   ├── Camera/ Cenario/ Efeitos/ Audio/
│   │   └── Editor/    ferramentas que montam as cenas (menu ELEGIA)
│   ├── Sprites/  Audio/  Fonts/  Prefabs/  Animations/  Settings/
├── Ferramentas/       scripts Python que geraram a arte e o áudio
└── docs/prints/       imagens das telas e fases
```

**Game loop:** a cada quadro, o `Update` de cada script lê os comandos (pela classe `Controles`, que junta teclado, mouse e controle), atualiza o estado (movimento, ataques, inimigos, cura) e a física roda no Rigidbody2D. A câmera segue o Nilo no `LateUpdate`, o parallax acompanha a câmera e o HUD reage a eventos (`Changed`) da vida e da Seiva.

## Como abrir o projeto na Unity

1. Instale a **Unity 6000.6.8f1** pelo Unity Hub (com o módulo *Windows Build Support*).
2. No Hub, clique em **Add project from disk** e escolha a pasta `ELEGIA`.
3. Abra a cena `Assets/Scenes/Menu.unity` e aperte **Play**.
4. O menu **ELEGIA** no topo da Unity remonta as cenas, tem atalhos de teste e exporta o jogo (**ELEGIA > Exportar o jogo para Windows**).

## Requisitos da disciplina

| Requisito | Onde está no jogo |
| --- | --- |
| Andar, correr, pular, escalar | `PlayerController.cs` |
| Animações para cada ação | Animator do Nilo e dos inimigos |
| 3 a 5 fases com dificuldade crescente | 3 capítulos com 5 a 6 áreas cada (17 áreas no total) |
| Obstáculos, coletáveis e desafios | Espinhos, fossos, Seiva, memórias, Brotos Vitais, plataformas de eco |
| HUD com pontuação, vidas e itens | Folhas de vida, Seiva, memórias, barra do chefe |
| Feedback visual e sonoro | Partículas, tremor de câmera, efeitos sonoros |
| Sprites com créditos | Arte própria (ver Créditos) |
| Animações de personagem e inimigos | Animator da Unity |
| Trilha sonora e efeitos | Música por capítulo e por chefe, 26 efeitos sonoros |

## Créditos

- **Criação, game design e direção:** Thais R. Aquino
- **Arte, animações, músicas e efeitos sonoros:** criados para este projeto (scripts em `Ferramentas/`)
- **Programação e desenvolvimento na Unity:** Thais R. Aquino
- **Fontes:**
  - [Cinzel e Cinzel Decorative](https://fonts.google.com/specimen/Cinzel), de Natanael Gama, licença SIL Open Font License 1.1
  - [EB Garamond](https://fonts.google.com/specimen/EB+Garamond), de Georg Duffner e Octavio Pardo, licença SIL Open Font License 1.1
  - Os textos das licenças estão em `Assets/Fonts/`.
- **Engine:** Unity 6 (URP 2D) · **Linguagem:** C#

Projeto acadêmico — UniFECAF, disciplina de Game Development, 2026.
