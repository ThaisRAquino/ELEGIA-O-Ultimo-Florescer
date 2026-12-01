using UnityEngine;

// ELEGIA - estilhaço disparado pela Sentinela de Cristal. Some ao bater no chão ou no Nilo.
// A esquiva atravessa o estilhaço sem dano.
public class CrystalShard : MonoBehaviour
{
    public Vector2 velocidade;
    public float vidaUtil = 3.5f;
    public float raio = 0.5f;

    int chao;

    void Start() { chao = LayerMask.GetMask("Ground"); }

    void Update()
    {
        transform.position += (Vector3)(velocidade * Time.deltaTime);
        vidaUtil -= Time.deltaTime;
        if (vidaUtil <= 0f || Physics2D.OverlapCircle(transform.position, 0.1f, chao) != null)
        {
            Destroy(gameObject);
            return;
        }
        var jogador = PlayerHealth.Instance;
        if (jogador == null || jogador.IsDead) return;
        Vector2 centro = (Vector2)jogador.transform.position + new Vector2(0f, 0.6f);
        if ((centro - (Vector2)transform.position).sqrMagnitude > raio * raio) return;
        var controle = jogador.GetComponent<PlayerController>();
        if (controle != null && controle.IsDodging) return;
        jogador.TakeDamage(1, transform.position, 0.25f);
        Destroy(gameObject);
    }
}
