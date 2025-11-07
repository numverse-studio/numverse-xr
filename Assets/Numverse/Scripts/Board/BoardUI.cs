using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoardUI : MonoBehaviour
{
    [Header("Left panel (problema)")]
    public RawImage imgProblem;
    public AspectRatioFitter problemAspect;

    [Header("Right panel (profesor)")]
    public TextMeshProUGUI txtBubble;

    [Header("Animación")]
    [Tooltip("Velocidad de tipeo (caracteres por segundo).")]
    public float typeCharsPerSecond = 40f;
    [Tooltip("Pausa entre pasos una vez tipeado cada paso.")]
    public float pauseBetweenSteps = 0.6f;

    [Header("Formato de texto")]
    [Tooltip("Máximo de caracteres por línea antes de envolver (aprox., por palabras).")]
    public int maxCharsPerLine = 38;
    [Tooltip("Líneas en blanco extra entre pasos (0 = ninguna, 1 = una línea, etc.).")]
    public int blankLinesBetweenSteps = 1;
    [Tooltip("Espaciado entre párrafos (en puntos Tipográficos de TMP).")]
    public float paragraphSpacing = 6f;        // más separación entre pasos
    [Tooltip("Habilita el wrapping nativo de TMP además del manual (recomendado).")]
    public bool enableTMPWordWrap = true;

    private Coroutine _playCo;
    private readonly StringBuilder _sb = new StringBuilder();

    void Start()
    {
        // Imagen
        var tex = GameState.I != null ? GameState.I.capturedTexture : null;
        if (imgProblem)
        {
            if (tex != null)
            {
                imgProblem.texture = tex;
                imgProblem.enabled = true;
                if (problemAspect)
                {
                    problemAspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                    problemAspect.aspectRatio = (float)tex.width / Mathf.Max(1, tex.height);
                }
            }
            else imgProblem.enabled = false;
        }

        // Configurar TMP
        if (txtBubble)
        {
            txtBubble.enableWordWrapping = enableTMPWordWrap;
            txtBubble.paragraphSpacing = paragraphSpacing;    // separa más cada paso
            // (opcional) txtBubble.lineSpacing = 0f;
            // Asegúrate que el RectTransform tenga un ancho razonable para envolver.
        }

        var steps = GameState.I != null ? GameState.I.aiSteps : null;
        if (_playCo != null) StopCoroutine(_playCo);
        _playCo = StartCoroutine(PlayStepsAppend(steps));
    }

    void OnDisable()
    {
        if (_playCo != null) StopCoroutine(_playCo);
    }

    IEnumerator PlayStepsAppend(string[] steps)
    {
        if (!txtBubble) yield break;

        _sb.Clear();
        txtBubble.text = "";

        if (steps == null || steps.Length == 0)
        {
            txtBubble.text = "No tengo pasos para este ejercicio todavía.";
            yield break;
        }

        for (int i = 0; i < steps.Length; i++)
        {
            string prefix = $"{i + 1}) ";
            string raw = steps[i] ?? "";

            // 1) Pre-wrap por palabras con límite de caracteres por línea.
            string wrapped = WrapByWords(prefix + raw, maxCharsPerLine);

            // 2) Tipeo acumulando (sin borrar lo anterior)
            yield return StartCoroutine(TypewriterAppend(wrapped));

            // 3) Agregar líneas en blanco extra entre pasos (deja “aire”).
            for (int b = 0; b < blankLinesBetweenSteps; b++)
            {
                _sb.Append('\n');
                txtBubble.text = _sb.ToString();
            }

            yield return new WaitForSeconds(pauseBetweenSteps);
        }

        // (opcional) mensaje final
        _sb.Append("¡Listo! Ahora intenta tú 😊");
        txtBubble.text = _sb.ToString();
    }

    IEnumerator TypewriterAppend(string textToAdd)
    {
        if (!txtBubble || string.IsNullOrEmpty(textToAdd))
            yield break;

        float delay = typeCharsPerSecond <= 0 ? 0f : 1f / typeCharsPerSecond;

        for (int i = 0; i < textToAdd.Length; i++)
        {
            _sb.Append(textToAdd[i]);
            txtBubble.text = _sb.ToString();
            if (delay > 0f) yield return new WaitForSeconds(delay);
            else yield return null;
        }
    }

    // ---------- WRAP POR PALABRAS CON LÍMITE DE CARACTERES ----------
    // Intenta no cortar palabras. Si una palabra es más larga que el límite, la parte.
    string WrapByWords(string input, int maxPerLine)
    {
        if (string.IsNullOrEmpty(input) || maxPerLine <= 0)
            return input;

        var words = input.Split(' ');
        var lineLen = 0;
        var sb = new StringBuilder();

        foreach (var w in words)
        {
            var word = w;
            // Si la palabra excede el límite por sí sola, la partimos en trozos
            while (word.Length > maxPerLine)
            {
                sb.Append(word, 0, maxPerLine);
                sb.Append('\n');
                word = word.Substring(maxPerLine);
                lineLen = 0;
            }

            int addLen = (lineLen == 0 ? 0 : 1) + word.Length; // +1 por espacio si no es inicio
            if (lineLen + addLen > maxPerLine)
            {
                sb.Append('\n');
                sb.Append(word);
                lineLen = word.Length;
            }
            else
            {
                if (lineLen > 0) { sb.Append(' '); lineLen++; }
                sb.Append(word);
                lineLen += word.Length;
            }
        }

        return sb.ToString();
    }
}
