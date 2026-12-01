using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// ELEGIA - exportação do jogo para Windows e prints das telas (entregáveis do projeto).
public static partial class ElegiaSetup
{
    [MenuItem("ELEGIA/Exportar o jogo para Windows (.exe)", false, 200)]
    public static void ExportarWindows()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("ELEGIA", "Pare o jogo (botão Play) antes de exportar.", "OK");
            return;
        }
        AtualizarCenasDoJogo();
        var cenas = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (cenas.Length == 0 || !cenas[0].EndsWith("Menu.unity"))
        {
            EditorUtility.DisplayDialog("ELEGIA", "Monte o menu inicial e os capítulos antes de exportar.", "OK");
            return;
        }

        // o nome da empresa decide onde o save fica guardado: mantém o original para não "sumir" com o progresso
        PlayerSettings.companyName = "DefaultCompany";
        PlayerSettings.productName = "ELEGIA";
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = false;
        // ícone do jogo: o Nilo parado
        var icone = AssetDatabase.LoadAssetAtPath<Texture2D>(NiloSprites + "/nilo_idle_0.png");
        if (icone != null) PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icone }, IconKind.Application);

        string raiz = Directory.GetParent(Application.dataPath).FullName;
        string pasta = Path.Combine(raiz, "Build", "ELEGIA");
        Directory.CreateDirectory(pasta);
        var opcoes = new BuildPlayerOptions
        {
            scenes = cenas,
            locationPathName = Path.Combine(pasta, "ELEGIA.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        var rel = BuildPipeline.BuildPlayer(opcoes);
        var r = rel.summary;
        string texto = r.result == BuildResult.Succeeded
            ? "Jogo exportado em:\n" + pasta + "\n\nTamanho: " + (r.totalSize / (1024f * 1024f)).ToString("0.0") + " MB\nTempo: " + r.totalTime.TotalSeconds.ToString("0") + " s"
            : "A exportação falhou (" + r.result + "). Erros: " + r.totalErrors + ". Veja o Console.";
        File.WriteAllText(Path.Combine(raiz, "Build", "resultado.txt"), r.result + "\n" + texto);
        EditorUtility.DisplayDialog("ELEGIA", texto, "OK");
    }

    // reaplica o tamanho e o pivô dos desenhos do Nilo (depois de gerar os desenhos de novo)
    [MenuItem("ELEGIA/Atualizar os desenhos do Nilo", false, 202)]
    public static void AtualizarDesenhosDoNilo()
    {
        int n = 0;
        foreach (var arquivo in Directory.GetFiles(NiloSprites, "nilo_*.png"))
        {
            ConfigurarSpriteDoNilo(arquivo.Replace('\\', '/'));
            n++;
        }
        Importar(Efe + "/corte.png", 80f, new Vector2(0.34f, 0.5f), Vector4.zero);   // arco do golpe, agora com margem
        AssetDatabase.Refresh();
        Debug.Log("Desenhos do Nilo atualizados: " + n);
    }

    // com o jogo rodando: salva a imagem da tela em ELEGIA/Prints, em tamanho grande
    [MenuItem("ELEGIA/Tirar print da tela (com o jogo rodando)", false, 201)]
    public static void TirarPrint()
    {
        string pasta = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Prints");
        Directory.CreateDirectory(pasta);
        string arquivo = Path.Combine(pasta, "elegia_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
        ScreenCapture.CaptureScreenshot(arquivo, 1);   // com a tela do jogo em Full HD, sai em 1920x1080
        Debug.Log("Print salvo em " + arquivo);
    }
}
