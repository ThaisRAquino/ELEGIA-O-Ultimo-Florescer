using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// ELEGIA - montagem do Capítulo I, O Bosque Esquecido: o mapa de verdade, com seis áreas interligadas.
// Usa as mesmas peças das cenas de teste (o resto da classe está em ElegiaSetup.cs).
//
// Medidas: 1 unidade = 1 bloco do protótipo. O chão da superfície fica em y = 0; a caverna, em y = -18.
public static partial class ElegiaSetup
{
    const string CapituloPath = "Assets/Scenes/Capitulo1.unity";

    [MenuItem("ELEGIA/Capítulo I - Montar o Bosque Esquecido")]
    public static void MontarCapitulo1()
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
        var terra = Importar(Cen + "/terra.png", 64f, centro, new Vector4(32, 32, 32, 32));
        var rocha = Importar(Cen + "/rocha.png", 64f, centro, new Vector4(32, 32, 32, 32));
        var caverna = Importar(Cen + "/terra_caverna.png", 64f, centro, new Vector4(32, 32, 32, 32));
        var plat = Importar(Cen + "/plataforma.png", 64f, centro, new Vector4(64, 0, 64, 0));
        var raiz = Importar(Cen + "/raiz.png", 64f, centro, Vector4.zero);
        var esp = Importar(Cen + "/espinhos.png", 128f, centro, Vector4.zero);
        var sant = Importar(Cen + "/santuario.png", 100f, new Vector2(0.5f, 8f / 256f), Vector4.zero);
        var teclaE = Importar(UI + "/dica_e.png", 128f, centro, Vector4.zero);
        var portao = Importar(Efe + "/portao.png", 64f, centro, Vector4.zero);
        var frag = Importar(UI + "/seiva.png", 128f, centro, Vector4.zero);
        var lamina = Importar(Efe + "/lamina.png", 100f, new Vector2(0.5f, 4f / 128f), Vector4.zero);
        var alertaSprite = Importar(Efe + "/alerta.png", 128f, centro, Vector4.zero);
        var pedra = Importar(Cen + "/pedra_memoria.png", 96f, new Vector2(0.5f, 8f / 128f), Vector4.zero);
        var altar = Importar(Cen + "/altar.png", 100f, new Vector2(0.5f, 8f / 160f), Vector4.zero);
        var auren = Importar(Cen + "/auren.png", 96f, new Vector2(0.5f, 8f / 192f), Vector4.zero);
        var broto = Importar(Cen + "/broto_vital.png", 128f, centro, Vector4.zero);
        var luminoso = Importar(Cen + "/fragmento_luminoso.png", 100f, centro, Vector4.zero);
        if (terra == null || rocha == null || caverna == null || pedra == null)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Não encontrei a arte do capítulo em " + Cen + ".", "OK");
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ----- luz ambiente -----
        var luzGo = new GameObject("Luz Global");
        var luzGlobal = luzGo.AddComponent<Light2D>();
        luzGlobal.lightType = Light2D.LightType.Global;
        luzGlobal.color = new Color(0.66f, 0.72f, 0.95f);
        luzGlobal.intensity = 0.8f;

        // ----- terreno -----
        var cenario = new GameObject("Cenario").transform;
        // superfície: dois grandes blocos, separados pelo poço que desce às Raízes Profundas
        Faixa("Superficie Oeste", terra, 0f, 50f, 0f, -7f, ground, cenario);
        Faixa("Superficie Leste", terra, 52f, 160f, 0f, -7f, ground, cenario);
        // rocha em volta da caverna
        Faixa("Rocha Oeste", rocha, 0f, 42f, -7f, -27f, ground, cenario);
        Faixa("Rocha Leste", rocha, 94f, 160f, -7f, -27f, ground, cenario);
        Faixa("Chao da Caverna", caverna, 42f, 94f, -18f, -27f, ground, cenario);
        // fundo escuro da caverna e do poço (só visual)
        Decor("Fundo da Caverna", rocha, 42f, 94f, -7f, -18f, new Color(0.3f, 0.32f, 0.5f), -60, cenario);
        Decor("Fundo do Poco", rocha, 50f, 52f, 0f, -7f, new Color(0.3f, 0.32f, 0.5f), -60, cenario);
        // limites do mapa
        Faixa("Limite Oeste", rocha, -1f, 0f, 22f, 0f, ground, cenario);
        Faixa("Limite Leste", rocha, 160f, 161f, 22f, 0f, ground, cenario);

        // Clareira do Despertar
        PlataformaArte("Plataforma da Clareira", plat, new Vector2(19.5f, 2.75f), 3f, ground, cenario);
        Espinhos("Espinhos da Clareira", esp, new Vector2(23f, 0f), 2f, cenario);

        // poço e Raízes Profundas
        RaizArte("Raiz do Poco", raiz, new Vector2(51f, -8f), 20f, cenario);
        PlataformaArte("Degrau do Broto", plat, new Vector2(44f, -12.25f), 4f, ground, cenario);
        PlataformaArte("Degrau Baixo", plat, new Vector2(48f, -15.25f), 2f, ground, cenario);
        PlataformaArte("Plataforma da Caverna", plat, new Vector2(74.5f, -15.25f), 3f, ground, cenario);
        Espinhos("Espinhos da Caverna", esp, new Vector2(71f, -18f), 2f, cenario);
        foreach (float x in new[] { 47f, 58f, 69f, 80f, 91f })
            LuzPontual("Cristal", new Vector3(x, -9.5f, 0f), new Color(0.6f, 0.56f, 1f), 0.55f, 6f, cenario);

        // raízes negras (cortadas com a lâmina)
        Faixa("Parede das Raizes Negras", rocha, 57f, 60f, 22f, 6f, ground, cenario);
        var barreira = Portao("Raizes Negras", portao, new Vector2(58.5f, 3f), 6f, ground, cenario);
        barreira.AddComponent<RootBarrier>();

        // Copas Antigas
        Faixa("Copas Antigas", terra, 73f, 87f, 6f, 0f, ground, cenario);
        RaizArte("Raiz das Copas Oeste", raiz, new Vector2(72.5f, 3.5f), 7f, cenario);
        RaizArte("Raiz das Copas Leste", raiz, new Vector2(87.5f, 3.5f), 7f, cenario);

        // selo do altar
        Faixa("Parede do Selo", rocha, 97f, 100f, 22f, 6f, ground, cenario);
        var selo = Portao("Selo do Altar", portao, new Vector2(98.5f, 3f), 6f, ground, cenario);
        selo.GetComponent<SpriteRenderer>().color = new Color(0.72f, 0.7f, 1f);

        // Guarda do Arauto
        Faixa("Parede da Arena Oeste", rocha, 102f, 105f, 22f, 6f, ground, cenario);
        Faixa("Parede da Arena Leste", rocha, 134f, 137f, 22f, 6f, ground, cenario);
        var entrada = Portao("Portao de Entrada", portao, new Vector2(103.5f, 3f), 6f, ground, cenario);
        var saida = Portao("Portao de Saida", portao, new Vector2(135.5f, 3f), 6f, ground, cenario);

        // ----- Nilo -----
        var nilo = (GameObject)PrefabUtility.InstantiatePrefab(prefabNilo);
        nilo.name = "Nilo";
        nilo.transform.position = new Vector3(4.5f, 0.5f, 0f);
        var vida = nilo.GetComponent<PlayerHealth>();
        vida.abyssY = -45f;   // a caverna é funda: aqui não há abismo
        nilo.GetComponent<PlayerController>().groundLayer = 1 << ground;

        // ----- câmera, fundo, HUD e áudio -----
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(4.5f, 2.5f, -10f);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Noite;
        camGo.AddComponent<AudioListener>();
        var seguir = camGo.AddComponent<CameraFollow>();
        seguir.target = nilo.transform;
        seguir.useLimits = true;   // a câmera para nas bordas do mapa
        seguir.minPosition = new Vector2(0f, -27f);
        seguir.maxPosition = new Vector2(160f, 60f);
        MontarFundo(camGo.transform);
        // o mapa é comprido: reposiciona e alarga as camadas do fundo para cobrirem tudo
        AjustarCamada("Arvore Primordial", 9f, 0f);
        AjustarCamada("Arvores Longe", 19f, 5f);
        AjustarCamada("Arvores Perto", 38f, 6f);
        MontarHUD(vida);
        MontarHUDDoCapitulo();
        MontarMenusDoJogo();
        MontarAudio();

        // ----- coletáveis -----
        var coletaveis = new GameObject("Coletaveis").transform;
        // posições do protótipo: (coluna, linha) -> mundo (coluna + 0,5 ; 14,5 - linha)
        int[,] fr = { {12,14},{15,12},{19,11},{28,14},{38,13}, {46,29},{55,32},{62,30},{66,32},{74,29},{80,32},{84,30},{88,32},
                      {64,12},{79,6},{81,8},{84,8},{93,13},{140,14},{146,12} };
        for (int i = 0; i < fr.GetLength(0); i++)
            Fragmento(frag, new Vector2(fr[i, 0] + 0.5f, 14.5f - fr[i, 1]), coletaveis);
        LaminaNoChao(lamina, new Vector2(90.5f, -18f), coletaveis);
        ItemSimples<VitalBud>("Broto Vital", broto, new Vector2(43.5f, -11.3f), new Vector2(0.7f, 0.7f), new Color(0.62f, 1f, 0.72f), coletaveis);
        var meta = ItemSimples<ChapterGoal>("Fragmento Luminoso", luminoso, new Vector2(150.5f, 1.4f), new Vector2(1f, 1.2f), new Color(0.72f, 0.68f, 1f), coletaveis);
        meta.proximaCena = Jogo.CenaCapitulo2;
        meta.tituloFim = "Fim do Capítulo I · O Bosque Esquecido";
        meta.interludio = new[] {
            "Quando tocou o fragmento luminoso, Nilo ouviu de novo aquela voz: “...você finalmente despertou.” Uma raiz da Árvore voltou a pulsar, e o pulso seguiu para baixo, para dentro da terra.",
            "Auren observava de longe. “O Arauto guardava estas raízes desde antes da Ruptura”, disse. “Se ele te deixou passar, é porque a Árvore quer que você desça.”",
            "Seguindo o brilho das raízes, Nilo encontrou uma fenda no fim do bosque. O ar ali era frio e cheirava a pedra molhada. Lá embaixo, cristais acendiam e apagavam, como se respirassem.",
            "Diziam que os Cristalinos guardaram nas profundezas tudo o que sabiam sobre a Seiva. Se alguém sabia o que Nilo era, esse alguém estaria lá." };

        // ----- santuários, memórias, altar e Auren -----
        var lugares = new GameObject("Lugares").transform;
        Santuario("Santuario das Raizes", sant, teclaE, new Vector2(44.5f, 0f), lugares);
        Santuario("Santuario das Copas", sant, teclaE, new Vector2(91.5f, 0f), lugares);
        PedraDeMemoria(pedra, new Vector2(8.5f, 0f), lugares,
            "“As raízes ainda brilham aqui. Fracas, mas vivas.”",
            "Ande com {Andar}, corra segurando {Correr} e pule com {Pular}.");
        PedraDeMemoria(pedra, new Vector2(54.5f, -18f), lugares,
            "“Os Cristalinos diziam que a Seiva lembra de tudo. Até do medo.”",
            "Sem lâmina, esquive com K: o Nilo atravessa o ataque sem sofrer dano.");
        PedraDeMemoria(pedra, new Vector2(44.5f, -18f), lugares,
            "“Alguém já esteve aqui antes de você. O broto acima ainda guarda o calor de outra mão.”",
            "Nem tudo está no caminho principal. Suba pelos degraus.");
        PedraDeMemoria(pedra, new Vector2(89.5f, 0f), lugares,
            "“Os Silvestres selavam passagens com Seiva, não com pedra.”",
            "No altar, use {Absorver} com 5 de Seiva. Segure {Curar} parado para curar (custa 3).");
        PedraDeMemoria(pedra, new Vector2(142.5f, 0f), lugares,
            "“A Corrupção não esquece. Ela procura o que perdeu.”",
            "O fragmento luminoso está logo à frente.");
        MontarAltar(altar, teclaE, new Vector2(95.5f, 0f), selo, lugares);
        MontarAuren(auren, new Vector2(34.5f, 0f), lugares);

        // ----- inimigos -----
        var inimigos = new GameObject("Inimigos").transform;
        var ctrlCriatura = MontarAnimacoesDaCriatura(out Sprite criaturaParada);
        if (ctrlCriatura != null)
        {
            Criatura(ctrlCriatura, criaturaParada, alertaSprite, 63f, 57f, 69f, inimigos, -18f);   // Raízes Profundas
            Criatura(ctrlCriatura, criaturaParada, alertaSprite, 66f, 61f, 71.5f, inimigos, 0f);   // depois das raízes negras
            Criatura(ctrlCriatura, criaturaParada, alertaSprite, 80f, 74f, 86f, inimigos, 6f);     // topo das Copas
        }
        MontarArauto(new Vector2(126f, 0f), 104.1f, 134.9f, entrada, saida, luzGlobal, inimigos);

        // ----- paisagem -----
        var cogumelos = new[] { Deco("cogumelo_0"), Deco("cogumelo_1") };
        Decorar("Detalhes do Chao", new[] { Deco("tufo_bosque_0"), Deco("tufo_bosque_1"), Deco("flor_bosque"), Deco("tufo_bosque_0"), cogumelos[0], cogumelos[1] },
            new[] { new Trecho(0f, 22.5f, 0f), new Trecho(25.5f, 50f, 0f), new Trecho(52f, 57f, 0f), new Trecho(60f, 72f, 0f), new Trecho(73f, 87f, 6f),
                    new Trecho(88f, 97f, 0f), new Trecho(105f, 134f, 0f), new Trecho(137f, 160f, 0f), new Trecho(42f, 70.5f, -18f), new Trecho(73f, 94f, -18f) },
            1.8f, 11, new Color(0.55f, 0.75f, 1f), 0.4f, cogumelos);
        CamadaDaFrente("frente_bosque", -3.7f, camGo.transform);
        Nevoa(-1.2f, new Color(0.6f, 0.62f, 1f, 0.2f), 0.5f, -55, camGo.transform);
        RaiosDeLuz(new[] { 12f, 34f, 62f, 84f, 112f, 145f }, 6f, new Color(0.75f, 0.72f, 1f));
        LuzDoNilo(nilo);
        PosProcessamento(cam, Bosque);

        // ----- áreas do mapa (as fases do capítulo) -----
        var capGo = new GameObject("Capitulo");
        var cap = capGo.AddComponent<Capitulo>();
        cap.tituloAbertura = "ELEGIA · O Último Florescer";
        cap.abertura = new[] {
            "Elarion nasceu ao redor da Árvore Primordial. Suas raízes atravessavam montanhas, cavernas e oceanos, e dentro dela corria a Seiva: a energia que sustenta a vida e guarda a memória de tudo o que toca.",
            "Quatro povos cresceram à sua sombra. Os Silvestres, nas florestas. Os Cristalinos, nas profundezas. Os Errantes, construtores de cidades. E os Celestes, que a chamavam de deusa.",
            "Então veio a Grande Ruptura. As raízes enlouqueceram, florestas inteiras foram tomadas por raízes negras e as criaturas esqueceram quem eram. Os sobreviventes deram um nome ao que restou: Corrupção.",
            "Muito tempo depois, num canto esquecido do bosque, onde as raízes ainda brilham fracas, algo pequeno abre os olhos pela primeira vez.",
            "Ele não sabe o próprio nome. Não sabe o que é. Mas a Seiva o reconhece.\n\nCapítulo I · O Bosque Esquecido" };
        cap.areas = new[] {
            NovaArea("Clareira do Despertar", 0f, -1f, 40f, 20f, 1),
            NovaArea("Santuário das Raízes", 40f, -1f, 20f, 20f, 0, 2, 3),
            NovaArea("Raízes Profundas", 42f, -27f, 52f, 21f, 1),
            NovaArea("Copas Antigas", 60f, -1f, 40f, 20f, 1, 4),
            NovaArea("Guarda do Arauto", 100f, -1f, 36f, 20f, 3, 5),
            NovaArea("Raiz Pulsante", 136f, -1f, 24f, 20f, 4) };

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, CapituloPath);
        AtualizarCenasDoJogo();
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = nilo;
        EditorUtility.DisplayDialog("ELEGIA",
            "Capítulo I montado e salvo em " + CapituloPath + ".\n\nAperte Play. M abre o mapa; Esc pausa; E absorve, descansa e ativa o altar.",
            "OK");
    }

    // ---------- peças ----------

    // bloco de terreno dado pelos limites: de x0 a x1, do topo ao fundo
    static void Faixa(string nome, Sprite s, float x0, float x1, float topo, float fundo, int camada, Transform pai)
    {
        BlocoArte(nome, s, new Vector2((x0 + x1) / 2f, (topo + fundo) / 2f), new Vector2(x1 - x0, Mathf.Abs(topo - fundo)), camada, pai);
    }

    static void Decor(string nome, Sprite s, float x0, float x1, float topo, float fundo, Color cor, int ordem, Transform pai)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = new Vector3((x0 + x1) / 2f, (topo + fundo) / 2f, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(x1 - x0 + 1f, Mathf.Abs(topo - fundo) + 1f);   // um pouco maior, para não aparecer fresta
        sr.color = cor;
        sr.sortingOrder = ordem;
    }

    static Light2D LuzPontual(string nome, Vector3 pos, Color cor, float intensidade, float raio, Transform pai)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = pos;
        var l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.color = cor;
        l.intensity = intensidade;
        l.pointLightInnerRadius = raio * 0.1f;
        l.pointLightOuterRadius = raio;
        return l;
    }

    static void AjustarCamada(string nome, float x, float repeticoes)
    {
        var go = GameObject.Find(nome);
        if (go == null) return;
        var p = go.transform.position;
        go.transform.position = new Vector3(x, p.y, p.z);
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr != null && repeticoes > 0f && sr.sprite != null)
        {
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(sr.sprite.bounds.size.x * repeticoes, sr.sprite.bounds.size.y);
        }
    }

    static T ItemSimples<T>(string nome, Sprite s, Vector2 pos, Vector2 tamanho, Color corDaLuz, Transform pai) where T : Component
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = 6;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = tamanho;
        var l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.color = corDaLuz;
        l.intensity = 1f;
        l.pointLightInnerRadius = 0.2f;
        l.pointLightOuterRadius = 3.2f;
        return go.AddComponent<T>();
    }

    static void PedraDeMemoria(Sprite s, Vector2 base_, Transform pai, string memoria, string dica)
    {
        var go = new GameObject("Pedra de Memoria");
        go.transform.SetParent(pai);
        go.transform.position = base_;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = 4;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(2.4f, 2.2f);
        col.offset = new Vector2(0f, 1.1f);
        var luz = LuzPontual("Luz", new Vector3(base_.x, base_.y + 0.8f, 0f), new Color(0.6f, 0.58f, 1f), 0.15f, 3.5f, go.transform);
        var m = go.AddComponent<MemoryStone>();
        m.memoria = memoria;
        m.dica = dica;
        m.luz = luz;
    }

    static void MontarAltar(Sprite s, Sprite teclaE, Vector2 base_, GameObject selo, Transform pai)
    {
        var go = new GameObject("Altar de Seiva");
        go.transform.SetParent(pai);
        go.transform.position = base_;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = 4;
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(2.2f, 2.4f);
        col.offset = new Vector2(0f, 1.2f);
        var luz = LuzPontual("Luz", new Vector3(base_.x, base_.y + 1.3f, 0f), new Color(0.62f, 1f, 0.72f), 0.3f, 5f, go.transform);
        var dica = new GameObject("Dica E");
        dica.transform.SetParent(go.transform);
        dica.transform.localPosition = new Vector3(0f, 2.2f, 0f);
        var dsr = dica.AddComponent<SpriteRenderer>();
        dsr.sprite = teclaE;
        dsr.sortingOrder = 30;
        dica.AddComponent<DicaDeBotao>().controle = Importar(UI + "/dica_rb.png", 128f, new Vector2(0.5f, 0.5f), Vector4.zero);
        dica.SetActive(false);
        var a = go.AddComponent<SeivaAltar>();
        a.selo = selo;
        a.luz = luz;
        a.spriteFragmento = AssetDatabase.LoadAssetAtPath<Sprite>(UI + "/seiva.png");
        a.dica = dica;
    }

    static void MontarAuren(Sprite s, Vector2 base_, Transform pai)
    {
        var go = new GameObject("Auren");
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
        LuzPontual("Luz", new Vector3(base_.x + 0.3f, base_.y + 1.6f, 0f), new Color(0.6f, 0.58f, 1f), 0.6f, 3.5f, go.transform);
        go.AddComponent<Auren>().visual = visual.transform;
    }

    static Capitulo.Area NovaArea(string nome, float x, float y, float largura, float altura, params int[] vizinhas)
    {
        return new Capitulo.Area { nome = nome, limites = new Rect(x, y, largura, altura), vizinhas = vizinhas };
    }

    // nome da área, contador de memórias, tela de fim e o mapa
    static void MontarHUDDoCapitulo()
    {
        var go = GameObject.Find("HUD");
        if (go == null) return;
        var hud = go.GetComponent<HUD>();
        var fonte = FontePadrao();
        var creme = new Color(0.9f, 0.89f, 0.84f);
        var meio = new Vector2(0.5f, 0.5f);

        var rmem = UIRect(go.transform, "Memorias", new Vector2(0f, 1f), new Vector2(36f, -158f), new Vector2(360f, 40f));
        var tmem = rmem.gameObject.AddComponent<Text>();
        tmem.font = fonte; tmem.fontSize = 28; tmem.color = new Color(0.73f, 0.72f, 1f); tmem.alignment = TextAnchor.MiddleLeft; tmem.raycastTarget = false;
        tmem.text = "Memórias 0/0";
        hud.memoriasTexto = tmem;

        var rban = UIRect(go.transform, "Nome da Area", new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(1000f, 70f));
        hud.grupoBanner = rban.gameObject.AddComponent<CanvasGroup>();
        var tban = rban.gameObject.AddComponent<Text>();
        tban.font = FonteTitulo(); tban.fontSize = 44; tban.color = creme; tban.alignment = TextAnchor.MiddleCenter; tban.raycastTarget = false;
        hud.bannerTexto = tban;

        // mapa
        var rmapa = UIRect(go.transform, "Mapa", meio, Vector2.zero, Vector2.zero);
        rmapa.anchorMin = Vector2.zero; rmapa.anchorMax = Vector2.one; rmapa.offsetMin = Vector2.zero; rmapa.offsetMax = Vector2.zero;
        var fundo = rmapa.gameObject.AddComponent<Image>();
        fundo.color = new Color(0.03f, 0.035f, 0.09f, 0.94f);
        fundo.raycastTarget = false;
        var rtit = UIRect(rmapa, "Titulo", new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(1200f, 70f));
        var ttit = rtit.gameObject.AddComponent<Text>();
        ttit.font = FonteTitulo(); ttit.fontSize = 48; ttit.color = new Color(0.91f, 0.78f, 0.42f); ttit.alignment = TextAnchor.MiddleCenter; ttit.raycastTarget = false;
        var rarea = UIRect(rmapa, "Areas", meio, new Vector2(0f, -10f), new Vector2(1400f, 460f));
        var rleg = UIRect(rmapa, "Legenda", new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(1400f, 50f));
        var tleg = rleg.gameObject.AddComponent<Text>();
        tleg.font = fonte; tleg.fontSize = 26; tleg.color = new Color(0.6f, 0.63f, 0.72f); tleg.alignment = TextAnchor.MiddleCenter; tleg.raycastTarget = false;
        tleg.text = "Losango dourado: santuário ativado     Ponto branco: Nilo     ?: área ainda não explorada     o mesmo botão fecha o mapa";
        var mapa = go.AddComponent<MapScreen>();
        mapa.painel = rmapa.gameObject;
        mapa.area = rarea;
        mapa.titulo = ttit;
        mapa.fonte = fonte;
        mapa.centroDoMundo = new Vector2(80f, -4f);

        // tela de fim do capítulo
        var rfim = UIRect(go.transform, "Fim do Capitulo", meio, Vector2.zero, Vector2.zero);
        rfim.anchorMin = Vector2.zero; rfim.anchorMax = Vector2.one; rfim.offsetMin = Vector2.zero; rfim.offsetMax = Vector2.zero;
        var ffundo = rfim.gameObject.AddComponent<Image>();
        ffundo.color = new Color(0.03f, 0.035f, 0.09f, 0.9f);
        ffundo.raycastTarget = false;
        var rft = UIRect(rfim, "Titulo", meio, new Vector2(0f, 220f), new Vector2(1500f, 90f));
        var tft = rft.gameObject.AddComponent<Text>();
        tft.font = FonteTitulo(); tft.fontSize = 52; tft.color = new Color(0.85f, 0.84f, 1f); tft.alignment = TextAnchor.MiddleCenter; tft.raycastTarget = false;
        tft.text = "“...você finalmente despertou.”";
        var rfc = UIRect(rfim, "Resumo", meio, new Vector2(0f, -60f), new Vector2(1300f, 420f));
        var tfc = rfc.gameObject.AddComponent<Text>();
        tfc.font = fonte; tfc.fontSize = 34; tfc.color = creme; tfc.alignment = TextAnchor.MiddleCenter; tfc.raycastTarget = false;
        hud.painelFim = rfim.gameObject;
        hud.fimTexto = tfc;
        rfim.gameObject.SetActive(false);
        rmapa.gameObject.SetActive(false);

        // tela de narrativa (prólogo, abertura, passagem entre capítulos e epílogo)
        var rn = UIRect(go.transform, "Narrativa", meio, Vector2.zero, Vector2.zero);
        rn.anchorMin = Vector2.zero; rn.anchorMax = Vector2.one; rn.offsetMin = Vector2.zero; rn.offsetMax = Vector2.zero;
        var nfundo = rn.gameObject.AddComponent<Image>();
        nfundo.color = new Color(0.015f, 0.015f, 0.04f, 0.97f);
        nfundo.raycastTarget = false;
        var ngrupo = rn.gameObject.AddComponent<CanvasGroup>();
        var nt = UIRect(rn, "Titulo", meio, new Vector2(0f, 300f), new Vector2(1600f, 90f)).gameObject.AddComponent<Text>();
        nt.font = FonteTitulo(); nt.fontSize = 50; nt.color = new Color(0.91f, 0.82f, 0.56f); nt.alignment = TextAnchor.MiddleCenter; nt.raycastTarget = false;
        var ns = UIRect(rn, "Subtitulo", meio, new Vector2(0f, 230f), new Vector2(1600f, 50f)).gameObject.AddComponent<Text>();
        ns.font = FonteTitulo(); ns.fontSize = 24; ns.color = new Color(0.68f, 0.66f, 0.95f); ns.alignment = TextAnchor.MiddleCenter; ns.raycastTarget = false;
        var nc = UIRect(rn, "Texto", meio, new Vector2(0f, -10f), new Vector2(1300f, 380f)).gameObject.AddComponent<Text>();
        nc.font = fonte; nc.fontSize = 42; nc.color = creme; nc.alignment = TextAnchor.MiddleCenter; nc.raycastTarget = false;
        nc.lineSpacing = 1.25f;
        nc.horizontalOverflow = HorizontalWrapMode.Wrap; nc.verticalOverflow = VerticalWrapMode.Overflow;
        var nd = UIRect(rn, "Dica", new Vector2(0.5f, 0f), new Vector2(0f, 90f), new Vector2(1400f, 44f)).gameObject.AddComponent<Text>();
        nd.font = fonte; nd.fontSize = 24; nd.color = new Color(0.55f, 0.58f, 0.68f); nd.alignment = TextAnchor.MiddleCenter; nd.raycastTarget = false;
        var narr = go.AddComponent<Narrativa>();
        narr.grupo = ngrupo; narr.titulo = nt; narr.subtitulo = ns; narr.corpo = nc; narr.dica = nd;
        rn.gameObject.SetActive(false);
    }
}
