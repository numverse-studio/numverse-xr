using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class AlternativesPanel : MonoBehaviour
{
    [Header("Roots")]
    [Tooltip("Canvas padre completo (Canvas_QuizPopup). Opcional pero recomendado.")]
    public GameObject canvasRoot;

    [Tooltip("Panel_AlternativesPopup completo (este GO).")]
    public GameObject panelRoot;

    [Header("Textos")]
    public TextMeshProUGUI txtTitle;
    public TextMeshProUGUI txtEquation;
    public TextMeshProUGUI txtFeedback;

    [Header("Botones de alternativas (4)")]
    public Button[] choiceButtons;
    public TextMeshProUGUI[] choiceLabels;

    [Header("Botón volver a pizarra")]
    public Button btnBackToBoard;

    [Header("Protección de apertura")]
    [Tooltip("Evita que el mismo input que abre el popup lo cierre inmediatamente.")]
    public float inputLockDurationOnShow = 0.45f;

    [Header("Mensajes")]
    [TextArea] public string successMessage = "¡Felicitaciones!\n¡Lo hiciste súper bien!";

    [TextArea]
    public string[] tryAgainMessages =
    {
        "Casi casi\n¡Inténtalo otra vez!",
        "Uy, no era ese.\n¡Tú puedes!",
        "No te rindas\n¡Prueba otra opción!"
    };

    public event Action CorrectAnswerSelected;
    public event Action<int> WrongAnswerSelected;
    public event Action PanelClosed;

    int[] _choices;
    int _correctIndex;
    bool _answeredCorrectly;
    bool _canClose;

    Coroutine _unlockCloseCoroutine;

    void Awake()
    {
        if (panelRoot == null)
            panelRoot = gameObject;

        AutoFillLabels();

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            int idx = i;

            if (choiceButtons[i] != null)
                choiceButtons[i].onClick.AddListener(() => OnChoicePressed(idx));
        }

        if (btnBackToBoard != null)
            btnBackToBoard.onClick.AddListener(OnBackToBoardPressed);

        HideInstantWithoutNotify();
    }

    void OnDestroy()
    {
        if (_unlockCloseCoroutine != null)
            StopCoroutine(_unlockCloseCoroutine);

        if (choiceButtons != null)
        {
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                if (choiceButtons[i] != null)
                    choiceButtons[i].onClick.RemoveAllListeners();
            }
        }

        if (btnBackToBoard != null)
            btnBackToBoard.onClick.RemoveListener(OnBackToBoardPressed);
    }

    void AutoFillLabels()
    {
        if (choiceButtons == null)
            choiceButtons = new Button[0];

        if (choiceLabels == null || choiceLabels.Length != choiceButtons.Length)
        {
            choiceLabels = new TextMeshProUGUI[choiceButtons.Length];

            for (int i = 0; i < choiceButtons.Length; i++)
            {
                if (choiceButtons[i] != null)
                    choiceLabels[i] = choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
            }
        }
    }

    public void Show()
    {
        Debug.Log("[AlternativesPanel] Show() llamado.");

        if (_unlockCloseCoroutine != null)
            StopCoroutine(_unlockCloseCoroutine);

        _canClose = false;

        if (canvasRoot != null)
            canvasRoot.SetActive(true);

        if (panelRoot != null)
            panelRoot.SetActive(true);

        LoadFromGameState();
        RefreshUI();

        _unlockCloseCoroutine = StartCoroutine(UnlockCloseAfterDelay());
    }

    IEnumerator UnlockCloseAfterDelay()
    {
        yield return new WaitForSeconds(inputLockDurationOnShow);

        _canClose = true;

        Debug.Log("[AlternativesPanel] Popup listo. Ya puede cerrarse manualmente.");
    }

    public void HideInstant()
    {
        HideInstantWithoutNotify();
        PanelClosed?.Invoke();
    }

    void HideInstantWithoutNotify()
    {
        _canClose = false;

        if (_unlockCloseCoroutine != null)
        {
            StopCoroutine(_unlockCloseCoroutine);
            _unlockCloseCoroutine = null;
        }

        if (panelRoot != null)
            panelRoot.SetActive(false);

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

        if (_correctIndex < 0 || _correctIndex > 3)
            _correctIndex = 0;
    }

    void RefreshUI()
    {
        if (txtTitle != null)
            txtTitle.text = "¿Cuál es tu respuesta?";

        if (txtEquation != null)
            txtEquation.text = GetEquationText();

        if (txtFeedback != null)
            txtFeedback.text = "";

        for (int i = 0; i < choiceButtons.Length && i < 4; i++)
        {
            if (choiceLabels != null && i < choiceLabels.Length && choiceLabels[i] != null)
                choiceLabels[i].text = _choices[i].ToString();

            if (choiceButtons[i] != null)
            {
                choiceButtons[i].interactable = true;
                choiceButtons[i].gameObject.SetActive(true);
            }
        }

        if (btnBackToBoard != null)
            btnBackToBoard.interactable = true;
    }

    string GetEquationText()
    {
        if (GameState.I == null)
            return "";

        if (!string.IsNullOrWhiteSpace(GameState.I.exerciseEquation))
            return GameState.I.exerciseEquation;

        return "";
    }

    void OnBackToBoardPressed()
    {
        if (!_canClose)
        {
            Debug.Log("[AlternativesPanel] Cierre ignorado porque el popup acaba de abrirse.");
            return;
        }

        HideInstant();
    }

    void OnChoicePressed(int index)
    {
        if (_answeredCorrectly)
            return;

        if (index == _correctIndex)
        {
            _answeredCorrectly = true;

            if (txtFeedback != null)
                txtFeedback.text = successMessage;

            for (int i = 0; i < choiceButtons.Length; i++)
            {
                if (choiceButtons[i] != null)
                    choiceButtons[i].interactable = false;
            }

            if (btnBackToBoard != null)
                btnBackToBoard.interactable = false;

            CorrectAnswerSelected?.Invoke();
        }
        else
        {
            if (index >= 0 && index < choiceButtons.Length && choiceButtons[index] != null)
                choiceButtons[index].interactable = false;

            if (txtFeedback != null && tryAgainMessages != null && tryAgainMessages.Length > 0)
            {
                int r = UnityEngine.Random.Range(0, tryAgainMessages.Length);
                txtFeedback.text = tryAgainMessages[r];
            }

            WrongAnswerSelected?.Invoke(index);
        }
    }
}