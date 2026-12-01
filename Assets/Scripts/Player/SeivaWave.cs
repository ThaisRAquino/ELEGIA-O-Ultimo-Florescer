using System.Collections.Generic;
using UnityEngine;

// ELEGIA - Onda de Seiva: projétil de luz lançado pelo Nilo. Atravessa os inimigos, acertando cada um uma vez,
// e se desfaz ao bater numa parede ou depois de um tempo.
public class SeivaWave : MonoBehaviour
{
    public int dir = 1;
    public float speed = 15f;
    public float life = 1.1f;
    public int damage = 2;
    public LayerMask ground;
    public Vector2 size = new Vector2(1f, 1.3f);

    SpriteRenderer sprite;
    readonly HashSet<IDamageable> atingidos = new HashSet<IDamageable>();

    void Awake() { sprite = GetComponent<SpriteRenderer>(); }

    void Update()
    {
        transform.position += new Vector3(dir * speed * Time.deltaTime, 0f, 0f);
        life -= Time.deltaTime;
        if (sprite != null && life < 0.25f) sprite.color = new Color(1f, 1f, 1f, Mathf.Clamp01(life / 0.25f));

        foreach (var c in Physics2D.OverlapBoxAll(transform.position, size, 0f))
        {
            var alvo = c.GetComponentInParent<IDamageable>();
            if (alvo != null && atingidos.Add(alvo))
            {
                alvo.TakeHit(damage, dir);
                AudioManager.Tocar("acerto");
                Particulas.Explodir(c.bounds.center, new Color(0.62f, 1f, 0.72f), 8, 5f, 0.3f);
            }
        }

        bool parede = Physics2D.OverlapPoint((Vector2)transform.position + new Vector2(dir * 0.4f, 0f), ground) != null;
        if (parede || life <= 0f) Destroy(gameObject);
    }
}
