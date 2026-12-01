using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

// ELEGIA - Santuário de Raízes: recupera a energia vital e define o ponto de retorno (decisão 24.4).
// Precisa de um Collider2D com "Is Trigger" cobrindo a área do santuário.
public class Sanctuary : MonoBehaviour
{
    public Light2D luz;              // a raiz luminosa reage à presença do Nilo
    public GameObject dica;          // tecla E flutuando
    public Transform pontoRetorno;   // onde o Nilo reaparece
    public bool Ativo { get; private set; }
    public string Chave { get; private set; }

    void Awake() { Chave = Jogo.Chave(transform.position); }

    // usado ao continuar um jogo salvo
    public void Restaurar() { Ativo = true; }

    // lista de todos os santuários da cena, usada pelo mapa
    public static readonly System.Collections.Generic.List<Sanctuary> Todos = new System.Collections.Generic.List<Sanctuary>();
    void OnEnable() { Todos.Add(this); }
    void OnDisable() { Todos.Remove(this); }

    PlayerHealth dentro;

    void OnTriggerEnter2D(Collider2D other)
    {
        var vida = other.GetComponentInParent<PlayerHealth>();
        if (vida != null) dentro = vida;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null) dentro = null;
    }

    void Update()
    {
        bool perto = dentro != null && !dentro.IsDead;
        if (dica != null) dica.SetActive(perto);

        if (luz != null)
        {
            float alvo = (Ativo ? 1.1f : 0.35f) + (perto ? 0.5f + 0.15f * Mathf.Sin(Time.time * 4f) : 0f);
            luz.intensity = Mathf.MoveTowards(luz.intensity, alvo, Time.deltaTime * 2f);
        }

        if (perto && Controles.Apertou(Controles.Acao.Absorver)) Descansar();
    }

    void Descansar()
    {
        bool primeiraVez = !Ativo;
        Ativo = true;
        dentro.SetRespawn(pontoRetorno != null ? pontoRetorno.position : transform.position);
        dentro.HealFull();
        AudioManager.Tocar("santuario");
        Particulas.Explodir(transform.position + new Vector3(0f, 1.3f, 0f), new Color(1f, 0.85f, 0.5f), 22, 4f, 0.35f);
        if (luz != null) luz.intensity = 2.2f; // clarão
        if (HUD.Instance != null)
            HUD.Instance.Mensagem(primeiraVez
                ? "Santuário de Raízes ativado. Energia vital restaurada e progresso salvo."
                : "Nilo descansa. Energia vital restaurada e progresso salvo.");
        Salvamento.Salvar();
    }
}
