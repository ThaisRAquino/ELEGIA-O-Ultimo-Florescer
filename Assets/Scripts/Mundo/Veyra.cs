using System.Collections;
using UnityEngine;

// ELEGIA - Veyra, a última dos Errantes. Conversa com o Nilo quando ele se aproxima.
// Na primeira conversa pode ensinar a Visão dos Ecos; depois, repete uma fala curta.
public class Veyra : MonoBehaviour
{
    public Sprite iconeVisao;   // desenho mostrado na tela de habilidade nova
    [TextArea] public string[] falasPrimeira;
    [TextArea] public string[] falasDepois;
    public bool ensinaVisao = true;
    public float tempoPorFala = 5f;
    public Transform visual;

    bool falou;
    Coroutine conversa;
    Vector3 base_;

    void Start() { if (visual != null) base_ = visual.localPosition; }

    void Update()
    {
        if (visual != null) visual.localPosition = base_ + new Vector3(0f, Mathf.Sin(Time.time * 1.3f) * 0.04f, 0f);
    }

    // usado ao continuar um jogo salvo em que a visão já foi aprendida
    public void MarcarFalou() { if (ensinaVisao) falou = true; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() == null || conversa != null) return;
        conversa = StartCoroutine(Conversar(falou ? falasDepois : falasPrimeira));
    }

    IEnumerator Conversar(string[] falas)
    {
        bool primeira = !falou;
        if (falas != null)
            foreach (var f in falas)
            {
                if (HUD.Instance != null) HUD.Instance.Mensagem(f, tempoPorFala + 0.5f);
                AudioManager.Tocar("fala");
                yield return new WaitForSeconds(tempoPorFala);
            }
        falou = true;
        if (primeira && ensinaVisao) Ensinar();
        yield return new WaitForSeconds(1f);
        conversa = null;
    }

    void Ensinar()
    {
        var jogador = PlayerHealth.Instance;
        var eco = jogador != null ? jogador.GetComponent<EchoVision>() : null;
        if (eco == null || eco.hasVision) return;
        eco.hasVision = true;
        Narrativa.MostrarHabilidade(iconeVisao, "Visão dos Ecos",
            "Nilo passa a ver o que já passou. Pontes caídas e memórias esquecidas aparecem por alguns segundos, e as pontes ficam firmes enquanto a visão durar.",
            "Usar: " + Controles.Texto(Controles.Acao.Visao));
    }
}
