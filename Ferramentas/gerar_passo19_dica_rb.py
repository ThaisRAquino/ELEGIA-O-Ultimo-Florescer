# ELEGIA - ícone do botão RB do controle, no mesmo estilo do ícone da tecla E (64x64)
from PIL import Image, ImageDraw, ImageFont
S = 8; N = 64 * S
im = Image.new('RGBA', (N, N), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
ouro = (232, 190, 92, 255); fundo = (30, 32, 52, 255); creme = (248, 232, 168, 255)
# botão de ombro: retângulo arredondado mais largo que alto, com o topo inclinado
d.rounded_rectangle([3 * S, 12 * S, 61 * S, 54 * S], radius=14 * S, fill=ouro)
d.rounded_rectangle([7 * S, 16 * S, 57 * S, 50 * S], radius=11 * S, fill=fundo)
f = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 26 * S)
w = d.textlength('RB', font=f)
d.text(((N - w) / 2, 17 * S), 'RB', font=f, fill=creme)
im.resize((64, 64), Image.LANCZOS).save('p19/dica_rb.png')
