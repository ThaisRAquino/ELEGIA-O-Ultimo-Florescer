using UnityEngine;

// ELEGIA - Passo 18: fundos pintados em 4 camadas (estilo Ori / Hollow Knight) e céu com brilho.
// Desenhados em Ferramentas/gerar_passo16_cenarios.py e preparados em gerar_passo18_fundos.py.
// A camada 1 é a mais distante (clara e desfocada); a 4 é a mais próxima (escura).
public static partial class ElegiaSetup
{
    const string Fundos = "Assets/Sprites/Fundos";

    // cor da base de cada camada (abaixo da linha do chão), para o desenho nunca terminar num corte
    static Color CorDaBase(string nome, int i)
    {
        switch (nome + i)
        {
            case "bosque1": return new Color(0.342f, 0.449f, 0.715f);
            case "bosque2": return new Color(0.232f, 0.343f, 0.575f);
            case "bosque3": return new Color(0.125f, 0.198f, 0.31f);
            case "bosque4": return new Color(0.049f, 0.072f, 0.14f);
            case "cavernas1": return new Color(0.213f, 0.43f, 0.553f);
            case "cavernas2": return new Color(0.138f, 0.326f, 0.438f);
            case "cavernas3": return new Color(0.057f, 0.137f, 0.217f);
            case "ruinas1": return new Color(0.799f, 0.533f, 0.51f);
            case "ruinas2": return new Color(0.582f, 0.339f, 0.413f);
            case "ruinas3": return new Color(0.299f, 0.15f, 0.25f);
            case "ruinas4": return new Color(0.131f, 0.064f, 0.111f);
        }
        return Color.clear;
    }

    static void FundoPintado(string nome, Transform cam, float chaoY)
    {
        var fundo = new GameObject("Fundo Pintado").transform;

        // céu preso à câmera
        var ceu = Importar(Fundos + "/ceu_" + nome + ".png", 16f, new Vector2(0.5f, 0.5f), Vector4.zero);
        if (ceu != null)
        {
            var go = new GameObject("Ceu");
            go.transform.SetParent(cam, false);
            go.transform.localPosition = new Vector3(0f, 0f, 20f);
            go.transform.localScale = new Vector3(1.6f, 1.1f, 1f);   // 32 unidades: cobre a tela toda
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ceu;
            sr.sortingOrder = -100;
        }

        var baseSprite = Importar(Fundos + "/base.png", 8f, new Vector2(0.5f, 1f), Vector4.zero);
        // a linha do chão fica a 86% da altura do desenho: o pivô fica nela
        var pivo = new Vector2(0.5f, (768f - 660f) / 768f);
        float[] ppu = { 70f, 62f, 54f, 46f };
        // quanto cada camada acompanha a câmera (1 = presa à câmera, 0 = parada no mundo)
        float[] fator = { 0.9f, 0.72f, 0.5f, 0.28f };
        // na vertical, só as camadas distantes acompanham um pouco; as próximas ficam paradas ao pular
        float[] fatorY = { 0.35f, 0.15f, 0f, 0f };
        if (nome == "bosque")   // Mapa 1: as árvores ficam mais presas ao cenário, sem parecer seguir o Nilo
        {
            fator = new float[] { 0.6f, 0.45f, 0.3f, 0.15f };
            fatorY = new float[] { 0.15f, 0f, 0f, 0f };
        }
        int[] ordem = { -95, -85, -75, -68 };
        for (int i = 1; i <= 4; i++)
        {
            var s = Importar(Fundos + "/" + nome + "_camada" + i + ".png", ppu[i - 1], pivo, Vector4.zero);
            if (s == null) continue;
            var go = new GameObject("Camada " + i);
            go.transform.SetParent(fundo);
            go.transform.position = new Vector3(10f, chaoY, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.sortingOrder = ordem[i - 1];
            sr.drawMode = SpriteDrawMode.Tiled;
            float largura = s.bounds.size.x;
            sr.size = new Vector2(largura * 14f, s.bounds.size.y);
            var par = go.AddComponent<Parallax>();
            par.cam = cam;
            par.fator = fator[i - 1];
            par.fatorY = fatorY[i - 1];

            // continuação da base: um bloco da mesma cor descendo bem abaixo do desenho
            var cor = CorDaBase(nome, i);
            if (baseSprite != null && cor.a > 0f)
            {
                var b = new GameObject("Base");
                b.transform.SetParent(go.transform, false);
                b.transform.localPosition = new Vector3(0f, -(768f - 660f) / ppu[i - 1] + 0.02f, 0f);   // logo abaixo do fim do desenho
                var bsr = b.AddComponent<SpriteRenderer>();
                bsr.sprite = baseSprite;
                b.transform.localScale = new Vector3(sr.size.x, 60f, 1f);   // o desenho tem 1 unidade: esticado, não repetido
                bsr.color = cor;
                bsr.sortingOrder = ordem[i - 1];
            }
        }
    }
}
