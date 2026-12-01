using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// ELEGIA - Visão dos Ecos: habilidade do Capítulo III, ensinada por Veyra.
// Tecla F: por alguns segundos o Nilo vê o que já passou. Plataformas de eco ficam firmes
// e memórias escondidas aparecem. Depois de usar, é preciso esperar um pouco.
public class EchoVision : MonoBehaviour
{
    public static EchoVision Instance { get; private set; }
    public static bool Ativa { get { return Instance != null && Instance.ativa; } }

    public bool hasVision;
    public float duracao = 4.5f;
    public float recarga = 1.2f;
    public Image overlay;       // tela levemente violeta enquanto a visão está ativa
    public Text indicador;      // canto da tela: pronta, ativa ou recarregando

    bool ativa;
    float restante, cd;
    PlayerHealth vida;

    public float Restante { get { return ativa ? restante : 0f; } }

    void Awake()
    {
        Instance = this;
        vida = GetComponent<PlayerHealth>();
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    void Update()
    {
        if (indicador != null && indicador.gameObject.activeSelf != hasVision) indicador.gameObject.SetActive(hasVision);
        if (!hasVision) { Pintar(0f); return; }

        bool podeUsar = Time.timeScale > 0f && !MenuDoJogo.Pausado && (vida == null || !vida.IsDead);
        if (Controles.Apertou(Controles.Acao.Visao) && podeUsar && !ativa && cd <= 0f)
        {
            ativa = true;
            restante = duracao;
            AudioManager.Tocar("eco");
        }

        if (ativa)
        {
            restante -= Time.deltaTime;
            if (restante <= 0f || (vida != null && vida.IsDead))
            {
                ativa = false;
                cd = recarga;
                AudioManager.Tocar("eco_fim");
            }
        }
        else cd -= Time.deltaTime;

        // pisca no último segundo, para avisar que os ecos vão sumir
        float alvo = 0f;
        if (ativa) alvo = restante < 1f && Mathf.FloorToInt(restante * 8f) % 2 == 0 ? 0.08f : 0.17f;
        Pintar(alvo);

        if (indicador != null)
            indicador.text = ativa ? "Visão dos Ecos: " + Mathf.CeilToInt(restante) + "s"
                : (cd > 0f ? "Visão dos Ecos: recarregando" : Controles.Curto(Controles.Acao.Visao) + " · Visão dos Ecos");
    }

    void Pintar(float alfa)
    {
        if (overlay == null) return;
        var c = overlay.color;
        c.a = Mathf.MoveTowards(c.a, alfa, Time.unscaledDeltaTime * 1.5f);
        overlay.color = c;
    }
}
