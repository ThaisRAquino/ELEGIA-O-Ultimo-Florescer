using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// ELEGIA - o que fica guardado quando o Nilo descansa em um Santuário de Raízes (decisão 24.4).
[Serializable]
public class DadosSalvos
{
    public float x, y;                 // santuário onde o Nilo descansou
    public int vidaMaxima = 4;
    public int seiva;
    public string cena = "Capitulo1";   // capítulo em que o jogo foi salvo
    public bool lamina, onda, impulso, visao, broto, raizesAbertas, altarAberto, arautoCaiu, erranteCaiu;
    public List<string> memorias = new List<string>();     // pedras de memória já lidas
    public List<string> fragmentos = new List<string>();   // fragmentos de Seiva já coletados
    public List<string> santuarios = new List<string>();   // santuários ativados
    public bool[] areas;                                   // áreas já descobertas no mapa
}

// ELEGIA - troca de cenas e leitura/gravação do progresso.
public static class Jogo
{
    public const string CenaMenu = "Menu";
    public const string CenaCapitulo1 = "Capitulo1";
    public const string CenaCapitulo2 = "Capitulo2";
    public const string CenaCapitulo3 = "Capitulo3";
    const string ChaveSave = "elegia_capitulo1";

    // ligado pelo menu inicial quando o jogador escolhe "Continuar"
    public static bool ContinuarAoCarregar;

    // o que o Nilo leva de um capítulo para o seguinte (energia, Seiva e habilidades)
    public static DadosSalvos Bagagem;

    public static bool TemSave { get { return PlayerPrefs.HasKey(ChaveSave); } }

    public static void Gravar(DadosSalvos d)
    {
        PlayerPrefs.SetString(ChaveSave, JsonUtility.ToJson(d));
        PlayerPrefs.Save();
    }

    public static bool Ler(out DadosSalvos d)
    {
        d = null;
        if (!TemSave) return false;
        try { d = JsonUtility.FromJson<DadosSalvos>(PlayerPrefs.GetString(ChaveSave)); }
        catch { d = null; }
        return d != null;
    }

    public static void Apagar()
    {
        PlayerPrefs.DeleteKey(ChaveSave);
        PlayerPrefs.Save();
    }

    public static void NovoJogo() { ContinuarAoCarregar = false; Bagagem = null; Carregar(CenaCapitulo1); }
    public static void IrParaMenu() { ContinuarAoCarregar = false; Bagagem = null; Carregar(CenaMenu); }

    // volta ao capítulo e ao santuário do último descanso
    public static void Continuar()
    {
        DadosSalvos d;
        string cena = Ler(out d) && !string.IsNullOrEmpty(d.cena) ? d.cena : CenaCapitulo1;
        ContinuarAoCarregar = true;
        Bagagem = null;
        Carregar(cena);
    }

    // fim de um capítulo: guarda o que o Nilo conquistou e abre o seguinte
    public static void ProximoCapitulo(string cena)
    {
        var d = new DadosSalvos();
        if (PlayerHealth.Instance != null)
        {
            d.vidaMaxima = PlayerHealth.Instance.maxHealth;
            var controle = PlayerHealth.Instance.GetComponent<PlayerController>();
            if (controle != null) d.impulso = controle.hasImpulse;
            var eco = PlayerHealth.Instance.GetComponent<EchoVision>();
            if (eco != null) d.visao = eco.hasVision;
        }
        if (PlayerSeiva.Instance != null) d.seiva = PlayerSeiva.Instance.Amount;
        if (PlayerCombat.Instance != null) { d.lamina = PlayerCombat.Instance.hasBlade; d.onda = PlayerCombat.Instance.hasWave; }
        Bagagem = d;
        ContinuarAoCarregar = false;
        Carregar(cena);
    }

    static void Carregar(string cena)
    {
        Transicao.Ir(cena);   // escurece, carrega e clareia aos poucos
    }

    public static void Sair()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // identifica um objeto do mapa pela posição em que ele foi colocado
    public static string Chave(Vector3 p)
    {
        return Mathf.RoundToInt(p.x * 10f) + "_" + Mathf.RoundToInt(p.y * 10f);
    }
}
