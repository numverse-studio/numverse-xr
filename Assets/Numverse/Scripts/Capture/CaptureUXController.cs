using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CaptureUXController : MonoBehaviour
{
    [Header("Referencias")]
    public CaptureGuideViewportGuard guard;   // GuideFrame
    public CanvasGroup alertGroup;            // Panel_Alert (CanvasGroup)
    public TMP_Text messageTMP;              // Texto dentro de la tarjeta
    public Button btnCapturar;               // Botón "Tomar Foto"

    [Header("Mensajes")]
    [TextArea]
    public string copyWarning =
        "¡Ups! Asegúrate de colocar tu ejercicio justo delante tuyo 😊";

    [Header("Animación")]
    public float fadeTime = 0.2f;            // 200 ms

    [Header("Debug")]
    public bool logDebug = true;

    bool _shown;

    void Start()
    {
        if (messageTMP) messageTMP.text = "";

        // Aseguramos que el objeto exista pero esté invisible
        if (alertGroup)
        {
            alertGroup.gameObject.SetActive(true);
            alertGroup.alpha = 0f;
            alertGroup.blocksRaycasts = false;
            alertGroup.interactable = false;
        }

        _shown = false;

        if (btnCapturar)
            btnCapturar.interactable = false;
    }

    void Update()
    {
        bool ok = (guard != null) && guard.IsFullyVisible;

        if (btnCapturar)
            btnCapturar.interactable = ok;

        if (!ok && !_shown)
        {
            if (messageTMP) messageTMP.text = copyWarning;
            SetAlertVisible(true, false);
        }
        else if (ok && _shown)
        {
            SetAlertVisible(false, false);
        }
    }

    void SetAlertVisible(bool visible, bool instant)
    {
        if (!alertGroup) return;

        _shown = visible;
        alertGroup.gameObject.SetActive(true); // siempre lo encendemos para animar

        if (logDebug)
            Debug.Log($"[CaptureUXController] SetAlertVisible({visible}, instant:{instant})");

        StopAllCoroutines();

        if (instant)
        {
            alertGroup.alpha = visible ? 1f : 0f;
            alertGroup.blocksRaycasts = visible;
            alertGroup.interactable = false;

            if (!visible)
                alertGroup.gameObject.SetActive(false);

            return;
        }

        StartCoroutine(FadeRoutine(visible));
    }

    IEnumerator FadeRoutine(bool visible)
    {
        float target = visible ? 1f : 0f;
        float start = alertGroup.alpha;
        float t = 0f;

        alertGroup.blocksRaycasts = visible;
        alertGroup.interactable = false;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            alertGroup.alpha = Mathf.Lerp(start, target, t / fadeTime);
            yield return null;
        }

        alertGroup.alpha = target;

        if (!visible)
            alertGroup.gameObject.SetActive(false);
    }
}
