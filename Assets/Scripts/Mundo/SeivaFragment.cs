using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// ELEGIA - fragmento de Seiva: coletável. Encostar coleta; a Absorção (E) puxa de longe.
// Precisa de um Collider2D com "Is Trigger".
public class SeivaFragment : MonoBehaviour
{
    public static readonly List<SeivaFragment> Todos = new List<SeivaFragment>();

    public int valor = 1;
    public float velocidadePuxada = 16f;

    Transform alvo;
    Vector3 origem;
    float fase;

    public string Chave { get; private set; }

    void Awake() { Chave = Jogo.Chave(transform.position); }
    void OnEnable() { Todos.Add(this); }
    void OnDisable() { Todos.Remove(this); }

    void Start()
    {
        // a gota de Seiva brilha em verde claro
        var luz = GetComponent<Light2D>();
        if (luz != null) luz.color = new Color(0.62f, 1f, 0.72f);
        origem = transform.position;
        fase = Random.value * 6.28f;
    }

    public bool extra;   // criado durante o jogo (não entra no salvamento)
    float espera;
    public void PuxarPara(Transform t) { alvo = t; }
    public void PuxarPara(Transform t, float depois) { alvo = t; espera = depois; }

    void Update()
    {
        if (espera > 0f) { espera -= Time.deltaTime; transform.position = origem + new Vector3(0f, Mathf.Sin(Time.time * 3f + fase) * 0.1f, 0f); }
        else if (alvo != null)
            transform.position = Vector3.MoveTowards(transform.position, alvo.position, velocidadePuxada * Time.deltaTime);
        else
            transform.position = origem + new Vector3(0f, Mathf.Sin(Time.time * 3f + fase) * 0.1f, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var seiva = other.GetComponentInParent<PlayerSeiva>();
        if (seiva == null) return;
        seiva.Add(valor);
        AudioManager.Tocar("coleta");
        Particulas.Explodir(transform.position, new Color(0.62f, 1f, 0.72f), 10, 3.5f, 0.3f);
        Destroy(gameObject);
    }
}
