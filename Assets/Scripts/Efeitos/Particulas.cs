using UnityEngine;

// ELEGIA - faíscas de luz usadas como resposta visual às ações (decisão de feedback do projeto):
// coletar Seiva, acertar e derrotar inimigos, levar dano, descansar no santuário.
// Uso: Particulas.Explodir(posição, cor, quantidade).
public partial class Particulas : MonoBehaviour
{
    public static Particulas Instance { get; private set; }
    public Sprite brilho;

    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }

    public static void Explodir(Vector3 pos, Color cor, int quantidade, float velocidade = 4f, float tamanho = 0.35f)
    {
        if (Instance == null || Instance.brilho == null) return;
        for (int i = 0; i < quantidade; i++)
        {
            var go = new GameObject("Faisca");
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Instance.brilho;
            sr.color = cor;
            sr.sortingOrder = 25;
            var f = go.AddComponent<Faisca>();
            float ang = Random.Range(0f, Mathf.PI * 2f);
            f.velocidade = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * velocidade * Random.Range(0.4f, 1f) + new Vector2(0f, 1.2f);
            f.vida = Random.Range(0.35f, 0.7f);
            go.transform.localScale = Vector3.one * tamanho * 2.2f * Random.Range(0.6f, 1.2f);
        }
    }
}

public partial class Particulas
{
    // uma faísca que nasce em volta do ponto e corre para ele (usada na cura)
    public static void Sugar(Vector3 centro, Color cor, float raio)
    {
        if (Instance == null || Instance.brilho == null) return;
        var go = new GameObject("Faisca");
        float ang = Random.Range(0f, Mathf.PI * 2f);
        go.transform.position = centro + new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * raio * Random.Range(0.7f, 1.1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Instance.brilho;
        sr.color = cor;
        sr.sortingOrder = 25;
        go.transform.localScale = Vector3.one * Random.Range(0.35f, 0.6f);
        var f = go.AddComponent<FaiscaParaDentro>();
        f.alvo = centro;
    }
}

public class FaiscaParaDentro : MonoBehaviour
{
    public Vector3 alvo;
    float t;
    Vector3 inicio, escala;
    SpriteRenderer sr;

    void Start() { inicio = transform.position; escala = transform.localScale; sr = GetComponent<SpriteRenderer>(); }

    void Update()
    {
        t += Time.deltaTime / 0.35f;
        if (t >= 1f) { Destroy(gameObject); return; }
        float e = t * t;
        transform.position = Vector3.Lerp(inicio, alvo, e);
        transform.localScale = escala * (1f - 0.6f * e);
        if (sr != null) { var c = sr.color; c.a = Mathf.Sin(t * Mathf.PI); sr.color = c; }
    }
}

// uma faísca: voa, desacelera, encolhe e some
public class Faisca : MonoBehaviour
{
    public Vector2 velocidade;
    public float vida = 0.5f;

    SpriteRenderer sr;
    float total;
    Vector3 escala;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        total = vida;
        escala = transform.localScale;
    }

    void Update()
    {
        vida -= Time.deltaTime;
        if (vida <= 0f) { Destroy(gameObject); return; }
        velocidade *= 1f - 3f * Time.deltaTime;
        velocidade.y -= 3f * Time.deltaTime;
        transform.position += (Vector3)(velocidade * Time.deltaTime);
        float k = vida / total;
        transform.localScale = escala * (0.3f + 0.7f * k);
        if (sr != null) { var c = sr.color; c.a = k; sr.color = c; }
    }
}
