using UnityEngine;
using UnityEngine.UI;

// ELEGIA - tela "Opções": volume da música, volume dos efeitos e tela cheia ou janela.
// Setas (ou o analógico) para os lados mudam o valor; Enter ou clique também mudam. Esc volta.
public class TelaOpcoes : MonoBehaviour
{
    static TelaOpcoes instancia;
    static int quadroFechou = -10;
    public static bool Aberta { get { return instancia != null || Time.frameCount <= quadroFechou + 1; } }

    MenuSimples menu, pai;
    Text[] valores;
    Text[] setasEsq, setasDir;   // as setas ◀ ▶ de cada linha, clicáveis com o mouse

    public static void Abrir(MenuSimples menuDeOrigem, Font fonteTitulo, Font fonteCorpo)
    {
        if (instancia != null) return;
        var go = new GameObject("Tela de Opcoes");
        instancia = go.AddComponent<TelaOpcoes>();
        instancia.pai = menuDeOrigem;
        if (menuDeOrigem != null) menuDeOrigem.bloqueado = true;
        instancia.Montar(fonteTitulo, fonteCorpo != null ? fonteCorpo : fonteTitulo);
    }

    static RectTransform Caixa(Transform pai, string nome, Vector2 pos, Vector2 tam)
    {
        var rt = new GameObject(nome, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(pai, false);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        return rt;
    }

    static Text Texto(Transform pai, string nome, Vector2 pos, Vector2 tam, Font f, int tamanho, Color cor, TextAnchor alinhamento)
    {
        var t = Caixa(pai, nome, pos, tam).gameObject.AddComponent<Text>();
        t.font = f; t.fontSize = tamanho; t.color = cor; t.alignment = alinhamento;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    void Montar(Font ft, Font fc)
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 800;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;

        var fundo = Caixa(transform, "Fundo", Vector2.zero, Vector2.zero);
        fundo.anchorMin = Vector2.zero; fundo.anchorMax = Vector2.one;
        var img = fundo.gameObject.AddComponent<Image>();
        img.color = new Color(0.02f, 0.025f, 0.06f, 1f);
        img.raycastTarget = false;

        Texto(transform, "Titulo", new Vector2(0f, 300f), new Vector2(1400f, 80f), ft, 58, new Color(0.91f, 0.82f, 0.56f), TextAnchor.MiddleCenter).text = "Opções";
        Texto(transform, "Info", new Vector2(0f, 235f), new Vector2(1600f, 40f), fc, 24, new Color(0.6f, 0.63f, 0.72f), TextAnchor.MiddleCenter).text =
            "Clique nas setas ◀ ▶, use as setas do teclado ou o analógico para mudar.";

        var lista = Caixa(transform, "Lista", new Vector2(0f, 120f), new Vector2(10f, 10f));
        lista.gameObject.SetActive(false);
        string[] nomes = { "Volume da música", "Volume dos efeitos", "Tela" };
        var rotulos = new Text[nomes.Length + 1];
        valores = new Text[nomes.Length];
        setasEsq = new Text[nomes.Length];
        setasDir = new Text[nomes.Length];
        const float passo = 70f;
        for (int i = 0; i < nomes.Length; i++)
        {
            rotulos[i] = Texto(lista, nomes[i], new Vector2(-180f, -i * passo), new Vector2(460f, passo - 8f), fc, 36, Color.white, TextAnchor.MiddleLeft);
            rotulos[i].text = nomes[i];
            valores[i] = Texto(lista, "Valor " + i, new Vector2(300f, -i * passo), new Vector2(340f, passo - 8f), ft, 34,
                new Color(0.91f, 0.82f, 0.56f), TextAnchor.MiddleCenter);
            // setas separadas, com área de clique generosa (o desenho é pequeno, a área não)
            setasEsq[i] = Texto(lista, "Seta esquerda " + i, new Vector2(95f, -i * passo), new Vector2(70f, passo - 4f), ft, 34,
                new Color(0.91f, 0.82f, 0.56f), TextAnchor.MiddleCenter);
            setasEsq[i].text = "◀";
            setasDir[i] = Texto(lista, "Seta direita " + i, new Vector2(505f, -i * passo), new Vector2(70f, passo - 4f), ft, 34,
                new Color(0.91f, 0.82f, 0.56f), TextAnchor.MiddleCenter);
            setasDir[i].text = "▶";
        }
        rotulos[nomes.Length] = Texto(lista, "Voltar", new Vector2(0f, -(nomes.Length + 0.6f) * passo), new Vector2(600f, passo - 8f), ft, 36, Color.white, TextAnchor.MiddleCenter);
        rotulos[nomes.Length].text = "Voltar";

        menu = lista.gameObject.AddComponent<MenuSimples>();
        menu.opcoes = rotulos;
        menu.ignorarCliqueNaLinha = false;
        menu.Escolheu += AoEscolher;
        lista.gameObject.SetActive(true);
        Atualizar();
    }

    static string Barra(float v)
    {
        int n = Mathf.RoundToInt(v * 10f);
        return new string('■', n) + new string('□', 10 - n) + "  " + Mathf.RoundToInt(v * 100f) + "%";
    }

    void Atualizar()
    {
        valores[0].text = Barra(Opcoes.Musica);
        valores[1].text = Barra(Opcoes.Efeitos);
        valores[2].text = Opcoes.TelaCheia ? "Tela cheia" : "Janela";
    }

    void Mudar(int i, int dir)
    {
        if (i == 0) Opcoes.MudarMusica(Opcoes.Musica + 0.1f * dir);
        else if (i == 1) { Opcoes.MudarEfeitos(Opcoes.Efeitos + 0.1f * dir); AudioManager.Tocar("coleta"); }
        else if (i == 2) Opcoes.MudarTela(!Opcoes.TelaCheia);
        Atualizar();
    }

    void AoEscolher(int i)
    {
        if (i < 3)
        {
            // Enter avança; no volume, depois do 100% volta para 0%
            if (i < 2 && ((i == 0 ? Opcoes.Musica : Opcoes.Efeitos) >= 0.99f)) { if (i == 0) Opcoes.MudarMusica(0f); else Opcoes.MudarEfeitos(0f); Atualizar(); }
            else Mudar(i, 1);
        }
        else Fechar();
    }

    void Update()
    {
        if (menu == null) return;
        int i = menu.Atual;
        if (i < 3)
        {
            if (Controles.Apertou(Controles.Acao.Esquerda)) Mudar(i, -1);
            if (Controles.Apertou(Controles.Acao.Direita)) Mudar(i, 1);
        }
        if (Controles.Apertou(Controles.Acao.Voltar)) Fechar();

        // clique do mouse nas setas: a da esquerda diminui, a da direita aumenta
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse != null)
        {
            Vector2 pos = mouse.position.ReadValue();
            for (int k = 0; k < setasEsq.Length; k++)
            {
                bool sobreEsq = RectTransformUtility.RectangleContainsScreenPoint(setasEsq[k].rectTransform, pos, null);
                bool sobreDir = RectTransformUtility.RectangleContainsScreenPoint(setasDir[k].rectTransform, pos, null);
                // a seta acende quando o mouse passa por cima
                var normal = new Color(0.91f, 0.82f, 0.56f); var acesa = new Color(0.62f, 1f, 0.72f);
                setasEsq[k].color = sobreEsq ? acesa : normal;
                setasDir[k].color = sobreDir ? acesa : normal;
                if (mouse.leftButton.wasPressedThisFrame && (sobreEsq || sobreDir))
                {
                    Mudar(k, sobreEsq ? -1 : 1);
                    AudioManager.Tocar("pulo");
                }
            }
        }
    }

    void Fechar()
    {
        quadroFechou = Time.frameCount;
        if (pai != null) pai.Desbloquear();
        instancia = null;
        Destroy(gameObject);
    }
}
