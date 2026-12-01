using UnityEngine;

// ELEGIA - ícone de botão sobre santuários e altares: mostra a tecla (E) no teclado e o botão (RB) no controle.
[RequireComponent(typeof(SpriteRenderer))]
public class DicaDeBotao : MonoBehaviour
{
    public Sprite teclado;
    public Sprite controle;

    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (teclado == null) teclado = sr.sprite;
    }

    void Update()
    {
        var alvo = Controles.UsandoControle && controle != null ? controle : teclado;
        if (sr.sprite != alvo) sr.sprite = alvo;
    }
}
