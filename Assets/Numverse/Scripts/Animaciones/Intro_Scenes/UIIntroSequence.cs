using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class UIIntroSequence : MonoBehaviour
{
    [Header("Ajustes")]
    [Tooltip("Duración de la transición de entrada")]
    public float duration = 0.35f;

    [Tooltip("Desplazamiento inicial hacia abajo, en píxeles del RectTransform")]
    public float startOffsetY = -0.06f;

    CanvasGroup _group;
    RectTransform _rt;
    Vector2 _originalAnchoredPos;

    void Awake()
    {
        _group = GetComponent<CanvasGroup>();
        _rt = GetComponent<RectTransform>();

        // Guardamos posición original
        _originalAnchoredPos = _rt.anchoredPosition;

        // Estado inicial: invisible y un poco más abajo
        _group.alpha = 0f;
        _rt.anchoredPosition = _originalAnchoredPos + new Vector2(0f, startOffsetY);
    }

    IEnumerator Start()
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);

            // Curva suave tipo easeOutQuad
            float eased = 1f - (1f - k) * (1f - k);

            // Fade
            _group.alpha = eased;

            // Desplazamiento hacia la posición final
            float y = Mathf.Lerp(startOffsetY, 0f, eased);
            _rt.anchoredPosition = _originalAnchoredPos + new Vector2(0f, y);

            yield return null;
        }

        // Asegurar estado final perfecto
        _group.alpha = 1f;
        _rt.anchoredPosition = _originalAnchoredPos;
    }
}
