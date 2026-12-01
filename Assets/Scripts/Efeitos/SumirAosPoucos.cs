using UnityEngine;

// ELEGIA - efeito rápido: o desenho cresce, some e é destruído.
public class SumirAosPoucos : MonoBehaviour
{
    public float duracao = 0.35f;
    public float crescimento = 0.8f;

    SpriteRenderer sr;
    Vector3 escala;
    float t;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        escala = transform.localScale;
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / duracao);
        transform.localScale = escala * (1f + crescimento * k);
        if (sr != null) { var c = sr.color; c.a = 1f - k; sr.color = c; }
        if (k >= 1f) Destroy(gameObject);
    }
}
