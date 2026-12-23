using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CaptureUXController : MonoBehaviour
{
    [Header("Referencias")]
    public CaptureGuideViewportGuard guard;   // GuideFrame
    public CanvasGroup alertGroup;           // Panel_Alert (CanvasGroup)
    public TMP_Text messageTMP;              // TXT_Message (TMP)
    public Button btnCapturar;               // Button_Capturar
    public RectTransform card;               // RectTransform de "Card" dentro de Panel_Alert

    [Header("Audio")]
    public AudioSource audioSource;          // AudioSource en AlertCanvas
    public AudioClip showSfx;                // sonido al aparecer
    public AudioClip hideSfx;                // sonido al desaparecer (opcional)

    [Header("Mensajes")]
    [TextArea]
    public string copyWarning =
        "¡Ups! Asegúrate de colocar tu ejercicio justo delante tuyo 😊";

    [Tooltip("Segundos que se ve un aviso temporal (error de cámara, internet, etc.)")]
    public float noticeSeconds = 6f;

    [Header("Animación")]
    public float fadeTime = 0.2f;            // 200 ms
    public float popUpTime = 0.12f;          // tiempo subida del pop
    public float popDownTime = 0.08f;        // tiempo bajada del pop

    [Header("Debug")]
    public bool logDebug = true;

    bool _shown;
    string _notice;
    float _noticeUntil;

    /// <summary>Muestra un aviso en la alerta durante noticeSeconds. Tiene prioridad sobre copyWarning.</summary>
    public void ShowNotice(string text)
    {
        _notice = text;
        _noticeUntil = Time.time + noticeSeconds;
    }

    public void HideNotice() => _noticeUntil = 0f;

    void Start()
    {
        if (messageTMP) messageTMP.text = "";

        if (alertGroup)
        {
            alertGroup.gameObject.SetActive(true);
            alertGroup.alpha = 0f;
            alertGroup.blocksRaycasts = false;
            alertGroup.interactable = false;
        }

        if (card)
            card.localScale = Vector3.one;

        _shown = false;

        if (btnCapturar)
            btnCapturar.interactable = false;
    }

    void Update()
    {
        bool ok = (guard != null) && guard.IsFullyVisible;

        if (btnCapturar)
            btnCapturar.interactable = ok;

        bool notice = Time.time < _noticeUntil;
        bool show = notice || !ok;

        if (show && messageTMP)
        {
            string text = notice ? _notice : copyWarning;
            if (messageTMP.text != text) messageTMP.text = text;
        }

        if (show != _shown)
            SetAlertVisible(show, false);
    }

    void SetAlertVisible(bool visible, bool instant)
    {
        if (!alertGroup) return;

        bool wasShown = _shown;
        _shown = visible;
        alertGroup.gameObject.SetActive(true);

        if (logDebug)
            Debug.Log($"[CaptureUXController] SetAlertVisible({visible}, instant:{instant})");

        StopAllCoroutines();

        // 🎵 Sonido según transición
        if (audioSource)
        {
            if (visible && !wasShown && showSfx)
            {
                audioSource.PlayOneShot(showSfx);
            }
            else if (!visible && wasShown && hideSfx)
            {
                audioSource.PlayOneShot(hideSfx);
            }
        }

        if (instant)
        {
            alertGroup.alpha = visible ? 1f : 0f;
            alertGroup.blocksRaycasts = visible;
            alertGroup.interactable = false;

            if (card)
                card.localScale = Vector3.one;

            if (!visible)
                alertGroup.gameObject.SetActive(false);

            return;
        }

        // Fade de la alerta
        StartCoroutine(FadeRoutine(visible));

        // Si se muestra, hacemos POP en la tarjeta
        if (visible && card)
            StartCoroutine(PopRoutine());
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
        {
            if (card)
                card.localScale = Vector3.one; // reset por si acaso

            alertGroup.gameObject.SetActive(false);
        }
    }

    IEnumerator PopRoutine()
    {
        Vector3 start = Vector3.one * 0.8f;
        Vector3 peak = Vector3.one * 1.05f;
        Vector3 end = Vector3.one;

        float t = 0f;

        // fase subida
        card.localScale = start;
        while (t < popUpTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / popUpTime);
            card.localScale = Vector3.Lerp(start, peak, k);
            yield return null;
        }

        // fase bajada
        t = 0f;
        while (t < popDownTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / popDownTime);
            card.localScale = Vector3.Lerp(peak, end, k);
            yield return null;
        }

        card.localScale = end;
    }
}
