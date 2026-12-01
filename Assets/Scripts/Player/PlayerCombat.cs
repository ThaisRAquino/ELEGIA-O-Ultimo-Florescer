using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

// ELEGIA - combate do Nilo (decisões 24.1 e 24.7).
//   Lâmina de Seiva: botão esquerdo do mouse, J ou X. Clicar em sequência encadeia um combo de três golpes;
//   o terceiro é mais largo, mais forte e avança o Nilo.
//   Onda de Seiva: botão direito do mouse ou L. Projétil que atravessa inimigos e gasta Seiva.
// O Nilo começa sem a lâmina (BladePickup) e ganha a Onda ao derrotar o Arauto.
[RequireComponent(typeof(PlayerController))]
public class PlayerCombat : MonoBehaviour
{
    public static PlayerCombat Instance { get; private set; }

    public bool hasBlade;
    public bool hasWave;

    [Header("Combo de três golpes")]
    public float[] tempos = { 0.24f, 0.24f, 0.34f };
    public int[] danos = { 1, 1, 2 };
    public Vector2[] alcances = { new Vector2(1.6f, 1.4f), new Vector2(1.6f, 1.4f), new Vector2(2.3f, 1.7f) };
    public float janelaCombo = 0.35f;    // tempo para emendar o próximo golpe
    public float pausaFinal = 0.3f;      // descanso depois do terceiro golpe
    public float avancoFinal = 7f;       // impulso do terceiro golpe
    public SpriteRenderer corte;         // arco de luz do golpe

    [Header("Onda de Seiva")]
    public Sprite ondaSprite;
    public int custoOnda = 2;
    public int danoOnda = 2;
    public float recargaOnda = 0.5f;

    public bool IsAttacking { get { return atk > 0f; } }

    PlayerController controle;
    PlayerHealth vida;
    PlayerSeiva seiva;
    Rigidbody2D rb;
    float atk, cd, cdOnda, comboTimer, avisoCd;
    int passo, ultimo, dir = 1;
    bool fila;
    readonly HashSet<IDamageable> atingidos = new HashSet<IDamageable>();

    void Awake()
    {
        Instance = this;
        controle = GetComponent<PlayerController>();
        vida = GetComponent<PlayerHealth>();
        seiva = GetComponent<PlayerSeiva>();
        rb = GetComponent<Rigidbody2D>();
        if (corte != null) corte.enabled = false;
    }

    public Sprite iconeOnda;   // desenho mostrado na tela de habilidade nova
    public void GiveBlade() { hasBlade = true; }

    public void GiveWave()
    {
        hasWave = true;
        AudioManager.Tocar("lamina");
        if (HUD.Instance != null)
            Narrativa.MostrarHabilidade(iconeOnda, "Onda de Seiva",
                "O Arauto deixou para trás um eco da sua força. Nilo agora lança uma onda de Seiva que atravessa os inimigos.",
                "Lançar: " + Controles.Texto(Controles.Acao.Onda) + "   ·   custa " + custoOnda + " de Seiva");
    }

    void Update()
    {
        if (Narrativa.Bloqueando) return;   // texto na tela: o Nilo não age
        cd -= Time.deltaTime;
        cdOnda -= Time.deltaTime;
        avisoCd -= Time.deltaTime;
        bool morto = vida != null && vida.IsDead;
        bool livre = !morto && !controle.IsDodging && !controle.IsClimbing;

        // ----- Lâmina de Seiva -----
        bool apertou = Controles.Apertou(Controles.Acao.Atacar);
        if (apertou && livre)
        {
            if (!hasBlade) Aviso("Nilo ainda não tem uma arma.");
            else if (atk > 0f) fila = true;                       // guarda o clique para emendar o próximo golpe
            else if (cd <= 0f) Iniciar(comboTimer > 0f && ultimo < 3 ? ultimo + 1 : 1);
        }

        if (atk > 0f && !morto)
        {
            atk -= Time.deltaTime;
            float duracao = tempos[passo - 1];
            float k = Mathf.Clamp01(1f - atk / duracao);
            DesenharCorte(k);
            if (k < 0.65f) Golpear();
            if (atk <= 0f) Terminar();
        }
        else
        {
            atk = 0f;
            if (corte != null) corte.enabled = false;
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f) ultimo = 0;
        }
        controle.AnimAction = atk > 0f ? passo : 0;

        // ----- Onda de Seiva -----
        bool onda = Controles.Apertou(Controles.Acao.Onda);
        if (onda && livre && hasWave && cdOnda <= 0f)
        {
            if (seiva != null && seiva.Spend(custoOnda)) LancarOnda();
            else Aviso("A Onda de Seiva custa " + custoOnda + " de Seiva.");
        }
    }

    void Iniciar(int n)
    {
        passo = n;
        atk = tempos[n - 1];
        dir = controle.Facing;
        fila = false;
        atingidos.Clear();
        AudioManager.Tocar(n == 3 ? "corte_forte" : "corte");
        if (n == 3 && rb != null) rb.linearVelocity = new Vector2(dir * avancoFinal, rb.linearVelocity.y);
    }

    void Terminar()
    {
        atk = 0f;
        if (passo >= 3)
        {
            // fim do combo: pequena pausa antes de recomeçar
            cd = pausaFinal;
            comboTimer = 0f;
            ultimo = 0;
            fila = false;
        }
        else
        {
            ultimo = passo;
            comboTimer = janelaCombo;
            if (fila) Iniciar(passo + 1);
        }
    }

    void DesenharCorte(float k)
    {
        if (corte == null) return;
        bool final = passo == 3;
        bool invertido = passo == 2;                               // o segundo golpe sobe em vez de descer
        float de = invertido ? -28f : 28f, ate = -de;
        corte.enabled = true;
        corte.flipX = dir < 0;
        corte.flipY = invertido;
        corte.transform.localPosition = new Vector3(dir * ((final ? 0.8f : 0.55f) + 0.25f * k), 0.12f, 0f);
        corte.transform.localRotation = Quaternion.Euler(0f, 0f, dir * Mathf.Lerp(de, ate, k));
        corte.transform.localScale = Vector3.one * ((final ? 1.35f : 0.9f) + 0.25f * k);
        corte.color = final ? new Color(1f, 0.95f, 0.72f, 1f - k * k) : new Color(1f, 1f, 1f, 1f - k * k);
    }

    void Golpear()
    {
        Vector2 tamanho = alcances[passo - 1];
        Vector2 centro = (Vector2)transform.position + new Vector2(dir * (0.15f + tamanho.x / 2f), 0.1f);
        var cols = Physics2D.OverlapBoxAll(centro, tamanho, 0f);
        foreach (var c in cols)
        {
            var alvo = c.GetComponentInParent<IDamageable>();
            if (alvo != null && atingidos.Add(alvo))
            {
                alvo.TakeHit(danos[passo - 1], dir);
                AudioManager.Tocar("acerto");
                Particulas.Explodir(c.ClosestPoint(centro), new Color(1f, 0.95f, 0.75f), passo == 3 ? 10 : 6, 5f, 0.28f);
                CameraFollow.Tremer(passo == 3 ? 0.14f : 0.07f, 0.12f);
            }
        }
    }

    void LancarOnda()
    {
        cdOnda = recargaOnda;
        int d = controle.Facing;
        var go = new GameObject("Onda de Seiva");
        go.transform.position = transform.position + new Vector3(d * 0.6f, 0.15f, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = ondaSprite;
        sr.flipX = d < 0;
        sr.sortingOrder = 12;
        var luz = go.AddComponent<Light2D>();
        luz.lightType = Light2D.LightType.Point;
        luz.color = new Color(0.7f, 1f, 0.75f);
        luz.intensity = 1.1f;
        luz.pointLightInnerRadius = 0.2f;
        luz.pointLightOuterRadius = 3f;
        var w = go.AddComponent<SeivaWave>();
        w.dir = d;
        w.damage = danoOnda;
        w.ground = controle.groundLayer;
        AudioManager.Tocar("onda_seiva");
    }

    void Aviso(string texto)
    {
        if (avisoCd > 0f || HUD.Instance == null) return;
        avisoCd = 3f;
        HUD.Instance.Mensagem(texto, 2.5f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + new Vector3(0.95f, 0.1f, 0f), new Vector3(1.6f, 1.4f, 0f));
    }
}
