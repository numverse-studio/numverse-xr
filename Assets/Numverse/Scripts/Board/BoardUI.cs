using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoardUI : MonoBehaviour
{
    [Header("Left panel (problema)")]
    [Tooltip("RawImage donde se mostrará la captura del ejercicio.")]
    public RawImage imgProblem;
    [Tooltip("Opcional: ajusta la relación de aspecto al de la imagen capturada.")]
    public AspectRatioFitter problemAspect;

    [Header("Right panel (profesor)")]
    [Tooltip("Texto dentro del globo del profesor (TMP).")]
    public TextMeshProUGUI txtBubble;

    [Header("Animación")]
    [Tooltip("Velocidad de tipeo (caracteres por segundo).")]
    public float typeCharsPerSecond = 40f;
    [Tooltip("Pausa entre pasos (segundos) una vez “tipeado” cada paso.")]
    public float pauseBetweenSteps = 1.0f;

    Coroutine _playCo;

    void Start()
    {
        // 1) Mostrar la imagen capturada (si existe)
        var tex = GameState.I != null ? GameState.I.capturedTexture : null;
        if (imgProblem != null)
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
            else
            {
                imgProblem.enabled = false; // no hay imagen
            }
        }

        // 2) Reproducir los pasos animados en el globo
        var steps = GameState.I != null ? GameState.I.aiSteps : null;
        if (_playCo != null) StopCoroutine(_playCo);
        _playCo = StartCoroutine(PlaySteps(steps));
    }

    void OnDisable()
    {
        if (_playCo != null) StopCoroutine(_playCo);
    }

    IEnumerator PlaySteps(string[] steps)
    {
        if (txtBubble) txtBubble.text = "";

        if (steps == null || steps.Length == 0)
        {
            if (txtBubble) txtBubble.text = "No tengo pasos para este ejercicio todavía.";
            yield break;
        }

        // Mostrar cada paso con efecto de tipeo
        for (int i = 0; i < steps.Length; i++)
        {
            string full = steps[i] ?? "";
            yield return StartCoroutine(Typewriter(full));
            yield return new WaitForSeconds(pauseBetweenSteps);
        }

        // Mensaje final opcional
        if (txtBubble) txtBubble.text = "¡Listo! Ahora intenta tú 😊";
    }

    IEnumerator Typewriter(string fullText)
    {
        if (txtBubble == null)
            yield break;

        txtBubble.text = "";
        if (string.IsNullOrEmpty(fullText))
            yield break;

        // chars/seg → seg/char
        float delay = typeCharsPerSecond <= 0 ? 0f : 1f / typeCharsPerSecond;

        for (int i = 0; i < fullText.Length; i++)
        {
            txtBubble.text = fullText.Substring(0, i + 1);
            yield return new WaitForSeconds(delay);
        }
    }
}
