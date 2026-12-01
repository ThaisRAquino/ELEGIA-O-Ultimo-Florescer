using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// ELEGIA - pausa (tecla Esc) e opções da tela de fim do capítulo.
public class MenuDoJogo : MonoBehaviour
{
    public static bool Pausado { get; private set; }

    public GameObject painelPausa;
    public MenuSimples menuPausa;   // 0 continuar, 1 controles, 2 opções, 3 menu inicial, 4 sair
    public Font fonteCorpo;         // usada na tela de controles
    public MenuSimples menuFim;     // (seguir para o próximo capítulo,) jogar de novo, menu inicial
    public string proximaCena;      // vazio no último capítulo
    public HUD hud;

    readonly List<Behaviour> travados = new List<Behaviour>();

    void Start()
    {
        Pausado = false;
        if (painelPausa != null) painelPausa.SetActive(false);
        if (menuPausa != null) menuPausa.Escolheu += AoEscolherPausa;
        if (menuFim != null) menuFim.Escolheu += AoEscolherFim;
    }

    void OnDestroy() { Pausado = false; }

    void Update()
    {
        if (TelaControles.Aberta || TelaOpcoes.Aberta) return;   // o Esc fecha a tela aberta por cima primeiro
        bool apertou = Controles.Apertou(Controles.Acao.Pausa) || (Pausado && Controles.Apertou(Controles.Acao.Voltar));
        if (!apertou) return;
        if (Pausado) Retomar();
        else if (PodePausar()) Pausar();
    }

    bool PodePausar()
    {
        if (Time.timeScale <= 0f || Narrativa.Bloqueando) return false;                                   // o mapa está aberto
        if (PlayerHealth.Instance != null && PlayerHealth.Instance.IsDead) return false;
        if (hud != null && hud.painelFim != null && hud.painelFim.activeSelf) return false;
        return true;
    }

    void Pausar()
    {
        Pausado = true;
        Time.timeScale = 0f;
        // desliga os comandos do Nilo enquanto o menu está aberto
        travados.Clear();
        if (PlayerHealth.Instance != null)
        {
            var nilo = PlayerHealth.Instance.gameObject;
            Travar(nilo.GetComponent<PlayerController>());
            Travar(nilo.GetComponent<PlayerCombat>());
            Travar(nilo.GetComponent<PlayerSeiva>());
        }
        if (painelPausa != null) painelPausa.SetActive(true);
    }

    void Travar(Behaviour b)
    {
        if (b == null || !b.enabled) return;
        b.enabled = false;
        travados.Add(b);
    }

    void Retomar()
    {
        if (painelPausa != null) painelPausa.SetActive(false);
        Time.timeScale = 1f;
        StartCoroutine(Destravar());
    }

    // espera um quadro, para o clique ou a tecla que fechou o menu não virar ataque ou pulo
    IEnumerator Destravar()
    {
        yield return null;
        foreach (var b in travados) if (b != null) b.enabled = true;
        travados.Clear();
        Pausado = false;
    }

    void AoEscolherPausa(int i)
    {
        if (i == 0) Retomar();
        else if (i == 1) TelaControles.Abrir(menuPausa, menuPausa.opcoes[0].font, fonteCorpo);
        else if (i == 2) TelaOpcoes.Abrir(menuPausa, menuPausa.opcoes[0].font, fonteCorpo);
        else if (i == 3) { Pausado = false; Jogo.IrParaMenu(); }
        else Jogo.Sair();
    }

    void AoEscolherFim(int i)
    {
        if (!string.IsNullOrEmpty(proximaCena))
        {
            if (i == 0) { Jogo.ProximoCapitulo(proximaCena); return; }
            i--;
        }
        if (i == 0) Jogo.NovoJogo();
        else Jogo.IrParaMenu();
    }
}
