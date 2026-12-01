using UnityEngine;

// ELEGIA - Broto Vital: melhoria opcional que aumenta a energia vital máxima (decisão 24.5).
public class VitalBud : MonoBehaviour
{
    void Start() { if (Capitulo.Instance != null) Capitulo.Instance.TemBroto = true; }

    void OnTriggerEnter2D(Collider2D other)
    {
        var vida = other.GetComponentInParent<PlayerHealth>();
        if (vida == null) return;
        vida.IncreaseMax(1);
        Particulas.Explodir(transform.position, new Color(0.62f, 1f, 0.72f), 24, 5f, 0.4f);
        if (Capitulo.Instance != null) Capitulo.Instance.BrotoAchado = true;
        AudioManager.Tocar("santuario");
        var sr = GetComponentInChildren<SpriteRenderer>();
        Narrativa.MostrarHabilidade(sr != null ? sr.sprite : null, "Broto Vital",
            "Um broto escondido guardava um pouco da vida da Árvore. A energia vital máxima de Nilo aumentou em uma folha.",
            "Energia vital: " + vida.maxHealth + " folhas");
        Destroy(gameObject);
    }
}
