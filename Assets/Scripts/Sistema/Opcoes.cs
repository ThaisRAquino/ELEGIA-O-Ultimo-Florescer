using UnityEngine;

// ELEGIA - opções do jogador: volume da música, volume dos efeitos e tela cheia ou janela.
// Ficam salvas no PlayerPrefs e valem desde a abertura do jogo.
public static class Opcoes
{
    const string KMusica = "elegia_op_musica", KEfeitos = "elegia_op_efeitos", KTela = "elegia_op_telacheia";

    public static float Musica { get; private set; } = 0.8f;
    public static float Efeitos { get; private set; } = 0.9f;
    public static bool TelaCheia { get; private set; } = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Carregar()
    {
        Musica = PlayerPrefs.GetFloat(KMusica, 0.8f);
        Efeitos = PlayerPrefs.GetFloat(KEfeitos, 0.9f);
        TelaCheia = PlayerPrefs.GetInt(KTela, 1) == 1;
        AplicarTela();
    }

    public static void MudarMusica(float v) { Musica = Mathf.Clamp01(Mathf.Round(v * 10f) / 10f); PlayerPrefs.SetFloat(KMusica, Musica); PlayerPrefs.Save(); }
    public static void MudarEfeitos(float v) { Efeitos = Mathf.Clamp01(Mathf.Round(v * 10f) / 10f); PlayerPrefs.SetFloat(KEfeitos, Efeitos); PlayerPrefs.Save(); }

    public static void MudarTela(bool cheia)
    {
        TelaCheia = cheia;
        PlayerPrefs.SetInt(KTela, cheia ? 1 : 0);
        PlayerPrefs.Save();
        AplicarTela();
    }

    static void AplicarTela()
    {
        if (Application.isEditor) return;   // no editor quem manda é a janela da Unity
        if (TelaCheia)
        {
            var r = Screen.currentResolution;
            Screen.SetResolution(r.width, r.height, FullScreenMode.FullScreenWindow);
        }
        else Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
    }
}
