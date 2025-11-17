using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OfflineSetupUI : MonoBehaviour
{
    [Header("Botones de grado")]
    public Button btnGrade1;
    public Button btnGrade2;
    public Button btnGrade3;

    [Header("Botón continuar")]
    public Button btnContinue;

    [Header("Colores de selección (opcional)")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.cyan;

    private OfflineGrade currentGrade = OfflineGrade.Grade1;
    private Button[] gradeButtons;

    private void Awake()
    {
        gradeButtons = new[] { btnGrade1, btnGrade2, btnGrade3 };
    }

    private void Start()
    {
        // Listeners de selección de grado
        btnGrade1.onClick.AddListener(() => SelectGrade(OfflineGrade.Grade1, btnGrade1));
        btnGrade2.onClick.AddListener(() => SelectGrade(OfflineGrade.Grade2, btnGrade2));
        btnGrade3.onClick.AddListener(() => SelectGrade(OfflineGrade.Grade3, btnGrade3));

        // Listener de continuar
        btnContinue.onClick.AddListener(OnClickContinue);

        // Selección por defecto (1er grado)
        SelectGrade(OfflineGrade.Grade1, btnGrade1);
    }

    private void SelectGrade(OfflineGrade grade, Button pressedButton)
    {
        currentGrade = grade;

        // Cambiar colores para marcar selección
        foreach (var b in gradeButtons)
        {
            var colors = b.colors;
            colors.normalColor = normalColor;
            b.colors = colors;
        }

        {
            var colors = pressedButton.colors;
            colors.normalColor = selectedColor;
            pressedButton.colors = colors;
        }
    }

    private void OnClickContinue()
    {
        // Guardar grado seleccionado en estado estático
        OfflineRuntimeState.SetGrade(currentGrade);

        // Cargar escena de pizarra offline
        _ = SceneFlow.I.SwapContent("SCN_Offline_Mode");
    }
}
