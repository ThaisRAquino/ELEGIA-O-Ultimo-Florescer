using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// ELEGIA - telas de narrativa: prólogo, abertura dos capítulos, passagem de um capítulo para o outro e epílogo.
// O texto aparece letra por letra; Enter, Espaço ou clique completam a frase e depois avançam.
// Enquanto a narrativa está na tela, o jogo fica parado.
public class Narrativa : MonoBehaviour
{
    public static Narrativa Instance { get; private set; }
    public static bool Ativa { get { return Instance != null && Instance.ativa; } }
    // continua valendo no quadro seguinte ao fim, para a tecla que fechou o texto não virar pulo ou golpe
    public static bool Bloqueando { get { return Ativa || Time.frameCount <= quadroFim + 1; } }
    static int quadroFim = -10;

    public CanvasGroup grupo;
    public Text titulo, subtitulo, corpo, dica;
    public float letrasPorSegundo = 48f;

    string[] paragrafos;
    int atual;
    float mostradas, inicio;
    bool ativa;
    Action aoTerminar;

    void Awake()
    {
        Instance = this;
        if (grupo != null) { grupo.alpha = 0f; grupo.gameObject.SetActive(false); }
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    // tela de habilidade nova: o jogo para e mostra o desenho, o que ela faz e qual botão usar
    public static void MostrarHabilidade(Sprite desenho, string nome, string descricao, string comando, Action depois = null)
    {
        if (Instance == null) { if (HUD.Instance != null) HUD.Instance.Mensagem(nome + ": " + comando, 6f); if (depois != null) depois(); return; }
        AudioManager.Tocar("vitoria");
        Instance.Abrir("Nova habilidade", nome, new[] { descricao }, depois);
        Instance.MostrarExtras(desenho, comando);
    }

    Image icone;
    Text textoComando;
    bool extras;
    int tamanhoSub;

    void MostrarExtras(Sprite desenho, string comando)
    {
        if (grupo == null) return;
        if (textoComando == null && titulo != null)
        {
            var rt = new GameObject("Comando", typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(grupo.transform, false);
            rt.anchoredPosition = new Vector2(0f, -190f);
            rt.sizeDelta = new Vector2(1500f, 70f);
            textoComando = rt.gameObject.AddComponent<Text>();
            textoComando.font = titulo.font;
            textoComando.fontSize = 36;
            textoComando.color = new Color(0.62f, 1f, 0.72f);
            textoComando.alignment = TextAnchor.MiddleCenter;
            textoComando.horizontalOverflow = HorizontalWrapMode.Wrap;
            textoComando.verticalOverflow = VerticalWrapMode.Overflow;
            textoComando.raycastTarget = false;

            var ri = new GameObject("Icone", typeof(RectTransform)).GetComponent<RectTransform>();
            ri.SetParent(grupo.transform, false);
            ri.anchoredPosition = new Vector2(0f, 110f);
            ri.sizeDelta = new Vector2(170f, 170f);
            icone = ri.gameObject.AddComponent<Image>();
            icone.preserveAspect = true;
            icone.raycastTarget = false;
        }
        if (textoComando != null) { textoComando.gameObject.SetActive(true); textoComando.text = comando; }
        if (icone != null) { icone.gameObject.SetActive(desenho != null); icone.sprite = desenho; }
        if (corpo != null) corpo.rectTransform.anchoredPosition = new Vector2(0f, -40f);
        if (subtitulo != null) { if (tamanhoSub == 0) tamanhoSub = subtitulo.fontSize; subtitulo.fontSize = 40; subtitulo.color = new Color(0.62f, 1f, 0.72f); subtitulo.verticalOverflow = VerticalWrapMode.Overflow; subtitulo.horizontalOverflow = HorizontalWrapMode.Overflow; }
        if (titulo != null) titulo.rectTransform.anchoredPosition = new Vector2(0f, 330f);
        extras = true;
    }

    void EsconderExtras()
    {
        if (textoComando != null) textoComando.gameObject.SetActive(false);
        if (icone != null) icone.gameObject.SetActive(false);
        if (corpo != null && extras) corpo.rectTransform.anchoredPosition = new Vector2(0f, -10f);
        if (subtitulo != null && extras && tamanhoSub > 0) { subtitulo.fontSize = tamanhoSub; subtitulo.color = new Color(0.68f, 0.66f, 0.95f); }
        if (titulo != null && extras) titulo.rectTransform.anchoredPosition = new Vector2(0f, 300f);
        extras = false;
    }

    public static void Mostrar(string tituloTexto, string subtituloTexto, string[] textos, Action depois)
    {
        if (Instance == null || textos == null || textos.Length == 0) { if (depois != null) depois(); return; }
        Instance.Abrir(tituloTexto, subtituloTexto, textos, depois);
    }

    void Abrir(string t, string sub, string[] textos, Action depois)
    {
        EsconderExtras();
        paragrafos = textos;
        aoTerminar = depois;
        atual = 0;
        mostradas = 0f;
        inicio = Time.unscaledTime;
        ativa = true;
        Time.timeScale = 0f;
        if (titulo != null) titulo.text = t ?? "";
        if (subtitulo != null) subtitulo.text = sub ?? "";
        if (corpo != null) corpo.text = "";
        if (grupo != null) grupo.gameObject.SetActive(true);
    }

    void Update()
    {
        if (grupo == null) return;
        float dt = Time.unscaledDeltaTime;
        if (!ativa)
        {
            if (grupo.gameObject.activeSelf)
            {
                grupo.alpha = Mathf.MoveTowards(grupo.alpha, 0f, dt * 2.5f);
                if (grupo.alpha <= 0f) grupo.gameObject.SetActive(false);
            }
            return;
        }
        grupo.alpha = Mathf.MoveTowards(grupo.alpha, 1f, dt * 2.5f);
        Time.timeScale = 0f;

        string texto = paragrafos[atual];
        bool completo = mostradas >= texto.Length;
        if (!completo && grupo.alpha > 0.6f) mostradas += dt * letrasPorSegundo;
        if (corpo != null) corpo.text = texto.Substring(0, Mathf.Min(texto.Length, Mathf.FloorToInt(mostradas)));
        if (dica != null)
        {
            dica.enabled = completo;
            string botao = Controles.UsandoControle ? "A" : "Enter, Espaço ou clique";
            dica.text = botao + (atual < paragrafos.Length - 1 ? " para continuar" : " para seguir");
        }

        if (Time.unscaledTime - inicio < 0.4f) return;
        var mouse = Mouse.current;
        bool avancar = Controles.Apertou(Controles.Acao.Confirmar) || Controles.Apertou(Controles.Acao.Pular)
                       || (mouse != null && mouse.leftButton.wasPressedThisFrame);
        if (!avancar) return;
        if (!completo) { mostradas = texto.Length; return; }
        atual++;
        mostradas = 0f;
        AudioManager.Tocar("fala");
        if (atual >= paragrafos.Length) Terminar();
    }

    void Terminar()
    {
        ativa = false;
        quadroFim = Time.frameCount;
        Time.timeScale = 1f;
        var depois = aoTerminar;
        aoTerminar = null;
        if (depois != null) depois();
    }
}
