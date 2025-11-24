using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AlternativesPanel : MonoBehaviour
{
    [Header("Roots")]
    [Tooltip("Canvas padre completo (Canvas_QuizPopup). Opcional pero recomendado.")]
    public GameObject canvasRoot;

    [Tooltip("Panel_AlternativesPopup completo (este GO).")]
    public GameObject panelRoot;

    [Header("Textos")]
    public TextMeshProUGUI txtTitle;
    public TextMeshProUGUI txtFeedback;

    [Header("Botones de alternativas (4)")]
    public Button[] choiceButtons;
    public TextMeshProUGUI[] choiceLabels;

    [Header("Botón volver a pizarra")]
    public Button btnBackToBoard;

    [Header("Mensajes")]
    [TextArea] public string successMessage = "¡Felicitaciones! 🎉\n¡Lo hiciste súper bien!";
    [TextArea]
    public string[] tryAgainMessages =
    {
        "Casi casi 😊\n¡Inténtalo otra vez!",
        "Uy, no era ese.\n¡Tú puedes!",
        "No te rindas 💪\n¡Prueba otra opción!"
    };

    int[] _choices;
    int _correctIndex;
    bool _answeredCorrectly;

    void Awake()
    {
        if (panelRoot == null) panelRoot = gameObject;

        // Autofill de labels si no los arrastras manualmente
        if (choiceLabels == null || choiceLabels.Length != choiceButtons.Length)
        {
            choiceLabels = new TextMeshProUGUI[choiceButtons.Length];
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                choiceLabels[i] = choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
            }
        }

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            int idx = i;
            choiceButtons[i].onClick.AddListener(() => OnChoicePressed(idx));
        }

        if (btnBackToBoard != null)
            btnBackToBoard.onClick.AddListener(HideInstant);

        HideInstant();
    }

    public void Show()
    {
        if (canvasRoot != null && !canvasRoot.activeSelf)
            canvasRoot.SetActive(true);

        panelRoot.SetActive(true);

        LoadFromGameState();
        RefreshUI();
    }

    public void HideInstant()
    {
        panelRoot.SetActive(false);

        // Si quieres apagar todo el canvas al cerrar:
        if (canvasRoot != null)
            canvasRoot.SetActive(false);
    }

    void LoadFromGameState()
    {
        _answeredCorrectly = false;

        if (GameState.I != null && GameState.I.aiChoices != null && GameState.I.aiChoices.Length == 4)
        {
            _choices = GameState.I.aiChoices;
            _correctIndex = GameState.I.aiCorrectIndex;
        }
        else
        {
            _choices = new int[] { 1, 2, 3, 4 };
            _correctIndex = 0;
        }

        if (_correctIndex < 0 || _correctIndex > 3) _correctIndex = 0;
    }

    void RefreshUI()
    {
        if (txtTitle != null)
            txtTitle.text = "¿Cuál es tu respuesta?";

        if (txtFeedback != null)
            txtFeedback.text = "";

        for (int i = 0; i < 4; i++)
        {
            if (choiceLabels[i] != null)
                choiceLabels[i].text = _choices[i].ToString();

            choiceButtons[i].interactable = true;
            choiceButtons[i].gameObject.SetActive(true);
        }
    }

    void OnChoicePressed(int index)
    {
        if (_answeredCorrectly) return;

        if (index == _correctIndex)
        {
            _answeredCorrectly = true;

            if (txtFeedback != null)
                txtFeedback.text = successMessage;

            for (int i = 0; i < 4; i++)
                choiceButtons[i].interactable = false;

            // (Opcional) podrías auto-cerrar luego de 1-2s si quieres
        }
        else
        {
            choiceButtons[index].interactable = false;

            if (txtFeedback != null && tryAgainMessages.Length > 0)
            {
                int r = Random.Range(0, tryAgainMessages.Length);
                txtFeedback.text = tryAgainMessages[r];
            }
        }
    }
}
