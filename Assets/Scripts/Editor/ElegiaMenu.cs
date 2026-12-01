using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// ELEGIA - Passo 10: menu inicial, pausa, opções da tela de fim e salvamento.
// (o resto da classe está em ElegiaSetup.cs e ElegiaCapitulo1.cs)
public static partial class ElegiaSetup
{
    const string MenuPath = "Assets/Scenes/Menu.unity";
    static readonly Color Creme = new Color(0.9f, 0.89f, 0.84f);
    static readonly Color VerdeSeiva = new Color(0.62f, 1f, 0.72f);

    [MenuItem("ELEGIA/Menu inicial - Montar a tela de abertura")]
    public static void MontarMenuInicial()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Pare o jogo (botão Play) antes de montar a cena.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        int ground = EnsureLayer("Ground");
        var centro = new Vector2(0.5f, 0.5f);
        var terra = Importar(Cen + "/terra.png", 64f, centro, new Vector4(32, 32, 32, 32));
        var sant = Importar(Cen + "/santuario.png", 100f, new Vector2(0.5f, 8f / 256f), Vector4.zero);
        var niloParado = AssetDatabase.LoadAssetAtPath<Sprite>(NiloSprites + "/nilo_idle_0.png");
        if (terra == null)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Não encontrei a arte do cenário em " + Cen + ".", "OK");
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var luzGo = new GameObject("Luz Global");
        var luzGlobal = luzGo.AddComponent<Light2D>();
        luzGlobal.lightType = Light2D.LightType.Global;
        luzGlobal.color = new Color(0.66f, 0.72f, 0.95f);
        luzGlobal.intensity = 0.8f;

        // um pedaço do bosque, com o Nilo diante de um santuário
        var cenario = new GameObject("Cenario").transform;
        Faixa("Chao", terra, -20f, 60f, 0f, -7f, ground, cenario);
        if (sant != null)
        {
            var s = new GameObject("Santuario");
            s.transform.SetParent(cenario);
            s.transform.position = new Vector3(11.4f, 0f, 0f);
            var sr = s.AddComponent<SpriteRenderer>();
            sr.sprite = sant;
            sr.sortingOrder = 4;
            LuzPontual("Luz do Santuario", new Vector3(11.4f, 1.3f, 0f), new Color(1f, 0.86f, 0.5f), 1.2f, 6f, s.transform);
        }
        if (niloParado != null)
        {
            var n = new GameObject("Nilo");
            n.transform.SetParent(cenario);
            n.transform.position = new Vector3(10f, 0f, 0f);
            var sr = n.AddComponent<SpriteRenderer>();
            sr.sprite = niloParado;
            sr.sortingOrder = 10;
        }

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(16f, 2.2f, -10f);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 4f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Noite;
        camGo.AddComponent<AudioListener>();
        MontarFundo(camGo.transform);
        MontarAudio();
        PosProcessamento(cam, Bosque);

        // ----- interface -----
        var go = new GameObject("Menu");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var topo = new Vector2(0.5f, 1f);
        // logotipo do jogo (desenhado em Ferramentas/gerar_passo15_logo.py); sem ele, usa texto
        var logo = Importar(UI + "/logo_elegia.png", 100f, new Vector2(0.5f, 0.5f), Vector4.zero);
        if (logo != null)
        {
            var rl = UIRect(go.transform, "Logotipo", topo, new Vector2(0f, -185f), new Vector2(760f, 320f));
            var il = rl.gameObject.AddComponent<Image>();
            il.sprite = logo;
            il.preserveAspect = true;
            il.raycastTarget = false;
        }
        else
        {
            TextoUI(go.transform, "Titulo", topo, new Vector2(0f, -90f), new Vector2(1600f, 220f), "ELEGIA", 170, Creme).font = FonteTitulo();
            TextoUI(go.transform, "Subtitulo", topo, new Vector2(0f, -312f), new Vector2(1600f, 70f), "O Último Florescer", 48, VerdeSeiva).font = FonteTitulo();
        }
        var menu = Opcoes(go.transform, "Opcoes", new Vector2(0.5f, 0.5f), new Vector2(0f, -150f),
            new[] { "Novo jogo", "Continuar", "Controles", "Opções", "Sair" }, 56f, 40);
        TextoUI(go.transform, "Ajuda", new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1700f, 40f),
            "Setas e Enter, o mouse ou o controle para escolher", 24, new Color(0.6f, 0.63f, 0.72f));

        var rf = UIRect(go.transform, "Fade", centro, Vector2.zero, Vector2.zero);
        rf.anchorMin = Vector2.zero; rf.anchorMax = Vector2.one; rf.offsetMin = Vector2.zero; rf.offsetMax = Vector2.zero;
        var fd = rf.gameObject.AddComponent<Image>();
        fd.color = new Color(0.02f, 0.01f, 0.04f, 1f);
        fd.raycastTarget = false;

        var mi = go.AddComponent<MenuInicial>();
        mi.menu = menu;
        mi.fade = fd;
        mi.fonteCorpo = FontePadrao();

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, MenuPath);
        AtualizarCenasDoJogo();
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("ELEGIA",
            "Menu inicial montado e salvo em " + MenuPath + ".\n\nCom esta cena aberta, o Play começa pelo menu.",
            "OK");
    }

    [MenuItem("ELEGIA/Testes (com o jogo rodando)/Apagar o progresso salvo (funciona com o jogo parado)")]
    public static void TesteApagarSave()
    {
        Jogo.Apagar();
        EditorUtility.DisplayDialog("ELEGIA", "Progresso salvo apagado.", "OK");
    }

    // o jogo exportado começa pelo menu e depois carrega o capítulo
    static void AtualizarCenasDoJogo()
    {
        var cenas = new List<EditorBuildSettingsScene>();
        foreach (var caminho in new[] { MenuPath, CapituloPath, Capitulo2Path, Capitulo3Path })
            if (File.Exists(caminho)) cenas.Add(new EditorBuildSettingsScene(caminho, true));
        EditorBuildSettings.scenes = cenas.ToArray();
    }

    static Text TextoUI(Transform pai, string nome, Vector2 ancora, Vector2 pos, Vector2 tam, string texto, int tamanho, Color cor)
    {
        var rt = UIRect(pai, nome, ancora, pos, tam);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = FontePadrao();
        t.fontSize = tamanho;
        t.color = cor;
        t.alignment = TextAnchor.MiddleCenter;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.text = texto;
        return t;
    }

    // lista vertical de opções; "pos" é o centro da primeira
    static MenuSimples Opcoes(Transform pai, string nome, Vector2 ancora, Vector2 pos, string[] rotulos, float passo, int tamanho)
    {
        var raiz = UIRect(pai, nome, ancora, pos, new Vector2(10f, 10f));
        var menu = raiz.gameObject.AddComponent<MenuSimples>();
        menu.opcoes = new Text[rotulos.Length];
        for (int i = 0; i < rotulos.Length; i++)
        {
            menu.opcoes[i] = TextoUI(raiz, rotulos[i], new Vector2(0.5f, 0.5f), new Vector2(0f, -i * passo),
                new Vector2(700f, passo - 10f), rotulos[i], tamanho, Creme);
            menu.opcoes[i].font = FonteTitulo();
        }
        return menu;
    }

    // pausa, opções da tela de fim e salvamento (chamado na montagem do capítulo)
    static void MontarMenusDoJogo(string proximaCena = null, string rotuloProxima = null)
    {
        var go = GameObject.Find("HUD");
        if (go == null) return;
        var hud = go.GetComponent<HUD>();
        var meio = new Vector2(0.5f, 0.5f);

        MenuSimples menuFim = null;
        if (hud.painelFim != null)
            menuFim = Opcoes(hud.painelFim.transform, "Opcoes", meio, new Vector2(0f, -330f),
                string.IsNullOrEmpty(proximaCena)
                    ? new[] { "Jogar de novo", "Menu inicial" }
                    : new[] { rotuloProxima, "Jogar de novo", "Menu inicial" }, 66f, 38);

        var rp = UIRect(go.transform, "Pausa", meio, Vector2.zero, Vector2.zero);
        rp.anchorMin = Vector2.zero; rp.anchorMax = Vector2.one; rp.offsetMin = Vector2.zero; rp.offsetMax = Vector2.zero;
        var fundo = rp.gameObject.AddComponent<Image>();
        fundo.color = new Color(0.03f, 0.035f, 0.09f, 0.92f);
        fundo.raycastTarget = false;
        TextoUI(rp, "Titulo", meio, new Vector2(0f, 330f), new Vector2(1200f, 100f), "Pausa", 72, Creme).font = FonteTitulo();
        var menuPausa = Opcoes(rp, "Opcoes", meio, new Vector2(0f, 200f),
            new[] { "Continuar", "Controles", "Opções", "Menu inicial", "Sair do jogo" }, 66f, 42);
        TextoUI(rp, "Controles", meio, new Vector2(0f, -280f), new Vector2(1700f, 300f),
            "Teclado e mouse: andar A/D ou setas · pular Espaço · correr Shift · esquiva Ctrl ou botão direito\n" +
            "atacar J ou botão esquerdo · Onda R ou botão do meio · absorver/interagir E · curar segurar Q · visão F · mapa M · som N\n" +
            "Controle: A pula · X ataca · B esquiva · Y Onda · RT corre · RB absorve · LB cura · LT visão\n\n" +
            "Troque as teclas em \"Controles\".  O progresso é salvo ao descansar em um Santuário de Raízes.",
            27, new Color(0.7f, 0.73f, 0.82f));

        var m = go.AddComponent<MenuDoJogo>();
        m.painelPausa = rp.gameObject;
        m.menuPausa = menuPausa;
        m.menuFim = menuFim;
        m.hud = hud;
        m.fonteCorpo = FontePadrao();
        m.proximaCena = proximaCena;
        rp.gameObject.SetActive(false);

        new GameObject("Salvamento").AddComponent<Salvamento>();
    }
}
