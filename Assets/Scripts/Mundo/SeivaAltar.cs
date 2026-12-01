using UnityEngine;
using UnityEngine.Rendering.Universal;

// ELEGIA - altar de Seiva: recebe Seiva pela Absorção (tecla E) e desfaz um selo.
// Precisa de um Collider2D com "Is Trigger".
public class SeivaAltar : MonoBehaviour
{
    public int custo = 5;
    public GameObject selo;          // portão que some quando o altar desperta
    public Light2D luz;
    public GameObject dica;          // tecla E
    public Sprite spriteFragmento;   // gota de Seiva que o altar oferece quando falta Seiva
    float ofertaCd;
    public bool Aberto { get; private set; }

    PlayerSeiva dentro;

    // usado ao continuar um jogo salvo
    public void Restaurar()
    {
        Aberto = true;
        if (selo != null) selo.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var s = other.GetComponentInParent<PlayerSeiva>();
        if (s == null) return;
        dentro = s;
        if (!Aberto && HUD.Instance != null)
            HUD.Instance.Mensagem("Altar de Seiva. Ele pede " + custo + " de Seiva ({Absorver}). Você tem " + s.Amount + ".", 4f);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerSeiva>() != null) dentro = null;
    }

    void Update()
    {
        if (dica != null) dica.SetActive(dentro != null && !Aberto);
        if (luz != null)
        {
            float alvo = Aberto ? 1.3f : (dentro != null ? 0.7f + 0.15f * Mathf.Sin(Time.time * 4f) : 0.3f);
            luz.intensity = Mathf.MoveTowards(luz.intensity, alvo, Time.deltaTime * 2f);
        }
        if (dentro == null || Aberto || !Controles.Apertou(Controles.Acao.Absorver)) return;

        if (dentro.Spend(custo))
        {
            Aberto = true;
            if (selo != null) selo.SetActive(false);
            if (luz != null) luz.intensity = 2.4f;
            AudioManager.Tocar("portao");
            AudioManager.Tocar("santuario");
            if (HUD.Instance != null) HUD.Instance.Mensagem("A Seiva corre pelo altar. O selo se desfaz.", 4f);
        }
        else Oferecer(custo - dentro.Amount);
    }

    // sem Seiva bastante, o altar nunca prende o Nilo: as raízes dele devolvem as gotas que faltam
    void Oferecer(int falta)
    {
        if (ofertaCd > Time.time) return;
        ofertaCd = Time.time + 2f;
        if (HUD.Instance != null)
            HUD.Instance.Mensagem("Faltam " + falta + " de Seiva. As raízes do altar sentem Nilo e devolvem a Seiva que guardavam.", 4f);
        if (spriteFragmento == null) { dentro.Add(falta); return; }
        AudioManager.Tocar("absorver");
        for (int i = 0; i < falta; i++)
        {
            float ang = Mathf.PI * (0.15f + 0.7f * (falta == 1 ? 0.5f : i / (float)(falta - 1)));
            var go = new GameObject("Seiva do Altar");
            go.transform.position = transform.position + new Vector3(Mathf.Cos(ang) * 1.6f, 1.2f + Mathf.Sin(ang) * 1.4f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spriteFragmento;
            sr.sortingOrder = 6;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.3f;
            var l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.intensity = 0.6f;
            l.pointLightOuterRadius = 1.6f;
            var f = go.AddComponent<SeivaFragment>();
            f.extra = true;
            if (dentro != null) f.PuxarPara(dentro.transform, 0.5f + 0.12f * i);
        }
    }
}
