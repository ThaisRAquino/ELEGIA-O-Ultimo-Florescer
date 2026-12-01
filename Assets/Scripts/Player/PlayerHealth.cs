using System;
using System.Collections;
using UnityEngine;

// ELEGIA - energia vital do Nilo: dano, invulnerabilidade, queda no abismo e retorno ao santuário.
[RequireComponent(typeof(PlayerController))]
public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    public int maxHealth = 4;
    public float invulnerableTime = 1f;   // tempo protegido depois de levar dano
    public float abyssY = -9f;            // abaixo desta altura o Nilo caiu no abismo
    public Vector2 knockback = new Vector2(8.5f, 13f);

    public int Current { get; private set; }
    public bool IsDead { get; private set; }
    public event Action Changed;          // avisa o HUD quando a energia muda

    PlayerController controle;
    Rigidbody2D rb;
    BoxCollider2D caixa;
    SpriteRenderer sprite;
    Vector3 respawnPoint;                 // último santuário usado (ou o ponto inicial)
    Vector3 lastSafe;                     // último chão firme, para voltar depois de cair
    float safeTimer, invul, abyssGuard;

    void Awake()
    {
        Instance = this;
        controle = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
        caixa = GetComponent<BoxCollider2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        Current = maxHealth;
        respawnPoint = lastSafe = transform.position;
    }

    void Update()
    {
        if (IsDead) return;
        invul -= Time.deltaTime;

        // pisca enquanto está invulnerável
        if (sprite != null)
        {
            bool apagado = invul > 0f && Mathf.FloorToInt(Time.time * 14f) % 2 == 0;
            sprite.color = apagado ? new Color(1f, 1f, 1f, 0.3f) : (controle.IsDodging ? new Color(1f, 1f, 1f, 0.55f) : Color.white);
        }

        // guarda o último chão firme
        // só vale como chão firme se houver chão bem embaixo do centro do Nilo, conferido agora
        var chao = controle.IsClimbing ? null : ChaoEmbaixo();
        if (chao != null) pisouNoEco = chao.GetComponent<EchoPlatform>() != null;
        // plataforma de eco não conta como chão firme: ela some quando a visão acaba
        if (chao != null && !pisouNoEco && invul <= 0f)
        {
            safeTimer += Time.deltaTime;
            if (safeTimer > 0.25f) lastSafe = transform.position;
        }
        else safeTimer = 0f;

        // a guarda evita contar a mesma queda mais de uma vez enquanto a física reposiciona o Nilo
        abyssGuard -= Time.deltaTime;
        if (abyssGuard <= 0f && transform.position.y < abyssY) CairNoAbismo();
    }

    bool pisouNoEco;   // o último chão tocado foi uma plataforma de eco

    Collider2D ChaoEmbaixo()
    {
        Bounds b = caixa.bounds;
        Vector2 pes = new Vector2(b.center.x, b.min.y);
        return Physics2D.OverlapBox(pes, new Vector2(0.12f, 0.1f), 0f, controle.groundLayer);
    }

    public void TakeDamage(int amount, Vector2 from) { TakeDamage(amount, from, 1f); }

    // empurrao: 1 = golpe normal; projeteis empurram menos, para nao jogar o Nilo num fosso
    public void TakeDamage(int amount, Vector2 from, float empurrao)
    {
        if (IsDead || invul > 0f || controle.IsDodging) return;
        AudioManager.Tocar("dano");
        Particulas.Explodir(transform.position + new Vector3(0f, 0.5f, 0f), new Color(1f, 0.4f, 0.45f), 9, 4.5f, 0.3f);
        CameraFollow.Tremer(0.22f, 0.25f);
        Current = Mathf.Max(0, Current - amount);
        Changed?.Invoke();
        if (Current <= 0) { StartCoroutine(Morrer()); return; }
        invul = invulnerableTime;
        float lado = transform.position.x < from.x ? -1f : 1f;
        controle.Knockback(new Vector2(lado * knockback.x * empurrao, knockback.y * Mathf.Max(0.5f, empurrao)), 0.25f * Mathf.Max(0.4f, empurrao));
    }

    void CairNoAbismo()
    {
        abyssGuard = 0.5f;
        CameraFollow.Tremer(0.2f, 0.25f);
        AudioManager.Tocar("dano");
        // caiu porque a ponte de eco sumiu: volta para a beira firme mais próxima, sem perder folha
        if (pisouNoEco)
        {
            pisouNoEco = false;
            if (HUD.Instance != null) HUD.Instance.Mensagem("O eco se desfez. Nilo volta para a beira firme.", 2.5f);
        }
        else
        {
            Current = Mathf.Max(0, Current - 1);
            Changed?.Invoke();
            if (Current <= 0) { StartCoroutine(Morrer()); return; }
        }
        Particulas.Explodir(lastSafe + new Vector3(0f, 0.6f, 0f), new Color(0.75f, 0.7f, 1f), 14, 3.5f, 0.3f);
        rb.linearVelocity = Vector2.zero;
        rb.position = lastSafe;
        transform.position = lastSafe;
        invul = invulnerableTime;
    }

    public void SetRespawn(Vector3 ponto) { respawnPoint = ponto; }
    public Vector3 RespawnPoint { get { return respawnPoint; } }

    // usado ao continuar um jogo salvo: o Nilo acorda no santuário, com a energia que tinha
    public void Restaurar(int maximo, Vector3 ponto)
    {
        maxHealth = maximo;
        Current = maximo;
        respawnPoint = lastSafe = ponto;
        transform.position = ponto;
        rb.position = ponto;
        rb.linearVelocity = Vector2.zero;
        Changed?.Invoke();
    }

    public void Heal(int n)
    {
        Current = Mathf.Min(maxHealth, Current + n);
        Changed?.Invoke();
    }

    public void IncreaseMax(int n)
    {
        maxHealth += n;
        Current = maxHealth;
        Changed?.Invoke();
    }

    public void HealFull()
    {
        Current = maxHealth;
        Changed?.Invoke();
    }

    IEnumerator Morrer()
    {
        IsDead = true;
        AudioManager.Tocar("morte");
        controle.enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        if (sprite != null) sprite.color = new Color(1f, 1f, 1f, 0.3f);
        if (HUD.Instance != null)
        {
            HUD.Instance.Fade(1f, 0.7f);
            HUD.Instance.Mensagem("A luz de Nilo se apaga...", 2f);
        }
        yield return new WaitForSeconds(1.6f);

        // retorno ao último Santuário de Raízes (decisão 24.3)
        transform.position = respawnPoint;
        rb.position = respawnPoint;
        lastSafe = respawnPoint;
        Current = maxHealth;
        Changed?.Invoke();
        rb.simulated = true;
        controle.enabled = true;
        invul = invulnerableTime;
        IsDead = false;
        if (HUD.Instance != null)
        {
            HUD.Instance.Fade(0f, 0.7f);
            HUD.Instance.Mensagem("Nilo retorna ao último Santuário de Raízes.");
        }
    }
}
