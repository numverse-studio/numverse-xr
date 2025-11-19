using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(RectTransform))]
public class ExercisePanelController : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("RawImage donde se mostrará la foto del ejercicio.")]
    public RawImage exerciseImage;

    [Tooltip("Texto donde se mostrará la ecuación o un resumen del ejercicio.")]
    public TextMeshProUGUI equationText;

    [Tooltip("Opcional: AspectRatioFitter para que la imagen no se deforme.")]
    public AspectRatioFitter imageAspectFitter;

    [Header("Placeholder")]
    [Tooltip("Texto a mostrar si no hay ecuación disponible.")]
    [TextArea]
    public string fallbackEquationText = "Aquí aparecerá tu ejercicio 🙂";

    void Start()
    {
        SyncFromGameState();
    }

    /// <summary>
    /// Llamar esto cuando entras a la escena o cuando cambie el ejercicio.
    /// </summary>
    public void SyncFromGameState()
    {
        // 1) Cargar la textura capturada (si existe)
        if (GameState.I != null && GameState.I.capturedTexture != null)
        {
            SetExerciseTexture(GameState.I.capturedTexture);
        }
        else
        {
            if (exerciseImage != null)
            {
                exerciseImage.texture = null;
                exerciseImage.color = new Color(1, 1, 1, 0.2f);
            }
        }

        // 2) Texto: primero intentamos con exerciseEquation, luego con steps[0]
        string eqText = null;

        if (GameState.I != null)
        {
            // Prioridad 1: ecuación limpia que vino del backend
            if (!string.IsNullOrWhiteSpace(GameState.I.exerciseEquation))
            {
                eqText = GameState.I.exerciseEquation;
            }
            // Prioridad 2: primer paso, como antes
            else if (GameState.I.aiSteps != null && GameState.I.aiSteps.Length > 0)
            {
                eqText = GameState.I.aiSteps[0];
            }
        }

        SetEquationText(eqText);
    }


    /// <summary>
    /// Asigna la textura al RawImage y ajusta la proporción.
    /// </summary>
    public void SetExerciseTexture(Texture2D tex)
    {
        if (exerciseImage == null || tex == null)
            return;

        exerciseImage.texture = tex;
        exerciseImage.color = Color.white; // aseguramos que se vea opaco

        // Ajustar proporción para que no se deforme
        if (imageAspectFitter != null)
        {
            float aspect = (float)tex.width / tex.height;
            imageAspectFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            imageAspectFitter.aspectRatio = aspect;
        }
    }

    /// <summary>
    /// Asigna el texto de la ecuación (o un placeholder si viene null/vacío).
    /// </summary>
    public void SetEquationText(string text)
    {
        if (equationText == null) return;

        if (string.IsNullOrWhiteSpace(text))
            equationText.text = fallbackEquationText;
        else
            equationText.text = text;
    }
}
