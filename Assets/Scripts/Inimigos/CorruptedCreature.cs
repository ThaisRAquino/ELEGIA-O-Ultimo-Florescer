using System.Collections;
using UnityEngine;

// ELEGIA - criatura corrompida: patrulha, avisa antes de atacar e investe (decisão 24.2: ataques com sinal visual).
// Cada golpe empurra a criatura para trás e a deixa atordoada: o golpe interrompe até a investida.
// Atordoada, ela não machuca ao encostar e espera um pouco antes de poder atacar de novo.
public class CorruptedCreature : MonoBehaviour, IDamageable
{
    [Header("Patrulha (posições X no mundo)")]
    public float patrolMinX;
    public float patrolMaxX;
    public float walkSpeed = 1.9f;

    [Header("Ataque")]
    public float detectRange = 5f;
    public float telegraphTime = 0.45f;   // aviso
    public float lungeTime = 0.32f;       // investida
    public float lungeSpeed = 12.5f;
    public float restTime = 0.85f;        // cansada, é a hora de atacar
    public int contactDamage = 1;

    [Header("Ao levar um golpe")]
    public float recuo = 7.5f;            // velocidade do empurrão
    public float atordoamento = 0.6f;     // tempo sem poder agir
    public float esperaAposGolpe = 0.9f;  // depois de se recuperar, ainda demora para atacar

    [Header("Vida")]
    public int health = 3;
    public int seivaDrop = 1;

    [Header("Partes")]
    public Animator anim;
    public SpriteRenderer sprite;
    public GameObject alerta;

    enum Estado { Patrulha, Aviso, Investida, Descanso, Atordoada, Morrendo }
    Estado estado = Estado.Patrulha;
    float timer, flash, velRecuo, semAtaque;
    int dir = 1;

    void Update()
    {
        if (estado == Estado.Morrendo) return;
        flash -= Time.deltaTime;
        if (sprite != null) sprite.color = flash > 0f ? new Color(1f, 0.5f, 0.5f) : Color.white;

        timer -= Time.deltaTime;
        semAtaque -= Time.deltaTime;
        Vector3 p = transform.position;
        switch (estado)
        {
            case Estado.Patrulha:
                p.x += dir * walkSpeed * Time.deltaTime;
                if (p.x <= patrolMinX) { p.x = patrolMinX; dir = 1; }
                if (p.x >= patrolMaxX) { p.x = patrolMaxX; dir = -1; }
                var alvo = PlayerHealth.Instance;
                if (alvo != null && !alvo.IsDead && semAtaque <= 0f)
                {
                    float dx = alvo.transform.position.x - p.x;
                    float dy = alvo.transform.position.y - p.y;
                    if (Mathf.Abs(dx) < detectRange && dy > -1f && dy < 2f)
                    {
                        dir = dx < 0f ? -1 : 1;
                        Mudar(Estado.Aviso, telegraphTime);
                    }
                }
                break;
            case Estado.Aviso:
                if (timer <= 0f) Mudar(Estado.Investida, lungeTime);
                break;
            case Estado.Investida:
                p.x = Mathf.Clamp(p.x + dir * lungeSpeed * Time.deltaTime, patrolMinX, patrolMaxX);
                if (timer <= 0f) Mudar(Estado.Descanso, restTime);
                break;
            case Estado.Descanso:
                if (timer <= 0f) Mudar(Estado.Patrulha, 0f);
                break;
            case Estado.Atordoada:
                // escorrega para trás com o empurrão, que vai perdendo força
                p.x = Mathf.Clamp(p.x + velRecuo * Time.deltaTime, patrolMinX, patrolMaxX);
                velRecuo = Mathf.MoveTowards(velRecuo, 0f, 30f * Time.deltaTime);
                if (timer <= 0f) { semAtaque = esperaAposGolpe; Mudar(Estado.Patrulha, 0f); }
                break;
        }
        transform.position = p;
        if (sprite != null) sprite.flipX = dir < 0;
        if (alerta != null) alerta.SetActive(estado == Estado.Aviso);
    }

    void Mudar(Estado novo, float tempo)
    {
        estado = novo;
        timer = tempo;
        if (anim == null) return;
        switch (novo)
        {
            case Estado.Patrulha: anim.Play("Walk"); break;
            case Estado.Aviso: anim.Play("Telegraph"); AudioManager.Tocar("alerta"); break;
            case Estado.Investida: anim.Play("Lunge"); break;
            case Estado.Descanso: anim.Play("Rest"); break;
            case Estado.Atordoada: anim.Play("Rest"); break;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (estado == Estado.Morrendo || estado == Estado.Atordoada) return;
        var vida = other.GetComponentInParent<PlayerHealth>();
        if (vida != null) vida.TakeDamage(contactDamage, transform.position);
    }

    public void TakeHit(int damage, int fromDir)
    {
        if (estado == Estado.Morrendo) return;
        health -= damage;
        flash = 0.12f;
        if (health <= 0) { StartCoroutine(Morrer()); return; }
        // qualquer golpe interrompe o que ela estava fazendo (até a investida) e a empurra para trás
        velRecuo = (fromDir == 0 ? -dir : fromDir) * recuo;
        Mudar(Estado.Atordoada, atordoamento);
    }

    IEnumerator Morrer()
    {
        estado = Estado.Morrendo;
        AudioManager.Tocar("purificar");
        Particulas.Explodir(transform.position + new Vector3(0f, 0.4f, 0f), new Color(0.62f, 1f, 0.72f), 16, 5f, 0.35f);
        CameraFollow.Tremer(0.12f, 0.15f);
        if (alerta != null) alerta.SetActive(false);
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (PlayerSeiva.Instance != null) PlayerSeiva.Instance.Add(seivaDrop);

        // a corrupção se desfaz em luz verde
        float t = 0f;
        while (t < 0.4f)
        {
            t += Time.deltaTime;
            float k = t / 0.4f;
            if (sprite != null) sprite.color = new Color(0.6f, 1f, 0.7f, 1f - k);
            transform.localScale = Vector3.one * (1f + 0.35f * k);
            yield return null;
        }
        Destroy(gameObject);
    }
}
