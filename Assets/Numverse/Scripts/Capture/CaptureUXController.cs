using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CaptureUXController : MonoBehaviour
{
    [Header("Referencias")]
    public CaptureGuideViewportGuard guard;   // GuideFrame (script de verificación)
    public CanvasGroup alertGroup;            // Panel_Alert (CanvasGroup)
    public TMP_Text messageTMP;               // <-- Asigna tu Text (TMP)
    public Button btnCapturar;                // Button_Capturar

    [Header("Mensajes")]
    [TextArea]
    public string copyWarning =
        "¡Ups! Asegúrate de colocar tu ejercicio justo delante tuyo 😊";

    [Header("Animación")]
    public float fadeTime = 0.2f;             // 200 ms

    bool _shown;

    void Start()
    {
        if (messageTMP) messageTMP.text = "";
        SetAlertVisible(false, true);  // oculto al inicio
        if (btnCapturar) btnCapturar.interactable = false;
    }

    void Update()
    {
        bool ok = guard && guard.IsFullyVisible;

        if (btnCapturar) btnCapturar.interactable = ok;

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
        _shown = visible;
        StopAllCoroutines();
        if (instant)
        {
            alertGroup.alpha = visible ? 1f : 0f;
            alertGroup.blocksRaycasts = visible;
            alertGroup.interactable = false; // es informativa
            return;
        }
        StartCoroutine(FadeRoutine(visible ? 1f : 0f));
    }

    IEnumerator FadeRoutine(float target)
    {
        alertGroup.interactable = false;
        alertGroup.blocksRaycasts = (target > 0f);
        float start = alertGroup.alpha;
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            alertGroup.alpha = Mathf.Lerp(start, target, t / fadeTime);
            yield return null;
        }
        alertGroup.alpha = target;
    }
}
