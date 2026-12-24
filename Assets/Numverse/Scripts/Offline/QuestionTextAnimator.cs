using UnityEngine;
using TMPro;

[RequireComponent(typeof(RectTransform))]
public class QuestionTextAnimator : MonoBehaviour
{
    [Header("Referencia al texto")]
    public TextMeshProUGUI label;

    [Header("Flotación")]
    [Tooltip("Cuánto se mueve hacia arriba/abajo el texto.")]
    public float floatAmplitude = 0.01f;
    [Tooltip("Velocidad de la flotación.")]
    public float floatSpeed = 1f;

    [Header("Pop al aparecer")]
    public float popScale = 1.1f;
    public float popDuration = 0.25f;

    [Header("Efecto máquina de escribir")]
    public bool useTypewriter = true;
    [Tooltip("Caracteres por segundo.")]
    public float typewriterSpeed = 40f;

    private RectTransform rt;
    private Vector3 basePos;
    private Vector3 baseScale;

    private string fullText = "";
    private float typewriterTimer = 0f;
    private int charsShown = 0;

    private float popTimer = 0f;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();

        if (label == null)
            label = GetComponent<TextMeshProUGUI>();

        basePos = rt.localPosition;
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        // Por si se re-activa el objeto, mantenemos la base
        basePos = rt.localPosition;
        baseScale = transform.localScale;
    }

    public void ShowText(string text)
    {
        fullText = text ?? "";
        popTimer = popDuration;

        if (label == null)
            return;

        label.text = fullText;

        if (useTypewriter)
        {
            typewriterTimer = 0f;
            charsShown = 0;
            label.maxVisibleCharacters = 0;
        }
        else
        {
            charsShown = fullText.Length;
            label.maxVisibleCharacters = charsShown;
        }
    }

    private void Update()
    {
        if (label == null)
            return;

        // ---- Efecto typewriter ----
        if (useTypewriter && !string.IsNullOrEmpty(fullText) && charsShown < fullText.Length)
        {
            typewriterTimer += Time.deltaTime * typewriterSpeed;
            int target = Mathf.Min(fullText.Length, Mathf.FloorToInt(typewriterTimer));

            if (target != charsShown)
            {
                charsShown = target;
                label.maxVisibleCharacters = charsShown;
            }
        }

        // ---- Flotación suave (para niños se ve más amigable) ----
        float t = Time.time * floatSpeed;
        float offsetY = Mathf.Sin(t) * floatAmplitude; // movimiento hacia arriba/abajo
        rt.localPosition = basePos + new Vector3(0f, offsetY, 0f);

        // ---- Pop de escala al aparecer ----
        if (popTimer > 0f)
        {
            popTimer -= Time.deltaTime;
            float normalized = Mathf.Clamp01(popTimer / popDuration); 
            float s = Mathf.Lerp(1f, popScale, normalized);
            transform.localScale = baseScale * s;
        }
        else
        {
            transform.localScale = baseScale;
        }
    }
}
