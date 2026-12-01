using System;
using UnityEngine;

// ELEGIA - estado do capítulo: áreas do mapa (decisão 24.6) e memórias encontradas (decisão 24.9).
// As áreas são as "fases" do jogo: cada uma tem seu desafio e a dificuldade cresce de uma para a outra.
public class Capitulo : MonoBehaviour
{
    public static Capitulo Instance { get; private set; }

    [Serializable]
    public class Area
    {
        public string nome;
        public Rect limites;      // x, y (canto de baixo), largura, altura, em unidades do mundo
        public int[] vizinhas;    // índices das áreas ligadas a esta
    }

    public string nomeDoCapitulo = "O Bosque Esquecido";
    public string tituloAbertura;            // título da tela de abertura
    [TextArea] public string[] abertura;     // narrativa mostrada ao começar o capítulo (não ao continuar um jogo salvo)
    public Area[] areas;

    public bool[] Descobertas { get; private set; }
    public int Atual { get; private set; } = -1;
    public int MemoriasTotal { get; private set; }
    public int MemoriasAchadas { get; private set; }
    public bool BrotoAchado { get; set; }
    public bool TemBroto { get; set; }      // este capítulo tem um Broto Vital escondido

    void Awake()
    {
        Instance = this;
        Descobertas = new bool[areas != null ? areas.Length : 0];
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    // usado ao continuar um jogo salvo
    public void Restaurar(bool[] salvas)
    {
        if (salvas == null) return;
        for (int i = 0; i < Descobertas.Length && i < salvas.Length; i++) Descobertas[i] = salvas[i];
    }

    public void RegistrarMemoria() { MemoriasTotal++; AtualizarHUD(); }
    public void MemoriaAchada() { MemoriasAchadas++; AtualizarHUD(); }

    void AtualizarHUD()
    {
        if (HUD.Instance != null) HUD.Instance.SetMemorias(MemoriasAchadas, MemoriasTotal);
    }

    void Start()
    {
        AtualizarHUD();
        // Salvamento roda depois deste Start, então aqui ainda dá para saber se o jogador escolheu "Continuar"
        if (!Jogo.ContinuarAoCarregar && abertura != null && abertura.Length > 0)
            Narrativa.Mostrar(tituloAbertura, "", abertura, null);
    }

    void Update()
    {
        var jogador = PlayerHealth.Instance;
        if (jogador == null || areas == null) return;
        Vector2 p = jogador.transform.position;
        for (int i = 0; i < areas.Length; i++)
        {
            if (!areas[i].limites.Contains(p)) continue;
            if (i != Atual)
            {
                Atual = i;
                Descobertas[i] = true;
                if (HUD.Instance != null) HUD.Instance.Banner(areas[i].nome);
            }
            break;
        }
    }
}
