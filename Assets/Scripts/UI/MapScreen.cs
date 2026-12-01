using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// ELEGIA - mapa do capítulo (decisão 24.6). Abre com M ou Tab e pausa o jogo.
// Mostra as áreas já descobertas, indica com "?" as vizinhas ainda não exploradas,
// marca os santuários ativados e a posição do Nilo. Não revela o que o jogador não encontrou.
public class MapScreen : MonoBehaviour
{
    public GameObject painel;        // fundo escuro do mapa
    public RectTransform area;       // onde as áreas são desenhadas
    public Text titulo;
    public Font fonte;
    public float escala = 8.5f;      // pixels por unidade do mundo
    public Vector2 centroDoMundo = new Vector2(80f, -1.5f);

    Image[] caixas;
    Text[] rotulos;
    RectTransform ponto;
    RectTransform[] marcas = new RectTransform[8];
    bool aberto;

    void Start()
    {
        if (painel != null) painel.SetActive(false);
        var c = Capitulo.Instance;
        if (c == null || c.areas == null || area == null) return;
        if (titulo != null) titulo.text = c.nomeDoCapitulo;
        caixas = new Image[c.areas.Length];
        rotulos = new Text[c.areas.Length];
        for (int i = 0; i < c.areas.Length; i++)
        {
            Rect r = c.areas[i].limites;
            var rt = Novo("Area " + c.areas[i].nome, area, Posicao(r.center), r.size * escala - new Vector2(8f, 8f));
            caixas[i] = rt.gameObject.AddComponent<Image>();
            caixas[i].raycastTarget = false;
            var rtxt = Novo("Nome", rt, Vector2.zero, r.size * escala - new Vector2(20f, 16f));
            var t = rtxt.gameObject.AddComponent<Text>();
            t.font = fonte; t.fontSize = 24; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            rotulos[i] = t;
        }
        for (int i = 0; i < marcas.Length; i++)
        {
            marcas[i] = Novo("Santuario", area, Vector2.zero, new Vector2(18f, 18f));
            marcas[i].localRotation = Quaternion.Euler(0f, 0f, 45f);
            var im = marcas[i].gameObject.AddComponent<Image>();
            im.color = new Color(0.91f, 0.78f, 0.42f);
            im.raycastTarget = false;
        }
        ponto = Novo("Nilo", area, Vector2.zero, new Vector2(16f, 16f));
        var pim = ponto.gameObject.AddComponent<Image>();
        pim.color = Color.white;
        pim.raycastTarget = false;
    }

    RectTransform Novo(string nome, Transform pai, Vector2 pos, Vector2 tam)
    {
        var g = new GameObject(nome, typeof(RectTransform));
        g.transform.SetParent(pai, false);
        var rt = (RectTransform)g.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        return rt;
    }

    Vector2 Posicao(Vector2 mundo) { return (mundo - centroDoMundo) * escala; }

    void OnDisable() { if (aberto) Time.timeScale = 1f; }

    void Update()
    {
        if (caixas != null && !MenuDoJogo.Pausado && !Narrativa.Bloqueando && (Controles.Apertou(Controles.Acao.Mapa) || (aberto && Controles.Apertou(Controles.Acao.Voltar))))
        {
            bool morto = PlayerHealth.Instance != null && PlayerHealth.Instance.IsDead;
            if (aberto || !morto)
            {
                aberto = !aberto;
                painel.SetActive(aberto);
                Time.timeScale = aberto ? 0f : 1f;   // o jogo pausa com o mapa aberto
            }
        }
        if (!aberto) return;

        var c = Capitulo.Instance;
        for (int i = 0; i < caixas.Length; i++)
        {
            bool descoberta = c.Descobertas[i];
            bool vizinha = false;
            if (!descoberta && c.areas[i].vizinhas != null)
                foreach (int v in c.areas[i].vizinhas)
                    if (v >= 0 && v < c.Descobertas.Length && c.Descobertas[v]) vizinha = true;
            caixas[i].gameObject.SetActive(descoberta || vizinha);
            if (descoberta)
            {
                caixas[i].color = i == c.Atual ? new Color(0.2f, 0.25f, 0.48f, 1f) : new Color(0.12f, 0.15f, 0.3f, 1f);
                rotulos[i].text = c.areas[i].nome;
                rotulos[i].color = new Color(0.9f, 0.89f, 0.84f);
            }
            else if (vizinha)
            {
                caixas[i].color = new Color(0.1f, 0.11f, 0.2f, 0.6f);
                rotulos[i].text = "?";
                rotulos[i].color = new Color(0.45f, 0.47f, 0.62f);
            }
        }

        int m = 0;
        foreach (var s in Sanctuary.Todos)
        {
            if (m >= marcas.Length) break;
            if (s == null || !s.Ativo) continue;
            marcas[m].gameObject.SetActive(true);
            marcas[m].anchoredPosition = Posicao((Vector2)s.transform.position + new Vector2(0f, 1.2f));
            m++;
        }
        for (; m < marcas.Length; m++) marcas[m].gameObject.SetActive(false);

        if (PlayerHealth.Instance != null)
        {
            ponto.anchoredPosition = Posicao(PlayerHealth.Instance.transform.position);
            ponto.gameObject.SetActive(Mathf.FloorToInt(Time.unscaledTime * 3f) % 2 == 0);
            ponto.SetAsLastSibling();
        }
    }
}
