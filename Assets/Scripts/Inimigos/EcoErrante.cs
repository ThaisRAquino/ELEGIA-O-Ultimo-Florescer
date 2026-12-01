using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// ELEGIA - O Eco Errante, memória corrompida da Cidade das Raízes (chefe final do Capítulo III).
// Decisões 24.2 e 24.7: padrões identificáveis, todo ataque tem aviso, duas fases.
//   Paira alto: para alcançá-lo, use o Impulso Vital ou as plataformas de eco (Visão dos Ecos).
//   Orbes: os olhos acendem e ele dispara orbes em leque (a esquiva atravessa).
//   Mergulho: ergue os braços, mergulha até onde o Nilo estava e fica exausto no chão (hora de atacar).
//   Raízes (só na fase 2): marcas vermelhas no chão viram espinhos.
public class EcoErrante : MonoBehaviour, IDamageable
{
    [Header("Arena (posições no mundo)")]
    public float arenaMinX;
    public float arenaMaxX;
    public float groundY;
    public GameObject portaEntrada;
    public GameObject portaSaida;

    [Header("Vida")]
    public int maxHealth = 24;
    public int seivaDrop = 3;

    [Header("Ataques")]
    public float alturaPairar = 4.2f;
    public float velocidadeOrbe = 7.5f;
    public float velocidadeMergulho = 15f;
    public float velocidadeMergulhoFase2 = 19f;
    public Vector2 corpo = new Vector2(1.3f, 1.6f);

    [Header("Partes")]
    public Animator anim;
    public SpriteRenderer sprite;
    public Sprite orbeSprite, marcaSprite, raizSprite;
    public Light2D luzGlobal;

    enum Estado { Dormindo, Pairar, AvisoTiro, AvisoMergulho, Mergulho, Exausto, Subir, AvisoRaizes, Raizes, Fase, Morto }
    Estado estado = Estado.Dormindo;
    int vida, ataque, dir = -1;
    bool fase2;
    float timer, flash;
    Vector3 inicio, alvo, visualBase;
    Collider2D colJogador;
    SpriteRenderer[] marcas = new SpriteRenderer[3];
    SpriteRenderer[] raizes = new SpriteRenderer[3];

    float AlturaVoo { get { return groundY + alturaPairar; } }
    float AlturaChao { get { return groundY + 1.0f; } }
    public bool Caiu { get { return estado == Estado.Morto; } }

    void Awake()
    {
        vida = maxHealth;
        inicio = transform.position;
        if (sprite != null) visualBase = sprite.transform.localPosition;
        for (int i = 0; i < 3; i++)
        {
            marcas[i] = NovoEfeito("Marca de Raiz", marcaSprite, 5);
            raizes[i] = NovoEfeito("Raiz do Eco", raizSprite, 9);
        }
    }

    SpriteRenderer NovoEfeito(string nome, Sprite s, int ordem)
    {
        var g = new GameObject(nome);
        var r = g.AddComponent<SpriteRenderer>();
        r.sprite = s;
        r.sortingOrder = ordem;
        g.SetActive(false);
        return r;
    }

    void Start()
    {
        if (anim != null) anim.Play("Idle");
        if (portaEntrada != null) portaEntrada.SetActive(false);
        if (portaSaida != null) portaSaida.SetActive(true);
    }

    void Update()
    {
        var jogador = PlayerHealth.Instance;
        if (jogador == null || estado == Estado.Morto) return;
        if (colJogador == null) colJogador = jogador.GetComponent<Collider2D>();
        Vector3 pj = jogador.transform.position;
        Vector3 p = transform.position;

        flash -= Time.deltaTime;
        if (sprite != null)
        {
            sprite.color = flash > 0f ? new Color(1f, 0.55f, 0.55f) : (fase2 ? new Color(1f, 0.82f, 0.86f) : Color.white);
            bool flutua = estado != Estado.Mergulho && estado != Estado.Exausto;
            sprite.transform.localPosition = visualBase + new Vector3(0f, flutua ? Mathf.Sin(Time.time * 2.2f) * 0.18f : 0f, 0f);
        }

        if (estado != Estado.Dormindo && jogador.IsDead) { Reiniciar(); return; }

        timer -= Time.deltaTime;
        switch (estado)
        {
            case Estado.Dormindo:
                if (!jogador.IsDead && pj.x > arenaMinX + 0.6f && pj.x < arenaMaxX - 0.6f && pj.y < groundY + 8f) Acordar();
                break;

            case Estado.Pairar:
                p = Vector3.MoveTowards(p, alvo, 6f * Time.deltaTime);
                dir = pj.x < p.x ? -1 : 1;
                if (timer <= 0f && ((p - alvo).sqrMagnitude < 0.09f || timer < -2f)) ProximoAtaque(pj);
                break;

            case Estado.AvisoTiro:
                dir = pj.x < p.x ? -1 : 1;
                if (timer <= 0f)
                {
                    Atirar(p, pj);
                    NovoAlvo();
                    Mudar(Estado.Pairar, fase2 ? 1.0f : 1.4f, "Idle");
                }
                break;

            case Estado.AvisoMergulho:
                dir = pj.x < p.x ? -1 : 1;
                if (timer <= 0f)
                {
                    alvo = new Vector3(Mathf.Clamp(pj.x, arenaMinX + 1f, arenaMaxX - 1f), AlturaChao, 0f);
                    Mudar(Estado.Mergulho, 3f, "Dive");
                }
                break;

            case Estado.Mergulho:
                p = Vector3.MoveTowards(p, alvo, (fase2 ? velocidadeMergulhoFase2 : velocidadeMergulho) * Time.deltaTime);
                if ((p - alvo).sqrMagnitude < 0.0025f || timer <= 0f)
                {
                    p = alvo;
                    AudioManager.Tocar("impacto"); CameraFollow.Tremer(0.3f, 0.3f);
                    Mudar(Estado.Exausto, fase2 ? 1.1f : 1.5f, "Stun");
                }
                break;

            case Estado.Exausto:
                if (timer <= 0f) { NovoAlvo(); Mudar(Estado.Subir, 0.9f, "Idle"); }
                break;

            case Estado.Subir:
                p = Vector3.MoveTowards(p, alvo, 7f * Time.deltaTime);
                if (timer <= 0f) Mudar(Estado.Pairar, 0.4f, "Idle");
                break;

            case Estado.AvisoRaizes:
                if (timer <= 0f)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        raizes[i].transform.position = marcas[i].transform.position + new Vector3(0f, -0.05f, 0f);
                        raizes[i].gameObject.SetActive(true);
                        marcas[i].gameObject.SetActive(false);
                    }
                    AudioManager.Tocar("impacto"); CameraFollow.Tremer(0.3f, 0.3f);
                    Mudar(Estado.Raizes, 0.5f, "Tele");
                }
                break;

            case Estado.Raizes:
                for (int i = 0; i < 3; i++)
                    Machucar(raizes[i].transform.position + new Vector3(0f, 0.85f, 0f), new Vector2(0.7f, 1.7f));
                if (timer <= 0f)
                {
                    for (int i = 0; i < 3; i++) raizes[i].gameObject.SetActive(false);
                    Mudar(Estado.Pairar, 0.6f, "Idle");
                }
                break;

            case Estado.Fase:
                if (timer <= 0f) { NovoAlvo(); Mudar(Estado.Pairar, 0.6f, "Idle"); }
                break;
        }
        transform.position = p;
        if (sprite != null) sprite.flipX = dir < 0;

        // o corpo só machuca durante o mergulho; pairando ou exausto ele pode ser tocado
        if (estado == Estado.Mergulho) Machucar(p, corpo);
    }

    void NovoAlvo()
    {
        // escolhe um ponto alto a 4-7 blocos do Nilo: sempre dentro da tela, para o aviso ser visto
        var jogador = PlayerHealth.Instance;
        float px = jogador != null ? jogador.transform.position.x : (arenaMinX + arenaMaxX) / 2f;
        float lado = Random.value < 0.5f ? -1f : 1f;
        float x = px + lado * Random.Range(4f, 7f);
        if (x < arenaMinX + 2f || x > arenaMaxX - 2f) x = px - lado * Random.Range(4f, 7f);
        alvo = new Vector3(Mathf.Clamp(x, arenaMinX + 2f, arenaMaxX - 2f), AlturaVoo, 0f);
    }

    void Acordar()
    {
        if (portaEntrada != null) portaEntrada.SetActive(true);
        AudioManager.Tocar("rugido");
        AudioManager.Tocar("portao");
        AudioManager.MusicaChefe(true);
        if (HUD.Instance != null)
        {
            HUD.Instance.MostrarChefe("O Eco Errante · Memória Corrompida");
            HUD.Instance.AtualizarChefe(1f);
            HUD.Instance.Mensagem("As memórias da cidade tomam forma. A passagem se fecha.");
        }
        ataque = 0;
        NovoAlvo();
        Mudar(Estado.Pairar, 1.4f, "Idle");
    }

    void ProximoAtaque(Vector3 pj)
    {
        string[] seq = fase2 ? new[] { "orbes", "raizes", "mergulho", "orbes", "mergulho", "raizes" } : new[] { "orbes", "mergulho" };
        string a = seq[ataque % seq.Length];
        ataque++;
        AudioManager.Tocar("alerta");
        if (a == "orbes") Mudar(Estado.AvisoTiro, fase2 ? 0.55f : 0.75f, "Tele");
        else if (a == "mergulho") Mudar(Estado.AvisoMergulho, fase2 ? 0.5f : 0.7f, "Tele");
        else
        {
            float[] xs = { pj.x, pj.x - 3.5f, pj.x + 3.5f };
            for (int i = 0; i < 3; i++)
            {
                float x = Mathf.Clamp(xs[i], arenaMinX + 0.6f, arenaMaxX - 0.6f);
                marcas[i].transform.position = new Vector3(x, groundY + 0.12f, 0f);
                marcas[i].gameObject.SetActive(true);
            }
            Mudar(Estado.AvisoRaizes, 0.8f, "Tele");
        }
    }

    void Atirar(Vector3 de, Vector3 pj)
    {
        int n = fase2 ? 5 : 3;
        Vector2 d = (Vector2)(pj + new Vector3(0f, 0.6f, 0f) - de);
        float baseAng = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
        for (int i = 0; i < n; i++)
        {
            float ang = (baseAng + (i - (n - 1) / 2f) * 16f) * Mathf.Deg2Rad;
            var go = new GameObject("Orbe Corrompido");
            go.transform.position = de;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = orbeSprite;
            sr.sortingOrder = 9;
            var s = go.AddComponent<CrystalShard>();
            s.velocidade = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * velocidadeOrbe;
            s.raio = 0.45f;
            s.vidaUtil = 4f;
        }
        AudioManager.Tocar("orbe");
    }

    void Machucar(Vector3 centro, Vector2 tamanho)
    {
        if (colJogador == null) return;
        var area = new Bounds(centro, new Vector3(tamanho.x, tamanho.y, 10f));
        if (area.Intersects(colJogador.bounds)) PlayerHealth.Instance.TakeDamage(1, centro);
    }

    void Mudar(Estado novo, float tempo, string animacao)
    {
        estado = novo;
        timer = tempo;
        if (anim != null) anim.Play(animacao);
    }

    void LimparAtaques()
    {
        for (int i = 0; i < 3; i++) { marcas[i].gameObject.SetActive(false); raizes[i].gameObject.SetActive(false); }
    }

    void Reiniciar()
    {
        LimparAtaques();
        vida = maxHealth;
        fase2 = false;
        dir = -1;
        transform.position = inicio;
        if (portaEntrada != null) portaEntrada.SetActive(false);
        if (HUD.Instance != null) HUD.Instance.EsconderChefe();
        AudioManager.MusicaChefe(false);
        Mudar(Estado.Dormindo, 0f, "Idle");
    }

    public void TakeHit(int damage, int fromDir)
    {
        if (estado == Estado.Dormindo || estado == Estado.Fase || estado == Estado.Morto) return;
        vida -= damage;
        flash = 0.12f;
        if (HUD.Instance != null) HUD.Instance.AtualizarChefe(Mathf.Max(0f, vida / (float)maxHealth));
        if (vida <= 0) { StartCoroutine(Cair()); return; }
        if (!fase2 && vida <= maxHealth / 2)
        {
            fase2 = true;
            LimparAtaques();
            Mudar(Estado.Fase, 1.3f, "Tele");
            AudioManager.Tocar("rugido");
            if (HUD.Instance != null) HUD.Instance.Mensagem("O Eco Errante grita. Raízes rompem o chão do salão.", 2.5f);
        }
    }

    // usado ao continuar um jogo salvo em que o chefe já tinha caído
    public void RestaurarDerrotado()
    {
        estado = Estado.Morto;
        LimparAtaques();
        if (portaEntrada != null) portaEntrada.SetActive(false);
        if (portaSaida != null) portaSaida.SetActive(false);
        if (luzGlobal != null) { luzGlobal.color = new Color(1f, 0.92f, 0.84f); luzGlobal.intensity = 1.05f; }
        AudioManager.Florescer();
        Destroy(gameObject);
    }

    IEnumerator Cair()
    {
        estado = Estado.Morto;
        LimparAtaques();
        Particulas.Explodir(transform.position, new Color(1f, 0.8f, 0.6f), 40, 7f, 0.45f);
        CameraFollow.Tremer(0.4f, 0.6f);
        AudioManager.Tocar("vitoria");
        AudioManager.Tocar("portao");
        AudioManager.MusicaChefe(false);
        AudioManager.Florescer();
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (anim != null) anim.Play("Stun");
        if (PlayerSeiva.Instance != null) PlayerSeiva.Instance.Add(seivaDrop);
        if (portaEntrada != null) portaEntrada.SetActive(false);
        if (portaSaida != null) portaSaida.SetActive(false);
        if (HUD.Instance != null)
        {
            HUD.Instance.EsconderChefe();
            HUD.Instance.Mensagem("O Eco Errante se desfaz. Por um instante, a cidade lembra de como era.", 5f);
        }
        float t = 0f;
        while (t < 1.5f)
        {
            t += Time.deltaTime;
            float k = t / 1.5f;
            if (sprite != null) sprite.color = new Color(1f, 0.85f, 0.7f, 1f - k);
            transform.localScale = Vector3.one * (1f + 0.3f * k);
            yield return null;
        }
        if (sprite != null) sprite.enabled = false;
        if (luzGlobal != null)
        {
            Color c0 = luzGlobal.color; float i0 = luzGlobal.intensity;
            Color c1 = new Color(1f, 0.92f, 0.84f); float i1 = 1.05f;
            t = 0f;
            while (t < 3f)
            {
                t += Time.deltaTime;
                luzGlobal.color = Color.Lerp(c0, c1, t / 3f);
                luzGlobal.intensity = Mathf.Lerp(i0, i1, t / 3f);
                yield return null;
            }
        }
        Destroy(gameObject);
    }
}
