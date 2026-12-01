using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// ELEGIA - som do jogo: efeitos e trilha em camadas (decisão 24.11).
// Qualquer script toca um efeito com AudioManager.Tocar("nome").
//   Trilha do bosque: toca sempre.
//   Camada do florescer: entra quando o Arauto cai e o bosque revive.
//   Trilha do chefe: substitui a do bosque durante a luta.
// A tecla N liga e desliga o som.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [System.Serializable]
    public class Som
    {
        public string nome;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    public Som[] sons;
    public AudioClip musicaBosque, musicaFlorescer, musicaChefe;
    [Range(0f, 1f)] public float volumeDaMusica = 0.9f;
    [Range(0f, 1f)] public float volumeEfeitos = 0.9f;

    AudioSource efeitos, fonteBosque, fonteCamada, fonteChefe;
    readonly Dictionary<string, Som> mapa = new Dictionary<string, Som>();
    float alvoBosque = 1f, alvoCamada, alvoChefe;
    bool floresceu, mudo;

    void Awake()
    {
        Instance = this;
        efeitos = gameObject.AddComponent<AudioSource>();
        efeitos.playOnAwake = false;
        fonteBosque = NovaMusica(musicaBosque);
        fonteCamada = NovaMusica(musicaFlorescer);
        fonteChefe = NovaMusica(musicaChefe);
        if (sons != null)
            foreach (var s in sons)
                if (s != null && s.clip != null && !string.IsNullOrEmpty(s.nome)) mapa[s.nome] = s;
    }

    AudioSource NovaMusica(AudioClip clip)
    {
        var f = gameObject.AddComponent<AudioSource>();
        f.clip = clip;
        f.loop = true;
        f.playOnAwake = false;
        f.volume = 0f;
        return f;
    }

    void Start()
    {
        // as duas faixas do bosque começam juntas para ficarem sincronizadas
        if (fonteBosque.clip != null) fonteBosque.Play();
        if (fonteCamada.clip != null) fonteCamada.Play();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        float passo = Time.unscaledDeltaTime * 0.7f;
        fonteBosque.volume = Mathf.MoveTowards(fonteBosque.volume, alvoBosque * volumeDaMusica * Opcoes.Musica, passo);
        fonteCamada.volume = Mathf.MoveTowards(fonteCamada.volume, alvoCamada * volumeDaMusica * Opcoes.Musica, passo);
        fonteChefe.volume = Mathf.MoveTowards(fonteChefe.volume, alvoChefe * volumeDaMusica * Opcoes.Musica, passo);
        if (alvoChefe > 0f && !fonteChefe.isPlaying && fonteChefe.clip != null) fonteChefe.Play();
        if (alvoChefe <= 0f && fonteChefe.isPlaying && fonteChefe.volume <= 0.001f) fonteChefe.Stop();

        var kb = Keyboard.current;
        if (kb != null && kb.nKey.wasPressedThisFrame)
        {
            mudo = !mudo;
            AudioListener.volume = mudo ? 0f : 1f;
            if (HUD.Instance != null) HUD.Instance.Mensagem(mudo ? "Som desligado." : "Som ligado.", 1.5f);
        }
    }

    public static void Tocar(string nome)
    {
        if (Instance != null) Instance.TocarInterno(nome);
    }

    void TocarInterno(string nome)
    {
        Som s;
        if (!mapa.TryGetValue(nome, out s)) return;
        efeitos.pitch = Random.Range(0.96f, 1.04f);   // pequena variação para não soar repetitivo
        efeitos.PlayOneShot(s.clip, s.volume * volumeEfeitos * Opcoes.Efeitos);
    }

    public static void MusicaChefe(bool ligada)
    {
        if (Instance == null) return;
        Instance.alvoChefe = ligada ? 1f : 0f;
        Instance.alvoBosque = ligada ? 0f : 1f;
        Instance.alvoCamada = ligada ? 0f : (Instance.floresceu ? 1f : 0f);
    }

    public static void Florescer()
    {
        if (Instance == null) return;
        Instance.floresceu = true;
        Instance.alvoCamada = 1f;
    }
}
