using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// ELEGIA - todos os comandos do jogo num lugar só: teclado, mouse e controle (gamepad).
// Cada ação tem uma tecla principal que o jogador pode trocar (tela "Controles") e atalhos fixos:
// setas para andar, botões do mouse e o controle. As teclas escolhidas ficam salvas no PlayerPrefs.
public static class Controles
{
    public enum Acao { Esquerda, Direita, Cima, Baixo, Pular, Correr, Esquiva, Atacar, Onda, Absorver, Curar, Visao, Mapa, Pausa, Confirmar, Voltar }

    // ações que aparecem na tela de troca de teclas, na ordem em que aparecem
    public static readonly Acao[] Trocaveis = {
        Acao.Esquerda, Acao.Direita, Acao.Cima, Acao.Baixo, Acao.Pular, Acao.Correr, Acao.Esquiva,
        Acao.Atacar, Acao.Onda, Acao.Absorver, Acao.Curar, Acao.Visao, Acao.Mapa };

    static readonly Dictionary<Acao, string> padrao = new Dictionary<Acao, string> {
        { Acao.Esquerda, "<Keyboard>/a" }, { Acao.Direita, "<Keyboard>/d" },
        { Acao.Cima, "<Keyboard>/w" }, { Acao.Baixo, "<Keyboard>/s" },
        { Acao.Pular, "<Keyboard>/space" }, { Acao.Correr, "<Keyboard>/leftShift" },
        { Acao.Esquiva, "<Keyboard>/leftCtrl" }, { Acao.Atacar, "<Keyboard>/j" },
        { Acao.Onda, "<Keyboard>/r" }, { Acao.Absorver, "<Keyboard>/e" },
        { Acao.Curar, "<Keyboard>/q" }, { Acao.Visao, "<Keyboard>/f" },
        { Acao.Mapa, "<Keyboard>/m" }, { Acao.Pausa, "<Keyboard>/escape" },
        { Acao.Confirmar, "<Keyboard>/enter" }, { Acao.Voltar, "<Keyboard>/escape" } };

    // atalhos fixos (não mudam ao trocar a tecla principal)
    static readonly Dictionary<Acao, string[]> extras = new Dictionary<Acao, string[]> {
        { Acao.Esquerda, new[] { "<Keyboard>/leftArrow", "<Gamepad>/leftStick/left", "<Gamepad>/dpad/left" } },
        { Acao.Direita, new[] { "<Keyboard>/rightArrow", "<Gamepad>/leftStick/right", "<Gamepad>/dpad/right" } },
        { Acao.Cima, new[] { "<Keyboard>/upArrow", "<Gamepad>/leftStick/up", "<Gamepad>/dpad/up" } },
        { Acao.Baixo, new[] { "<Keyboard>/downArrow", "<Gamepad>/leftStick/down", "<Gamepad>/dpad/down" } },
        { Acao.Pular, new[] { "<Gamepad>/buttonSouth" } },
        { Acao.Correr, new[] { "<Gamepad>/rightTrigger" } },
        { Acao.Esquiva, new[] { "<Mouse>/rightButton", "<Mouse>/backButton", "<Mouse>/forwardButton", "<Gamepad>/buttonEast" } },
        { Acao.Atacar, new[] { "<Mouse>/leftButton", "<Gamepad>/buttonWest" } },
        { Acao.Onda, new[] { "<Mouse>/middleButton", "<Gamepad>/buttonNorth" } },
        { Acao.Absorver, new[] { "<Gamepad>/rightShoulder" } },
        { Acao.Curar, new[] { "<Gamepad>/leftShoulder" } },
        { Acao.Visao, new[] { "<Gamepad>/leftTrigger" } },
        { Acao.Mapa, new[] { "<Keyboard>/tab", "<Gamepad>/select" } },
        { Acao.Pausa, new[] { "<Gamepad>/start" } },
        { Acao.Confirmar, new[] { "<Keyboard>/numpadEnter", "<Keyboard>/space", "<Gamepad>/buttonSouth", "<Gamepad>/start" } },
        { Acao.Voltar, new[] { "<Gamepad>/buttonEast" } } };

    static readonly Dictionary<Acao, string> nomes = new Dictionary<Acao, string> {
        { Acao.Esquerda, "Andar para a esquerda" }, { Acao.Direita, "Andar para a direita" },
        { Acao.Cima, "Subir (escalar)" }, { Acao.Baixo, "Descer (escalar)" },
        { Acao.Pular, "Pular / Impulso Vital" }, { Acao.Correr, "Correr (segurar)" },
        { Acao.Esquiva, "Esquiva (dash)" }, { Acao.Atacar, "Atacar" }, { Acao.Onda, "Onda de Seiva" },
        { Acao.Absorver, "Absorver / interagir" }, { Acao.Curar, "Curar (segurar parado)" },
        { Acao.Visao, "Visão dos Ecos" }, { Acao.Mapa, "Mapa" }, { Acao.Pausa, "Pausa" },
        { Acao.Confirmar, "Confirmar" }, { Acao.Voltar, "Voltar" } };

    static readonly Dictionary<string, string> nomeDoControle = new Dictionary<string, string> {
        { "<Gamepad>/buttonSouth", "A" }, { "<Gamepad>/buttonEast", "B" }, { "<Gamepad>/buttonWest", "X" },
        { "<Gamepad>/buttonNorth", "Y" }, { "<Gamepad>/rightTrigger", "RT" }, { "<Gamepad>/leftTrigger", "LT" },
        { "<Gamepad>/rightShoulder", "RB" }, { "<Gamepad>/leftShoulder", "LB" }, { "<Gamepad>/select", "Select" },
        { "<Gamepad>/start", "Start" }, { "<Gamepad>/leftStick/left", "analógico" }, { "<Gamepad>/leftStick/right", "analógico" },
        { "<Gamepad>/leftStick/up", "analógico" }, { "<Gamepad>/leftStick/down", "analógico" } };

    static readonly Dictionary<string, string> nomeDoMouse = new Dictionary<string, string> {
        { "<Mouse>/leftButton", "botão esquerdo do mouse" }, { "<Mouse>/rightButton", "botão direito do mouse" },
        { "<Mouse>/middleButton", "botão do meio do mouse" } };

    static InputAction[] acoes;
    const string Prefixo = "elegia_tecla_";

    // o projeto não recarrega o código entre um Play e outro: recria as ações a cada vez que o jogo começa
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        if (operacao != null) { operacao.Dispose(); operacao = null; }
        if (acoes != null) foreach (var a in acoes) if (a != null) a.Dispose();
        acoes = null;
        ultima.Clear();
    }

    static InputAction A(Acao a)
    {
        if (acoes == null) Iniciar();
        return acoes[(int)a];
    }

    static void Iniciar()
    {
        var todas = (Acao[])Enum.GetValues(typeof(Acao));
        acoes = new InputAction[todas.Length];
        foreach (var a in todas)
        {
            var acao = new InputAction(a.ToString(), InputActionType.Button);
            acao.AddBinding(padrao[a]);                       // índice 0: a tecla que o jogador pode trocar
            if (extras.TryGetValue(a, out var lista))
                foreach (var caminho in lista) acao.AddBinding(caminho);
            string salvo = PlayerPrefs.GetString(Prefixo + a, "");
            if (!string.IsNullOrEmpty(salvo)) acao.ApplyBindingOverride(0, salvo);
            acao.Enable();
            acoes[(int)a] = acao;
        }
    }

    public static bool Segurando(Acao a) { return A(a).IsPressed(); }
    public static bool Apertou(Acao a) { return A(a).WasPressedThisFrame(); }
    public static bool Soltou(Acao a) { return A(a).WasReleasedThisFrame(); }

    public static float Horizontal { get { return (Segurando(Acao.Direita) ? 1f : 0f) - (Segurando(Acao.Esquerda) ? 1f : 0f); } }
    public static float Vertical { get { return (Segurando(Acao.Cima) ? 1f : 0f) - (Segurando(Acao.Baixo) ? 1f : 0f); } }

    // true quando o último comando veio do controle (troca sozinho ao usar o teclado ou o mouse)
    public static bool UltimoFoiControle { get; internal set; }
    public static bool UsandoControle { get { return UltimoFoiControle && Gamepad.current != null; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CriarVigia()
    {
        var go = new GameObject("Vigia dos Controles");
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<VigiaDosControles>();
    }

    // nome curto do comando no aparelho em uso: "Q" no teclado, "LB" no controle
    public static string Curto(Acao a)
    {
        if (UsandoControle)
        {
            string c = NoControle(a);
            if (!string.IsNullOrEmpty(c)) return c;
        }
        return Tecla(a);
    }

    // troca as marcas {Pular}, {Curar}, {Andar}... de um texto pelo botão certo
    public static string Resolver(string texto)
    {
        if (string.IsNullOrEmpty(texto) || texto.IndexOf('{') < 0) return texto;
        string andar = UsandoControle ? "o analógico" : Tecla(Acao.Esquerda) + " e " + Tecla(Acao.Direita) + " (ou as setas)";
        texto = texto.Replace("{Andar}", andar);
        foreach (Acao a in Enum.GetValues(typeof(Acao)))
            texto = texto.Replace("{" + a + "}", Curto(a));
        return texto;
    }

    public static string NomeDaAcao(Acao a) { return nomes[a]; }

    // nome da tecla principal, em português
    public static string Tecla(Acao a)
    {
        var acao = A(a);
        string caminho = acao.bindings[0].effectivePath;
        return NomeDaTecla(caminho);
    }

    public static string NomeDaTecla(string caminho)
    {
        if (string.IsNullOrEmpty(caminho)) return "—";
        string k = caminho.Substring(caminho.LastIndexOf('/') + 1);
        switch (k)
        {
            case "space": return "Espaço";
            case "leftShift": return "Shift esquerdo";
            case "rightShift": return "Shift direito";
            case "leftCtrl": return "Ctrl esquerdo";
            case "rightCtrl": return "Ctrl direito";
            case "leftAlt": return "Alt esquerdo";
            case "rightAlt": return "Alt direito";
            case "enter": return "Enter";
            case "tab": return "Tab";
            case "backspace": return "Backspace";
            case "escape": return "Esc";
            case "leftArrow": return "Seta esquerda";
            case "rightArrow": return "Seta direita";
            case "upArrow": return "Seta para cima";
            case "downArrow": return "Seta para baixo";
            case "capsLock": return "Caps Lock";
            case "semicolon": return "Ç";
            case "comma": return "Vírgula";
            case "period": return "Ponto";
            case "slash": return "/";
            case "quote": return "Acento";
        }
        if (k.StartsWith("numpad")) return "Num " + k.Substring(6);
        if (k.StartsWith("digit")) return k.Substring(5);
        return k.Length == 1 ? k.ToUpperInvariant() : char.ToUpperInvariant(k[0]) + k.Substring(1);
    }

    // texto para as dicas do jogo: "J ou botão esquerdo do mouse" (com controle: "X no controle")
    public static string Texto(Acao a)
    {
        var acao = A(a);
        string s = Tecla(a);
        string controle = null;
        for (int i = 1; i < acao.bindings.Count; i++)
        {
            string p = acao.bindings[i].path;
            if (nomeDoMouse.TryGetValue(p, out var m)) s += " ou " + m;
            if (controle == null && nomeDoControle.TryGetValue(p, out var c)) controle = c;
        }
        if (UsandoControle && controle != null) return controle + " no controle";
        return s;
    }

    public static string NoControle(Acao a)
    {
        var acao = A(a);
        for (int i = 1; i < acao.bindings.Count; i++)
            if (nomeDoControle.TryGetValue(acao.bindings[i].path, out var c)) return c;
        return "";
    }

    // ----- troca de tecla -----
    static InputActionRebindingExtensions.RebindingOperation operacao;
    public static bool Trocando { get { return operacao != null; } }

    public static void Trocar(Acao a, Action aoTerminar)
    {
        if (operacao != null) return;
        var acao = A(a);
        ultima[a] = acao.bindings[0].effectivePath;   // tecla antiga, para trocar com quem já usava a nova
        acao.Disable();
        operacao = acao.PerformInteractiveRebinding(0)
            .WithControlsHavingToMatchPath("<Keyboard>")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(op => Fim(a, true, aoTerminar))
            .OnCancel(op => Fim(a, false, aoTerminar));
        operacao.Start();
    }

    static void Fim(Acao a, bool trocou, Action aoTerminar)
    {
        var acao = A(a);
        if (operacao != null) { operacao.Dispose(); operacao = null; }
        if (trocou)
        {
            string novo = acao.bindings[0].effectivePath;
            // se outra ação usava a mesma tecla, ela fica com a tecla antiga desta
            foreach (var outra in Trocaveis)
            {
                if (outra == a) continue;
                if (A(outra).bindings[0].effectivePath == novo)
                {
                    string antiga = UltimaTecla(a);
                    A(outra).ApplyBindingOverride(0, antiga);
                    PlayerPrefs.SetString(Prefixo + outra, antiga);
                }
            }
            PlayerPrefs.SetString(Prefixo + a, novo);
            PlayerPrefs.Save();
        }
        acao.Enable();
        aoTerminar?.Invoke();
    }

    // guarda a tecla anterior para a troca entre duas ações
    static readonly Dictionary<Acao, string> ultima = new Dictionary<Acao, string>();
    static string UltimaTecla(Acao a)
    {
        return ultima.TryGetValue(a, out var s) ? s : padrao[a];
    }

    public static void RestaurarPadrao()
    {
        foreach (var a in Trocaveis)
        {
            A(a).RemoveBindingOverride(0);
            PlayerPrefs.DeleteKey(Prefixo + a);
        }
        ultima.Clear();
        PlayerPrefs.Save();
    }
}

// observa qual aparelho o jogador usou por último (teclado/mouse ou controle)
public class VigiaDosControles : MonoBehaviour
{
    void Update()
    {
        var g = Gamepad.current;
        if (g != null && !g.CheckStateIsAtDefaultIgnoringNoise())
        {
            // o analógico precisa sair bem do centro, para um controle parado não "roubar" a vez
            bool mexeu = g.leftStick.ReadValue().magnitude > 0.35f || g.rightStick.ReadValue().magnitude > 0.35f;
            bool apertou = g.buttonSouth.isPressed || g.buttonEast.isPressed || g.buttonWest.isPressed || g.buttonNorth.isPressed
                || g.leftShoulder.isPressed || g.rightShoulder.isPressed || g.leftTrigger.ReadValue() > 0.3f || g.rightTrigger.ReadValue() > 0.3f
                || g.dpad.ReadValue().magnitude > 0.5f || g.startButton.isPressed || g.selectButton.isPressed;
            if (mexeu || apertou) Controles.UltimoFoiControle = true;
        }
        var kb = Keyboard.current;
        if (kb != null && kb.anyKey.wasPressedThisFrame) Controles.UltimoFoiControle = false;
        var m = Mouse.current;
        if (m != null && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame || m.delta.ReadValue().magnitude > 3f))
            Controles.UltimoFoiControle = false;
    }
}
