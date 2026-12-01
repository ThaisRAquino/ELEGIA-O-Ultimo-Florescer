using UnityEngine;
using UnityEngine.Rendering.Universal;

// ELEGIA - pedra de memória: guarda um fragmento da história de Elarion (narrativa ambiental, decisão 24.9).
// Precisa de um Collider2D com "Is Trigger".
public class MemoryStone : MonoBehaviour
{
    [TextArea] public string memoria;   // o que a pedra lembra
    [TextArea] public string dica;      // ajuda de jogo mostrada junto
    public Light2D luz;

    bool achada;
    public bool Achada { get { return achada; } }
    public string Chave { get; private set; }

    void Awake() { Chave = Jogo.Chave(transform.position); }

    // usado ao continuar um jogo salvo: a pedra já tinha sido lida
    public void Restaurar()
    {
        if (achada) return;
        achada = true;
        if (Capitulo.Instance != null) Capitulo.Instance.MemoriaAchada();
        if (luz != null) luz.intensity = 1.1f;
    }

    void Start()
    {
        if (Capitulo.Instance != null) Capitulo.Instance.RegistrarMemoria();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() == null) return;
        if (!achada)
        {
            achada = true;
            if (Capitulo.Instance != null) Capitulo.Instance.MemoriaAchada();
            AudioManager.Tocar("cura");
            Particulas.Explodir(transform.position + new Vector3(0f, 1f, 0f), new Color(0.75f, 0.72f, 1f), 14, 3f, 0.3f);
            if (luz != null) luz.intensity = 1.1f;   // a pedra passa a brilhar
        }
        if (HUD.Instance != null)
            HUD.Instance.Mensagem(string.IsNullOrEmpty(dica) ? memoria : memoria + "\n" + dica, 7f);
    }
}
