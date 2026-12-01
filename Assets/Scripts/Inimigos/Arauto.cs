using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// ELEGIA - O Arauto, guardião corrompido do Bosque Esquecido (chefe do Capítulo I).
// Decisões 24.2 e 24.7: padrões identificáveis, todo ataque tem aviso, duas fases.
//   Investida: recua e treme, depois corre até a parede e fica tonto (hora de atacar).
//   Salto: agacha, salta até onde o Nilo está e solta duas ondas pelo chão.
//   Raízes (só na fase 2): marcas vermelhas no chão viram espinhos.
public class Arauto : MonoBehaviour, IDamageable
{
    [Header("Arena (posições no mundo)")]
    public float arenaMinX;
    public float arenaMaxX;
    public float groundY;
    public GameObject portaEntrada;   // fecha quando a luta começa
    public GameObject portaSaida;     // abre quando o Arauto cai

    [Header("Vida")]
    public int maxHealth = 20;
    public int seivaDrop = 3;

    [Header("Ataques")]
    public float chargeSpeed = 15f;
    public float chargeSpeedFase2 = 19f;
    public float jumpHeight = 5.5f;
    public float waveSpeed = 8f;
    public Vector2 corpo = new Vector2(1.8f, 2f);   // tamanho da área que machuca

    [Header("Partes")]
    public Animator anim;
    public SpriteRenderer sprite;
    public Sprite marcaSprite, raizSprite, ondaSprite;
    public Light2D luzGlobal;         // o bosque clareia quando o Arauto cai (decisão 24.10)

    enum Estado { Dormindo, Parado, AvisoInvestida, Investida, Tonto, AvisoSalto, Salto, AvisoRaizes, Raizes, Fase, Morto }
    Estado estado = Estado.Dormindo;
    int vida, dir = -1, ataque;
    bool fase2;
    float timer, flash, saltoDe, saltoPara;
    Vector3 inicio;
    Collider2D colJogador;

    SpriteRenderer[] marcas = new SpriteRenderer[3];
    SpriteRenderer[] raizes = new SpriteRenderer[3];
    SpriteRenderer[] ondas = new SpriteRenderer[2];
    int[] ondaDir = new int[2];
    float[] ondaTempo = new float[2];

    float Meia { get { return corpo.x / 2f; } }

    void Awake()
    {
        vida = maxHealth;
        inicio = transform.position;
        for (int i = 0; i < 3; i++)
        {
            marcas[i] = NovoEfeito("Marca de Raiz", marcaSprite, 5);
            raizes[i] = NovoEfeito("Raiz do Arauto", raizSprite, 9);
        }
        for (int i = 0; i < 2; i++) ondas[i] = NovoEfeito("Onda do Arauto", ondaSprite, 9);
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
        if (anim != null) anim.Play("Sleep");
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
            sprite.color = flash > 0f ? new Color(1f, 0.55f, 0.55f) : (fase2 ? new Color(1f, 0.86f, 0.74f) : Color.white);

        // se o Nilo morrer, a luta recomeça do zero
        if (estado != Estado.Dormindo && jogador.IsDead) { Reiniciar(); return; }

        timer -= Time.deltaTime;
        switch (estado)
        {
            case Estado.Dormindo:
                if (!jogador.IsDead && pj.x > arenaMinX + 0.6f && pj.x < arenaMaxX - 0.6f && pj.y < groundY + 6f) Acordar();
                break;

            case Estado.Parado:
                dir = pj.x < p.x ? -1 : 1;
                if (timer <= 0f) ProximoAtaque(pj);
                break;

            case Estado.AvisoInvestida:
                if (timer <= 0f) Mudar(Estado.Investida, 10f, "Charge");
                break;

            case Estado.Investida:
                p.x += dir * (fase2 ? chargeSpeedFase2 : chargeSpeed) * Time.deltaTime;
                bool bateu = false;
                if (p.x <= arenaMinX + Meia) { p.x = arenaMinX + Meia; bateu = true; }
                if (p.x >= arenaMaxX - Meia) { p.x = arenaMaxX - Meia; bateu = true; }
                if (bateu) { Mudar(Estado.Tonto, fase2 ? 0.9f : 1.1f, "Stun"); AudioManager.Tocar("impacto"); CameraFollow.Tremer(0.3f, 0.3f); }
                break;

            case Estado.Tonto:
                if (timer <= 0f) Mudar(Estado.Parado, 0.5f, "Idle");
                break;

            case Estado.AvisoSalto:
                if (timer <= 0f)
                {
                    saltoDe = p.x;
                    saltoPara = Mathf.Clamp(pj.x, arenaMinX + Meia, arenaMaxX - Meia);
                    Mudar(Estado.Salto, 0.7f, "Jump");
                }
                break;

            case Estado.Salto:
                float s = Mathf.Clamp01(1f - timer / 0.7f);
                p.x = Mathf.Lerp(saltoDe, saltoPara, s);
                p.y = groundY + jumpHeight * 4f * s * (1f - s);
                if (timer <= 0f)
                {
                    p.y = groundY;
                    SoltarOndas(p.x);
                    AudioManager.Tocar("impacto"); CameraFollow.Tremer(0.3f, 0.3f);
                    Mudar(Estado.Parado, fase2 ? 0.7f : 1f, "Idle");
                }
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
                    Mudar(Estado.Raizes, 0.5f, "RootTele");
                    AudioManager.Tocar("impacto"); CameraFollow.Tremer(0.3f, 0.3f);
                }
                break;

            case Estado.Raizes:
                for (int i = 0; i < 3; i++)
                    Machucar(raizes[i].transform.position + new Vector3(0f, 0.85f, 0f), new Vector2(0.7f, 1.7f));
                if (timer <= 0f)
                {
                    for (int i = 0; i < 3; i++) raizes[i].gameObject.SetActive(false);
                    Mudar(Estado.Parado, 0.7f, "Idle");
                }
                break;

            case Estado.Fase:
                if (timer <= 0f) Mudar(Estado.Parado, 0.6f, "Idle");
                break;
        }
        transform.position = p;
        if (sprite != null) sprite.flipX = dir < 0;

        // o corpo do Arauto só machuca enquanto ele ataca em movimento (investida e salto);
        // parado, avisando ou tonto ele pode ser tocado, para o Nilo nunca ficar preso sem saída
        if (estado == Estado.Investida || estado == Estado.Salto)
            Machucar(p + new Vector3(0f, corpo.y / 2f, 0f), corpo);

        AtualizarOndas();
    }

    void Acordar()
    {
        if (portaEntrada != null) portaEntrada.SetActive(true);
        AudioManager.Tocar("rugido");
        AudioManager.Tocar("portao");
        AudioManager.MusicaChefe(true);
        if (HUD.Instance != null)
        {
            HUD.Instance.MostrarChefe("O Arauto · Guardião Corrompido");
            HUD.Instance.AtualizarChefe(1f);
            HUD.Instance.Mensagem("O Arauto desperta. A passagem se fecha.");
        }
        ataque = 0;
        Mudar(Estado.Parado, 1.4f, "Idle");
    }

    void ProximoAtaque(Vector3 pj)
    {
        // fase 1: investida, salto. fase 2: investida, raízes, salto, raízes.
        string[] seq = fase2 ? new[] { "investida", "raizes", "salto", "raizes" } : new[] { "investida", "salto" };
        string a = seq[ataque % seq.Length];
        ataque++;
        AudioManager.Tocar("alerta");
        if (a == "investida") Mudar(Estado.AvisoInvestida, fase2 ? 0.55f : 0.7f, "ChargeTele");
        else if (a == "salto") Mudar(Estado.AvisoSalto, 0.5f, "JumpTele");
        else
        {
            float[] xs = { pj.x, pj.x - 3.5f, pj.x + 3.5f };
            for (int i = 0; i < 3; i++)
            {
                float x = Mathf.Clamp(xs[i], arenaMinX + 0.6f, arenaMaxX - 0.6f);
                marcas[i].transform.position = new Vector3(x, groundY + 0.12f, 0f);
                marcas[i].gameObject.SetActive(true);
            }
            Mudar(Estado.AvisoRaizes, 0.8f, "RootTele");
        }
    }

    void SoltarOndas(float x)
    {
        for (int i = 0; i < 2; i++)
        {
            ondaDir[i] = i == 0 ? -1 : 1;
            ondaTempo[i] = 1.3f;
            ondas[i].transform.position = new Vector3(x, groundY, 0f);
            ondas[i].flipX = ondaDir[i] < 0;
            ondas[i].gameObject.SetActive(true);
        }
    }

    void AtualizarOndas()
    {
        for (int i = 0; i < 2; i++)
        {
            if (!ondas[i].gameObject.activeSelf) continue;
            ondaTempo[i] -= Time.deltaTime;
            Vector3 o = ondas[i].transform.position;
            o.x += ondaDir[i] * waveSpeed * Time.deltaTime;
            ondas[i].transform.position = o;
            if (ondaTempo[i] <= 0f || o.x < arenaMinX || o.x > arenaMaxX) { ondas[i].gameObject.SetActive(false); continue; }
            Machucar(o + new Vector3(0f, 0.3f, 0f), new Vector2(0.6f, 0.6f));
        }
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
        for (int i = 0; i < 2; i++) ondas[i].gameObject.SetActive(false);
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
        Mudar(Estado.Dormindo, 0f, "Sleep");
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
            // segunda fase: fica um instante invulnerável, depois ataca mais rápido e usa as raízes
            fase2 = true;
            LimparAtaques();
            Vector3 p = transform.position;
            p.y = groundY;
            transform.position = p;
            Mudar(Estado.Fase, 1.3f, "Phase");
            AudioManager.Tocar("rugido");
            if (HUD.Instance != null) HUD.Instance.Mensagem("A Corrupção toma conta do Arauto.", 2.5f);
        }
    }

    public bool Caiu { get { return estado == Estado.Morto; } }

    // usado ao continuar um jogo salvo em que o Arauto já tinha caído
    public void RestaurarDerrotado()
    {
        estado = Estado.Morto;
        LimparAtaques();
        if (portaEntrada != null) portaEntrada.SetActive(false);
        if (portaSaida != null) portaSaida.SetActive(false);
        if (luzGlobal != null)
        {
            luzGlobal.color = new Color(0.86f, 0.93f, 0.84f);
            luzGlobal.intensity = 1.05f;
        }
        AudioManager.Florescer();
        Destroy(gameObject);
    }

    IEnumerator Cair()
    {
        estado = Estado.Morto;
        LimparAtaques();
        Particulas.Explodir(transform.position + new Vector3(0f, 1f, 0f), new Color(0.62f, 1f, 0.72f), 40, 7f, 0.45f);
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
            HUD.Instance.Mensagem("O Arauto se desfaz em folhas. O bosque volta a respirar.", 5f);
        }

        // a corrupção se desfaz em luz verde
        float t = 0f;
        while (t < 1.2f)
        {
            t += Time.deltaTime;
            float k = t / 1.2f;
            if (sprite != null) sprite.color = new Color(0.6f, 1f, 0.7f, 1f - k);
            transform.localScale = Vector3.one * (1f + 0.25f * k);
            yield return null;
        }
        if (sprite != null) sprite.enabled = false;

        // o bosque clareia
        if (luzGlobal != null)
        {
            Color c0 = luzGlobal.color; float i0 = luzGlobal.intensity;
            Color c1 = new Color(0.86f, 0.93f, 0.84f); float i1 = 1.05f;
            t = 0f;
            while (t < 3f)
            {
                t += Time.deltaTime;
                luzGlobal.color = Color.Lerp(c0, c1, t / 3f);
                luzGlobal.intensity = Mathf.Lerp(i0, i1, t / 3f);
                yield return null;
            }
        }
        // a recompensa do guardião: a Onda de Seiva
        if (PlayerCombat.Instance != null && !PlayerCombat.Instance.hasWave) PlayerCombat.Instance.GiveWave();
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(arenaMinX, groundY, 0f), new Vector3(arenaMinX, groundY + 6f, 0f));
        Gizmos.DrawLine(new Vector3(arenaMaxX, groundY, 0f), new Vector3(arenaMaxX, groundY + 6f, 0f));
    }
}
