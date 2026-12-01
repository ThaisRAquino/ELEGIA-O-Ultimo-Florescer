using UnityEngine;
using UnityEngine.UI;

// ELEGIA - interface na tela: folhas de energia vital, Seiva, mensagens e o escurecer da tela.
public class HUD : MonoBehaviour
{
    public static HUD Instance { get; private set; }

    public PlayerHealth vida;
    public Image[] folhas;
    public Sprite folhaCheia, folhaVazia;
    public Text seivaTexto;
    public Text mensagem;
    public CanvasGroup grupoMensagem;
    public Image fade;

    [Header("Barra do chefe")]
    public CanvasGroup grupoChefe;
    public Text nomeChefe;
    public RectTransform barraChefe;

    [Header("Capítulo")]
    public Text bannerTexto;          // nome da área ao entrar nela
    public CanvasGroup grupoBanner;
    public Text memoriasTexto;
    public GameObject painelFim;
    public Text fimTexto;

    float msgTimer, bannerTimer, fadeAlvo, fadeVel = 1f;
    bool chefeVisivel;

    void Awake() { Instance = this; }

    void Start()
    {
        if (vida == null) vida = PlayerHealth.Instance;
        if (vida != null) vida.Changed += Atualizar;
        Atualizar();
        if (PlayerSeiva.Instance != null)
        {
            PlayerSeiva.Instance.Changed += AtualizarSeiva;
            AtualizarSeiva();
        }
        if (grupoMensagem != null) grupoMensagem.alpha = 0f;
        if (grupoChefe != null) grupoChefe.alpha = 0f;
        if (grupoBanner != null) grupoBanner.alpha = 0f;
        if (painelFim != null) painelFim.SetActive(false);
    }

    void OnDestroy()
    {
        if (vida != null) vida.Changed -= Atualizar;
        if (PlayerSeiva.Instance != null) PlayerSeiva.Instance.Changed -= AtualizarSeiva;
        if (Instance == this) Instance = null;
    }

    void Atualizar()
    {
        if (vida == null || folhas == null) return;
        for (int i = 0; i < folhas.Length; i++)
        {
            if (folhas[i] == null) continue;
            folhas[i].enabled = i < vida.maxHealth;
            folhas[i].sprite = i < vida.Current ? folhaCheia : folhaVazia;
        }
    }

    void AtualizarSeiva()
    {
        if (PlayerSeiva.Instance != null) SetSeiva(PlayerSeiva.Instance.Amount);
    }

    public void SetSeiva(int quantidade)
    {
        if (seivaTexto != null) seivaTexto.text = quantidade.ToString();
    }

    public void Mensagem(string texto, float duracao = 3.5f)
    {
        texto = Controles.Resolver(texto);   // {Pular}, {Curar}... viram a tecla ou o botão do controle
        if (mensagem != null) mensagem.text = texto;
        msgTimer = duracao;
    }

    public void Banner(string nome)
    {
        if (bannerTexto != null) bannerTexto.text = nome;
        bannerTimer = 3f;
    }

    public void SetMemorias(int achadas, int total)
    {
        if (memoriasTexto != null) memoriasTexto.text = "Memórias " + achadas + "/" + total;
    }

    public void FimDoCapitulo(string resumo)
    {
        if (fimTexto != null) fimTexto.text = resumo;
        if (painelFim != null) painelFim.SetActive(true);
        // nenhuma mensagem antiga fica por cima do resumo
        msgTimer = 0f;
        if (grupoMensagem != null) grupoMensagem.alpha = 0f;
        bannerTimer = 0f;
        if (grupoBanner != null) grupoBanner.alpha = 0f;
    }

    public void MostrarChefe(string nome)
    {
        chefeVisivel = true;
        if (nomeChefe != null) nomeChefe.text = nome;
    }

    public void AtualizarChefe(float fracao)
    {
        if (barraChefe != null) barraChefe.anchorMax = new Vector2(Mathf.Clamp01(fracao), 1f);
    }

    public void EsconderChefe() { chefeVisivel = false; }

    public void Fade(float alvo, float duracao)
    {
        fadeAlvo = alvo;
        fadeVel = 1f / Mathf.Max(0.01f, duracao);
    }

    void Update()
    {
        msgTimer -= Time.unscaledDeltaTime;
        if (grupoMensagem != null)
            grupoMensagem.alpha = Mathf.MoveTowards(grupoMensagem.alpha, msgTimer > 0f ? 1f : 0f, Time.unscaledDeltaTime * 4f);
        bannerTimer -= Time.unscaledDeltaTime;
        if (grupoBanner != null)
            grupoBanner.alpha = Mathf.MoveTowards(grupoBanner.alpha, bannerTimer > 0f && !chefeVisivel ? 1f : 0f, Time.unscaledDeltaTime * 2.5f);
        if (grupoChefe != null)
            grupoChefe.alpha = Mathf.MoveTowards(grupoChefe.alpha, chefeVisivel ? 1f : 0f, Time.unscaledDeltaTime * 3f);
        if (fade != null)
        {
            var c = fade.color;
            c.a = Mathf.MoveTowards(c.a, fadeAlvo, Time.unscaledDeltaTime * fadeVel);
            fade.color = c;
        }
    }
}
