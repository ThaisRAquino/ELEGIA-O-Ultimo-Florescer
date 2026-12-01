using UnityEngine;

// ELEGIA - raízes negras que fecham uma passagem. Só a Lâmina de Seiva corta: é a primeira trava do mapa.
public class RootBarrier : MonoBehaviour, IDamageable
{
    public int golpes = 3;
    public string mensagemAoAbrir = "As raízes negras cedem. O caminho a leste está aberto.";
    public string mensagemSemLamina = "Raízes negras. Só uma lâmina cortaria isso.";

    SpriteRenderer sprite;
    float flash, avisoCd;
    Vector3 origem;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        origem = transform.position;
    }

    void Update()
    {
        flash -= Time.deltaTime;
        avisoCd -= Time.deltaTime;
        if (sprite != null) sprite.color = flash > 0f ? new Color(1f, 0.6f, 0.6f) : Color.white;
        transform.position = origem + (flash > 0f ? new Vector3(Mathf.Sin(Time.time * 90f) * 0.05f, 0f, 0f) : Vector3.zero);

        // sem a lâmina, avisa o jogador do que falta
        var jogador = PlayerHealth.Instance;
        if (jogador == null || avisoCd > 0f || HUD.Instance == null) return;
        bool perto = Mathf.Abs(jogador.transform.position.x - origem.x) < 2.2f && Mathf.Abs(jogador.transform.position.y - origem.y) < 3.5f;
        if (perto && PlayerCombat.Instance != null && !PlayerCombat.Instance.hasBlade)
        {
            avisoCd = 6f;
            HUD.Instance.Mensagem(mensagemSemLamina, 3f);
        }
    }

    public void TakeHit(int damage, int fromDir)
    {
        golpes -= damage;
        flash = 0.15f;
        if (golpes > 0) return;
        AudioManager.Tocar("portao");
        Particulas.Explodir(transform.position, new Color(0.8f, 0.5f, 0.9f), 24, 5f, 0.4f);
        CameraFollow.Tremer(0.2f, 0.25f);
        if (HUD.Instance != null) HUD.Instance.Mensagem(mensagemAoAbrir, 4f);
        gameObject.SetActive(false);
    }
}
