using UnityEngine;

// ELEGIA - a Lâmina de Seiva crescendo no chão. Ao tocar, o Nilo passa a poder atacar.
public class BladePickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        var combate = other.GetComponentInParent<PlayerCombat>();
        if (combate == null || combate.hasBlade) return;
        combate.GiveBlade();
        Particulas.Explodir(transform.position + new Vector3(0f, 0.6f, 0f), new Color(0.62f, 1f, 0.72f), 24, 5f, 0.4f);
        AudioManager.Tocar("lamina");
        var sr = GetComponentInChildren<SpriteRenderer>();
        Narrativa.MostrarHabilidade(sr != null ? sr.sprite : null, "Lâmina de Seiva",
            "Uma extensão das raízes de Nilo. Golpes seguidos formam um combo de três cortes, e cada acerto empurra os inimigos para trás.",
            "Atacar: " + Controles.Texto(Controles.Acao.Atacar));
        Destroy(gameObject);
    }
}
