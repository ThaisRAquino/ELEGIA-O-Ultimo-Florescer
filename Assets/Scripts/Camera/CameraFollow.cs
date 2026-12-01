using UnityEngine;

// ELEGIA - câmera que acompanha o Nilo com suavidade.
// Coloque este script na Main Camera e arraste o objeto "Nilo" para o campo Target.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothness = 5f;
    public float lookAhead = 1.5f;                 // quanto a câmera se adianta na direção do Nilo
    public Vector2 offset = new Vector2(0f, 2f);

    [Header("Limites do mapa (opcional)")]
    // bordas do mapa no mundo: a câmera nunca mostra nada além delas, então o mapa parece contínuo
    public bool useLimits = false;
    public Vector2 minPosition;
    public Vector2 maxPosition;

    PlayerController player;
    Camera cam;
    static float tremor, tremorTotal, forcaTremor;
    Vector3 deslocamento;

    // a tela treme nos impactos (golpes fortes, dano, chefes batendo no chão)
    public static void Tremer(float forca, float duracao)
    {
        if (forca < forcaTremor * (tremor / Mathf.Max(0.01f, tremorTotal))) return;
        forcaTremor = forca;
        tremor = tremorTotal = duracao;
    }

    void Start()
    {
        if (target != null) player = target.GetComponent<PlayerController>();
        cam = GetComponent<Camera>();
        // começa já no lugar certo, sem deslizar desde a borda
        if (target != null) transform.position = Alvo();
    }

    Vector3 Alvo()
    {
        float ahead = player != null ? player.Facing * lookAhead : 0f;
        Vector3 goal = new Vector3(target.position.x + offset.x + ahead, target.position.y + offset.y, transform.position.z);
        if (useLimits)
        {
            float meiaAltura = cam != null ? cam.orthographicSize : 6f;
            float meiaLargura = meiaAltura * (cam != null ? cam.aspect : 16f / 9f);
            goal.x = Limitar(goal.x, minPosition.x + meiaLargura, maxPosition.x - meiaLargura);
            goal.y = Limitar(goal.y, minPosition.y + meiaAltura, maxPosition.y - meiaAltura);
        }
        return goal;
    }

    // se o mapa for menor que a tela nessa direção, a câmera fica no meio dele
    static float Limitar(float v, float min, float max)
    {
        return min > max ? (min + max) / 2f : Mathf.Clamp(v, min, max);
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 goal = Alvo();
        Vector3 semTremor = transform.position - deslocamento;
        semTremor = Vector3.Lerp(semTremor, goal, Mathf.Min(1f, smoothness * Time.deltaTime));
        deslocamento = Vector3.zero;
        if (tremor > 0f)
        {
            tremor -= Time.deltaTime;
            float k = Mathf.Clamp01(tremor / tremorTotal);
            deslocamento = (Vector3)(Random.insideUnitCircle * forcaTremor * k);
        }
        transform.position = semTremor + deslocamento;
    }
}
