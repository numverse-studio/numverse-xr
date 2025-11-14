using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class UICaptureOutro : MonoBehaviour
{
    [Header("Ajustes")]
    [Tooltip("Duración de la animación de salida")]
    public float duration = 0.35f;

    [Tooltip("Escala final al terminar la animación (1 = sin cambio)")]
    public float endScale = 0.95f;

    CanvasGroup _group;
    Vector3 _originalScale;

    void Awake()
    {
        _group = GetComponent<CanvasGroup>();
        _originalScale = transform.localScale;
    }

    /// <summary>
    /// Llama a esta corrutina antes de cambiar de escena / contenido.
    /// </summary>
    public IEnumerator PlayOutro()
    {
        float t = 0f;
        float startAlpha = _group.alpha;
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = _originalScale * endScale;

        // Opcional: desactivar interacción mientras se va
        _group.interactable = false;
        _group.blocksRaycasts = false;

        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);

            // Curva suave tipo easeOutQuad
            float eased = 1f - (1f - k) * (1f - k);

            // Fade out
            _group.alpha = Mathf.Lerp(startAlpha, 0f, eased);

            // Scale ligero
            transform.localScale = Vector3.Lerp(startScale, targetScale, eased);

            yield return null;
        }

        _group.alpha = 0f;
        transform.localScale = targetScale;
    }

    /// <summary>
    /// Por si alguna vez quieres restaurar visualmente el panel desde código.
    /// </summary>
    public void ResetVisual()
    {
        _group.alpha = 1f;
        transform.localScale = _originalScale;
        _group.interactable = true;
        _group.blocksRaycasts = true;
    }
}
