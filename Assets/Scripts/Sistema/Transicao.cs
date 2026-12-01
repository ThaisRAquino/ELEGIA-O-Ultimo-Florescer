using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ELEGIA - troca de cena com escurecimento: a tela vai ao preto, a cena nova carrega e a imagem volta aos poucos.
// Vive entre as cenas (DontDestroyOnLoad) e é criada sozinha na primeira vez.
public class Transicao : MonoBehaviour
{
    static Transicao instancia;
    Image preto;
    bool indo;

    public static bool Ocupada { get { return instancia != null && instancia.indo; } }

    public static void Ir(string cena)
    {
        Garantir();
        if (!instancia.indo) instancia.StartCoroutine(instancia.Rotina(cena));
    }

    static void Garantir()
    {
        if (instancia != null) return;
        var go = new GameObject("Transicao");
        DontDestroyOnLoad(go);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;
        var rt = new GameObject("Preto", typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(go.transform, false);
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        instancia = go.AddComponent<Transicao>();
        instancia.preto = rt.gameObject.AddComponent<Image>();
        instancia.preto.color = new Color(0.01f, 0.01f, 0.03f, 0f);
        instancia.preto.raycastTarget = false;
    }

    void Alfa(float a) { var c = preto.color; c.a = a; preto.color = c; }

    IEnumerator Rotina(string cena)
    {
        indo = true;
        preto.raycastTarget = true;
        for (float t = preto.color.a; t < 1f; t += Time.unscaledDeltaTime / 0.7f) { Alfa(t); yield return null; }
        Alfa(1f);
        Time.timeScale = 1f;
        var op = SceneManager.LoadSceneAsync(cena);
        while (op != null && !op.isDone) yield return null;
        yield return null;
        yield return new WaitForSecondsRealtime(0.25f);
        preto.raycastTarget = false;
        for (float t = 1f; t > 0f; t -= Time.unscaledDeltaTime / 1.1f) { Alfa(t); yield return null; }
        Alfa(0f);
        indo = false;
    }
}
