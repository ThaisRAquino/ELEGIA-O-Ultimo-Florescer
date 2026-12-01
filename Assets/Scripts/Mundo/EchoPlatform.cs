using UnityEngine;

// ELEGIA - plataforma de eco: lembrança de uma ponte que caiu.
// Só fica firme enquanto a Visão dos Ecos (tecla F) está ativa; fora dela, é só um contorno apagado.
[RequireComponent(typeof(BoxCollider2D))]
public class EchoPlatform : MonoBehaviour
{
    public SpriteRenderer visual;

    BoxCollider2D col;
    float alfa = 0.2f;

    void Awake() { col = GetComponent<BoxCollider2D>(); }

    void Update()
    {
        bool firme = EchoVision.Ativa;
        col.enabled = firme;
        float alvo = firme ? 1f : 0.2f + 0.12f * Mathf.Sin(Time.time * 2.5f + transform.position.x);
        // no último segundo da visão a plataforma treme de brilho, avisando que vai sumir
        if (firme && EchoVision.Instance.Restante < 1f) alvo = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(Time.time * 14f));
        alfa = Mathf.MoveTowards(alfa, alvo, Time.deltaTime * 5f);
        if (visual != null) { var c = visual.color; c.a = alfa; visual.color = c; }
    }
}
