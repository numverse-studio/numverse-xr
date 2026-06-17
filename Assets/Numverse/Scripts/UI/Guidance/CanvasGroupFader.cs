using System.Collections;
using UnityEngine;

/// <summary>
/// Controla opacidad e interacción de un CanvasGroup.
/// Útil para atenuar elementos secundarios durante el onboarding.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupFader : MonoBehaviour
{
    public float defaultDuration = 0.25f;

    private CanvasGroup _canvasGroup;
    private Coroutine _fadeCo;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Show(bool instant = false)
    {
        FadeTo(1f, true, true, instant ? 0f : defaultDuration);
    }

    public void Hide(bool instant = false)
    {
        FadeTo(0f, false, false, instant ? 0f : defaultDuration);
    }

    public void Dim(float alpha = 0.45f, bool allowInteraction = false)
    {
        FadeTo(alpha, allowInteraction, allowInteraction, defaultDuration);
    }

    public void Restore()
    {
        FadeTo(1f, true, true, defaultDuration);
    }

    public void FadeTo(float alpha, bool interactable, bool blocksRaycasts, float duration)
    {
        if (_fadeCo != null)
            StopCoroutine(_fadeCo);

        _fadeCo = StartCoroutine(FadeCoroutine(alpha, interactable, blocksRaycasts, duration));
    }

    IEnumerator FadeCoroutine(float targetAlpha, bool interactable, bool blocksRaycasts, float duration)
    {
        if (_canvasGroup == null)
            yield break;

        float startAlpha = _canvasGroup.alpha;

        if (duration <= 0f)
        {
            _canvasGroup.alpha = targetAlpha;
            _canvasGroup.interactable = interactable;
            _canvasGroup.blocksRaycasts = blocksRaycasts;
            yield break;
        }

        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }

        _canvasGroup.alpha = targetAlpha;
        _canvasGroup.interactable = interactable;
        _canvasGroup.blocksRaycasts = blocksRaycasts;
    }
}