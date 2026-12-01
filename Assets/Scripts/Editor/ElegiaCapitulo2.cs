using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// ELEGIA - montagem do Capítulo II, As Cavernas do Silêncio (a segunda fase do jogo).
// Habilidade nova: Impulso Vital (segundo salto). Inimigo novo: Sentinela de Cristal.
//
// Medidas pensadas para o pulo do Nilo: um salto sobe 3,7 unidades; com o Impulso Vital, 6,3.
//   degraus de até 3: um salto;  muralhas de 4,5: só com o Impulso Vital;
//   fossos de 6,5: só correndo e usando o Impulso Vital.
public static partial class ElegiaSetup
{
    const string Capitulo2Path = "Assets/Scenes/Capitulo2.unity";
    const string Cav = "Assets/Sprites/Cavernas";
    const string SentAnims = "Assets/Animations/Sentinela";

    [MenuItem("ELEGIA/Capítulo II - Montar as Cavernas do Silêncio")]
    public static void MontarCapitulo2()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Pare o jogo (botão Play) antes de montar a cena.", "OK");
            return;
        }
        var prefabNilo = AssetDatabase.LoadAssetAtPath<GameObject>(NiloPrefab);
        if (prefabNilo == null || prefabNilo.GetComponent<PlayerCombat>() == null)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Monte antes a cena do Passo 8: ela cria o Nilo completo que o capítulo usa.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EnsureTag("Climbable");
        int ground = EnsureLayer("Ground");
        var centro = new Vector2(0.5f, 0.5f);
        var terra = Importar(Cav + "/cav_terra.png", 64f, centro, new Vector4(32, 32, 32, 32));
        var rocha = Importar(Cav + "/cav_rocha.png", 64f, centro, new Vector4(32, 32, 32, 32));
        var plat = Importar(Cav + "/cav_plataforma.png", 64f, centro, new Vector4(64, 0, 64, 0));
        var esp = Importar(Cav + "/espinhos_cristal.png", 128f, centro, Vector4.zero);
        var raiz = Importar(Cen + "/raiz.png", 64f, centro, Vector4.zero);
        var sant = Importar(Cen + "/santuario.png", 100f, new Vector2(0.5f, 8f / 256f), Vector4.zero);
        var teclaE = Importar(UI + "/dica_e.png", 128f, centro, Vector4.zero);
        var frag = Importar(UI + "/seiva.png", 128f, centro, Vector4.zero);
        var alertaSprite = Importar(Efe + "/alerta.png", 128f, centro, Vector4.zero);
        var registro = Importar(Cav + "/registro.png", 96f, new Vector2(0.5f, 8f / 160f), Vector4.zero);
        var broto = Importar(Cen + "/broto_vital.png", 128f, centro, Vector4.zero);
        var luminoso = Importar(Cen + "/fragmento_luminoso.png", 100f, centro, Vector4.zero);
        var semente = Importar(Cav + "/semente_impulso.png", 110f, centro, Vector4.zero);
        var anel = Importar(Cav + "/anel_impulso.png", 100f, centro, Vector4.zero);
        var estilhaco = Importar(Cav + "/estilhaco.png", 80f, centro, Vector4.zero);
        var deco0 = Importar(Cav + "/cristal_deco_0.png", 80f, new Vector2(0.5f, 6f / 160f), Vector4.zero);
        var deco1 = Importar(Cav + "/cristal_deco_1.png", 80f, new Vector2(0.5f, 6f / 160f), Vector4.zero);
        if (terra == null || rocha == null || plat == null || registro == null || semente == null)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Não encontrei a arte das cavernas em " + Cav + ".", "OK");
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ----- luz ambiente: mais escura e azulada que o bosque -----
        var luzGo = new GameObject("Luz Global");
        var luzGlobal = luzGo.AddComponent<Light2D>();
        luzGlobal.lightType = Light2D.LightType.Global;
        luzGlobal.color = new Color(0.56f, 0.76f, 0.92f);
        luzGlobal.intensity = 0.72f;

        // ----- terreno -----
        var cenario = new GameObject("Cenario").transform;
        Faixa("Chao 1", terra, 0f, 48f, 0f, -22f, ground, cenario);
        Faixa("Chao 2", terra, 54.5f, 66f, 0f, -22f, ground, cenario);
        Faixa("Chao 3", terra, 75f, 150f, 0f, -22f, ground, cenario);
        Faixa("Muralha do Impulso", terra, 30f, 34f, 4.5f, 0f, ground, cenario);          // só com o Impulso Vital
        Faixa("Degrau do Mirante", terra, 92f, 96f, 4.5f, 0f, ground, cenario);
        Faixa("Mirante de Cristal", terra, 96f, 112f, 9f, 0f, ground, cenario);
        Faixa("Teto", rocha, -1f, 151f, 22f, 16f, ground, cenario);
        Faixa("Limite Oeste", rocha, -1f, 0f, 16f, -22f, ground, cenario);
        Faixa("Limite Leste", rocha, 150f, 151f, 16f, -22f, ground, cenario);
        Decor("Fundo Alto", rocha, 0f, 150f, 16f, 11f, new Color(0.3f, 0.42f, 0.58f), -65, cenario);

        PlataformaArte("Plataforma da Descida", plat, new Vector2(17.5f, 2.75f), 3f, ground, cenario);
        PlataformaArte("Plataforma do Broto", plat, new Vector2(28.5f, 8.25f), 2.5f, ground, cenario);   // opcional
        PlataformaArte("Ilha do Fosso", plat, new Vector2(70.5f, 1.25f), 2f, ground, cenario);
        Espinhos("Cristais da Descida", esp, new Vector2(13f, 0f), 2f, cenario);
        Espinhos("Cristais do Mirante", esp, new Vector2(108f, 9f), 2f, cenario);
        Espinhos("Cristais da Camara", esp, new Vector2(133f, 0f), 2f, cenario);
        RaizArte("Raiz do Mirante", raiz, new Vector2(112.5f, 4.5f), 9f, cenario);

        // cristais decorativos, com luz própria
        float[,] cristais = { {5,0},{22,0},{36,0},{44,0},{57,0},{64,0},{77,0},{90,0},{102,9},{114,0},{126,0},{138,0},{147,0} };
        for (int i = 0; i < cristais.GetLength(0); i++)
        {
            var go = new GameObject("Cristal");
            go.transform.SetParent(cenario);
            go.transform.position = new Vector3(cristais[i, 0], cristais[i, 1], 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = i % 2 == 0 ? deco0 : deco1;
            sr.sortingOrder = -5;
            LuzPontual("Luz", new Vector3(cristais[i, 0], cristais[i, 1] + 1f, 0f), new Color(0.5f, 0.92f, 1f), 0.75f, 6.5f, go.transform);
        }

        // ----- Nilo: chega do Capítulo I já com a lâmina e a Onda de Seiva -----
        var nilo = (GameObject)PrefabUtility.InstantiatePrefab(prefabNilo);
        nilo.name = "Nilo";
        nilo.transform.position = new Vector3(3.5f, 0.5f, 0f);
        var vida = nilo.GetComponent<PlayerHealth>();
        vida.abyssY = -10f;                       // os fossos não têm fundo: cair custa uma folha
        var controle = nilo.GetComponent<PlayerController>();
        controle.groundLayer = 1 << ground;
        controle.impulseSprite = anel;
        var combate = nilo.GetComponent<PlayerCombat>();
        combate.hasBlade = true;
        combate.hasWave = true;

        // ----- câmera e fundo da caverna -----
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(3.5f, 2.5f, -10f);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.05f, 0.09f);
        camGo.AddComponent<AudioListener>();
        var seguir = camGo.AddComponent<CameraFollow>();
        seguir.target = nilo.transform;
        seguir.useLimits = true;   // a câmera para nas bordas do mapa
        seguir.minPosition = new Vector2(0f, -8f);
        seguir.maxPosition = new Vector2(150f, 22f);
        var fundo = new GameObject("Fundo").transform;
        var baixo = new Vector2(0.5f, 0f);
        FundoPintado("cavernas", camGo.transform, -0.6f);   // fundo pintado em 4 camadas (passo 18)

        // ----- HUD, menus e áudio -----
        MontarHUD(vida);
        MontarHUDDoCapitulo();
        MontarMenusDoJogo();
        var hud = GameObject.Find("HUD");
        var mapa = hud.GetComponent<MapScreen>();
        if (mapa != null) mapa.centroDoMundo = new Vector2(75f, 8.5f);
        var painelFim = hud.GetComponent<HUD>().painelFim;
        if (painelFim != null)
        {
            var titulo = painelFim.transform.Find("Titulo");
            if (titulo != null) titulo.GetComponent<Text>().text = "“A Ruptura não foi um acidente.”";
        }
        MontarAudio();
        var audioGo = GameObject.Find("Audio");
        var audio = audioGo != null ? audioGo.GetComponent<AudioManager>() : null;
        if (audio != null)
        {
            var m1 = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Musica/cavernas.wav");
            var m2 = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Musica/cavernas_camada.wav");
            if (m1 != null) audio.musicaBosque = m1;
            if (m2 != null) audio.musicaFlorescer = m2;
        }

        // ----- coletáveis -----
        var coletaveis = new GameObject("Coletaveis").transform;
        float[,] fr = { {10,1.2f},{17.5f,4f},{24,1.2f},{32,5.7f},{40,1.2f},{45,1.2f},{51.2f,3.6f},{58,1.2f},{63,1.2f},{70.5f,2.8f},
                        {80,1.2f},{85,1.2f},{94,5.7f},{99,10.2f},{104,10.2f},{110.5f,10.2f},{120,1.2f},{128,1.2f},{137,1.2f},{141,1.2f} };
        for (int i = 0; i < fr.GetLength(0); i++)
            Fragmento(frag, new Vector2(fr[i, 0], fr[i, 1]), coletaveis);
        ItemSimples<ImpulsePickup>("Semente do Impulso Vital", semente, new Vector2(27.5f, 1f), new Vector2(0.9f, 1f), new Color(0.6f, 1f, 0.85f), coletaveis);
        ItemSimples<VitalBud>("Broto Vital", broto, new Vector2(28.5f, 9.2f), new Vector2(0.7f, 0.7f), new Color(0.62f, 1f, 0.72f), coletaveis);
        var meta = ItemSimples<ChapterGoal>("Fragmento Luminoso", luminoso, new Vector2(144.5f, 1.4f), new Vector2(1f, 1.2f), new Color(0.72f, 0.68f, 1f), coletaveis);
        meta.frase = "Os registros silenciam. Mais fundo, as ruínas dos Errantes aguardam.\nFim do Capítulo II.";
        meta.proximaCena = Jogo.CenaCapitulo3;
        meta.tituloFim = "Fim do Capítulo II · As Cavernas do Silêncio";
        meta.interludio = new[] {
            "Os registros dos Cristalinos contavam o que ninguém queria lembrar: a Ruptura não foi um acidente. Alguém abriu a Árvore por dentro, puxando a Seiva até ela não aguentar mais.",
            "Os nomes nas inscrições apontavam para o mesmo lugar: a cidade dos Errantes, construída entre as raízes para tirar delas tudo o que pudessem.",
            "O último registro dizia que, no dia da Ruptura, algo pequeno e vivo foi levado para longe. Nilo leu aquilo duas vezes e sentiu o peito brilhar, sem saber por quê.",
            "Um túnel antigo subia em direção à superfície. Quando Nilo saiu da escuridão, o céu ardia em laranja, e diante dele se erguiam as torres partidas da Cidade das Raízes." };

        // ----- santuários e registros dos Cristalinos -----
        var lugares = new GameObject("Lugares").transform;
        Santuario("Santuario da Galeria", sant, teclaE, new Vector2(37.5f, 0f), lugares);
        Santuario("Santuario da Passagem", sant, teclaE, new Vector2(88.5f, 0f), lugares);
        PedraDeMemoria(registro, new Vector2(7.5f, 0f), lugares,
            "Registro dos Cristalinos: “Aqui guardamos o que a Seiva lembra. Fale baixo: o silêncio também escuta.”",
            "A muralha adiante é alta demais para um salto só. Procure o que brilha perto dela.");
        PedraDeMemoria(registro, new Vector2(41.5f, 0f), lugares,
            "Registro: “No dia da Ruptura, a Seiva não secou. Ela foi puxada.”",
            "Os fossos não têm fundo. Corra ({Correr}), pule e use o Impulso Vital no ar ({Pular} de novo).");
        PedraDeMemoria(registro, new Vector2(78.5f, 0f), lugares,
            "Registro: “Vimos as raízes se retorcerem em direção ao Coração, como se alguém as chamasse.”",
            "As Sentinelas avisam antes de disparar. Um golpe durante o aviso cancela o tiro; a esquiva (K) atravessa o estilhaço.");
        PedraDeMemoria(registro, new Vector2(100.5f, 9f), lugares,
            "Registro: “A Ruptura não foi um acidente. Alguém abriu a Árvore por dentro.”",
            "");
        PedraDeMemoria(registro, new Vector2(116.5f, 0f), lugares,
            "Registro: “Quem fez isso levou algo consigo. Algo pequeno. Algo vivo.”",
            "A raiz atrás de você leva de volta ao Mirante.");

        // ----- inimigos -----
        var inimigos = new GameObject("Inimigos").transform;
        var ctrlCriatura = MontarAnimacoesDaCriatura(out Sprite criaturaParada);
        if (ctrlCriatura != null)
        {
            Criatura(ctrlCriatura, criaturaParada, alertaSprite, 21f, 16f, 25f, inimigos, 0f);
            Criatura(ctrlCriatura, criaturaParada, alertaSprite, 82f, 80f, 86f, inimigos, 0f);
            Criatura(ctrlCriatura, criaturaParada, alertaSprite, 128f, 120f, 131f, inimigos, 0f);
        }
        var ctrlSentinela = MontarAnimacoesDaSentinela(out Sprite sentinelaParada);
        if (ctrlSentinela != null)
        {
            Sentinela(ctrlSentinela, sentinelaParada, alertaSprite, estilhaco, new Vector2(63.5f, 1.4f), inimigos);
            Sentinela(ctrlSentinela, sentinelaParada, alertaSprite, estilhaco, new Vector2(104.5f, 10.4f), inimigos);
            Sentinela(ctrlSentinela, sentinelaParada, alertaSprite, estilhaco, new Vector2(124f, 1.4f), inimigos);
            Sentinela(ctrlSentinela, sentinelaParada, alertaSprite, estilhaco, new Vector2(139f, 2.6f), inimigos);
        }

        // ----- paisagem -----
        var cristaisPeq = new[] { Deco("cristalzinho_0"), Deco("cristalzinho_1") };
        Decorar("Detalhes do Chao", new[] { cristaisPeq[0], cristaisPeq[1], Deco("pedrinhas_caverna"), Deco("pedrinhas_caverna") },
            new[] { new Trecho(0f, 12f, 0f), new Trecho(14f, 30f, 0f), new Trecho(34f, 48f, 0f), new Trecho(30f, 34f, 4.5f), new Trecho(54.5f, 66f, 0f),
                    new Trecho(80f, 92f, 0f), new Trecho(92f, 96f, 4.5f), new Trecho(96f, 107f, 9f), new Trecho(109f, 112f, 9f),
                    new Trecho(112f, 132f, 0f), new Trecho(134f, 150f, 0f) },
            2.2f, 22, new Color(0.5f, 0.92f, 1f), 0.35f, cristaisPeq);
        CamadaDaFrente("frente_caverna", -3.7f, camGo.transform, new Color(4f / 255f, 10f / 255f, 18f / 255f));
        Nevoa(-1.2f, new Color(0.4f, 0.75f, 0.9f, 0.18f), 0.5f, -55, camGo.transform);
        Ambiente(camGo.transform, new Color(0.5f, 0.92f, 1f), new Color(0.62f, 0.6f, 1f), 0.3f, 0f);
        LuzDoNilo(nilo);
        PosProcessamento(cam, Cavernas);

        // ----- áreas do mapa -----
        var capGo = new GameObject("Capitulo");
        var cap = capGo.AddComponent<Capitulo>();
        cap.nomeDoCapitulo = "As Cavernas do Silêncio";
        cap.tituloAbertura = "Capítulo II · As Cavernas do Silêncio";
        cap.abertura = new[] {
            "Nas Cavernas do Silêncio, até o eco parece ter medo de fazer barulho. As paredes guardam os registros de um povo que estudou a Seiva até o fim: os Cristalinos.",
            "Logo na entrada, alguma coisa brilha entre as pedras, pulsando no mesmo ritmo que Nilo." };
        cap.areas = new[] {
            NovaArea("Descida dos Ecos", 0f, -1f, 34f, 17f, 1),
            NovaArea("Galeria dos Cristais", 34f, -1f, 41f, 17f, 0, 2),
            NovaArea("Passagem Funda", 75f, -1f, 21f, 17f, 1, 3),
            NovaArea("Mirante de Cristal", 96f, -1f, 16f, 17f, 2, 4),
            NovaArea("Câmara dos Registros", 112f, -1f, 38f, 17f, 3) };

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, Capitulo2Path);
        AtualizarCenasDoJogo();
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = nilo;
        EditorUtility.DisplayDialog("ELEGIA",
            "Capítulo II montado e salvo em " + Capitulo2Path + ".\n\nAperte Play. O Impulso Vital (segundo salto) é encontrado logo no começo.",
            "OK");
    }

    static RuntimeAnimatorController MontarAnimacoesDaSentinela(out Sprite parada)
    {
        parada = null;
        Directory.CreateDirectory(SentAnims);
        var centro = new Vector2(0.5f, 0.5f);
        var idle = Clip(SentAnims + "/Sentinela_Idle.anim", Quadros(Cav, "sentinela_idle", 100f, centro), 6f);
        var carga = Clip(SentAnims + "/Sentinela_Charge.anim", Quadros(Cav, "sentinela_carga", 100f, centro), 10f);
        if (idle == null || carga == null) return null;
        parada = AssetDatabase.LoadAssetAtPath<Sprite>(Cav + "/sentinela_idle_0.png");

        string path = SentAnims + "/Sentinela.controller";
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
        var sm = ctrl.layers[0].stateMachine;
        // o script CrystalSentinel troca de estado com anim.Play("nome")
        var sIdle = sm.AddState("Idle", new Vector3(300, 0)); sIdle.motion = idle;
        var sCarga = sm.AddState("Charge", new Vector3(300, 70)); sCarga.motion = carga;
        sm.defaultState = sIdle;
        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
        return ctrl;
    }

    static void Sentinela(RuntimeAnimatorController ctrl, Sprite parada, Sprite alertaSprite, Sprite estilhaco, Vector2 pos, Transform pai)
    {
        var go = new GameObject("Sentinela de Cristal");
        go.transform.SetParent(pai);
        go.transform.position = pos;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform);
        visual.transform.localPosition = Vector3.zero;
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = parada;
        sr.sortingOrder = 8;
        var anim = visual.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        LuzPontual("Luz", new Vector3(pos.x, pos.y, 0f), new Color(1f, 0.4f, 0.5f), 0.5f, 2.6f, go.transform);

        var al = new GameObject("Alerta");
        al.transform.SetParent(go.transform);
        al.transform.localPosition = new Vector3(0f, 0.95f, 0f);
        var asr = al.AddComponent<SpriteRenderer>();
        asr.sprite = alertaSprite;
        asr.sortingOrder = 30;
        al.SetActive(false);

        var s = go.AddComponent<CrystalSentinel>();
        s.anim = anim;
        s.sprite = sr;
        s.alerta = al;
        s.estilhaco = estilhaco;
    }
}
