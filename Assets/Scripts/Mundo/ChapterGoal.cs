using System.Collections;
using UnityEngine;

// ELEGIA - o fragmento luminoso no fim do capítulo.
// Ao tocá-lo, aparece a narrativa de passagem e o próximo capítulo começa sozinho.
// No último capítulo, depois do epílogo, aparece a tela final com o resumo.
public class ChapterGoal : MonoBehaviour
{
    [TextArea] public string frase = "Uma raiz da Árvore volta a pulsar.\nFim do Capítulo I.";
    public string tituloFim = "Fim do Capítulo";
    [TextArea] public string[] interludio;   // narrativa mostrada ao terminar o capítulo
    public string proximaCena;               // vazio no último capítulo

    bool usado;
    Vector3 origem;

    void Start() { origem = transform.position; }

    void Update()
    {
        transform.position = origem + new Vector3(0f, Mathf.Sin(Time.time * 2f) * 0.15f, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var vida = other.GetComponentInParent<PlayerHealth>();
        if (vida == null || usado) return;
        usado = true;
        AudioManager.Tocar("vitoria");
        Particulas.Explodir(transform.position, new Color(1f, 0.92f, 0.75f), 40, 6f, 0.45f);
        var rb = vida.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;
        var controle = vida.GetComponent<PlayerController>();
        if (controle != null) controle.enabled = false;
        StartCoroutine(Encerrar());
    }

    IEnumerator Encerrar()
    {
        var cap = Capitulo.Instance;
        string resumoCurto = "";
        string resumo = frase;
        if (cap != null)
        {
            resumoCurto = "Memórias encontradas: " + cap.MemoriasAchadas + " de " + cap.MemoriasTotal;
            resumo += "\n\nMemórias encontradas: " + cap.MemoriasAchadas + " de " + cap.MemoriasTotal;
            if (cap.TemBroto)
            {
                resumoCurto += "   ·   Broto Vital: " + (cap.BrotoAchado ? "encontrado" : "não encontrado");
                resumo += "\nBroto Vital: " + (cap.BrotoAchado ? "encontrado" : "não encontrado");
            }
        }
        if (PlayerSeiva.Instance != null)
        {
            resumoCurto += "   ·   Seiva: " + PlayerSeiva.Instance.Amount;
            resumo += "\nSeiva guardada: " + PlayerSeiva.Instance.Amount;
        }

        yield return new WaitForSeconds(1.4f);

        string proxima = proximaCena;
        System.Action depois = () =>
        {
            if (!string.IsNullOrEmpty(proxima)) Jogo.ProximoCapitulo(proxima);
            else if (HUD.Instance != null) HUD.Instance.FimDoCapitulo(resumo);
        };
        if (interludio != null && interludio.Length > 0) Narrativa.Mostrar(tituloFim, resumoCurto, interludio, depois);
        else depois();
    }
}
