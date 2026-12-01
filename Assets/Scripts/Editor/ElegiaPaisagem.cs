using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// ELEGIA - paisagem: detalhes no chão, camada da frente, névoa, raios de luz, partículas de ambiente
// e o brilho do Nilo. Usado na montagem dos três capítulos.
public static partial class ElegiaSetup
{
    const string Pai = "Assets/Sprites/Paisagem";

    // um trecho de chão onde podem nascer detalhes: de x0 a x1, na altura y
    public struct Trecho
    {
        public float x0, x1, y;
        public Trecho(float x0, float x1, float y) { this.x0 = x0; this.x1 = x1; this.y = y; }
    }

    static Sprite Deco(string nome) { return Importar(Pai + "/" + nome + ".png", 64f, new Vector2(0.5f, 0f), Vector4.zero); }

    // espalha detalhes pelo chão; alguns ganham uma luz pequena (cogumelos, cristais)
    static void Decorar(string nomeGrupo, Sprite[] sprites, Trecho[] trechos, float espaco, int semente,
                        Color corDaLuz, float chanceDeLuz, Sprite[] comLuz)
    {
        var pai = new GameObject(nomeGrupo).transform;
        var r = new System.Random(semente);
        int luzes = 0;
        foreach (var t in trechos)
        {
            float x = t.x0 + 0.4f + (float)r.NextDouble() * espaco;
            while (x < t.x1 - 0.4f)
            {
                var s = sprites[r.Next(sprites.Length)];
                bool noFosso = false;
                foreach (var f in fossos) if (x > f.x && x < f.y && Mathf.Abs(t.y - f.z) < 0.1f) noFosso = true;
                if (s != null && !noFosso)
                {
                    var go = new GameObject("Detalhe");
                    go.transform.SetParent(pai);
                    go.transform.position = new Vector3(x, t.y - 0.06f, 0f);
                    float escala = 0.8f + (float)r.NextDouble() * 0.5f;
                    go.transform.localScale = new Vector3(r.Next(2) == 0 ? escala : -escala, escala, 1f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = s;
                    sr.sortingOrder = 2;
                    bool brilha = comLuz != null && System.Array.IndexOf(comLuz, s) >= 0;
                    if (brilha && luzes < 30 && r.NextDouble() < chanceDeLuz)
                    {
                        LuzPontual("Luz", new Vector3(x, t.y + 0.4f, 0f), corDaLuz, 0.6f, 1.8f, go.transform);
                        luzes++;
                    }
                }
                x += espaco * (0.5f + (float)r.NextDouble());
            }
        }
        fossos.Clear();
    }

    // silhuetas escuras na frente de tudo, que passam mais rápido que o cenário (dão profundidade)
    // base: cor que continua abaixo do desenho, para o buraco não aparecer vazado (só onde não há caverna embaixo)
    static void CamadaDaFrente(string arquivo, float y, Transform cam, Color? base_ = null)
    {
        var s = Importar(Pai + "/" + arquivo + ".png", 64f, new Vector2(0.5f, 0f), Vector4.zero);
        if (s == null) return;
        var go = new GameObject("Plantas da Frente");
        go.transform.position = new Vector3(140f, y, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(s.bounds.size.x * 20f, s.bounds.size.y);
        sr.sortingOrder = 60;
        var par = go.AddComponent<Parallax>();
        par.cam = cam;
        par.fator = -0.35f;   // na vertical fica parada, como o resto do cenário
        var baseSprite = Importar(Fundos + "/base.png", 8f, new Vector2(0.5f, 1f), Vector4.zero);
        if (base_.HasValue && baseSprite != null)
        {
            var b = new GameObject("Base");
            b.transform.SetParent(go.transform, false);
            b.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            b.transform.localScale = new Vector3(sr.size.x, 40f, 1f);
            var bsr = b.AddComponent<SpriteRenderer>();
            bsr.sprite = baseSprite;
            bsr.color = base_.Value;
            bsr.sortingOrder = 60;
        }
    }

    // névoa baixa entre o fundo e o terreno
    static void Nevoa(float y, Color cor, float fator, int ordem, Transform cam)
    {
        var s = Importar(Pai + "/nevoa.png", 32f, new Vector2(0.5f, 0f), Vector4.zero);
        if (s == null) return;
        var go = new GameObject("Nevoa");
        go.transform.position = new Vector3(90f, y, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(s.bounds.size.x * 18f, s.bounds.size.y);
        sr.color = cor;
        sr.sortingOrder = ordem;
        var par = go.AddComponent<Parallax>();
        par.cam = cam;
        par.fator = fator;
    }

    // raios de luz diagonais que respiram devagar
    static void RaiosDeLuz(float[] xs, float y, Color cor)
    {
        var s = Importar(Pai + "/raio_luz.png", 40f, new Vector2(0.5f, 0.5f), Vector4.zero);
        if (s == null) return;
        var pai = new GameObject("Raios de Luz").transform;
        foreach (float x in xs)
        {
            var go = new GameObject("Raio");
            go.transform.SetParent(pai);
            go.transform.position = new Vector3(x, y, 0f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, 18f);
            go.transform.localScale = new Vector3(1.4f, 1.2f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.color = new Color(cor.r, cor.g, cor.b, 0.12f);
            sr.sortingOrder = -40;
            var p = go.AddComponent<Pulsar>();
            p.alfaMin = 0.06f;
            p.alfaMax = 0.2f;
        }
    }

    // partículas de ambiente presas à câmera (esporos, brasas...)
    static void Ambiente(Transform cam, Color c1, Color c2, float subida, float vento)
    {
        var brilho = Importar(Cen + "/brilho.png", 64f, new Vector2(0.5f, 0.5f), Vector4.zero);
        var mat = EnsureParticleMaterial();
        if (brilho == null || mat == null) return;
        var go = new GameObject("Particulas de Ambiente");
        go.transform.SetParent(cam, false);
        go.transform.localPosition = new Vector3(0f, 0f, 10f);
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 9f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.22f);
        main.startColor = new ParticleSystem.MinMaxGradient(c1, c2);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 160;
        var em = ps.emission;
        em.rateOverTime = 14f;
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(30f, 16f, 0.1f);
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.x = new ParticleSystem.MinMaxCurve(vento - 0.2f, vento + 0.2f);
        vel.y = new ParticleSystem.MinMaxCurve(subida - 0.15f, subida + 0.15f);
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

    // um brilho suave em volta do Nilo, para ele se destacar no escuro
    static void LuzDoNilo(GameObject nilo)
    {
        var go = new GameObject("Brilho do Nilo");
        go.transform.SetParent(nilo.transform, false);
        go.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        var l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.color = new Color(0.62f, 1f, 0.76f);
        l.intensity = 0.45f;
        l.pointLightInnerRadius = 0.2f;
        l.pointLightOuterRadius = 3f;
    }
}
