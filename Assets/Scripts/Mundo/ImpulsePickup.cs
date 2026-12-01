using UnityEngine;

// ELEGIA - Semente do Impulso Vital: habilidade permanente do Capítulo II (decisão 24.5).
// Ao tocar, o Nilo passa a ter um segundo salto no ar.
public class ImpulsePickup : MonoBehaviour
{
    Vector3 origem;

    void Start() { origem = transform.position; }

    void Update()
    {
        transform.position = origem + new Vector3(0f, Mathf.Sin(Time.time * 2.2f) * 0.12f, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var controle = other.GetComponentInParent<PlayerController>();
        if (controle == null || controle.hasImpulse) return;
        controle.hasImpulse = true;
        Particulas.Explodir(transform.position, new Color(0.6f, 1f, 0.9f), 24, 5f, 0.4f);
        AudioManager.Tocar("lamina");
        var sr = GetComponentInChildren<SpriteRenderer>();
        Narrativa.MostrarHabilidade(sr != null ? sr.sprite : null, "Impulso Vital",
            "A semente desperta a força das raízes. No meio do salto, Nilo pode se impulsionar mais uma vez e alcançar lugares altos.",
            "Segundo salto: aperte " + Controles.Texto(Controles.Acao.Pular) + " de novo no ar");
        Destroy(gameObject);
    }
}
