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

    [Header("Audio")]
    [Tooltip("AudioSource que reproduce los efectos. Si lo dejas vacío, se añade/usa uno en este mismo objeto automáticamente.")]
    public AudioSource audioSource;
    [Tooltip("Sonido al acertar. Arrastra Audio/Board/CorrectAnswer.")]
    public AudioClip correctClip;
    [Tooltip("Sonido al fallar. Arrastra Audio/Board/IncorrectAnswer.")]
    public AudioClip errorClip;

    [Header("Confetti FX")]
    [Tooltip("Objeto con el ParticleSystem de confeti (instancia de PS_Confetti). Se activa y se reproduce al acertar.")]
    public GameObject confettiObject;

    public event Action CorrectAnswerSelected;
    public event Action<int> WrongAnswerSelected;
    public event Action PanelClosed;

    string[] _choices;
    int _correctIndex;
    bool _answeredCorrectly;
    bool _canClose;

    ParticleSystem _confettiPS;

    Coroutine _unlockCloseCoroutine;

    void Awake()
    {
        if (panelRoot == null)
            panelRoot = gameObject;

        AutoFillLabels();

        SetupFeedbackFX();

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

    // Prepara el AudioSource y cachea el ParticleSystem del confeti.
    void SetupFeedbackFX()
    {
        // Si no se asignó un AudioSource en el Inspector, usa el de este objeto o crea uno.
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // Sonido 2D (UI): siempre audible, sin depender de la posición.

        if (confettiObject != null)
            _confettiPS = confettiObject.GetComponent<ParticleSystem>();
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

        StopConfetti();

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
            _choices = new string[] { "1", "2", "3", "4" };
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
                choiceLabels[i].text = _choices[i];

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

            // Sonido de éxito + confeti (igual que en el modo offline).
            PlayClip(correctClip);
            PlayConfetti();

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
            // Sonido de error (igual que en el modo offline).
            PlayClip(errorClip);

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

    // Reproduce un clip puntual si está asignado.
    void PlayClip(AudioClip clip)
    {
        if (clip == null || audioSource == null)
            return;

        audioSource.PlayOneShot(clip);

        // Ducking: baja la música de fondo mientras dura el efecto.
        if (BackgroundMusic.I != null)
            BackgroundMusic.I.Duck(clip.length);
    }

    // Activa y reproduce el confeti desde cero (igual que OfflineModeManager.PlayConfetti).
    void PlayConfetti()
    {
        if (confettiObject == null)
            return;

        if (!confettiObject.activeSelf)
            confettiObject.SetActive(true);

        if (_confettiPS == null)
            _confettiPS = confettiObject.GetComponent<ParticleSystem>();

        if (_confettiPS != null)
        {
            _confettiPS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            _confettiPS.Clear(true);
            _confettiPS.time = 0f;
            _confettiPS.Play(true);
        }
    }

    // Detiene el confeti al cerrar el popup para que no quede colgado.
    void StopConfetti()
    {
        if (_confettiPS != null)
            _confettiPS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
