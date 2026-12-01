using System;
using UnityEngine;

// ELEGIA - a Seiva do Nilo: quantidade guardada, Absorção da Seiva (E) e cura (segurar Q).
[RequireComponent(typeof(PlayerController))]
public class PlayerSeiva : MonoBehaviour
{
    public static PlayerSeiva Instance { get; private set; }

    [Header("Absorção da Seiva")]
    public float absorbRadius = 3.6f;
    public float absorbCooldown = 0.45f;
    public SpriteRenderer pulso;          // anel que se expande ao absorver

    [Header("Cura (decisão 24.8: recuperação controlada)")]
    public int healCost = 3;              // Seiva gasta por folha
    public float healHold = 1.1f;         // tempo segurando o botão de cura

    public int Amount { get; private set; }
    public event Action Changed;

    PlayerController controle;
    PlayerHealth vida;
    Rigidbody2D rb;
    float cd, pulsoT, curaT, avisoCd;
    const float PulsoDuracao = 0.45f;

    void Awake()
    {
        Instance = this;
        controle = GetComponent<PlayerController>();
        vida = GetComponent<PlayerHealth>();
        rb = GetComponent<Rigidbody2D>();
        if (pulso != null) pulso.enabled = false;
    }

    public void Add(int n)
    {
        Amount += n;
        Changed?.Invoke();
    }

    public bool Spend(int n)
    {
        if (Amount < n) return false;
        Amount -= n;
        Changed?.Invoke();
        return true;
    }

    void Update()
    {
        if (Narrativa.Bloqueando) { PararCura(); return; }   // texto na tela: o Nilo não age
        if (vida != null && vida.IsDead) { PararCura(); return; }
        cd -= Time.deltaTime;
        avisoCd -= Time.deltaTime;

        // ----- Absorção: puxa os fragmentos próximos -----
        if (Controles.Apertou(Controles.Acao.Absorver) && cd <= 0f)
        {
            cd = absorbCooldown;
            pulsoT = PulsoDuracao;
            AudioManager.Tocar("absorver");
            foreach (var f in SeivaFragment.Todos)
                if (f != null && Vector2.Distance(f.transform.position, transform.position) <= absorbRadius)
                    f.PuxarPara(transform);
        }
        if (pulso != null)
        {
            pulsoT -= Time.deltaTime;
            pulso.enabled = pulsoT > 0f;
            if (pulsoT > 0f)
            {
                float k = 1f - pulsoT / PulsoDuracao;
                pulso.transform.localScale = Vector3.one * (absorbRadius * k);   // o desenho tem 2 unidades de diâmetro
                pulso.color = new Color(1f, 1f, 1f, 1f - k);
            }
        }

        // dica, uma vez: Nilo ferido e com Seiva bastante para se curar
        if (!dicaMostrada && vida != null && vida.Current < vida.maxHealth && Amount >= healCost && HUD.Instance != null)
        {
            dicaMostrada = true;
            HUD.Instance.Mensagem("Nilo está ferido. Segure " + Controles.Texto(Controles.Acao.Curar) + " parado para curar com " + healCost + " de Seiva.", 5f);
        }

        // ----- Cura: segurar o botão parado no chão -----
        bool parado = controle.IsGrounded && !controle.IsClimbing && !controle.IsDodging && Mathf.Abs(rb.linearVelocity.x) < 0.5f;
        bool segurando = Controles.Segurando(Controles.Acao.Curar);
        if (Controles.Apertou(Controles.Acao.Curar)) toqueT = 0f;
        if (segurando) toqueT += Time.deltaTime;

        bool carregando = false;
        if (segurando && vida != null)
        {
            if (vida.Current >= vida.maxHealth) Aviso("A energia vital de Nilo está completa.");
            else if (Amount < healCost) Aviso("Curar custa " + healCost + " de Seiva. Você tem " + Amount + ".");
            else if (!parado) Aviso("Fique parado no chão para curar.");
            else
            {
                carregando = true;
                curaT += Time.deltaTime;
                if (curaT >= healHold)
                {
                    curaT = 0f;
                    Spend(healCost);
                    vida.Heal(1);
                    AudioManager.Tocar("cura");
                    pulsoT = PulsoDuracao;
                    Particulas.Explodir(transform.position + new Vector3(0f, 0.6f, 0f), CorDaCura, 26, 5f, 0.4f);
                    CameraFollow.Tremer(0.08f, 0.15f);
                    flash = 1f;
                }
            }
        }
        // soltou cedo demais: ensina que é preciso segurar
        if (Controles.Soltou(Controles.Acao.Curar) && curaT > 0f && curaT < healHold * 0.5f && toqueT < 0.3f)
            Aviso("Segure " + Controles.Curto(Controles.Acao.Curar) + " até o anel de luz se fechar.");
        if (!carregando) curaT = Mathf.Max(0f, curaT - Time.deltaTime * 3f);

        DesenharCura(carregando);
    }

    static bool dicaMostrada;
    static readonly Color CorDaCura = new Color(0.55f, 1f, 0.62f);
    SpriteRenderer aura, nucleo;
    UnityEngine.Rendering.Universal.Light2D luz;
    float luzBase, faiscaT, flash, toqueT, somT;

    void CriarAura()
    {
        Sprite anel = pulso != null ? pulso.sprite : null;
        Sprite brilho = Particulas.Instance != null ? Particulas.Instance.brilho : null;
        if (anel != null)
        {
            var go = new GameObject("Aura da Cura");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            aura = go.AddComponent<SpriteRenderer>();
            aura.sprite = anel;
            aura.sortingOrder = 24;
            aura.enabled = false;
        }
        if (brilho != null)
        {
            var go = new GameObject("Brilho da Cura");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            nucleo = go.AddComponent<SpriteRenderer>();
            nucleo.sprite = brilho;
            nucleo.sortingOrder = 23;
            nucleo.enabled = false;
        }
        foreach (var l in GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>())
            if (l.lightType == UnityEngine.Rendering.Universal.Light2D.LightType.Point) { luz = l; luzBase = l.intensity; break; }
    }

    // anel de luz que se fecha em volta do Nilo enquanto o botão está seguro; ao fechar, a folha volta
    void DesenharCura(bool carregando)
    {
        if (aura == null && nucleo == null) CriarAura();
        float k = Mathf.Clamp01(curaT / healHold);
        flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime * 2.5f);
        bool visivel = k > 0.01f || flash > 0.01f;
        if (aura != null)
        {
            aura.enabled = visivel;
            float escala = Mathf.Lerp(1.6f, 0.45f, k * k) + flash * 1.2f;
            aura.transform.localScale = Vector3.one * escala;
            aura.transform.Rotate(0f, 0f, Time.deltaTime * 120f);
            aura.color = new Color(CorDaCura.r, CorDaCura.g, CorDaCura.b, Mathf.Max(0.25f + 0.75f * k, flash));
        }
        if (nucleo != null)
        {
            nucleo.enabled = visivel;
            float pulsar = 1f + 0.12f * Mathf.Sin(Time.time * 18f);
            nucleo.transform.localScale = Vector3.one * (0.6f + 2.2f * k + flash * 3f) * pulsar;
            nucleo.color = new Color(CorDaCura.r, CorDaCura.g, CorDaCura.b, 0.5f * k + 0.6f * flash);
        }
        if (luz != null) luz.intensity = luzBase + 1.6f * k + 2f * flash;

        if (carregando)
        {
            // faíscas de Seiva correm para o Nilo
            faiscaT -= Time.deltaTime;
            if (faiscaT <= 0f)
            {
                faiscaT = 0.05f;
                Particulas.Sugar(transform.position + new Vector3(0f, 0.55f, 0f), CorDaCura, 1.8f);
            }
            somT -= Time.deltaTime;
            if (somT <= 0f) { somT = 0.3f; AudioManager.Tocar("absorver"); }
        }
        else somT = 0f;
    }

    void PararCura()
    {
        curaT = 0f;
        if (aura != null) aura.enabled = false;
        if (nucleo != null) nucleo.enabled = false;
        if (luz != null) luz.intensity = luzBase;
    }

    void Aviso(string texto)
    {
        if (avisoCd > 0f || HUD.Instance == null) return;
        avisoCd = 3f;
        HUD.Instance.Mensagem(texto, 2.5f);
    }
}
