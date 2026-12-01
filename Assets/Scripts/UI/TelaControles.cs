using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// ELEGIA - tela "Controles": mostra cada comando e deixa o jogador trocar a tecla.
// Abre pelo menu inicial e pela pausa. A tela é montada aqui mesmo, na hora de abrir.
public class TelaControles : MonoBehaviour
{
    static TelaControles instancia;
    static int quadroFechou = -10;
    // continua valendo no quadro seguinte ao fechar, para o Esc que fechou não fechar a pausa também
    public static bool Aberta { get { return instancia != null || Time.frameCount <= quadroFechou + 1; } }

    MenuSimples menu, pai;
    Text[] teclas, controles;
    Text aviso;
    int quadroTroca = -10;

    public static void Abrir(MenuSimples menuDeOrigem, Font fonteTitulo, Font fonteCorpo)
    {
        if (instancia != null) return;
        var go = new GameObject("Tela de Controles");
        instancia = go.AddComponent<TelaControles>();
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
        scaler.matchWidthOrHeight = 1f;   // a lista é alta: escala pela altura da tela

        var fundo = Caixa(transform, "Fundo", Vector2.zero, Vector2.zero);
        fundo.anchorMin = Vector2.zero; fundo.anchorMax = Vector2.one;
        var img = fundo.gameObject.AddComponent<Image>();
        img.color = new Color(0.02f, 0.025f, 0.06f, 1f);
        img.raycastTarget = false;

        Texto(transform, "Titulo", new Vector2(0f, 450f), new Vector2(1400f, 80f), ft, 58, new Color(0.91f, 0.82f, 0.56f), TextAnchor.MiddleCenter).text = "Controles";
        Texto(transform, "Info", new Vector2(0f, 395f), new Vector2(1600f, 40f), fc, 24, new Color(0.6f, 0.63f, 0.72f), TextAnchor.MiddleCenter).text =
            "Escolha um comando e aperte a nova tecla.   Setas, botões do mouse e controle continuam valendo.";

        var lista = Caixa(transform, "Lista", new Vector2(0f, 330f), new Vector2(10f, 10f));
        lista.gameObject.SetActive(false);          // o menu só liga depois de receber as opções
        int n = Controles.Trocaveis.Length;
        var rotulos = new Text[n + 2];
        teclas = new Text[n];
        controles = new Text[n];
        const float passo = 46f;
        for (int i = 0; i < n; i++)
        {
            var a = Controles.Trocaveis[i];
            var r = Texto(lista, a.ToString(), new Vector2(-150f, -i * passo), new Vector2(560f, passo - 6f), fc, 30,
                Color.white, TextAnchor.MiddleLeft);
            r.text = Controles.NomeDaAcao(a);
            rotulos[i] = r;
            teclas[i] = Texto(lista, "Tecla " + a, new Vector2(270f, -i * passo), new Vector2(320f, passo - 6f), ft, 28,
                new Color(0.91f, 0.82f, 0.56f), TextAnchor.MiddleCenter);
            controles[i] = Texto(lista, "Controle " + a, new Vector2(530f, -i * passo), new Vector2(260f, passo - 6f), fc, 22,
                new Color(0.56f, 0.59f, 0.69f), TextAnchor.MiddleLeft);
            // o texto do comando ocupa a área toda, para o mouse acertar a linha
            r.raycastTarget = false;
        }
        rotulos[n] = Texto(lista, "Restaurar", new Vector2(0f, -(n + 0.5f) * passo), new Vector2(700f, passo - 6f), ft, 30, Color.white, TextAnchor.MiddleCenter);
        rotulos[n].text = "Restaurar o padrão";
        rotulos[n + 1] = Texto(lista, "Voltar", new Vector2(0f, -(n + 1.5f) * passo), new Vector2(700f, passo - 6f), ft, 30, Color.white, TextAnchor.MiddleCenter);
        rotulos[n + 1].text = "Voltar";

        aviso = Texto(transform, "Aviso", new Vector2(0f, -500f), new Vector2(1700f, 40f), fc, 24, new Color(0.62f, 1f, 0.72f), TextAnchor.MiddleCenter);

        menu = lista.gameObject.AddComponent<MenuSimples>();
        menu.opcoes = rotulos;
        menu.Escolheu += AoEscolher;
        lista.gameObject.SetActive(true);
        Atualizar();
    }

    void Atualizar()
    {
        for (int i = 0; i < teclas.Length; i++)
        {
            var a = Controles.Trocaveis[i];
            string c = Controles.NoControle(a);
            teclas[i].text = Controles.Tecla(a);
            controles[i].text = string.IsNullOrEmpty(c) ? "" : "controle: " + c;
        }
        aviso.text = Controles.UsandoControle ? "Controle conectado." : "Dica: a Esquiva também sai no botão direito do mouse, e a Onda no botão do meio.";
    }

    void AoEscolher(int i)
    {
        int n = Controles.Trocaveis.Length;
        if (i < n) StartCoroutine(Trocar(i));
        else if (i == n) { Controles.RestaurarPadrao(); Atualizar(); aviso.text = "Teclas padrão restauradas."; }
        else Fechar();
    }

    IEnumerator Trocar(int i)
    {
        var a = Controles.Trocaveis[i];
        teclas[i].text = "aperte a nova tecla…";
        aviso.text = "Aperte a tecla para \"" + Controles.NomeDaAcao(a) + "\".   Esc cancela.";
        menu.bloqueado = true;
        yield return new WaitForSecondsRealtime(0.2f);   // espera soltar o Enter que escolheu a linha
        bool fim = false;
        Controles.Trocar(a, () => fim = true);
        while (!fim) yield return null;
        quadroTroca = Time.frameCount;
        menu.bloqueado = false;
        Atualizar();
        aviso.text = "\"" + Controles.NomeDaAcao(a) + "\" agora é " + Controles.Tecla(a) + ".";
    }

    void Update()
    {
        if (Controles.Trocando || menu == null || menu.bloqueado) return;
        if (Time.frameCount <= quadroTroca + 1) return;   // o Esc que cancelou a troca não fecha a tela
        if (Controles.Apertou(Controles.Acao.Voltar)) Fechar();
    }

    void Fechar()
    {
        quadroFechou = Time.frameCount;
        if (pai != null) pai.Desbloquear();
        instancia = null;
        Destroy(gameObject);
    }
}
