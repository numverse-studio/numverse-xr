using UnityEngine;
using System.Collections;

public class UIButtonPop : MonoBehaviour
{
    [Header("Ajustes")]
    public float popScale = 1.1f;
    public float duration = 0.25f;

    Vector3 originalScale;

    void Start()
    {
        // Guardamos escala original real
        originalScale = transform.localScale;

        // Iniciamos pop una vez se haya creado completamente el UI
        StartCoroutine(PopAnimation());
    }

    IEnumerator PopAnimation()
    {
        float t = 0f;

        Vector3 small = originalScale * 0.85f;    // tamaño inicial pequeño
        Vector3 big = originalScale * popScale;   // tamaño grande
        transform.localScale = small;

        while (t < duration)
        {
            float p = t / duration;

            // Curva tipo "Bounce" suave para niños:
            // ida rápida → sobrepaso ligero → vuelve
            if (p < 0.4f)
            {
                // pequeño → grande (acelerado)
                float k = p / 0.4f;
                transform.localScale = Vector3.Lerp(small, big, EaseOutQuad(k));
            }
            else
            {
                // grande → normal (rebote suave)
                float k = (p - 0.4f) / 0.6f;
                transform.localScale = Vector3.Lerp(big, originalScale, EaseOutBack(k));
            }

            t += Time.deltaTime;
            yield return null;
        }

        transform.localScale = originalScale;
    }

    // Curvas suaves infantiles

    float EaseOutQuad(float x)
    {
        return 1f - (1f - x) * (1f - x);
    }

    float EaseOutBack(float x)
    {
        float c1 = 1.70158f;
        float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3) + c1 * Mathf.Pow(x - 1f, 2);
    }
}
