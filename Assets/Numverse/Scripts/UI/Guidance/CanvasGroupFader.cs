using System.Collections;
using UnityEngine;

/// <summary>
/// Controla opacidad e interacción de un CanvasGroup.
/// Sirve para paneles UI normales y también para dimmers visuales del onboarding.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupFader : MonoBehaviour
{
    [Header("Duración")]
    public float defaultDuration = 0.35f;

    [Header("Easing")]
    [Tooltip("Si está activo, usa una curva suave en vez de un fade lineal.")]
    public bool useEasing = true;

    [Tooltip("Curva de transición. Por defecto es ease-in-out.")]
    public AnimationCurve easingCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Tiempo")]
    [Tooltip("Útil si el Time.timeScale cambia. Para esta escena normalmente puede quedar desactivado.")]
    public bool useUnscaledTime = false;

    private CanvasGroup _canvasGroup;
    private Coroutine _fadeCo;

    void Awake()
    {
        EnsureCanvasGroup();
    }

    void OnDisable()
    {
        if (_fadeCo != null)
        {
            StopCoroutine(_fadeCo);
            _fadeCo = null;
        }
    }

    void EnsureCanvasGroup()
    {
        if (_canvasGroup == null)
            _canvasGroup = GetComponent<CanvasGroup>();
    }

    // --------------------------------------------------------------------
    // Métodos clásicos
    // --------------------------------------------------------------------

    /// <summary>
    /// Muestra el CanvasGroup como panel interactivo.
    /// Útil para paneles normales, no para dimmers visuales.
    /// </summary>
    public void Show(bool instant = false)
    {
        FadeTo(1f, true, true, instant ? 0f : defaultDuration);
    }

    /// <summary>
    /// Oculta el CanvasGroup y desactiva interacción.
    /// </summary>
    public void Hide(bool instant = false)
    {
        FadeTo(0f, false, false, instant ? 0f : defaultDuration);
    }

    /// <summary>
    /// Atenúa el CanvasGroup. Puede permitir o bloquear interacción según allowInteraction.
    /// </summary>
    public void Dim(float alpha = 0.45f, bool allowInteraction = false)
    {
        FadeTo(alpha, allowInteraction, allowInteraction, defaultDuration);
    }

    /// <summary>
    /// Restaura el CanvasGroup como panel visible e interactivo.
    /// </summary>
    public void Restore()
    {
        FadeTo(1f, true, true, defaultDuration);
    }

    // --------------------------------------------------------------------
    // Métodos recomendados para dimmers visuales
    // --------------------------------------------------------------------

    /// <summary>
    /// Muestra un dimmer visual sin bloquear raycasts ni interacción.
    /// Ideal para Panel_RightDimmer o fondos oscuros.
    /// </summary>
    public void ShowVisual(bool instant = false, float alpha = 1f)
    {
        FadeTo(alpha, false, false, instant ? 0f : defaultDuration);
    }

    /// <summary>
    /// Atenúa visualmente sin bloquear interacción.
    /// </summary>
    public void DimVisual(float alpha = 0.45f, bool instant = false)
    {
        FadeTo(alpha, false, false, instant ? 0f : defaultDuration);
    }

    /// <summary>
    /// Cambia suavemente la opacidad de un dimmer visual.
    /// No bloquea interacción.
    /// </summary>
    public void FadeVisualTo(float alpha, float duration = -1f)
    {
        float finalDuration = duration < 0f ? defaultDuration : duration;
        FadeTo(alpha, false, false, finalDuration);
    }

    /// <summary>
    /// Oculta un dimmer visual sin bloquear interacción.
    /// </summary>
    public void HideVisual(bool instant = false)
    {
        FadeTo(0f, false, false, instant ? 0f : defaultDuration);
    }

    // --------------------------------------------------------------------
    // Método base
    // --------------------------------------------------------------------

    public void FadeTo(float alpha, bool interactable, bool blocksRaycasts, float duration)
    {
        EnsureCanvasGroup();

        if (_canvasGroup == null)
            return;

        alpha = Mathf.Clamp01(alpha);

        if (_fadeCo != null)
        {
            StopCoroutine(_fadeCo);
            _fadeCo = null;
        }

        if (duration <= 0f)
        {
            ApplyImmediately(alpha, interactable, blocksRaycasts);
            return;
        }

        _fadeCo = StartCoroutine(FadeCoroutine(alpha, interactable, blocksRaycasts, duration));
    }

    IEnumerator FadeCoroutine(float targetAlpha, bool interactable, bool blocksRaycasts, float duration)
    {
        if (_canvasGroup == null)
            yield break;

        float startAlpha = _canvasGroup.alpha;
        float time = 0f;

        // Dejamos la interacción en el estado final desde el inicio.
        // Así un dimmer visual nunca bloquea raycasts durante el fade.
        _canvasGroup.interactable = interactable;
        _canvasGroup.blocksRaycasts = blocksRaycasts;

        while (time < duration)
        {
            time += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

            float rawT = Mathf.Clamp01(time / duration);
            float easedT = EvaluateEase(rawT);

            _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, easedT);

            yield return null;
        }

        _canvasGroup.alpha = targetAlpha;
        _canvasGroup.interactable = interactable;
        _canvasGroup.blocksRaycasts = blocksRaycasts;

        _fadeCo = null;
    }

    void ApplyImmediately(float alpha, bool interactable, bool blocksRaycasts)
    {
        _canvasGroup.alpha = alpha;
        _canvasGroup.interactable = interactable;
        _canvasGroup.blocksRaycasts = blocksRaycasts;
    }

    float EvaluateEase(float t)
    {
        if (!useEasing)
            return t;

        if (easingCurve == null || easingCurve.length == 0)
            return Mathf.SmoothStep(0f, 1f, t);

        return Mathf.Clamp01(easingCurve.Evaluate(t));
    }

    // --------------------------------------------------------------------
    // Utilidades opcionales
    // --------------------------------------------------------------------

    public float GetAlpha()
    {
        EnsureCanvasGroup();
        return _canvasGroup != null ? _canvasGroup.alpha : 0f;
    }

    public void SetInteraction(bool interactable, bool blocksRaycasts)
    {
        EnsureCanvasGroup();

        if (_canvasGroup == null)
            return;

        _canvasGroup.interactable = interactable;
        _canvasGroup.blocksRaycasts = blocksRaycasts;
    }

    public void StopFade()
    {
        if (_fadeCo != null)
        {
            StopCoroutine(_fadeCo);
            _fadeCo = null;
        }
    }
}