using UnityEngine;

// ELEGIA - Sentinela de Cristal: inimigo das Cavernas do Silêncio.
// Flutua no lugar, avisa (olho acende e alerta aparece) e dispara um estilhaço na direção do Nilo.
// Um golpe durante o aviso cancela o disparo (ataques sinalizados, decisão 24.2).
public class CrystalSentinel : MonoBehaviour, IDamageable
{
    public float alcance = 9f;
    public float espera = 1.7f;          // tempo entre os disparos
    public float carga = 0.7f;           // aviso antes de disparar
    public float velocidadeDoTiro = 9f;
    public int vida = 2;
    public int seivaDrop = 1;

    public Animator anim;
    public SpriteRenderer sprite;
    public GameObject alerta;
    public Sprite estilhaco;

    bool carregando;
    float timer, flash, velRecuo;
    Vector3 origem;

    void Start()
    {
        origem = transform.position;
        timer = espera;
        if (alerta != null) alerta.SetActive(false);
    }

    void Update()
    {
        // recua um pouco quando é golpeada
        origem.x += velRecuo * Time.deltaTime;
        velRecuo = Mathf.MoveTowards(velRecuo, 0f, 12f * Time.deltaTime);
        transform.position = origem + new Vector3(0f, Mathf.Sin(Time.time * 2f + origem.x) * 0.15f, 0f);
        flash -= Time.deltaTime;
        if (sprite != null) sprite.color = flash > 0f ? new Color(1f, 0.55f, 0.55f) : Color.white;

        var jogador = PlayerHealth.Instance;
        if (jogador == null || jogador.IsDead) { if (carregando) Cancelar(); return; }
        Vector2 d = jogador.transform.position - transform.position;

        bool noAlcance = d.magnitude < alcance && Mathf.Abs(d.y) < 5f;
        timer -= Time.deltaTime;
        if (!carregando)
        {
            // fora do alcance a contagem não avança: ao chegar, o Nilo tem um instante antes do primeiro aviso
            if (!noAlcance) timer = Mathf.Max(timer, 0.8f);
            if (timer <= 0f && noAlcance)
            {
                carregando = true;
                timer = carga;
                if (anim != null) anim.Play("Charge");
                if (alerta != null) alerta.SetActive(true);
                AudioManager.Tocar("alerta");
            }
        }
        else if (timer <= 0f)
        {
            Atirar(jogador.transform.position + new Vector3(0f, 0.6f, 0f));
            Cancelar();
        }
    }

    void Cancelar()
    {
        carregando = false;
        timer = espera;
        if (anim != null) anim.Play("Idle");
        if (alerta != null) alerta.SetActive(false);
    }

    void Atirar(Vector3 alvo)
    {
        Vector2 dir = ((Vector2)(alvo - transform.position)).normalized;
        var go = new GameObject("Estilhaco");
        go.transform.position = transform.position;
        go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = estilhaco;
        sr.sortingOrder = 9;
        go.AddComponent<CrystalShard>().velocidade = dir * velocidadeDoTiro;
        AudioManager.Tocar("estilhaco");
    }

    public void TakeHit(int damage, int fromDir)
    {
        vida -= damage;
        flash = 0.15f;
        velRecuo = (fromDir == 0 ? 1 : fromDir) * 3f;
        if (carregando) Cancelar();
        timer = espera;   // perde o disparo e precisa recomeçar a contagem
        if (vida > 0) return;
        AudioManager.Tocar("cristal");
        Particulas.Explodir(transform.position, new Color(0.6f, 0.95f, 1f), 16, 5f, 0.35f);
        CameraFollow.Tremer(0.12f, 0.15f);
        if (PlayerSeiva.Instance != null) PlayerSeiva.Instance.Add(seivaDrop);
        Destroy(gameObject);
    }
}
