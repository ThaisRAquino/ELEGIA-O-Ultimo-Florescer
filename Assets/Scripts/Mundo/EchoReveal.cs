using UnityEngine;
using UnityEngine.Rendering.Universal;

// ELEGIA - objeto escondido que só aparece com a Visão dos Ecos (por exemplo, uma memória perdida).
public class EchoReveal : MonoBehaviour
{
    SpriteRenderer[] desenhos;
    Collider2D[] colisores;   // só dá para tocar no que está à vista
    Light2D[] luzes;
    float[] intensidades;
    float alfa;

    void Awake()
    {
        desenhos = GetComponentsInChildren<SpriteRenderer>(true);
        luzes = GetComponentsInChildren<Light2D>(true);
        colisores = GetComponentsInChildren<Collider2D>(true);
        intensidades = new float[luzes.Length];
        for (int i = 0; i < luzes.Length; i++) intensidades[i] = luzes[i].intensity;
        Aplicar();
    }

    void Update()
    {
        alfa = Mathf.MoveTowards(alfa, EchoVision.Ativa ? 1f : 0f, Time.deltaTime * 3f);
        Aplicar();
    }

    void Aplicar()
    {
        foreach (var d in desenhos) if (d != null) { var c = d.color; c.a = alfa; d.color = c; }
        for (int i = 0; i < luzes.Length; i++)
            if (luzes[i] != null) luzes[i].intensity = intensidades[i] * alfa;
        if (colisores != null)
            foreach (var c in colisores) if (c != null) c.enabled = alfa > 0.5f;
    }
}
