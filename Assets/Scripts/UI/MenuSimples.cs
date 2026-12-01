using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// ELEGIA - lista de opções usada no menu inicial, na pausa e na tela de fim.
// Funciona com o teclado (setas ou W e S, Enter ou Espaço) e com o mouse (passar por cima e clicar).
public class MenuSimples : MonoBehaviour
{
    public Text[] opcoes;
    public Color corNormal = new Color(0.9f, 0.89f, 0.84f);
    public Color corAtiva = new Color(0.62f, 1f, 0.72f);
    public Color corDesligada = new Color(0.42f, 0.44f, 0.52f);

    public event Action<int> Escolheu;

    bool[] desligada;
    [System.NonSerialized] public bool bloqueado;   // outra tela por cima: ignora os comandos
    public int Atual { get { return atual; } }
    [System.NonSerialized] public bool ignorarCliqueNaLinha;   // a tela trata o clique por conta própria (ex.: setas das Opções)
    int atual, quadroInicial;
    Vector2 ultimoMouse;

    bool[] Desligadas()
    {
        if (desligada == null) desligada = new bool[opcoes != null ? opcoes.Length : 0];
        return desligada;
    }

    public void Desligar(int i)
    {
        if (i < 0 || i >= Desligadas().Length) return;
        desligada[i] = true;
        if (atual == i) Mover(1, false);
        Pintar();
    }

    // volta a aceitar comandos; ignora o resto deste quadro (a tecla que fechou a outra tela)
    public void Desbloquear()
    {
        bloqueado = false;
        quadroInicial = Time.frameCount;
    }

    void OnEnable()
    {
        quadroInicial = Time.frameCount;   // a tecla que abriu o menu não vale como escolha
        atual = 0;
        if (Desligadas().Length > 0 && desligada[0]) Mover(1, false);
        Pintar();
    }

    void Mover(int passo, bool comSom)
    {
        int n = Desligadas().Length;
        if (n == 0) return;
        for (int k = 0; k < n; k++)
        {
            atual = (atual + passo + n) % n;
            if (!desligada[atual]) break;
        }
        if (comSom) AudioManager.Tocar("pulo");
        Pintar();
    }

    void Pintar()
    {
        if (opcoes == null) return;
        for (int i = 0; i < opcoes.Length; i++)
        {
            if (opcoes[i] == null) continue;
            bool ativa = i == atual && !Desligadas()[i];
            opcoes[i].color = Desligadas()[i] ? corDesligada : (ativa ? corAtiva : corNormal);
            opcoes[i].transform.localScale = Vector3.one * (ativa ? 1.14f : 1f);
        }
    }

    int OpcaoSobOMouse(Vector2 pos)
    {
        for (int i = 0; i < opcoes.Length; i++)
            if (opcoes[i] != null && !Desligadas()[i]
                && RectTransformUtility.RectangleContainsScreenPoint(opcoes[i].rectTransform, pos, null)) return i;
        return -1;
    }

    void Update()
    {
        if (opcoes == null || opcoes.Length == 0 || Time.frameCount == quadroInicial) return;

        if (bloqueado || Controles.Trocando) return;
        if (Controles.Apertou(Controles.Acao.Cima)) Mover(-1, true);
        if (Controles.Apertou(Controles.Acao.Baixo)) Mover(1, true);
        if (Controles.Apertou(Controles.Acao.Confirmar))
        {
            Escolher();
            return;
        }

        var mouse = Mouse.current;
        if (mouse == null) return;
        Vector2 pos = mouse.position.ReadValue();
        int sob = OpcaoSobOMouse(pos);
        if (pos != ultimoMouse && sob >= 0 && sob != atual)
        {
            atual = sob;
            AudioManager.Tocar("pulo");
            Pintar();
        }
        ultimoMouse = pos;
        if (mouse.leftButton.wasPressedThisFrame && sob >= 0 && !ignorarCliqueNaLinha)
        {
            atual = sob;
            Pintar();
            Escolher();
        }
    }

    void Escolher()
    {
        if (Desligadas().Length == 0 || desligada[atual]) return;
        AudioManager.Tocar("coleta");
        if (Escolheu != null) Escolheu(atual);
    }
}
