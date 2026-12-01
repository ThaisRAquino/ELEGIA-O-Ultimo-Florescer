using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// ELEGIA - efeitos de tela (pós-processamento) por capítulo, no espírito de Ori e Hollow Knight:
//   brilho que se espalha nas luzes (bloom), bordas escurecidas (vinheta) e cores próprias de cada lugar.
public static partial class ElegiaSetup
{
    const string PerfisPath = "Assets/Settings/Perfis";

    public struct Clima
    {
        public string nome;
        public float brilho, limiar, espalhar;
        public Color corDoBrilho;
        public float vinheta;
        public Color corDaVinheta;
        public float exposicao, contraste, saturacao;
        public Color filtro;
        public Color sombras, luzes;   // tons das partes escuras e das claras
    }

    public static readonly Clima Bosque = new Clima {
        nome = "Bosque", brilho = 1.5f, limiar = 0.72f, espalhar = 0.72f, corDoBrilho = new Color(0.78f, 0.8f, 1f),
        vinheta = 0.34f, corDaVinheta = new Color(0.02f, 0.02f, 0.08f),
        exposicao = 0.15f, contraste = 9f, saturacao = 6f, filtro = new Color(0.94f, 0.96f, 1f),
        sombras = new Color(0.44f, 0.46f, 0.58f), luzes = new Color(0.5f, 0.56f, 0.52f) };
    public static readonly Clima Cavernas = new Clima {
        nome = "Cavernas", brilho = 1.7f, limiar = 0.7f, espalhar = 0.75f, corDoBrilho = new Color(0.7f, 0.95f, 1f),
        vinheta = 0.4f, corDaVinheta = new Color(0f, 0.02f, 0.05f),
        exposicao = 0.12f, contraste = 10f, saturacao = 5f, filtro = new Color(0.9f, 0.98f, 1f),
        sombras = new Color(0.42f, 0.5f, 0.56f), luzes = new Color(0.5f, 0.56f, 0.57f) };
    public static readonly Clima Ruinas = new Clima {
        nome = "Ruinas", brilho = 1.1f, limiar = 0.85f, espalhar = 0.7f, corDoBrilho = new Color(1f, 0.82f, 0.62f),
        vinheta = 0.28f, corDaVinheta = new Color(0.06f, 0.02f, 0.06f),
        exposicao = 0.12f, contraste = 7f, saturacao = 0f, filtro = new Color(1f, 0.98f, 0.96f),
        sombras = new Color(0.47f, 0.44f, 0.54f), luzes = new Color(0.55f, 0.52f, 0.48f) };

    static VolumeProfile PerfilDoClima(Clima c)
    {
        System.IO.Directory.CreateDirectory(PerfisPath);
        string path = PerfisPath + "/Clima_" + c.nome + ".asset";
        if (System.IO.File.Exists(path)) AssetDatabase.DeleteAsset(path);

        var perfil = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(perfil, path);

        var bloom = perfil.Add<Bloom>(true);
        bloom.intensity.Override(c.brilho);
        bloom.threshold.Override(c.limiar);
        bloom.scatter.Override(c.espalhar);
        bloom.tint.Override(c.corDoBrilho);
        bloom.highQualityFiltering.Override(true);

        var vin = perfil.Add<Vignette>(true);
        vin.intensity.Override(c.vinheta);
        vin.smoothness.Override(0.45f);
        vin.color.Override(c.corDaVinheta);

        var cor = perfil.Add<ColorAdjustments>(true);
        cor.postExposure.Override(c.exposicao);
        cor.contrast.Override(c.contraste);
        cor.saturation.Override(c.saturacao);
        cor.colorFilter.Override(c.filtro);

        var tons = perfil.Add<SplitToning>(true);
        tons.shadows.Override(c.sombras);
        tons.highlights.Override(c.luzes);
        tons.balance.Override(0f);

        foreach (var comp in perfil.components)
        {
            comp.name = comp.GetType().Name;
            AssetDatabase.AddObjectToAsset(comp, perfil);
        }
        EditorUtility.SetDirty(perfil);
        AssetDatabase.SaveAssets();
        return perfil;
    }

    // liga os efeitos na câmera da cena e cria o volume global com o clima do capítulo
    static void PosProcessamento(Camera cam, Clima c)
    {
        if (cam == null) return;
        var dados = cam.GetComponent<UniversalAdditionalCameraData>();
        if (dados == null) dados = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
        dados.renderPostProcessing = true;
        cam.allowHDR = true;

        var go = new GameObject("Efeitos de Tela");
        var vol = go.AddComponent<Volume>();
        vol.isGlobal = true;
        vol.priority = 1f;
        vol.sharedProfile = PerfilDoClima(c);
    }
}
