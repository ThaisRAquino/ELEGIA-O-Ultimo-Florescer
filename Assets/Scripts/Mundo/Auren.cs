using System.Collections;
using UnityEngine;

// ELEGIA - Auren, o Guardião das Memórias. Conversa com o Nilo quando ele se aproxima,
// e o que diz muda conforme o progresso (antes da lâmina, com a lâmina, depois do Arauto).
public class Auren : MonoBehaviour
{
    [TextArea] public string[] falasInicio = {
        "Auren: “Você despertou. Faz muito tempo que ninguém desperta neste bosque.”",
        "Auren: “Eu sou Auren. Guardo o que a Árvore ainda lembra, mesmo quando ela mesma esquece.”",
        "Auren: “As raízes negras fecham o caminho a leste. Mas nas Raízes Profundas, lá embaixo, ainda cresce uma lâmina de Seiva. Desça pelo poço.”" };
    [TextArea] public string[] falasLamina = {
        "Auren: “Essa lâmina… então a Árvore ainda responde a alguém.”",
        "Auren: “As raízes negras não vão resistir a ela. Além do altar espera o Arauto, que guardava estas raízes desde antes da Ruptura.”" };
    [TextArea] public string[] falasDepois = {
        "Auren: “O Arauto guardava estas raízes antes de você nascer. Ou antes de você voltar.”",
        "Auren: “Siga o pulso das raízes, pequeno. Ele leva para baixo, para onde os Cristalinos guardaram a verdade.”" };
    public float tempoPorFala = 5f;
    public Transform visual;

    Vector3 base_;
    Coroutine conversa;
    string[] ultimaConversa;

    void Start() { if (visual != null) base_ = visual.localPosition; }

    void Update()
    {
        // flutua devagar
        if (visual != null) visual.localPosition = base_ + new Vector3(0f, Mathf.Sin(Time.time * 1.6f) * 0.06f, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() == null || conversa != null) return;
        var combate = PlayerCombat.Instance;
        string[] falas = falasInicio;
        if (combate != null && combate.hasWave) falas = falasDepois;
        else if (combate != null && combate.hasBlade) falas = falasLamina;
        // conversa já ouvida: repete só a última fala
        if (falas == ultimaConversa && falas.Length > 1) falas = new[] { falas[falas.Length - 1] };
        else ultimaConversa = falas;
        conversa = StartCoroutine(Conversar(falas));
    }

    IEnumerator Conversar(string[] falas)
    {
        foreach (var f in falas)
        {
            if (HUD.Instance != null) HUD.Instance.Mensagem(f, tempoPorFala + 0.5f);
            AudioManager.Tocar("fala");
            yield return new WaitForSeconds(tempoPorFala);
        }
        conversa = null;
    }
}
