using UnityEngine;

// ELEGIA - faz um desenho de luz (raio de sol, névoa) respirar devagar, variando a transparência.
public class Pulsar : MonoBehaviour
{
    public float alfaMin = 0.08f;
    public float alfaMax = 0.2f;
    public float velocidade = 0.6f;

    SpriteRenderer sr;
    float fase;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        fase = Random.value * 6.28f;
    }

    void Update()
    {
        if (sr == null) return;
        var c = sr.color;
        c.a = Mathf.Lerp(alfaMin, alfaMax, 0.5f + 0.5f * Mathf.Sin(Time.time * velocidade + fase));
        sr.color = c;
    }
}
