using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// ELEGIA - ferramentas de montagem. Este arquivo só roda dentro do editor da Unity.
// Ele cria o menu "ELEGIA" na barra superior.
public static partial class ElegiaSetup
{
    const string ScenePath = "Assets/Scenes/Teste_Movimento.unity";
    const string SquarePath = "Assets/Sprites/Blocos/quadrado.png";
    const string MaterialPath = "Assets/Settings/SemAtrito.physicsMaterial2D";
    const string NiloSprites = "Assets/Sprites/Nilo";
    const string Cen = "Assets/Sprites/Cenario";
    const string UI = "Assets/Sprites/UI";
    const string Efe = "Assets/Sprites/Efeitos";
    const string CriSprites = "Assets/Sprites/Criatura";
    const string CriAnims = "Assets/Animations/Criatura";
    const string ArSprites = "Assets/Sprites/Arauto";
    const string ArAnims = "Assets/Animations/Arauto";
    const string ParticulaMat = "Assets/Settings/Particula.mat";
    const string NiloAnims = "Assets/Animations/Nilo";
    const string NiloController = "Assets/Animations/Nilo/Nilo.controller";
    const string NiloPrefab = "Assets/Prefabs/Nilo.prefab";
    const float NiloPPU = 200f;                                   // 256 px = 1,28 unidade
    static readonly Vector2 NiloPivot = new Vector2(0.5f, 22f / 160f); // linha do chão no desenho (desenho de 320 px, com 32 px de margem)

    static readonly Color Terra = new Color(0.16f, 0.14f, 0.21f);
    static readonly Color Musgo = new Color(0.21f, 0.44f, 0.30f);
    static readonly Color Raiz = new Color(0.31f, 0.60f, 0.41f);
    static readonly Color Manto = new Color(0.37f, 0.68f, 0.48f);
    static readonly Color Noite = new Color(0.047f, 0.055f, 0.122f);

    [MenuItem("ELEGIA/Passo 1 - Cena de teste (Nilo em blocos)")]
    public static void MontarPasso1() { MontarCena(1); }

    [MenuItem("ELEGIA/Passo 2 - Cena de teste (Nilo desenhado e animado)")]
    public static void MontarPasso2() { MontarCena(2); }

    [MenuItem("ELEGIA/Passo 3 - Cena de teste (cenário do Bosque)")]
    public static void MontarPasso3() { MontarCena(3); }

    [MenuItem("ELEGIA/Passo 4 - Cena de teste (vida, espinhos, abismo e santuário)")]
    public static void MontarPasso4() { MontarCena(4); }

    [MenuItem("ELEGIA/Passo 5 - Cena de teste (Seiva, lâmina, esquiva e criatura)")]
    public static void MontarPasso5() { MontarCena(5); }

    [MenuItem("ELEGIA/Passo 6 - Cena de teste (o Arauto)")]
    public static void MontarPasso6() { MontarCena(6); }

    [MenuItem("ELEGIA/Passo 7 - Cena de teste (com trilha e efeitos sonoros)")]
    public static void MontarPasso7() { MontarCena(7); }

    [MenuItem("ELEGIA/Passo 8 - Cena de teste (combo, Onda de Seiva e animações de ataque)")]
    public static void MontarPasso8() { MontarCena(8); }

    // ----- atalhos para testar com o jogo rodando -----
    static bool TesteProntoParaUsar()
    {
        if (EditorApplication.isPlaying && PlayerHealth.Instance != null) return true;
        EditorUtility.DisplayDialog("ELEGIA", "Este atalho só funciona com o jogo rodando (botão Play).", "OK");
        return false;
    }

    [MenuItem("ELEGIA/Testes (com o jogo rodando)/Dar todas as habilidades e 10 de Seiva")]
    public static void TesteDarTudo()
    {
        if (!TesteProntoParaUsar()) return;
        if (PlayerCombat.Instance != null) { PlayerCombat.Instance.hasBlade = true; PlayerCombat.Instance.hasWave = true; }
        if (PlayerSeiva.Instance != null) PlayerSeiva.Instance.Add(10);
        var controle = PlayerHealth.Instance.GetComponent<PlayerController>();
        if (controle != null) controle.hasImpulse = true;
        var eco = PlayerHealth.Instance.GetComponent<EchoVision>();
        if (eco != null) eco.hasVision = true;
    }

    [MenuItem("ELEGIA/Testes (com o jogo rodando)/Levar o Nilo até a arena do chefe")]
    public static void TesteIrParaArena()
    {
        if (!TesteProntoParaUsar()) return;
        // para um pouco antes da entrada da arena, onde quer que ela esteja na cena aberta
        var alvo = new Vector3(38.5f, 0.5f, 0f);
        var chefe = GameObject.Find("O Arauto");
        var arauto = chefe != null ? chefe.GetComponent<Arauto>() : null;
        if (arauto != null) alvo = new Vector3(arauto.arenaMinX - 2.2f, arauto.groundY + 0.5f, 0f);
        var errante = AcharNaCena<EcoErrante>("O Eco Errante");
        if (errante != null) alvo = new Vector3(errante.arenaMinX - 2.2f, errante.groundY + 0.5f, 0f);
        var rb = PlayerHealth.Instance.GetComponent<Rigidbody2D>();
        if (rb != null) { rb.position = alvo; rb.linearVelocity = Vector2.zero; }
        PlayerHealth.Instance.transform.position = alvo;
    }

    [MenuItem("ELEGIA/Testes (com o jogo rodando)/Tirar metade da vida do chefe (depois que ele acordar)")]
    public static void TesteFerirChefe()
    {
        if (!TesteProntoParaUsar()) return;
        var errante = AcharNaCena<EcoErrante>("O Eco Errante");
        if (errante != null) { errante.TakeHit(errante.maxHealth / 2, 0); return; }
        var arauto = AcharNaCena<Arauto>("O Arauto");
        if (arauto != null) arauto.TakeHit(arauto.maxHealth / 2, 0);
    }

    static T AcharNaCena<T>(string nome) where T : Component
    {
        var go = GameObject.Find(nome);
        return go != null ? go.GetComponent<T>() : null;
    }

    [MenuItem("ELEGIA/Testes (com o jogo rodando)/Curar o Nilo")]
    public static void TesteCurar()
    {
        if (!TesteProntoParaUsar()) return;
        PlayerHealth.Instance.HealFull();
    }

    static void MontarCena(int passo)
    {
        bool comArte = passo >= 2;      // Nilo desenhado
        bool comCenario = passo >= 3;   // chão, fundo, luzes e partículas
        bool comVida = passo >= 4;      // energia vital, perigos, santuário e HUD
        bool comCombate = passo >= 5;   // Seiva, lâmina, esquiva e criatura
        bool comChefe = passo >= 6;     // arena e o Arauto
        bool comAudio = passo >= 7;     // trilha e efeitos
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Pare o jogo (botão Play) antes de montar a cena.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EnsureTag("Climbable");
        int ground = EnsureLayer("Ground");
        if (ground < 0)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Não foi possível criar a camada Ground.", "OK");
            return;
        }
        Sprite quadrado = EnsureSquareSprite();
        PhysicsMaterial2D semAtrito = EnsureMaterial();

        RuntimeAnimatorController controlador = null;
        Sprite niloParado = null;
        if (comArte)
        {
            controlador = MontarAnimacoesDoNilo(out niloParado);
            if (controlador == null || niloParado == null)
            {
                EditorUtility.DisplayDialog("ELEGIA", "Não encontrei os desenhos do Nilo em " + NiloSprites + ".", "OK");
                return;
            }
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Transform camT = null; // preenchido mais abaixo
        var cenario = new GameObject("Cenario").transform;
        if (comCenario)
        {
            var terra = Importar(Cen + "/terra.png", 64f, new Vector2(0.5f, 0.5f), new Vector4(32, 32, 32, 32));
            var plat = Importar(Cen + "/plataforma.png", 64f, new Vector2(0.5f, 0.5f), new Vector4(64, 0, 64, 0));
            var raiz = Importar(Cen + "/raiz.png", 64f, new Vector2(0.5f, 0.5f), Vector4.zero);
            if (terra == null || plat == null || raiz == null)
            {
                EditorUtility.DisplayDialog("ELEGIA", "Não encontrei a arte do cenário em " + Cen + ".", "OK");
                return;
            }

            // luz ambiente azulada de noite; o Nilo carrega a própria luz
            var luzGo = new GameObject("Luz Global");
            var luz = luzGo.AddComponent<Light2D>();
            luz.lightType = Light2D.LightType.Global;
            luz.color = new Color(0.66f, 0.72f, 0.95f);
            luz.intensity = 0.8f;

            BlocoArte("Chao Esquerdo", terra, new Vector2(-1.5f, -1.5f), new Vector2(27f, 3f), ground, cenario);
            BlocoArte("Chao Direito", terra, new Vector2(25f, -1.5f), new Vector2(20f, 3f), ground, cenario);
            if (!comVida) BlocoArte("Fundo do Buraco", terra, new Vector2(13.5f, -2.5f), new Vector2(3f, 1f), ground, cenario);
            if (comVida)
            {
                // o buraco vira um abismo, e entram os espinhos e o santuário
                var esp = Importar(Cen + "/espinhos.png", 128f, new Vector2(0.5f, 0.5f), Vector4.zero);
                var sant = Importar(Cen + "/santuario.png", 100f, new Vector2(0.5f, 8f / 256f), Vector4.zero);
                var teclaE = Importar(UI + "/dica_e.png", 128f, new Vector2(0.5f, 0.5f), Vector4.zero);
                if (esp != null) Espinhos("Espinhos", esp, new Vector2(-3f, 0f), 2f, cenario);
                if (sant != null) Santuario("Santuario de Raizes", sant, teclaE, new Vector2(18f, 0f), cenario);
                if (sant != null && comChefe) Santuario("Santuario da Arena", sant, teclaE, new Vector2(37f, 0f), cenario);
            }
            BlocoArte("Parede Esquerda", terra, new Vector2(-15.5f, 6f), new Vector2(1f, 18f), ground, cenario);
            if (!comChefe) BlocoArte("Parede Direita", terra, new Vector2(35.5f, 6f), new Vector2(1f, 18f), ground, cenario);
            else
            {
                // depois do penhasco: um segundo santuário e a arena do Arauto
                BlocoArte("Chao da Arena", terra, new Vector2(48f, -1.5f), new Vector2(26f, 3f), ground, cenario);
                BlocoArte("Parede do Fim", terra, new Vector2(61.5f, 6f), new Vector2(1f, 18f), ground, cenario);
            }
            BlocoArte("Penhasco", terra, new Vector2(25f, 3f), new Vector2(6f, 6f), ground, cenario);
            PlataformaArte("Plataforma Baixa", plat, new Vector2(4f, 2.5f), 3f, ground, cenario);
            PlataformaArte("Plataforma Alta", plat, new Vector2(8.5f, 5f), 3f, ground, cenario);
            RaizArte("Raiz de Subida", raiz, new Vector2(21.5f, 3.5f), 7f, cenario);
            RaizArte("Raiz de Descida", raiz, new Vector2(28.5f, 3.5f), 7f, cenario);
        }
        else
        {
            var luzGo = new GameObject("Luz Global");
            var luz = luzGo.AddComponent<Light2D>();
            luz.lightType = Light2D.LightType.Global;
            luz.intensity = 1f;

            Bloco("Chao Esquerdo", quadrado, new Vector2(-1.5f, -1.5f), new Vector2(27f, 3f), Terra, ground, cenario, true);
            Bloco("Chao Direito", quadrado, new Vector2(25f, -1.5f), new Vector2(20f, 3f), Terra, ground, cenario, true);
            Bloco("Fundo do Buraco", quadrado, new Vector2(13.5f, -2.5f), new Vector2(3f, 1f), Terra, ground, cenario, true);
            Bloco("Parede Esquerda", quadrado, new Vector2(-15.5f, 6f), new Vector2(1f, 18f), Terra, ground, cenario, false);
            Bloco("Parede Direita", quadrado, new Vector2(35.5f, 6f), new Vector2(1f, 18f), Terra, ground, cenario, false);
            Bloco("Plataforma Baixa", quadrado, new Vector2(4f, 2.5f), new Vector2(3f, 0.5f), Terra, ground, cenario, true);
            Bloco("Plataforma Alta", quadrado, new Vector2(8.5f, 5f), new Vector2(3f, 0.5f), Terra, ground, cenario, true);
            Bloco("Penhasco", quadrado, new Vector2(25f, 3f), new Vector2(6f, 6f), Terra, ground, cenario, true);
            RaizEscalavel("Raiz de Subida", quadrado, new Vector2(21.5f, 3.5f), new Vector2(0.6f, 7f), cenario);
            RaizEscalavel("Raiz de Descida", quadrado, new Vector2(28.5f, 3.5f), new Vector2(0.6f, 7f), cenario);
        }

        // ----- Nilo -----
        var nilo = new GameObject("Nilo");
        nilo.tag = "Player";
        nilo.transform.position = new Vector3(-10f, 0.5f, 0f);
        nilo.AddComponent<Rigidbody2D>();
        var caixa = nilo.AddComponent<BoxCollider2D>();
        caixa.sharedMaterial = semAtrito;
        if (comArte)
        {
            caixa.size = new Vector2(0.6f, 0.9f);
            var visual = new GameObject("Visual");
            visual.transform.SetParent(nilo.transform);
            visual.transform.localPosition = new Vector3(0f, -0.45f, 0f); // pés na base da caixa de colisão
            var sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = niloParado;
            sr.sortingOrder = 10;
            var anim = visual.AddComponent<Animator>();
            anim.runtimeAnimatorController = controlador;
        }
        else
        {
            nilo.transform.localScale = new Vector3(0.6f, 0.9f, 1f);
            caixa.size = Vector2.one;
            var sr = nilo.AddComponent<SpriteRenderer>();
            sr.sprite = quadrado;
            sr.color = Manto;
            sr.sortingOrder = 10;
        }
        var controle = nilo.AddComponent<PlayerController>();
        controle.groundLayer = 1 << ground;
        if (comCenario)
        {
            // luz de Seiva que o Nilo carrega
            var luzNilo = new GameObject("Luz do Nilo");
            luzNilo.transform.SetParent(nilo.transform);
            luzNilo.transform.localPosition = new Vector3(0f, 0.1f, 0f);
            var ln = luzNilo.AddComponent<Light2D>();
            ln.lightType = Light2D.LightType.Point;
            ln.color = new Color(1f, 0.9f, 0.62f);
            ln.intensity = 0.9f;
            ln.pointLightInnerRadius = 0.4f;
            ln.pointLightOuterRadius = 4.5f;

            // setinha de dica para escalar
            var dicaSprite = Importar(Cen + "/dica_subir.png", 128f, new Vector2(0.5f, 0.5f), Vector4.zero);
            var dica = new GameObject("Dica Subir");
            dica.transform.SetParent(nilo.transform);
            dica.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            var dsr = dica.AddComponent<SpriteRenderer>();
            dsr.sprite = dicaSprite;
            dsr.sortingOrder = 30;
            dica.SetActive(false);
            controle.climbHint = dica;
        }
        PlayerHealth vida = comVida ? nilo.AddComponent<PlayerHealth>() : null;
        if (comCombate)
        {
            var centro = new Vector2(0.5f, 0.5f);
            var seivaComp = nilo.AddComponent<PlayerSeiva>();
            var pulsoGo = new GameObject("Pulso de Absorcao");
            pulsoGo.transform.SetParent(nilo.transform);
            pulsoGo.transform.localPosition = Vector3.zero;
            var psr = pulsoGo.AddComponent<SpriteRenderer>();
            psr.sprite = Importar(Efe + "/anel.png", 64f, centro, Vector4.zero);
            psr.sortingOrder = 11;
            psr.enabled = false;
            seivaComp.pulso = psr;

            var combate = nilo.AddComponent<PlayerCombat>();
            var corteGo = new GameObject("Corte da Lamina");
            corteGo.transform.SetParent(nilo.transform);
            corteGo.transform.localPosition = Vector3.zero;
            var csr = corteGo.AddComponent<SpriteRenderer>();
            csr.sprite = Importar(Efe + "/corte.png", 80f, new Vector2(0.34f, 0.5f), Vector4.zero);
            csr.sortingOrder = 12;
            csr.enabled = false;
            combate.corte = csr;
            combate.ondaSprite = Importar(Efe + "/onda_seiva.png", 80f, centro, Vector4.zero);
        }
        if (comArte)
        {
            Directory.CreateDirectory("Assets/Prefabs");
            PrefabUtility.SaveAsPrefabAssetAndConnect(nilo, NiloPrefab, InteractionMode.AutomatedAction);
        }

        // ----- câmera -----
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(-10f, 2.5f, -10f);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = comArte ? 6f : 8f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Noite;
        camGo.AddComponent<AudioListener>();
        var seguir = camGo.AddComponent<CameraFollow>();
        seguir.target = nilo.transform;
        camT = camGo.transform;
        if (comCenario) MontarFundo(camT);
        if (comVida) MontarHUD(vida);
        if (comAudio) MontarAudio();
        if (comCombate)
        {
            var centro = new Vector2(0.5f, 0.5f);
            var frag = Importar(UI + "/seiva.png", 128f, centro, Vector4.zero);
            var lamina = Importar(Efe + "/lamina.png", 100f, new Vector2(0.5f, 4f / 128f), Vector4.zero);
            var coletaveis = new GameObject("Coletaveis").transform;
            LaminaNoChao(lamina, new Vector2(-7.5f, 0f), coletaveis);
            foreach (var pos in new[] {
                new Vector2(-6f, 0.7f), new Vector2(-5.2f, 0.7f), new Vector2(4f, 3.6f), new Vector2(8.5f, 6.1f),
                new Vector2(16.3f, 0.7f), new Vector2(24f, 6.9f), new Vector2(26f, 6.9f), new Vector2(31f, 0.7f) })
                Fragmento(frag, pos, coletaveis);

            var inimigos = new GameObject("Inimigos").transform;
            var ctrlCriatura = MontarAnimacoesDaCriatura(out Sprite criaturaParada);
            var alertaSprite = Importar(Efe + "/alerta.png", 128f, centro, Vector4.zero);
            if (ctrlCriatura != null)
            {
                Criatura(ctrlCriatura, criaturaParada, alertaSprite, 8.5f, 6.2f, 11.4f, inimigos);
                Criatura(ctrlCriatura, criaturaParada, alertaSprite, 32f, 29.8f, 34.4f, inimigos);
            }
            if (comChefe)
            {
                var portao = Importar(Efe + "/portao.png", 64f, centro, Vector4.zero);
                var entrada = Portao("Portao de Entrada", portao, new Vector2(39.5f, 3f), 6f, ground, cenario);
                var saida = Portao("Portao de Saida", portao, new Vector2(56.5f, 3f), 6f, ground, cenario);
                var luzAmbiente = GameObject.Find("Luz Global");
                MontarArauto(new Vector2(52f, 0f), 40f, 56f, entrada, saida,
                    luzAmbiente != null ? luzAmbiente.GetComponent<Light2D>() : null, inimigos);
                foreach (var pos in new[] { new Vector2(58f, 0.7f), new Vector2(59f, 0.7f), new Vector2(60f, 0.7f) })
                    Fragmento(frag, pos, coletaveis);
            }
        }

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = nilo;
        EditorUtility.DisplayDialog("ELEGIA",
            "Cena de teste montada e salva em " + ScenePath + ".\n\nAperte Play e teste: setas ou A/D, Shift para correr, Espaço para pular e seta para cima nas raízes verdes.",
            "OK");
    }

    // ================= animações do Nilo =================

    static RuntimeAnimatorController MontarAnimacoesDoNilo(out Sprite parado)
    {
        parado = null;
        if (!Directory.Exists(NiloSprites)) return null;
        AssetDatabase.Refresh();
        Directory.CreateDirectory(NiloAnims);

        var idle = CriarClip("Idle", CarregarQuadros("idle"), 7f);
        var walk = CriarClip("Walk", CarregarQuadros("walk"), 12f);
        var run = CriarClip("Run", CarregarQuadros("run"), 16f);
        var jump = CriarClip("Jump", CarregarQuadros("jump"), 8f);
        var fall = CriarClip("Fall", CarregarQuadros("fall"), 8f);
        var climb = CriarClip("Climb", CarregarQuadros("climb"), 8f);
        // golpes e esquiva (os golpes não repetem: param no último desenho)
        var atk1 = CriarClip("Attack1", CarregarQuadros("atk1"), 13f, false);
        var atk2 = CriarClip("Attack2", CarregarQuadros("atk2"), 13f, false);
        var atk3 = CriarClip("Attack3", CarregarQuadros("atk3"), 9f, false);
        var dodge = CriarClip("Dodge", CarregarQuadros("dodge"), 12f);
        if (idle == null || walk == null || run == null || jump == null || fall == null || climb == null) return null;
        parado = AssetDatabase.LoadAssetAtPath<Sprite>(NiloSprites + "/nilo_idle_0.png");

        if (File.Exists(NiloController)) AssetDatabase.DeleteAsset(NiloController);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(NiloController);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("ClimbMove", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Climbing", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Running", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("Action", AnimatorControllerParameterType.Int);   // 0 nada, 1-3 golpes, 4 esquiva

        var sm = ctrl.layers[0].stateMachine;
        var sIdle = sm.AddState("Idle", new Vector3(300, 0)); sIdle.motion = idle;
        var sWalk = sm.AddState("Walk", new Vector3(300, 70)); sWalk.motion = walk;
        var sRun = sm.AddState("Run", new Vector3(300, 140)); sRun.motion = run;
        var sJump = sm.AddState("Jump", new Vector3(300, 210)); sJump.motion = jump;
        var sFall = sm.AddState("Fall", new Vector3(300, 280)); sFall.motion = fall;
        var sClimb = sm.AddState("Climb", new Vector3(300, 350)); sClimb.motion = climb;
        sClimb.speedParameterActive = true;
        sClimb.speedParameter = "ClimbMove";
        sm.defaultState = sIdle;

        // Cada transição sai de "Any State" e as condições nunca são verdadeiras ao mesmo tempo.
        // Golpes e esquiva têm prioridade: valem quando Action é diferente de zero.
        AnimationClip[] acoes = { atk1, atk2, atk3, dodge };
        string[] nomesAcoes = { "Attack1", "Attack2", "Attack3", "Dodge" };
        for (int i = 0; i < acoes.Length; i++)
        {
            if (acoes[i] == null) continue;
            var sa = sm.AddState(nomesAcoes[i], new Vector3(560, i * 70));
            sa.motion = acoes[i];
            var ta = Transicao(sm, sa);
            ta.AddCondition(AnimatorConditionMode.Equals, i + 1, "Action");
        }

        var t = Transicao(sm, sClimb);
        t.AddCondition(AnimatorConditionMode.If, 0, "Climbing");
        t.AddCondition(AnimatorConditionMode.Equals, 0, "Action");

        t = Transicao(sm, sJump);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Climbing");
        t.AddCondition(AnimatorConditionMode.Equals, 0, "Action");
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
        t.AddCondition(AnimatorConditionMode.Greater, 0.1f, "VerticalSpeed");

        t = Transicao(sm, sFall);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Climbing");
        t.AddCondition(AnimatorConditionMode.Equals, 0, "Action");
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
        t.AddCondition(AnimatorConditionMode.Less, 0.1f, "VerticalSpeed");

        t = Transicao(sm, sRun);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Climbing");
        t.AddCondition(AnimatorConditionMode.Equals, 0, "Action");
        t.AddCondition(AnimatorConditionMode.If, 0, "Grounded");
        t.AddCondition(AnimatorConditionMode.If, 0, "Running");

        t = Transicao(sm, sWalk);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Climbing");
        t.AddCondition(AnimatorConditionMode.Equals, 0, "Action");
        t.AddCondition(AnimatorConditionMode.If, 0, "Grounded");
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Running");
        t.AddCondition(AnimatorConditionMode.Greater, 0.4f, "Speed");

        t = Transicao(sm, sIdle);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Climbing");
        t.AddCondition(AnimatorConditionMode.Equals, 0, "Action");
        t.AddCondition(AnimatorConditionMode.If, 0, "Grounded");
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "Running");
        t.AddCondition(AnimatorConditionMode.Less, 0.4f, "Speed");

        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
        return ctrl;
    }

    static AnimatorStateTransition Transicao(AnimatorStateMachine sm, AnimatorState destino)
    {
        var t = sm.AddAnyStateTransition(destino);
        t.hasExitTime = false;
        t.duration = 0f;
        t.canTransitionToSelf = false;
        return t;
    }

    static Sprite[] CarregarQuadros(string nome)
    {
        var lista = new List<Sprite>();
        for (int i = 0; i < 64; i++)
        {
            string path = NiloSprites + "/nilo_" + nome + "_" + i + ".png";
            if (!File.Exists(path)) break;
            ConfigurarSpriteDoNilo(path);
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s != null) lista.Add(s);
        }
        return lista.ToArray();
    }

    static void ConfigurarSpriteDoNilo(string path)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null)
        {
            AssetDatabase.ImportAsset(path);
            imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
        }
        var st = new TextureImporterSettings();
        imp.ReadTextureSettings(st);
        bool certo = st.textureType == TextureImporterType.Sprite
            && st.spriteMode == (int)SpriteImportMode.Single
            && Mathf.Approximately(st.spritePixelsPerUnit, NiloPPU)
            && st.spriteAlignment == (int)SpriteAlignment.Custom
            && Vector2.Distance(st.spritePivot, NiloPivot) < 0.0001f
            && st.filterMode == FilterMode.Bilinear
            && !st.mipmapEnabled
            && st.spriteMeshType == SpriteMeshType.FullRect
            && imp.textureCompression == TextureImporterCompression.Uncompressed;
        if (certo) return;
        st.textureType = TextureImporterType.Sprite;
        st.spriteMode = (int)SpriteImportMode.Single;
        st.spritePixelsPerUnit = NiloPPU;
        st.spriteAlignment = (int)SpriteAlignment.Custom;
        st.spritePivot = NiloPivot;
        st.filterMode = FilterMode.Bilinear;
        st.mipmapEnabled = false;
        st.alphaIsTransparency = true;
        st.spriteMeshType = SpriteMeshType.FullRect;
        imp.SetTextureSettings(st);
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();
    }

    static AnimationClip CriarClip(string nome, Sprite[] quadros, float fps, bool repetir = true)
    {
        if (quadros == null || quadros.Length == 0) return null;
        string path = NiloAnims + "/Nilo_" + nome + ".anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        bool novo = clip == null;
        if (novo) clip = new AnimationClip();
        clip.frameRate = fps;

        // um quadro-chave por desenho, mais um no fim para o último desenho durar o tempo certo
        var chaves = new ObjectReferenceKeyframe[quadros.Length + 1];
        for (int i = 0; i < quadros.Length; i++)
            chaves[i] = new ObjectReferenceKeyframe { time = i / fps, value = quadros[i] };
        chaves[quadros.Length] = new ObjectReferenceKeyframe { time = quadros.Length / fps, value = quadros[quadros.Length - 1] };
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, chaves);

        var cfg = AnimationUtility.GetAnimationClipSettings(clip);
        cfg.loopTime = repetir;
        AnimationUtility.SetAnimationClipSettings(clip, cfg);

        if (novo) AssetDatabase.CreateAsset(clip, path);
        else EditorUtility.SetDirty(clip);
        return clip;
    }

    // ================= áudio (Passo 7) =================

    static void MontarAudio()
    {
        const string sfx = "Assets/Audio/SFX";
        const string mus = "Assets/Audio/Musica";
        if (!Directory.Exists(sfx)) return;
        AssetDatabase.Refresh();
        // volume de cada efeito; os que não estão na lista entram com 1
        var volumes = new Dictionary<string, float> {
            { "pulo", 0.45f }, { "corte", 0.6f }, { "esquiva", 0.6f }, { "alerta", 0.45f }, { "acerto", 0.8f },
            { "coleta", 0.7f }, { "absorver", 0.7f }, { "impacto", 0.9f }, { "rugido", 0.9f } };
        var lista = new List<AudioManager.Som>();
        foreach (var arquivo in Directory.GetFiles(sfx, "*.wav"))
        {
            string path = arquivo.Replace(System.IO.Path.DirectorySeparatorChar, '/');
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) continue;
            string nome = Path.GetFileNameWithoutExtension(path);
            float v;
            lista.Add(new AudioManager.Som { nome = nome, clip = clip, volume = volumes.TryGetValue(nome, out v) ? v : 1f });
        }
        var go = new GameObject("Audio");
        var am = go.AddComponent<AudioManager>();
        am.sons = lista.ToArray();
        am.musicaBosque = AssetDatabase.LoadAssetAtPath<AudioClip>(mus + "/bosque.wav");
        am.musicaFlorescer = AssetDatabase.LoadAssetAtPath<AudioClip>(mus + "/bosque_florescer.wav");
        am.musicaChefe = AssetDatabase.LoadAssetAtPath<AudioClip>(mus + "/chefe.wav");
    }

    // ================= o Arauto (Passo 6) =================

    static GameObject Portao(string nome, Sprite s, Vector2 centro, float altura, int camada, Transform pai)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = centro;
        go.layer = camada;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(1f, altura);
        sr.sortingOrder = 5;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, altura);
        col.offset = Vector2.zero;
        return go;
    }

    static void MontarArauto(Vector2 base_, float minX, float maxX, GameObject entrada, GameObject saida, Light2D luzGlobal, Transform pai)
    {
        if (!Directory.Exists(ArSprites)) return;
        Directory.CreateDirectory(ArAnims);
        var pivot = new Vector2(0.5f, 12f / 256f);
        var nomes = new[,] {
            { "Sleep", "arauto_sleep", "2" }, { "Idle", "arauto_idle", "3" }, { "ChargeTele", "arauto_chargetele", "16" },
            { "Charge", "arauto_charge", "8" }, { "Stun", "arauto_stun", "6" }, { "JumpTele", "arauto_jumptele", "8" },
            { "Jump", "arauto_jump", "8" }, { "RootTele", "arauto_roottele", "10" }, { "Phase", "arauto_phase", "16" } };
        string path = ArAnims + "/Arauto.controller";
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
        var sm = ctrl.layers[0].stateMachine;
        Sprite dormindo = null;
        for (int i = 0; i < nomes.GetLength(0); i++)
        {
            var quadros = Quadros(ArSprites, nomes[i, 1], 100f, pivot);
            var clip = Clip(ArAnims + "/Arauto_" + nomes[i, 0] + ".anim", quadros, float.Parse(nomes[i, 2]));
            if (clip == null) continue;
            var st = sm.AddState(nomes[i, 0], new Vector3(300, i * 60));
            st.motion = clip;
            if (i == 0) { sm.defaultState = st; dormindo = quadros[0]; }
        }
        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();

        var go = new GameObject("O Arauto");
        go.transform.SetParent(pai);
        go.transform.position = base_;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.8f, 2f);
        col.offset = new Vector2(0f, 1f);

        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(1.35f, 1.35f, 1f);
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = dormindo;
        sr.sortingOrder = 8;
        var anim = visual.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;

        var luz = new GameObject("Brilho da Corrupcao");
        luz.transform.SetParent(go.transform);
        luz.transform.localPosition = new Vector3(0f, 1.2f, 0f);
        var l = luz.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.color = new Color(1f, 0.35f, 0.42f);
        l.intensity = 0.9f;
        l.pointLightInnerRadius = 0.4f;
        l.pointLightOuterRadius = 4.5f;

        var a = go.AddComponent<Arauto>();
        a.arenaMinX = minX;
        a.arenaMaxX = maxX;
        a.groundY = base_.y;
        a.portaEntrada = entrada;
        a.portaSaida = saida;
        a.anim = anim;
        a.sprite = sr;
        a.luzGlobal = luzGlobal;
        a.marcaSprite = Importar(Efe + "/marca.png", 64f, new Vector2(0.5f, 0.5f), Vector4.zero);
        a.raizSprite = Importar(Efe + "/raiz_ataque.png", 64f, new Vector2(0.5f, 0f), Vector4.zero);
        a.ondaSprite = Importar(Efe + "/onda.png", 64f, new Vector2(0.5f, 0f), Vector4.zero);
    }

    // ================= Seiva, lâmina e criatura (Passo 5) =================

    static void Fragmento(Sprite s, Vector2 pos, Transform pai)
    {
        var go = new GameObject("Fragmento de Seiva");
        go.transform.SetParent(pai);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = 6;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.3f;
        var luz = go.AddComponent<Light2D>();
        luz.lightType = Light2D.LightType.Point;
        luz.color = new Color(0.62f, 1f, 0.72f);
        luz.intensity = 0.6f;
        luz.pointLightInnerRadius = 0.1f;
        luz.pointLightOuterRadius = 1.6f;
        go.AddComponent<SeivaFragment>();
    }

    static void LaminaNoChao(Sprite s, Vector2 base_, Transform pai)
    {
        var go = new GameObject("Lamina de Seiva");
        go.transform.SetParent(pai);
        go.transform.position = base_;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = 6;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.7f, 1.1f);
        col.offset = new Vector2(0f, 0.6f);
        var luz = go.AddComponent<Light2D>();
        luz.lightType = Light2D.LightType.Point;
        luz.color = new Color(0.7f, 1f, 0.75f);
        luz.intensity = 0.9f;
        luz.pointLightInnerRadius = 0.2f;
        luz.pointLightOuterRadius = 2.6f;
        go.AddComponent<BladePickup>();
    }

    static void Criatura(RuntimeAnimatorController ctrl, Sprite parada, Sprite alertaSprite, float x, float minX, float maxX, Transform pai, float y = 0f)
    {
        var go = new GameObject("Criatura Corrompida");
        go.transform.SetParent(pai);
        go.transform.position = new Vector3(x, y, 0f);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.05f, 0.8f);
        col.offset = new Vector2(0f, 0.46f);

        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = Vector3.one * 1.3f;   // maior, para ser lida com clareza
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = parada;
        sr.sortingOrder = 8;
        // brilho vermelho dos olhos: a criatura se destaca no escuro
        var olhos = new GameObject("Brilho dos Olhos");
        olhos.transform.SetParent(go.transform);
        olhos.transform.localPosition = new Vector3(0.2f, 0.6f, 0f);
        var lo = olhos.AddComponent<Light2D>();
        lo.lightType = Light2D.LightType.Point;
        lo.color = new Color(1f, 0.35f, 0.42f);
        lo.intensity = 0.7f;
        lo.pointLightInnerRadius = 0.1f;
        lo.pointLightOuterRadius = 1.8f;
        var anim = visual.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;

        var al = new GameObject("Alerta");
        al.transform.SetParent(go.transform);
        al.transform.localPosition = new Vector3(0f, 1.45f, 0f);
        var asr = al.AddComponent<SpriteRenderer>();
        asr.sprite = alertaSprite;
        asr.sortingOrder = 30;
        al.SetActive(false);

        var c = go.AddComponent<CorruptedCreature>();
        c.patrolMinX = minX;
        c.patrolMaxX = maxX;
        c.anim = anim;
        c.sprite = sr;
        c.alerta = al;
    }

    static Sprite[] Quadros(string pasta, string prefixo, float ppu, Vector2 pivot)
    {
        var lista = new List<Sprite>();
        for (int i = 0; i < 64; i++)
        {
            var s = Importar(pasta + "/" + prefixo + "_" + i + ".png", ppu, pivot, Vector4.zero);
            if (s == null) break;
            lista.Add(s);
        }
        return lista.ToArray();
    }

    static AnimationClip Clip(string path, Sprite[] quadros, float fps)
    {
        if (quadros == null || quadros.Length == 0) return null;
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        bool novo = clip == null;
        if (novo) clip = new AnimationClip();
        clip.frameRate = fps;
        var chaves = new ObjectReferenceKeyframe[quadros.Length + 1];
        for (int i = 0; i < quadros.Length; i++)
            chaves[i] = new ObjectReferenceKeyframe { time = i / fps, value = quadros[i] };
        chaves[quadros.Length] = new ObjectReferenceKeyframe { time = quadros.Length / fps, value = quadros[quadros.Length - 1] };
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), chaves);
        var cfg = AnimationUtility.GetAnimationClipSettings(clip);
        cfg.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, cfg);
        if (novo) AssetDatabase.CreateAsset(clip, path);
        else EditorUtility.SetDirty(clip);
        return clip;
    }

    static RuntimeAnimatorController MontarAnimacoesDaCriatura(out Sprite parada)
    {
        parada = null;
        if (!Directory.Exists(CriSprites)) return null;
        Directory.CreateDirectory(CriAnims);
        var pivot = new Vector2(0.5f, 8f / 128f);
        var walk = Clip(CriAnims + "/Criatura_Walk.anim", Quadros(CriSprites, "criatura_walk", 128f, pivot), 8f);
        var tele = Clip(CriAnims + "/Criatura_Telegraph.anim", Quadros(CriSprites, "criatura_tele", 128f, pivot), 16f);
        var lunge = Clip(CriAnims + "/Criatura_Lunge.anim", Quadros(CriSprites, "criatura_lunge", 128f, pivot), 8f);
        var rest = Clip(CriAnims + "/Criatura_Rest.anim", Quadros(CriSprites, "criatura_rest", 128f, pivot), 3f);
        if (walk == null || tele == null || lunge == null || rest == null) return null;
        parada = AssetDatabase.LoadAssetAtPath<Sprite>(CriSprites + "/criatura_walk_0.png");

        string path = CriAnims + "/Criatura.controller";
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
        var sm = ctrl.layers[0].stateMachine;
        // o script CorruptedCreature troca de estado com anim.Play("nome")
        var sWalk = sm.AddState("Walk", new Vector3(300, 0)); sWalk.motion = walk;
        var sTele = sm.AddState("Telegraph", new Vector3(300, 70)); sTele.motion = tele;
        var sLunge = sm.AddState("Lunge", new Vector3(300, 140)); sLunge.motion = lunge;
        var sRest = sm.AddState("Rest", new Vector3(300, 210)); sRest.motion = rest;
        sm.defaultState = sWalk;
        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
        return ctrl;
    }

    // ================= perigos, santuário e HUD (Passo 4) =================

    // fossos abertos no chão (x0, x1, altura do chão): a decoração não nasce em cima deles
    static readonly List<Vector3> fossos = new List<Vector3>();

    // espinhos ficam no fundo de um fosso, para o jogador ver de longe que ali não se pisa
    static void Espinhos(string nome, Sprite s, Vector2 base_, float largura, Transform pai, float fosso = 1.25f)
    {
        if (fosso > 0f && Cavar(pai, base_, largura + 0.5f, fosso)) base_.y -= fosso;
        CriarEspinhos(nome, s, base_, largura, pai);
    }

    static bool Cavar(Transform pai, Vector2 base_, float largura, float prof)
    {
        float x0 = base_.x - largura / 2f, x1 = base_.x + largura / 2f;
        foreach (Transform t in pai)
        {
            var sr = t.GetComponent<SpriteRenderer>();
            var col = t.GetComponent<BoxCollider2D>();
            if (sr == null || col == null || col.isTrigger || sr.drawMode != SpriteDrawMode.Tiled) continue;
            float topo = t.position.y + col.size.y / 2f, fundo = t.position.y - col.size.y / 2f;
            float bx0 = t.position.x - col.size.x / 2f, bx1 = t.position.x + col.size.x / 2f;
            if (Mathf.Abs(topo - base_.y) > 0.05f || bx0 > x0 - 0.5f || bx1 < x1 + 0.5f) continue;
            if (topo - fundo < prof + 0.5f) continue;   // bloco fino demais para um fosso
            string nome = t.name;
            int camada = t.gameObject.layer;
            var arte = sr.sprite;
            Object.DestroyImmediate(t.gameObject);
            Faixa(nome + " (oeste)", arte, bx0, x0, topo, fundo, camada, pai);
            Faixa(nome + " (leste)", arte, x1, bx1, topo, fundo, camada, pai);
            Faixa(nome + " (fundo do fosso)", arte, x0, x1, topo - prof, fundo, camada, pai);
            fossos.Add(new Vector3(x0 - 0.3f, x1 + 0.3f, topo));
            return true;
        }
        return false;
    }

    static void CriarEspinhos(string nome, Sprite s, Vector2 base_, float largura, Transform pai)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = new Vector3(base_.x, base_.y + 0.3125f, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(largura, 0.625f);
        sr.sortingOrder = 3;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(largura - 0.3f, 0.35f);
        col.offset = new Vector2(0f, -0.1f);
        go.AddComponent<Hazard>();
        // brilho vermelho que pulsa: aviso de perigo
        var luz = LuzPontual("Brilho de Perigo", go.transform.position + new Vector3(0f, 0.3f, 0f), new Color(1f, 0.25f, 0.2f), 1.8f, largura * 0.7f + 2f, go.transform);
        luz.gameObject.AddComponent<PiscarLuz>();
    }

    static void Santuario(string nome, Sprite s, Sprite teclaE, Vector2 base_, Transform pai)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = base_;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = 4;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(2.2f, 2.4f);
        col.offset = new Vector2(0f, 1.2f);

        var luzGo = new GameObject("Luz");
        luzGo.transform.SetParent(go.transform);
        luzGo.transform.localPosition = new Vector3(0f, 1.3f, 0f);
        var luz = luzGo.AddComponent<Light2D>();
        luz.lightType = Light2D.LightType.Point;
        luz.color = new Color(1f, 0.86f, 0.5f);
        luz.intensity = 0.35f;
        luz.pointLightInnerRadius = 0.3f;
        luz.pointLightOuterRadius = 5.5f;

        var dica = new GameObject("Dica E");
        dica.transform.SetParent(go.transform);
        dica.transform.localPosition = new Vector3(0f, 2.95f, 0f);
        var dsr = dica.AddComponent<SpriteRenderer>();
        dsr.sprite = teclaE;
        dsr.sortingOrder = 30;
        dica.AddComponent<DicaDeBotao>().controle = Importar(UI + "/dica_rb.png", 128f, new Vector2(0.5f, 0.5f), Vector4.zero);
        dica.SetActive(false);

        var ponto = new GameObject("Ponto de Retorno");
        ponto.transform.SetParent(go.transform);
        ponto.transform.localPosition = new Vector3(0f, 0.5f, 0f);

        var st = go.AddComponent<Sanctuary>();
        st.luz = luz;
        st.dica = dica;
        st.pontoRetorno = ponto.transform;
    }

    // fontes do jogo (licença SIL OFL, créditos no README): EB Garamond para textos, Cinzel para títulos
    static Font FontePadrao()
    {
        var propria = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/EBGaramond-Medium.ttf");
        if (propria != null) return propria;
        return FonteDoSistema();
    }

    static Font FonteTitulo()
    {
        var propria = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Cinzel-Bold.ttf");
        return propria != null ? propria : FontePadrao();
    }

    static Font FonteDoSistema()
    {
        Font f = null;
        try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (f == null) { try { f = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { } }
        return f;
    }

    static RectTransform UIRect(Transform pai, string nome, Vector2 ancora, Vector2 pos, Vector2 tam)
    {
        var g = new GameObject(nome, typeof(RectTransform));
        g.transform.SetParent(pai, false);
        var rt = (RectTransform)g.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = ancora;
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        return rt;
    }

    static void MontarHUD(PlayerHealth vida)
    {
        var cheia = Importar(UI + "/vida_cheia.png", 64f, new Vector2(0.5f, 0.5f), Vector4.zero);
        var vazia = Importar(UI + "/vida_vazia.png", 64f, new Vector2(0.5f, 0.5f), Vector4.zero);
        var seiva = Importar(UI + "/seiva.png", 64f, new Vector2(0.5f, 0.5f), Vector4.zero);
        var fonte = FontePadrao();
        var creme = new Color(0.9f, 0.89f, 0.84f);

        var go = new GameObject("HUD");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        var hud = go.AddComponent<HUD>();
        hud.vida = vida;
        // faíscas de resposta às ações
        go.AddComponent<Particulas>().brilho = Importar(Cen + "/brilho.png", 64f, new Vector2(0.5f, 0.5f), Vector4.zero);
        hud.folhaCheia = cheia;
        hud.folhaVazia = vazia;

        // folhas de energia vital (até 8, para as melhorias futuras)
        var cantoSup = new Vector2(0f, 1f);
        hud.folhas = new Image[8];
        for (int i = 0; i < 8; i++)
        {
            var rt = UIRect(go.transform, "Folha " + (i + 1), cantoSup, new Vector2(30f + i * 58f, -26f), new Vector2(64f, 64f));
            var im = rt.gameObject.AddComponent<Image>();
            im.sprite = cheia;
            im.raycastTarget = false;
            im.enabled = i < 5;
            hud.folhas[i] = im;
        }

        // Seiva
        var rs = UIRect(go.transform, "Seiva Icone", cantoSup, new Vector2(34f, -98f), new Vector2(52f, 52f));
        var ims = rs.gameObject.AddComponent<Image>();
        ims.sprite = seiva;
        ims.raycastTarget = false;
        var rtx = UIRect(go.transform, "Seiva Texto", cantoSup, new Vector2(94f, -100f), new Vector2(220f, 48f));
        var tx = rtx.gameObject.AddComponent<Text>();
        tx.font = fonte; tx.fontSize = 36; tx.color = creme; tx.alignment = TextAnchor.MiddleLeft; tx.text = "0"; tx.raycastTarget = false;
        hud.seivaTexto = tx;

        // mensagens
        var rp = UIRect(go.transform, "Mensagem", new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(1320f, 150f));
        var painel = rp.gameObject.AddComponent<Image>();
        painel.color = new Color(0.03f, 0.035f, 0.09f, 0.84f);
        painel.raycastTarget = false;
        hud.grupoMensagem = rp.gameObject.AddComponent<CanvasGroup>();
        var rm = UIRect(rp, "Texto", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        rm.anchorMin = Vector2.zero; rm.anchorMax = Vector2.one; rm.offsetMin = new Vector2(24f, 8f); rm.offsetMax = new Vector2(-24f, -8f);
        var tm = rm.gameObject.AddComponent<Text>();
        tm.font = fonte; tm.fontSize = 28; tm.color = creme; tm.alignment = TextAnchor.MiddleCenter; tm.raycastTarget = false;
        tm.verticalOverflow = VerticalWrapMode.Overflow;
        hud.mensagem = tm;

        // barra do chefe (aparece só durante a luta)
        var rc = UIRect(go.transform, "Chefe", new Vector2(0.5f, 1f), new Vector2(0f, -28f), new Vector2(680f, 86f));
        hud.grupoChefe = rc.gameObject.AddComponent<CanvasGroup>();
        var rn = UIRect(rc, "Nome", new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(680f, 44f));
        var tn = rn.gameObject.AddComponent<Text>();
        tn.font = FonteTitulo(); tn.fontSize = 30; tn.color = creme; tn.alignment = TextAnchor.MiddleCenter; tn.raycastTarget = false;
        hud.nomeChefe = tn;
        var rb2 = UIRect(rc, "Barra Fundo", new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(640f, 16f));
        var bf = rb2.gameObject.AddComponent<Image>();
        bf.color = new Color(0.08f, 0.06f, 0.12f, 0.9f);
        bf.raycastTarget = false;
        var rfill = UIRect(rb2, "Barra", new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        rfill.anchorMin = Vector2.zero; rfill.anchorMax = Vector2.one; rfill.offsetMin = new Vector2(2f, 2f); rfill.offsetMax = new Vector2(-2f, -2f);
        var bi = rfill.gameObject.AddComponent<Image>();
        bi.color = new Color(0.84f, 0.24f, 0.33f);
        bi.raycastTarget = false;
        hud.barraChefe = rfill;

        // escurecer a tela na morte
        var rf = UIRect(go.transform, "Fade", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        rf.anchorMin = Vector2.zero; rf.anchorMax = Vector2.one; rf.offsetMin = Vector2.zero; rf.offsetMax = Vector2.zero;
        var fd = rf.gameObject.AddComponent<Image>();
        fd.color = new Color(0.02f, 0.01f, 0.04f, 0f);
        fd.raycastTarget = false;
        hud.fade = fd;
    }

    // ================= cenário desenhado =================

    static Sprite Importar(string path, float ppu, Vector2 pivot, Vector4 borda)
    {
        if (!File.Exists(path)) return null;
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null)
        {
            AssetDatabase.ImportAsset(path);
            imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return null;
        }
        var st = new TextureImporterSettings();
        imp.ReadTextureSettings(st);
        bool certo = st.textureType == TextureImporterType.Sprite
            && st.spriteMode == (int)SpriteImportMode.Single
            && Mathf.Approximately(st.spritePixelsPerUnit, ppu)
            && st.spriteAlignment == (int)SpriteAlignment.Custom
            && Vector2.Distance(st.spritePivot, pivot) < 0.0001f
            && st.spriteBorder == borda
            && st.filterMode == FilterMode.Bilinear
            && !st.mipmapEnabled
            && st.spriteMeshType == SpriteMeshType.FullRect
            && imp.textureCompression == TextureImporterCompression.Uncompressed;
        if (!certo)
        {
            st.textureType = TextureImporterType.Sprite;
            st.spriteMode = (int)SpriteImportMode.Single;
            st.spritePixelsPerUnit = ppu;
            st.spriteAlignment = (int)SpriteAlignment.Custom;
            st.spritePivot = pivot;
            st.spriteBorder = borda;
            st.filterMode = FilterMode.Bilinear;
            st.wrapMode = TextureWrapMode.Clamp;
            st.mipmapEnabled = false;
            st.alphaIsTransparency = true;
            st.spriteMeshType = SpriteMeshType.FullRect;
            imp.SetTextureSettings(st);
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void BlocoArte(string nome, Sprite terra, Vector2 centro, Vector2 tamanho, int camada, Transform pai)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = centro;
        go.layer = camada;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = terra;
        sr.drawMode = SpriteDrawMode.Tiled;   // repete o miolo e mantém as bordas com musgo
        sr.size = tamanho;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = tamanho;
        col.offset = Vector2.zero;
    }

    static void PlataformaArte(string nome, Sprite plat, Vector2 centro, float largura, int camada, Transform pai)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = centro;
        go.layer = camada;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(largura, 0.5f);
        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform);
        visual.transform.localPosition = new Vector3(0f, -0.0625f, 0f);
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = plat;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(largura, 0.625f);
        sr.sortingOrder = 1;
    }

    static void RaizArte(string nome, Sprite raiz, Vector2 centro, float altura, Transform pai)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = centro;
        go.tag = "Climbable";
        // o cipó é montado com pedaços inteiros empilhados a partir da base, para a curva nunca ser cortada no meio
        float pedaco = raiz.bounds.size.y;
        int n = Mathf.Max(1, Mathf.RoundToInt(altura / pedaco));
        float baseY = -altura / 2f;
        for (int k = 0; k < n; k++)
        {
            var t = new GameObject("Trecho " + (k + 1));
            t.transform.SetParent(go.transform, false);
            t.transform.localPosition = new Vector3(0f, baseY + pedaco * (k + 0.5f), 0f);
            var tsr = t.AddComponent<SpriteRenderer>();
            tsr.sprite = raiz;
            tsr.sortingOrder = 2;
        }
        float topo = baseY + pedaco * n;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.6f, altura);
        col.offset = Vector2.zero;
        col.isTrigger = true;
        // ponta: o cipó afina e termina num broto, em vez de um corte reto
        var ponta = Importar(Cen + "/raiz_ponta.png", 64f, new Vector2(0.5f, 0f), Vector4.zero);
        if (ponta != null)
        {
            var p = new GameObject("Ponta");
            p.transform.SetParent(go.transform, false);
            p.transform.localPosition = new Vector3(0f, topo, 0f);   // encaixa logo acima do último trecho, sem sobrepor
            var psr = p.AddComponent<SpriteRenderer>();
            psr.sprite = ponta;
            psr.sortingOrder = 2;
        }
    }

    static void MontarFundo(Transform cam)
    {
        var fundo = new GameObject("Fundo").transform;
        var baixo = new Vector2(0.5f, 0f);

        // céu e árvores: fundo pintado em 4 camadas (passo 18)
        FundoPintado("bosque", cam, -0.6f);
        var ceu = (Sprite)null;
        if (ceu != null)
        {
            var go = new GameObject("Ceu");
            go.transform.SetParent(cam, false);
            go.transform.localPosition = new Vector3(0f, 0f, 20f);
            go.transform.localScale = new Vector3(90f, 1.3f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ceu;
            sr.sortingOrder = -100;
        }

        Camada("Arvore Primordial", Cen + "/arvore_primordial.png", 72f, new Vector2(0.5f, 64f / 1032f), new Vector3(12f, -2.6f, 0f), 0f, 0.3f, -90, fundo, cam);   // imagem com margem: o pivô fica na base antiga   // entre as camadas 1 e 2


        // poeira de Seiva flutuando na frente da câmera
        var brilho = Importar(Cen + "/brilho.png", 64f, new Vector2(0.5f, 0.5f), Vector4.zero);
        var mat = EnsureParticleMaterial();
        if (brilho != null && mat != null)
        {
            var go = new GameObject("Poeira de Seiva");
            go.transform.SetParent(cam, false);
            go.transform.localPosition = new Vector3(0f, 0f, 10f);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 9f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.24f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.91f, 0.78f, 0.42f), new Color(0.62f, 0.6f, 1f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 150;
            var em = ps.emission;
            em.rateOverTime = 12f;
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(30f, 16f, 0.1f);
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f);
            vel.y = new ParticleSystem.MinMaxCurve(0.05f, 0.35f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var cor = ps.colorOverLifetime;
            cor.enabled = true;
            var g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.8f, 0.3f), new GradientAlphaKey(0.8f, 0.7f), new GradientAlphaKey(0f, 1f) });
            cor.color = new ParticleSystem.MinMaxGradient(g);
            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = mat;
            rend.sortingOrder = 20;
        }
    }

    static void Camada(string nome, string path, float ppu, Vector2 pivot, Vector3 pos, float repeticoes, float fator, int ordem, Transform pai, Transform cam)
    {
        var sprite = Importar(path, ppu, pivot, Vector4.zero);
        if (sprite == null) return;
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = ordem;
        if (repeticoes > 0f)
        {
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(sprite.bounds.size.x * repeticoes, sprite.bounds.size.y);
        }
        var par = go.AddComponent<Parallax>();
        par.cam = cam;
        par.fator = fator;
    }

    static Material EnsureParticleMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(ParticulaMat);
        if (mat != null) return mat;
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Cen + "/brilho.png");
        var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null || tex == null) return null;
        mat = new Material(shader);
        mat.mainTexture = tex;
        AssetDatabase.CreateAsset(mat, ParticulaMat);
        return mat;
    }

    // ================= peças do cenário em blocos (Passos 1 e 2) =================

    static GameObject Bloco(string nome, Sprite s, Vector2 centro, Vector2 tamanho, Color cor, int camada, Transform pai, bool comMusgo)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = centro;
        go.transform.localScale = new Vector3(tamanho.x, tamanho.y, 1f);
        go.layer = camada;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.color = cor;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = Vector2.one;

        if (comMusgo)
        {
            // faixa de musgo no topo, só visual
            var topo = new GameObject(nome + " (musgo)");
            topo.transform.SetParent(pai);
            topo.transform.position = new Vector3(centro.x, centro.y + tamanho.y / 2f - 0.1f, 0f);
            topo.transform.localScale = new Vector3(tamanho.x, 0.2f, 1f);
            var tsr = topo.AddComponent<SpriteRenderer>();
            tsr.sprite = s;
            tsr.color = Musgo;
            tsr.sortingOrder = 1;
        }
        return go;
    }

    static void RaizEscalavel(string nome, Sprite s, Vector2 centro, Vector2 tamanho, Transform pai)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = centro;
        go.transform.localScale = new Vector3(tamanho.x, tamanho.y, 1f);
        go.tag = "Climbable";
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.color = Raiz;
        sr.sortingOrder = 2;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = Vector2.one;
        col.isTrigger = true;
    }

    // ================= configurações do projeto =================

    static void EnsureTag(string tag)
    {
        foreach (var t in UnityEditorInternal.InternalEditorUtility.tags)
            if (t == tag) return;
        UnityEditorInternal.InternalEditorUtility.AddTag(tag);
    }

    static int EnsureLayer(string nome)
    {
        int existente = LayerMask.NameToLayer(nome);
        if (existente >= 0) return existente;
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0) return -1;
        var so = new SerializedObject(assets[0]);
        var layers = so.FindProperty("layers");
        if (layers == null) return -1;
        for (int i = 6; i < layers.arraySize; i++)
        {
            var p = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(p.stringValue))
            {
                p.stringValue = nome;
                so.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
                return i;
            }
        }
        return -1;
    }

    static Sprite EnsureSquareSprite()
    {
        if (!File.Exists(SquarePath))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SquarePath));
            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            var px = new Color32[16 * 16];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
            tex.SetPixels32(px);
            tex.Apply();
            File.WriteAllBytes(SquarePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(SquarePath);
        }
        var imp = (TextureImporter)AssetImporter.GetAtPath(SquarePath);
        if (imp.textureType != TextureImporterType.Sprite || imp.spriteImportMode != SpriteImportMode.Single || imp.spritePixelsPerUnit != 16f)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 16f;
            imp.filterMode = FilterMode.Point;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(SquarePath);
    }

    static PhysicsMaterial2D EnsureMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(MaterialPath);
        if (mat != null) return mat;
        mat = new PhysicsMaterial2D("SemAtrito");
        mat.friction = 0f;
        mat.bounciness = 0f;
        AssetDatabase.CreateAsset(mat, MaterialPath);
        return mat;
    }
}
