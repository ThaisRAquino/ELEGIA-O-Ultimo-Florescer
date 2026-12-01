using UnityEngine;
using UnityEngine.Rendering.Universal;

// ELEGIA - luz que pulsa devagar (o brilho vermelho dos espinhos avisa que eles machucam).
public class PiscarLuz : MonoBehaviour
{
    public float velocidade = 3f;
    public float variacao = 0.45f;

    Light2D luz;
    float baseI, fase;

    void Start()
    {
        luz = GetComponent<Light2D>();
        if (luz != null) baseI = luz.intensity;
        fase = transform.position.x;
    }

    void Update()
    {
        if (luz != null) luz.intensity = baseI * (1f + variacao * Mathf.Sin(Time.time * velocidade + fase));
    }
}
