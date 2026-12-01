using UnityEngine;
using UnityEngine.InputSystem;

// ELEGIA - movimento do Nilo: andar, correr, pular e escalar.
// Os valores vêm do protótipo do navegador (1 bloco de 20 px = 1 unidade da Unity).
// Coloque este script no objeto "Nilo", que precisa de Rigidbody2D e BoxCollider2D.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 5.75f;
    public float runSpeed = 9.25f;
    public float groundAcceleration = 14f;
    public float airAcceleration = 8f;

    [Header("Pulo")]
    public float jumpSpeed = 23.5f;
    public float jumpCutSpeed = 9f;      // velocidade ao soltar o botão cedo (pulo curto)
    public float coyoteTime = 0.1f;      // tolerância depois de sair da borda
    public float jumpBufferTime = 0.12f; // tolerância ao apertar um pouco antes de tocar o chão
    public float gravityScale = 7.65f;
    public float maxFallSpeed = 21f;
    public float fallGravityMultiplier = 0.72f;   // na descida a gravidade é menor: dá tempo de mirar a plataforma

    [Header("Escalada")]
    public float climbSpeed = 4.5f;
    public float climbSideSpeed = 2.75f;
    public float climbJumpSpeed = 20f;
    public GameObject climbHint;         // setinha que aparece quando dá para escalar

    [Header("Esquiva (Ctrl ou botão direito do mouse)")]
    public float dodgeSpeed = 17f;
    public float dodgeTime = 0.26f;
    public float dodgeCooldown = 0.7f;

    [Header("Impulso Vital (segundo salto no ar)")]
    public bool hasImpulse;              // habilidade ganha no Capítulo II
    public float impulseSpeed = 20f;
    public Sprite impulseSprite;         // anel que aparece sob os pés

    [Header("Chão")]
    public LayerMask groundLayer;        // marque a camada "Ground" no Inspector
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);

    public bool IsGrounded { get; private set; }
    public bool IsClimbing { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsDodging { get { return dodgeTimer > 0f; } }   // durante a esquiva o Nilo não leva dano
    public int Facing { get; private set; } = 1;
    [HideInInspector] public int AnimAction;   // golpe em andamento (1, 2 ou 3), informado pelo PlayerCombat

    Rigidbody2D rb;
    BoxCollider2D box;
    Animator animator;       // fica no objeto filho "Visual"
    SpriteRenderer sprite;   // idem

    float coyoteTimer, jumpBufferTimer, noGrabTimer, controlLock, dodgeTimer, dodgeCd;
    int dodgeDir = 1;
    bool airDodged;
    bool impulseUsed;
    bool jumping;
    int climbablesTouching;        // quantas raízes escaláveis o Nilo está tocando
    Collider2D currentClimbable;   // a raiz em que ele está agora

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        animator = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        rb.gravityScale = gravityScale;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void Update()
    {
        if (Narrativa.Bloqueando) return;   // texto na tela: o Nilo não age
        // ----- leitura dos comandos (teclado, mouse ou controle: veja Controles.cs) -----
        float dir = Controles.Horizontal;
        float vertical = Controles.Vertical;
        bool runHeld = Controles.Segurando(Controles.Acao.Correr);
        bool jumpHeld = Controles.Segurando(Controles.Acao.Pular);
        bool jumpPressed = Controles.Apertou(Controles.Acao.Pular);
        if (jumpPressed) jumpBufferTimer = jumpBufferTime;

        // logo depois de levar dano o Nilo é empurrado e fica um instante sem controle
        bool locked = controlLock > 0f;
        if (locked)
        {
            controlLock -= Time.deltaTime;
            dir = 0f; vertical = 0f; runHeld = false; jumpBufferTimer = 0f;
        }

        // ----- chão -----
        Bounds b = box.bounds;
        Vector2 feet = new Vector2(b.center.x, b.min.y);
        IsGrounded = Physics2D.OverlapBox(feet, groundCheckSize, 0f, groundLayer) != null;
        if (IsGrounded) coyoteTimer = coyoteTime;

        coyoteTimer -= Time.deltaTime;
        jumpBufferTimer -= Time.deltaTime;
        noGrabTimer -= Time.deltaTime;

        Vector2 v = rb.linearVelocity;
        bool onClimbable = climbablesTouching > 0 && currentClimbable != null;

        // ----- entrar e sair da escalada -----
        // agarra segurando para cima no chão, ou sozinho ao tocar a raiz no ar
        bool wantsGrab = vertical > 0f || !IsGrounded;
        if (!IsClimbing && onClimbable && wantsGrab && noGrabTimer <= 0f)
        {
            IsClimbing = true;
            jumping = false;
            rb.gravityScale = 0f;
        }
        if (IsClimbing && (!onClimbable || (IsGrounded && vertical < 0f)))
            StopClimbing();

        // ----- esquiva: um avanço rápido que atravessa ataques -----
        dodgeCd -= Time.deltaTime;
        if (IsGrounded) airDodged = false;
        if (IsGrounded || IsClimbing) impulseUsed = false;
        bool dodgePressed = Controles.Apertou(Controles.Acao.Esquiva);
        if (dodgePressed && !locked && dodgeCd <= 0f && dodgeTimer <= 0f && (IsGrounded || !airDodged))
        {
            if (IsClimbing) StopClimbing();
            dodgeTimer = dodgeTime;
            dodgeCd = dodgeCooldown;
            dodgeDir = dir != 0f ? (dir > 0f ? 1 : -1) : Facing;
            noGrabTimer = dodgeTime + 0.1f;
            if (!IsGrounded) airDodged = true;   // só uma esquiva por salto
            AudioManager.Tocar("esquiva");
        }

        if (dodgeTimer > 0f)
        {
            dodgeTimer -= Time.deltaTime;
            rb.gravityScale = 0f;
            v.x = dodgeDir * dodgeSpeed;
            v.y = 0f;
            jumping = false;
            Facing = dodgeDir;
            dir = 0f;
            if (dodgeTimer <= 0f)
            {
                rb.gravityScale = gravityScale;
                v.x = dodgeDir * walkSpeed;
            }
        }
        else if (IsClimbing)
        {
            v.x = dir * climbSideSpeed;
            v.y = vertical * climbSpeed;
            // não deixa subir além do topo da raiz
            if (v.y > 0f && b.center.y >= currentClimbable.bounds.max.y) v.y = 0f;
            if (jumpBufferTimer > 0f)
            {
                StopClimbing();
                jumpBufferTimer = 0f;
                if (vertical < 0f)
                {
                    // baixo + pulo: solta a raiz
                    noGrabTimer = 0.4f;
                    v.y = 0f;
                }
                else if (dir != 0f)
                {
                    // direção + pulo: salta para o lado
                    noGrabTimer = 0.3f;
                    v.x = dir * walkSpeed * 1.2f;
                    v.y = climbJumpSpeed * 0.85f;
                    jumping = true;
                    AudioManager.Tocar("pulo");
                }
                else
                {
                    // só pulo: impulso para cima e agarra de novo mais alto
                    noGrabTimer = 0.25f;
                    v.y = climbJumpSpeed;
                    AudioManager.Tocar("pulo");
                }
            }
        }
        else
        {
            // ----- andar e correr -----
            float target = dir * (runHeld ? runSpeed : walkSpeed);
            float accel = IsGrounded ? groundAcceleration : airAcceleration;
            if (!locked) v.x = Mathf.Lerp(v.x, target, Mathf.Min(1f, accel * Time.deltaTime));

            // ----- pular -----
            if (jumpBufferTimer > 0f && coyoteTimer > 0f)
            {
                v.y = jumpSpeed;
                jumpBufferTimer = 0f;
                coyoteTimer = 0f;
                jumping = true;
                noGrabTimer = 0.22f; // deixa o pulo subir antes de agarrar uma raiz
                AudioManager.Tocar("pulo");
            }
            // ----- Impulso Vital: um segundo salto, uma vez por queda -----
            else if (hasImpulse && !impulseUsed && !locked && !IsGrounded && coyoteTimer <= 0f && jumpPressed)
            {
                v.y = impulseSpeed;
                impulseUsed = true;
                jumping = true;
                jumpBufferTimer = 0f;
                noGrabTimer = 0.15f;
                AudioManager.Tocar("impulso");
                if (impulseSprite != null)
                {
                    var anel = new GameObject("Impulso Vital");
                    anel.transform.position = feet;
                    var asr = anel.AddComponent<SpriteRenderer>();
                    asr.sprite = impulseSprite;
                    asr.sortingOrder = 9;
                    anel.AddComponent<SumirAosPoucos>();
                }
            }
            if (jumping && !jumpHeld && v.y > jumpCutSpeed) v.y = jumpCutSpeed;
            if (v.y <= 0f) jumping = false;
            if (v.y < -maxFallSpeed) v.y = -maxFallSpeed;
            // subida normal, descida um pouco mais lenta
            rb.gravityScale = v.y < 0f && !IsGrounded ? gravityScale * fallGravityMultiplier : gravityScale;
        }

        rb.linearVelocity = v;

        // ----- direção e animação -----
        if (dir != 0f) Facing = dir > 0f ? 1 : -1;
        IsRunning = (runHeld && !IsClimbing && Mathf.Abs(v.x) > walkSpeed + 0.2f) || dodgeTimer > 0f;
        if (sprite != null) sprite.flipX = Facing < 0;
        if (climbHint != null) climbHint.SetActive(onClimbable && !IsClimbing && IsGrounded);
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(v.x));
            animator.SetFloat("VerticalSpeed", v.y);
            animator.SetBool("Grounded", IsGrounded);
            animator.SetBool("Climbing", IsClimbing);
            animator.SetBool("Running", IsRunning);
            animator.SetInteger("Action", dodgeTimer > 0f ? 4 : AnimAction);   // 0 nada, 1-3 golpes, 4 esquiva
            // na raiz, a animação de escalar só anda enquanto o Nilo se move
            animator.SetFloat("ClimbMove", IsClimbing && v.sqrMagnitude < 0.05f ? 0f : 1f);
        }
    }

    // Empurrão ao levar dano: joga o Nilo para longe e tira o controle por um instante.
    public void Knockback(Vector2 velocity, float duration)
    {
        StopClimbing();
        dodgeTimer = 0f;
        noGrabTimer = duration + 0.2f;
        controlLock = duration;
        jumping = false;
        rb.linearVelocity = velocity;
    }

    void StopClimbing()
    {
        IsClimbing = false;
        rb.gravityScale = gravityScale;
    }

    // As raízes escaláveis são objetos com Collider2D marcado como "Is Trigger" e a tag "Climbable".
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Climbable")) return;
        climbablesTouching++;
        currentClimbable = other;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Climbable")) return;
        climbablesTouching = Mathf.Max(0, climbablesTouching - 1);
        if (climbablesTouching == 0) currentClimbable = null;
    }

    void OnDrawGizmosSelected()
    {
        var c = GetComponent<BoxCollider2D>();
        if (c == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(new Vector2(c.bounds.center.x, c.bounds.min.y), groundCheckSize);
    }
}
