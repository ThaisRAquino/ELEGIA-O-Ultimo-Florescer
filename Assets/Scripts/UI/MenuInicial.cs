using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// ELEGIA - tela inicial: Novo jogo, Continuar (se houver progresso salvo) e Sair.
public class MenuInicial : MonoBehaviour
{
    public MenuSimples menu;
    public Image fade;          // cobre a tela ao entrar e ao sair
    public Font fonteCorpo;     // usada na tela de controles

    float alvo;
    bool saindo;
    static bool creditoMostrado;   // o cartão de autoria aparece uma vez, ao abrir o jogo
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { creditoMostrado = false; }

    void Start()
    {
        Time.timeScale = 1f;
        if (menu != null)
        {
            if (!Jogo.TemSave) menu.Desligar(1);
            menu.Escolheu += AoEscolher;
        }
        if (fade != null) { var c = fade.color; c.a = 1f; fade.color = c; }
        alvo = 0f;
        if (!creditoMostrado)
        {
            creditoMostrado = true;
            StartCoroutine(Credito());
        }
    }

    // cartão de abertura: "Criado por Thais R. Aquino" (pula com Enter, Espaço, clique ou A)
    IEnumerator Credito()
    {
        if (menu != null) menu.bloqueado = true;
        var go = new GameObject("Credito de Abertura");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 900;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;
        var grupo = go.AddComponent<CanvasGroup>();
        grupo.alpha = 1f;

        var fundoRt = new GameObject("Fundo", typeof(RectTransform)).GetComponent<RectTransform>();
        fundoRt.SetParent(go.transform, false);
        fundoRt.anchorMin = Vector2.zero; fundoRt.anchorMax = Vector2.one; fundoRt.offsetMin = Vector2.zero; fundoRt.offsetMax = Vector2.zero;
        var fundoImg = fundoRt.gameObject.AddComponent<Image>();
        fundoImg.color = new Color(0.01f, 0.01f, 0.03f, 1f);

        Font titulo = menu != null && menu.opcoes.Length > 0 ? menu.opcoes[0].font : null;
        Font corpo = fonteCorpo != null ? fonteCorpo : titulo;
        var textos = new GameObject("Textos", typeof(RectTransform)).GetComponent<RectTransform>();
        textos.SetParent(go.transform, false);
        var grupoTexto = textos.gameObject.AddComponent<CanvasGroup>();
        grupoTexto.alpha = 0f;
        Linha(textos, "Criado por Thais R. Aquino", new Vector2(0f, 0f), titulo, 76, new Color(0.93f, 0.84f, 0.58f));

        float t = 0f;
        System.Func<bool> pulou = () => Time.unscaledTime > 0.3f &&
            (Controles.Apertou(Controles.Acao.Confirmar) || (UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame));
        // aparece, fica um pouco e some
        while (t < 3.6f)
        {
            t += Time.unscaledDeltaTime;
            grupoTexto.alpha = t < 0.9f ? t / 0.9f : (t > 2.9f ? Mathf.Clamp01((3.6f - t) / 0.7f) : 1f);
            if (t > 0.2f && pulou()) break;
            yield return null;
        }
        // o fundo preto se desfaz e mostra o menu
        float a0 = grupoTexto.alpha;
        for (float k = 0f; k < 1f; k += Time.unscaledDeltaTime / 0.8f)
        {
            grupoTexto.alpha = a0 * (1f - k);
            grupo.alpha = 1f - k;
            yield return null;
        }
        Destroy(go);
        if (menu != null) menu.Desbloquear();
    }

    static void Linha(Transform pai, string texto, Vector2 pos, Font f, int tamanho, Color cor)
    {
        var rt = new GameObject(texto, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(pai, false);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(1600f, tamanho * 1.6f);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = f; t.fontSize = tamanho; t.color = cor; t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.text = texto;
    }

    void Update()
    {
        if (fade == null) return;
        var c = fade.color;
        c.a = Mathf.MoveTowards(c.a, alvo, Time.unscaledDeltaTime * 1.8f);
        fade.color = c;
    }

    void AoEscolher(int i)
    {
        if (i == 2) { TelaControles.Abrir(menu, menu.opcoes[0].font, fonteCorpo); return; }
        if (i == 3) { TelaOpcoes.Abrir(menu, menu.opcoes[0].font, fonteCorpo); return; }
        if (saindo) return;
        saindo = true;
        StartCoroutine(Sair(i));
    }

    IEnumerator Sair(int i)
    {
        alvo = 1f;
        yield return new WaitForSecondsRealtime(0.6f);
        if (i == 0) Jogo.NovoJogo();
        else if (i == 1) Jogo.Continuar();
        else Jogo.Sair();   // 0 novo jogo, 1 continuar, 2 controles, 3 opções, 4 sair
    }
}
