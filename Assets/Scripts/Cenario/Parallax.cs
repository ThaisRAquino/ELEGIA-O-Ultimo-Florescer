using UnityEngine;

// ELEGIA - faz uma camada do fundo acompanhar a câmera só em parte, criando profundidade.
// fator 0 = parada no mundo (como o chão); fator 1 = presa à câmera (como o céu).
[DefaultExecutionOrder(100)] // roda depois da câmera se mover
public class Parallax : MonoBehaviour
{
    public Transform cam;
    [Range(0f, 1f)] public float fator = 0.5f;
    [Range(0f, 1f)] public float fatorY = 0f;   // quanto acompanha a câmera na vertical

    Vector3 inicio;
    float camInicioX, camInicioY;

    void Start()
    {
        if (cam == null && Camera.main != null) cam = Camera.main.transform;
        inicio = transform.position;
        if (cam != null) { camInicioX = cam.position.x; camInicioY = cam.position.y; }
    }

    void LateUpdate()
    {
        if (cam == null) return;
        transform.position = new Vector3(inicio.x + (cam.position.x - camInicioX) * fator,
                                         inicio.y + (cam.position.y - camInicioY) * fatorY, inicio.z);
    }
}
