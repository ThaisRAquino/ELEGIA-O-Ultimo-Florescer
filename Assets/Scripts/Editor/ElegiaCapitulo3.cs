using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// ELEGIA - montagem do Capítulo III, A Cidade das Raízes (a terceira e última fase).
// Habilidade nova: Visão dos Ecos (tecla F), ensinada por Veyra. Chefe final: o Eco Errante.
// Exige tudo o que foi aprendido antes: escalar, lâmina, Seiva no altar, esquiva, Impulso Vital.
//
// Medidas: um salto sobe 3,7; com o Impulso Vital, cerca de 6,3. Correndo, os dois saltos cobrem
// uns 11 blocos: por isso os abismos da avenida têm 14 e só se atravessam pelas plataformas de eco.
public static partial class ElegiaSetup
{
    const string Capitulo3Path = "Assets/Scenes/Capitulo3.unity";
    const string Rui = "Assets/Sprites/Ruinas";
    const string ErrAnims = "Assets/Animations/Errante";

    [MenuItem("ELEGIA/Capítulo III - Montar a Cidade das Raízes")]
    public static void MontarCapitulo3()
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
        var terra = Importar(Rui + "/rui_terra.png", 64f, centro, new Vector4(32, 32, 32, 32));
        var rocha = Importar(Rui + "/rui_rocha.png", 64f, centro, new Vector4(32, 32, 32, 32));
        var plat = Importar(Rui + "/rui_plataforma.png", 64f, centro, new Vector4(64, 0, 64, 0));
        var platEco = Importar(Rui + "/plataforma_eco.png", 64f, centro, new Vector4(32, 0, 32, 0));
        var col0 = Importar(Rui + "/coluna_0.png", 40f, new Vector2(0.5f, 0f), Vector4.zero);
        var col1 = Importar(Rui + "/coluna_1.png", 40f, new Vector2(0.5f, 0f), Vector4.zero);
        var veyraS = Importar(Rui + "/veyra.png", 96f, new Vector2(0.5f, 6f / 192f), Vector4.zero);
        var orbe = Importar(Rui + "/orbe.png", 80f, centro, Vector4.zero);
        var olho = Importar(Rui + "/olho_eco.png", 128f, centro, Vector4.zero);
        var ceu = Importar(Rui + "/ceu_ruinas.png", 16f, centro, Vector4.zero);
        var raiz = Importar(Cen + "/raiz.png", 64f, centro, Vector4.zero);
        var esp = Importar(Cen + "/espinhos.png", 128f, centro, Vector4.zero);
        var sant = Importar(Cen + "/santuario.png", 100f, new Vector2(0.5f, 8f / 256f), Vector4.zero);
        var teclaE = Importar(UI + "/dica_e.png", 128f, centro, Vector4.zero);
        var frag = Importar(UI + "/seiva.png", 128f, centro, Vector4.zero);
        var portao = Importar(Efe + "/portao.png", 64f, centro, Vector4.zero);
        var alertaSprite = Importar(Efe + "/alerta.png", 128f, centro, Vector4.zero);
        var marca = Importar(Efe + "/marca.png", 64f, new Vector2(0.5f, 0.5f), Vector4.zero);
        var raizAtk = Importar(Efe + "/raiz_ataque.png", 64f, new Vector2(0.5f, 0f), Vector4.zero);
        var pedra = Importar(Cen + "/pedra_memoria.png", 96f, new Vector2(0.5f, 8f / 128f), Vector4.zero);
        var altar = Importar(Cen + "/altar.png", 100f, new Vector2(0.5f, 8f / 160f), Vector4.zero);
        var luminoso = Importar(Cen + "/fragmento_luminoso.png", 100f, centro, Vector4.zero);
        var estilhaco = Importar(Cav + "/estilhaco.png", 80f, centro, Vector4.zero);
        if (terra == null || platEco == null || veyraS == null || orbe == null)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Não encontrei a arte das ruínas em " + Rui + ".", "OK");
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ----- luz do entardecer -----
        var luzGo = new GameObject("Luz Global");
        var luzGlobal = luzGo.AddComponent<Light2D>();
        luzGlobal.lightType = Light2D.LightType.Global;
        luzGlobal.color = new Color(0.95f, 0.8f, 0.74f);
        luzGlobal.intensity = 0.82f;

        // ----- terreno -----
        var cenario = new GameObject("Cenario").transform;
        Faixa("Portal das Ruinas", terra, 0f, 36f, 0f, -22f, ground, cenario);
        Faixa("Avenida Meio", terra, 50f, 66f, 0f, -22f, ground, cenario);
        Faixa("Cidade Baixa", terra, 80f, 175f, 0f, -22f, ground, cenario);
        Faixa("Limite Oeste", rocha, -1f, 0f, 22f, 0f, ground, cenario);
        Faixa("Limite Leste", rocha, 175f, 176f, 22f, 0f, ground, cenario);

        PlataformaArte("Sacada do Portal", plat, new Vector2(20f, 2.75f), 3f, ground, cenario);
        // abismos da Avenida Partida: só os ecos das pontes atravessam
        PlataformaEco("Eco da Ponte 1", platEco, new Vector2(40f, 0.5f), 2.5f, ground, cenario);
        PlataformaEco("Eco da Ponte 2", platEco, new Vector2(45.5f, 0.5f), 2.5f, ground, cenario);
        PlataformaEco("Eco da Ponte 3", platEco, new Vector2(70f, 1.25f), 2.5f, ground, cenario);
        PlataformaEco("Eco da Ponte 4", platEco, new Vector2(75f, 2.5f), 2.5f, ground, cenario);

        // raízes negras: só a lâmina abre a Torre dos Ecos
        Faixa("Parede das Raizes Negras", terra, 81f, 84f, 22f, 6f, ground, cenario);
        PortalDeRuina(81f, 84f, col0, cenario);   // colunas ligam a parede ao chão: nada fica solto no ar
        var barreira = Portao("Raizes Negras", portao, new Vector2(82.5f, 3f), 6f, ground, cenario);
        barreira.AddComponent<RootBarrier>().mensagemAoAbrir = "As raízes negras cedem. A Torre dos Ecos está à frente.";

        // Torre dos Ecos: sobe pela raiz, atravessa por cima com a ajuda de um eco
        Faixa("Torre Oeste", terra, 86f, 92f, 8f, 0f, ground, cenario);
        Faixa("Torre Leste", terra, 99f, 105f, 8f, 0f, ground, cenario);
        RaizArte("Raiz da Torre", raiz, new Vector2(85.5f, 4f), 8f, cenario);
        RaizArte("Raiz de Saida do Poco", raiz, new Vector2(98.5f, 4f), 8f, cenario);
        Espinhos("Espinhos do Poco", esp, new Vector2(95f, 0f), 6f, cenario, 0f);   // já fica no fundo do poço
        PlataformaEco("Eco do Passadico", platEco, new Vector2(95.5f, 7.25f), 2.5f, ground, cenario);
        PlataformaEco("Eco da Memoria", platEco, new Vector2(102.5f, 11.25f), 2.5f, ground, cenario);

        // selo do altar
        Faixa("Parede do Selo", terra, 117f, 120f, 22f, 6f, ground, cenario);
        PortalDeRuina(117f, 120f, col0, cenario);
        var selo = Portao("Selo do Altar", portao, new Vector2(118.5f, 3f), 6f, ground, cenario);
        selo.GetComponent<SpriteRenderer>().color = new Color(0.72f, 0.7f, 1f);

        // Salão do Errante
        Faixa("Parede do Salao Oeste", terra, 120f, 123f, 22f, 6f, ground, cenario);
        PortalDeRuina(120f, 123f, col0, cenario);
        Faixa("Parede do Salao Leste", terra, 152f, 155f, 22f, 6f, ground, cenario);
        PortalDeRuina(152f, 155f, col0, cenario);
        var entrada = Portao("Portao do Salao", portao, new Vector2(121.5f, 3f), 6f, ground, cenario);
        var saida = Portao("Portao do Coracao", portao, new Vector2(153.5f, 3f), 6f, ground, cenario);
        PlataformaArte("Pedestal do Salao", plat, new Vector2(137.5f, 2.75f), 3f, ground, cenario);
        PlataformaEco("Eco do Salao Oeste", platEco, new Vector2(129.5f, 2.75f), 3f, ground, cenario);
        PlataformaEco("Eco do Salao Leste", platEco, new Vector2(145.5f, 2.75f), 3f, ground, cenario);

        // colunas e lanternas
        float[] colunas = { 4f, 12f, 26f, 31f, 53f, 63f, 88f, 108f, 113f, 126f, 149f, 158f, 166f, 172f };
        for (int i = 0; i < colunas.Length; i++)
        {
            float y = colunas[i] > 86f && colunas[i] < 105f ? 8f : 0f;
            var go = new GameObject("Coluna");
            go.transform.SetParent(cenario);
            go.transform.position = new Vector3(colunas[i], y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = i % 3 == 1 ? col1 : col0;
            sr.sortingOrder = -6;
            sr.color = new Color(0.85f, 0.8f, 0.82f);
            if (i % 2 == 0) LuzPontual("Lanterna", new Vector3(colunas[i], y + 3.5f, 0f), new Color(1f, 0.78f, 0.5f), 0.8f, 6f, go.transform);
        }

        // ----- Nilo -----
        var nilo = (GameObject)PrefabUtility.InstantiatePrefab(prefabNilo);
        nilo.name = "Nilo";
        nilo.transform.position = new Vector3(3.5f, 0.5f, 0f);
        var vida = nilo.GetComponent<PlayerHealth>();
        vida.abyssY = -10f;
        var controle = nilo.GetComponent<PlayerController>();
        controle.groundLayer = 1 << ground;
        controle.impulseSprite = Importar(Cav + "/anel_impulso.png", 100f, centro, Vector4.zero);
        controle.hasImpulse = true;     // vem dos capítulos anteriores
        var combate = nilo.GetComponent<PlayerCombat>();
        combate.hasBlade = true;
        combate.hasWave = true;
        var eco = nilo.AddComponent<EchoVision>();

        // ----- câmera e fundo das ruínas -----
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(3.5f, 2.5f, -10f);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.08f, 0.16f);
        camGo.AddComponent<AudioListener>();
        var seguir = camGo.AddComponent<CameraFollow>();
        seguir.target = nilo.transform;
        seguir.useLimits = true;   // a câmera para nas bordas do mapa
        seguir.minPosition = new Vector2(0f, -8f);
        seguir.maxPosition = new Vector2(175f, 60f);
        FundoPintado("ruinas", camGo.transform, -0.6f);   // fundo pintado em 4 camadas (passo 18)
        if (false && ceu != null)
        {
            var c = new GameObject("Ceu");
            c.transform.SetParent(camGo.transform, false);
            c.transform.localPosition = new Vector3(0f, 0f, 20f);
            c.transform.localScale = new Vector3(8f, 0.42f, 1f);
            var csr = c.AddComponent<SpriteRenderer>();
            csr.sprite = ceu;
            csr.sortingOrder = -100;
        }
        var fundo = new GameObject("Fundo").transform;
        var baixo = new Vector2(0.5f, 0f);


        // ----- HUD, Visão dos Ecos, menus e áudio -----
        MontarHUD(vida);
        MontarHUDDoCapitulo();
        MontarMenusDoJogo();
        MontarHUDDaVisao(eco, olho);
        var hud = GameObject.Find("HUD");
        var mapa = hud.GetComponent<MapScreen>();
        if (mapa != null) { mapa.centroDoMundo = new Vector2(87.5f, 10f); mapa.escala = 7.5f; }
        var painelFim = hud.GetComponent<HUD>().painelFim;
        if (painelFim != null)
        {
            var titulo = painelFim.transform.Find("Titulo");
            if (titulo != null) titulo.GetComponent<Text>().text = "“A Árvore não está doente. Está procurando.”";
        }
        MontarAudio();
        var audioGo = GameObject.Find("Audio");
        var audio = audioGo != null ? audioGo.GetComponent<AudioManager>() : null;
        if (audio != null)
        {
            var m1 = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Musica/cidade.wav");
            var m2 = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Musica/cidade_camada.wav");
            var m3 = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Musica/chefe_final.wav");
            if (m1 != null) audio.musicaBosque = m1;
            if (m2 != null) audio.musicaFlorescer = m2;
            if (m3 != null) audio.musicaChefe = m3;
        }

        // ----- coletáveis -----
        var coletaveis = new GameObject("Coletaveis").transform;
        float[,] fr = { {10,1.2f},{20,4f},{26,1.2f},{40,1.8f},{45.5f,1.8f},{55,1.2f},{60,1.2f},{70,2.6f},{75,3.8f},
                        {80.8f,1.2f},{89,9.2f},{95.5f,8.6f},{101,9.2f},{108,1.2f},{111,1.2f},{115,1.2f},{158,1.2f},{163,1.2f},{168,1.2f} };
        for (int i = 0; i < fr.GetLength(0); i++)
            Fragmento(frag, new Vector2(fr[i, 0], fr[i, 1]), coletaveis);
        var meta = ItemSimples<ChapterGoal>("Fragmento Luminoso", luminoso, new Vector2(171.5f, 1.4f), new Vector2(1f, 1.2f), new Color(1f, 0.85f, 0.6f), coletaveis);
        meta.tituloFim = "Fim do Capítulo III · A Cidade das Raízes";
        meta.interludio = new[] {
            "O fragmento pulsou no mesmo ritmo que o coração de Nilo. Pela primeira vez, ele entendeu a voz que o seguia desde o bosque: era a própria Árvore.",
            "Veyra ficou em silêncio por muito tempo. “Meu povo tirou dela a essência”, disse, por fim. “E a Árvore fez de você o caminho de volta.”",
            "Mas os Errantes não se arrependem fácil. “Se a Árvore se recuperar, ela vai prender o mundo no passado para sempre. Talvez seja melhor deixá-la morrer, Nilo. Pense nisso.”",
            "Acima das ruínas, onde as nuvens tocam os galhos mais altos, fica o Reino dos Ecos, a terra dos Celestes. É para lá que a Árvore chama agora.",
            "Nilo ainda não sabe o que vai escolher. Mas, pela primeira vez, sabe quem é." };
        meta.frase = "O fragmento pulsa no mesmo ritmo que Nilo. A Árvore o reconheceu.\n" +
                     "Fim do Capítulo III. A jornada continua no Reino dos Ecos.\n\n" +
                     "Obrigado por jogar ELEGIA – O Último Florescer.";

        // ----- Veyra, santuários, altar e memórias -----
        var lugares = new GameObject("Lugares").transform;
        MontarVeyra(veyraS, new Vector2(14.5f, 0f), lugares, true,
            new[] {
                "Veyra: “Um broto que anda… Faz muito tempo que a cidade não recebe visitas. Eu sou Veyra, a última dos Errantes.”",
                "Veyra: “Nós víamos o que já passou: ecos. Pontes que caíram, memórias que ninguém guardou.”",
                "Veyra: “Feche os olhos, pequeno… e veja.”" },
            new[] { "Veyra: “Os ecos não duram muito, assim como as lembranças. Atravesse depressa.”" });
        MontarVeyra(veyraS, new Vector2(160.5f, 0f), lugares, false,
            new[] {
                "Veyra: “Você calou o Eco. Agora eu entendo o que ele guardava.”",
                "Veyra: “A Árvore não está doente, Nilo. A Corrupção é a reação dela à perda da própria essência. Ela está procurando o que lhe tiraram.”",
                "Veyra: “Algo pequeno. Algo vivo… Você sente também, não sente? A Árvore está chamando você.”" },
            new[] { "Veyra: “O fragmento à frente pulsa no mesmo ritmo que você.”" });
        Santuario("Santuario do Portal", sant, teclaE, new Vector2(33.5f, 0f), lugares);
        Santuario("Santuario da Praca", sant, teclaE, new Vector2(109.5f, 0f), lugares);
        MontarAltar(altar, teclaE, new Vector2(114.5f, 0f), selo, lugares);
        PedraDeMemoria(pedra, new Vector2(7.5f, 0f), lugares,
            "Inscrição dos Errantes: “Construímos a cidade entre as raízes, para ouvir a Árvore respirar.”",
            "Há alguém com uma lanterna logo adiante.");
        PedraDeMemoria(pedra, new Vector2(30.5f, 0f), lugares,
            "Inscrição: “As pontes da avenida caíram na Ruptura. Seus ecos ainda estão lá.”",
            "Diante do abismo, aperte {Visao} e atravesse enquanto os ecos durarem.");
        PedraDeMemoria(pedra, new Vector2(89.5f, 8f), lugares,
            "Inscrição: “Depois da Ruptura, a Árvore começou a se retorcer. Os sábios chamaram isso de doença.”",
            "Algumas memórias só aparecem com a Visão dos Ecos. Olhe para cima.");
        PedraDeMemoria(pedra, new Vector2(102.5f, 11.5f), lugares,
            "Memória escondida: “Não era doença. Era luto. A Árvore chorava algo que perdeu.”",
            "");
        lugares.GetChild(lugares.childCount - 1).gameObject.AddComponent<EchoReveal>();
        PedraDeMemoria(pedra, new Vector2(165.5f, 0f), lugares,
            "Inscrição: “Se a essência voltar, a Árvore vai lembrar. E quem a carrega vai ter que escolher.”",
            "");

        // ----- inimigos -----
        var inimigos = new GameObject("Inimigos").transform;
        var ctrlCriatura = MontarAnimacoesDaCriatura(out Sprite criaturaParada);
        if (ctrlCriatura != null)
        {
            Criatura(ctrlCriatura, criaturaParada, alertaSprite, 26f, 22f, 31f, inimigos, 0f);
            Criatura(ctrlCriatura, criaturaParada, alertaSprite, 56f, 52f, 61f, inimigos, 0f);
            Criatura(ctrlCriatura, criaturaParada, alertaSprite, 111f, 107f, 113f, inimigos, 0f);
        }
        var ctrlSentinela = MontarAnimacoesDaSentinela(out Sprite sentinelaParada);
        if (ctrlSentinela != null)
        {
            Sentinela(ctrlSentinela, sentinelaParada, alertaSprite, estilhaco, new Vector2(63.5f, 2.6f), inimigos);
            Sentinela(ctrlSentinela, sentinelaParada, alertaSprite, estilhaco, new Vector2(103.5f, 9.6f), inimigos);
        }
        MontarErrante(new Vector2(144f, 4.2f), 123.1f, 151.9f, entrada, saida, luzGlobal, orbe, marca, raizAtk, inimigos);

        // ----- paisagem -----
        Decorar("Detalhes do Chao", new[] { Deco("tufo_ruinas_0"), Deco("tufo_ruinas_1"), Deco("flor_ruinas"), Deco("entulho_0"), Deco("entulho_1"), Deco("tufo_ruinas_0") },
            new[] { new Trecho(0f, 36f, 0f), new Trecho(50f, 66f, 0f), new Trecho(86f, 92f, 8f), new Trecho(99f, 105f, 8f),
                    new Trecho(105f, 117f, 0f), new Trecho(123f, 152f, 0f), new Trecho(155f, 175f, 0f) },
            1.9f, 33, Color.white, 0f, null);
        CamadaDaFrente("frente_ruinas", -3.7f, camGo.transform, new Color(22f / 255f, 12f / 255f, 22f / 255f));
        Nevoa(-1.2f, new Color(1f, 0.75f, 0.65f, 0.16f), 0.5f, -55, camGo.transform);
        RaiosDeLuz(new[] { 8f, 30f, 58f, 90f, 115f, 140f, 165f }, 7f, new Color(1f, 0.8f, 0.55f));
        Ambiente(camGo.transform, new Color(1f, 0.72f, 0.42f), new Color(1f, 0.5f, 0.38f), -0.25f, 0.35f);
        LuzDoNilo(nilo);
        PosProcessamento(cam, Ruinas);

        // ----- áreas do mapa -----
        var capGo = new GameObject("Capitulo");
        var cap = capGo.AddComponent<Capitulo>();
        cap.nomeDoCapitulo = "A Cidade das Raízes";
        cap.tituloAbertura = "Capítulo III · A Cidade das Raízes";
        cap.abertura = new[] {
            "Os Errantes ergueram aqui suas máquinas de Seiva. Hoje restam colunas quebradas, pontes que caíram e raízes que abraçam as torres como se quisessem escondê-las.",
            "Entre as ruínas, uma luz de lanterna ainda se move. Alguém sobreviveu." };
        cap.areas = new[] {
            NovaArea("Portal das Ruínas", 0f, -1f, 36f, 22f, 1),
            NovaArea("Avenida Partida", 36f, -1f, 44f, 22f, 0, 2),
            NovaArea("Torre dos Ecos", 80f, -1f, 26f, 22f, 1, 3),
            NovaArea("Praça do Santuário", 106f, -1f, 14f, 22f, 2, 4),
            NovaArea("Salão do Errante", 120f, -1f, 35f, 22f, 3, 5),
            NovaArea("Coração das Ruínas", 155f, -1f, 20f, 22f, 4) };

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, Capitulo3Path);
        AtualizarCenasDoJogo();
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = nilo;
        EditorUtility.DisplayDialog("ELEGIA",
            "Capítulo III montado e salvo em " + Capitulo3Path + ".\n\nAperte Play. Fale com Veyra para aprender a Visão dos Ecos (tecla F).",
            "OK");
    }

    // ---------- peças ----------

    static void PlataformaEco(string nome, Sprite s, Vector2 centro, float largura, int camada, Transform pai)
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
        sr.sprite = s;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(largura, 0.625f);
        sr.sortingOrder = 1;
        go.AddComponent<EchoPlatform>().visual = sr;
    }

    static void MontarVeyra(Sprite s, Vector2 base_, Transform pai, bool ensina, string[] falas, string[] depois)
    {
        var go = new GameObject("Veyra");
        go.transform.SetParent(pai);
        go.transform.position = base_;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(4f, 2.6f);
        col.offset = new Vector2(0f, 1.3f);
        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform);
        visual.transform.localPosition = Vector3.zero;
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = 5;
        sr.flipX = true;   // olha para o Nilo, que chega pela esquerda
        LuzPontual("Lanterna", new Vector3(base_.x - 0.3f, base_.y + 1.6f, 0f), new Color(1f, 0.8f, 0.5f), 1f, 4.5f, go.transform);
        var v = go.AddComponent<Veyra>();
        v.visual = visual.transform;
        v.ensinaVisao = ensina;
        v.falasPrimeira = falas;
        v.falasDepois = depois;
    }

    static void MontarHUDDaVisao(EchoVision eco, Sprite olho)
    {
        var go = GameObject.Find("HUD");
        if (go == null || eco == null) return;
        var ro = UIRect(go.transform, "Tela dos Ecos", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        ro.anchorMin = Vector2.zero; ro.anchorMax = Vector2.one; ro.offsetMin = Vector2.zero; ro.offsetMax = Vector2.zero;
        ro.SetSiblingIndex(0);   // fica atrás de todo o resto do HUD
        var im = ro.gameObject.AddComponent<Image>();
        im.color = new Color(0.45f, 0.38f, 1f, 0f);
        im.raycastTarget = false;
        eco.overlay = im;

        var canto = new Vector2(0f, 0f);
        var ri = UIRect(go.transform, "Icone dos Ecos", canto, new Vector2(30f, 30f), new Vector2(54f, 54f));
        var ii = ri.gameObject.AddComponent<Image>();
        ii.sprite = olho;
        ii.raycastTarget = false;
        var rt = UIRect(go.transform, "Visao dos Ecos", canto, new Vector2(96f, 36f), new Vector2(520f, 42f));
        var tx = rt.gameObject.AddComponent<Text>();
        tx.font = FontePadrao(); tx.fontSize = 26; tx.color = new Color(0.8f, 0.76f, 1f);
        tx.alignment = TextAnchor.MiddleLeft; tx.raycastTarget = false;
        tx.text = "Visão dos Ecos";
        eco.indicador = tx;
        // o ícone aparece junto com o texto
        ri.SetParent(rt, true);
    }

    static RuntimeAnimatorController MontarAnimacoesDoErrante(out Sprite parado)
    {
        parado = null;
        Directory.CreateDirectory(ErrAnims);
        var centro = new Vector2(0.5f, 0.5f);
        var idle = Clip(ErrAnims + "/Errante_Idle.anim", Quadros(Rui, "errante_idle", 100f, centro), 6f);
        var tele = Clip(ErrAnims + "/Errante_Tele.anim", Quadros(Rui, "errante_tele", 100f, centro), 10f);
        var dive = Clip(ErrAnims + "/Errante_Dive.anim", Quadros(Rui, "errante_dive", 100f, centro), 6f);
        var stun = Clip(ErrAnims + "/Errante_Stun.anim", Quadros(Rui, "errante_stun", 100f, centro), 3f);
        if (idle == null || tele == null || dive == null || stun == null) return null;
        parado = AssetDatabase.LoadAssetAtPath<Sprite>(Rui + "/errante_idle_0.png");

        string path = ErrAnims + "/Errante.controller";
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
        var sm = ctrl.layers[0].stateMachine;
        // o script EcoErrante troca de estado com anim.Play("nome")
        var sIdle = sm.AddState("Idle", new Vector3(300, 0)); sIdle.motion = idle;
        var sTele = sm.AddState("Tele", new Vector3(300, 70)); sTele.motion = tele;
        var sDive = sm.AddState("Dive", new Vector3(300, 140)); sDive.motion = dive;
        var sStun = sm.AddState("Stun", new Vector3(300, 210)); sStun.motion = stun;
        sm.defaultState = sIdle;
        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
        return ctrl;
    }

    static void MontarErrante(Vector2 pos, float minX, float maxX, GameObject entrada, GameObject saida, Light2D luzGlobal,
                              Sprite orbe, Sprite marca, Sprite raizAtk, Transform pai)
    {
        var ctrl = MontarAnimacoesDoErrante(out Sprite parado);
        var go = new GameObject("O Eco Errante");
        go.transform.SetParent(pai);
        go.transform.position = pos;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 1.1f;

        var visual = new GameObject("Visual");
        visual.transform.SetParent(go.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = Vector3.one * 1.35f;   // maior que os inimigos comuns
        var sr = visual.AddComponent<SpriteRenderer>();
        sr.sprite = parado;
        sr.sortingOrder = 8;
        Animator anim = null;
        if (ctrl != null)
        {
            anim = visual.AddComponent<Animator>();
            anim.runtimeAnimatorController = ctrl;
        }
        LuzPontual("Brilho", new Vector3(pos.x, pos.y + 0.6f, 0f), new Color(1f, 0.4f, 0.55f), 0.8f, 4f, go.transform);

        var e = go.AddComponent<EcoErrante>();
        e.arenaMinX = minX;
        e.arenaMaxX = maxX;
        e.groundY = 0f;
        e.portaEntrada = entrada;
        e.portaSaida = saida;
        e.anim = anim;
        e.sprite = sr;
        e.orbeSprite = orbe;
        e.marcaSprite = marca;
        e.raizSprite = raizAtk;
        e.luzGlobal = luzGlobal;
    }

    // duas colunas de pedra nas laterais de uma passagem, do chão até a parede de cima
    static void PortalDeRuina(float x0, float x1, Sprite coluna, Transform pai)
    {
        if (coluna == null) return;
        foreach (float x in new[] { x0 + 0.25f, x1 - 0.25f })
        {
            var go = new GameObject("Coluna do Portal");
            go.transform.SetParent(pai);
            go.transform.position = new Vector3(x, 0f, 0f);
            go.transform.localScale = new Vector3(0.7f, 6.3f / coluna.bounds.size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = coluna;
            sr.sortingOrder = 4;
        }
    }
}
