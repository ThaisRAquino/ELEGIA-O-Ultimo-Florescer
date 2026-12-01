using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// ELEGIA - salvamento do capítulo. Grava quando o Nilo descansa em um santuário
// e, se o jogador escolheu "Continuar" no menu, devolve o mundo ao estado gravado.
// Roda depois dos outros scripts, para encontrar tudo já pronto.
[DefaultExecutionOrder(500)]
public class Salvamento : MonoBehaviour
{
    public static Salvamento Instance { get; private set; }

    readonly List<string> fragmentosIniciais = new List<string>();

    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }

    void Start()
    {
        foreach (var f in SeivaFragment.Todos)
            if (f != null) fragmentosIniciais.Add(f.Chave);

        bool continuar = Jogo.ContinuarAoCarregar;
        Jogo.ContinuarAoCarregar = false;
        string cena = SceneManager.GetActiveScene().name;
        DadosSalvos d;
        if (continuar && Jogo.Ler(out d) && (string.IsNullOrEmpty(d.cena) || d.cena == cena)) Aplicar(d);
        else if (Jogo.Bagagem != null)
        {
            // chegou de outro capítulo: recebe o que conquistou e já grava o começo deste
            AplicarJogador(Jogo.Bagagem, PlayerHealth.Instance != null ? PlayerHealth.Instance.transform.position : Vector3.zero);
            Jogo.Bagagem = null;
            SalvarAgora();
        }
    }

    static void AplicarJogador(DadosSalvos d, Vector3 ponto)
    {
        var vida = PlayerHealth.Instance;
        if (vida == null) return;
        vida.Restaurar(d.vidaMaxima, ponto);
        if (PlayerSeiva.Instance != null && d.seiva > 0) PlayerSeiva.Instance.Add(d.seiva);
        // habilidades: soma o que o jogador conquistou com o que o capítulo já garante
        if (PlayerCombat.Instance != null)
        {
            PlayerCombat.Instance.hasBlade |= d.lamina;
            PlayerCombat.Instance.hasWave |= d.onda;
        }
        var controle = vida.GetComponent<PlayerController>();
        if (controle != null) controle.hasImpulse |= d.impulso;
        var eco = vida.GetComponent<EchoVision>();
        if (eco != null) eco.hasVision |= d.visao;
    }

    // todos os componentes de um tipo na cena, inclusive em objetos desligados
    static List<T> Todos<T>() where T : Component
    {
        var lista = new List<T>();
        foreach (var raiz in SceneManager.GetActiveScene().GetRootGameObjects())
            lista.AddRange(raiz.GetComponentsInChildren<T>(true));
        return lista;
    }

    public static void Salvar()
    {
        if (Instance != null) Instance.SalvarAgora();
    }

    void SalvarAgora()
    {
        var vida = PlayerHealth.Instance;
        if (vida == null) return;
        var d = new DadosSalvos();
        d.x = vida.RespawnPoint.x;
        d.y = vida.RespawnPoint.y;
        d.vidaMaxima = vida.maxHealth;
        d.cena = SceneManager.GetActiveScene().name;
        var controle = vida.GetComponent<PlayerController>();
        if (controle != null) d.impulso = controle.hasImpulse;
        var eco = vida.GetComponent<EchoVision>();
        if (eco != null) d.visao = eco.hasVision;
        if (PlayerSeiva.Instance != null) d.seiva = PlayerSeiva.Instance.Amount;
        if (PlayerCombat.Instance != null)
        {
            d.lamina = PlayerCombat.Instance.hasBlade;
            d.onda = PlayerCombat.Instance.hasWave;
        }
        var cap = Capitulo.Instance;
        if (cap != null)
        {
            d.broto = cap.BrotoAchado;
            d.areas = (bool[])cap.Descobertas.Clone();
        }
        foreach (var b in Todos<RootBarrier>()) if (!b.gameObject.activeSelf) d.raizesAbertas = true;
        foreach (var a in Todos<SeivaAltar>()) if (a.Aberto) d.altarAberto = true;
        var arautos = Todos<Arauto>();
        d.arautoCaiu = arautos.Count == 0 || arautos[0].Caiu;
        var errantes = Todos<EcoErrante>();
        d.erranteCaiu = errantes.Count == 0 || errantes[0].Caiu;
        foreach (var m in Todos<MemoryStone>()) if (m.Achada) d.memorias.Add(m.Chave);
        foreach (var s in Todos<Sanctuary>()) if (s.Ativo) d.santuarios.Add(s.Chave);

        var restantes = new HashSet<string>();
        foreach (var f in SeivaFragment.Todos) if (f != null) restantes.Add(f.Chave);
        foreach (var chave in fragmentosIniciais) if (!restantes.Contains(chave)) d.fragmentos.Add(chave);

        Jogo.Gravar(d);
    }

    void Aplicar(DadosSalvos d)
    {
        var vida = PlayerHealth.Instance;
        if (vida == null) return;
        var ponto = new Vector3(d.x, d.y, 0f);
        AplicarJogador(d, ponto);
        var cam = Camera.main;
        if (cam != null) cam.transform.position = new Vector3(d.x, d.y + 2f, cam.transform.position.z);

        var cap = Capitulo.Instance;
        if (cap != null)
        {
            cap.BrotoAchado = d.broto;
            cap.Restaurar(d.areas);
        }
        if (d.lamina) foreach (var b in Todos<BladePickup>()) Destroy(b.gameObject);
        if (d.impulso) foreach (var b in Todos<ImpulsePickup>()) Destroy(b.gameObject);
        if (d.broto) foreach (var b in Todos<VitalBud>()) Destroy(b.gameObject);
        if (d.raizesAbertas) foreach (var b in Todos<RootBarrier>()) b.gameObject.SetActive(false);
        if (d.altarAberto) foreach (var a in Todos<SeivaAltar>()) a.Restaurar();
        if (d.arautoCaiu) foreach (var a in Todos<Arauto>()) a.RestaurarDerrotado();
        if (d.erranteCaiu) foreach (var e in Todos<EcoErrante>()) e.RestaurarDerrotado();
        if (d.visao) foreach (var v in Todos<Veyra>()) v.MarcarFalou();
        foreach (var m in Todos<MemoryStone>()) if (d.memorias.Contains(m.Chave)) m.Restaurar();
        foreach (var s in Todos<Sanctuary>()) if (d.santuarios.Contains(s.Chave)) s.Restaurar();
        foreach (var f in new List<SeivaFragment>(SeivaFragment.Todos))
            if (f != null && d.fragmentos.Contains(f.Chave)) Destroy(f.gameObject);

        if (HUD.Instance != null) HUD.Instance.Mensagem("Nilo desperta no último Santuário de Raízes.", 3.5f);
    }
}
