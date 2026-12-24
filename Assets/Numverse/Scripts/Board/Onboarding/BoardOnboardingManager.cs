using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoardOnboardingManager : MonoBehaviour
{
    [Header("Estado actual")]
    [SerializeField] private BoardOnboardingState currentState = BoardOnboardingState.None;

    [Header("Configuración general")]
    public bool playOnStart = true;

    [Tooltip("Tiempo para mostrar el mensaje inicial.")]
    public float arrivalDuration = 3.0f;

    [Tooltip("Tiempo para guiar la mirada hacia el ejercicio capturado.")]
    public float focusExerciseDuration = 5.0f;

    [Tooltip("Tiempo para guiar la mirada hacia la pizarra.")]
    public float focusBoardDuration = 5.0f;

    [Tooltip("Tiempo para guiar la mirada hacia el panel derecho de pasos IA.")]
    public float focusAssistantPanelDuration = 4.0f;

    [Tooltip("Tiempo que permanece el mensaje correcto antes de mostrar explicación.")]
    public float afterCorrectDelay = 2.0f;

    [Header("Canvas temporal de onboarding")]
    [Tooltip("Canvas completo que existe solo durante el onboarding.")]
    public GameObject onboardingGuideRoot;

    [Tooltip("Fader del canvas temporal completo de onboarding.")]
    public CanvasGroupFader onboardingGuideFader;

    [Tooltip("Fader SOLO del fondo oscuro del Canvas_OnboardingGuide. Asignar Panel_BackdropDimmer.")]
    public CanvasGroupFader onboardingBackdropFader;

    [Tooltip("Tiempo de fade al cerrar el onboarding.")]
    public float onboardingGuideFadeOutDuration = 0.45f;

    [Tooltip("Pequeña espera para evitar que el mismo click/gatillo de Comenzar dibuje en la pizarra.")]
    public float inputReleaseDelayAfterStart = 0.15f;

    [Header("Intensidad del oscuro por paso")]
    [Range(0f, 1f)] public float backdropAlphaArrival = 0.45f;
    [Range(0f, 1f)] public float backdropAlphaFocusExercise = 0.38f;
    [Range(0f, 1f)] public float backdropAlphaFocusBoard = 0.22f;
    [Range(0f, 1f)] public float backdropAlphaFocusAssistantPanel = 0.22f;
    [Range(0f, 1f)] public float backdropAlphaReadyToSolve = 0.30f;

    [Range(0f, 1f)] public float rightDimmerAlphaArrival = 0.42f;
    [Range(0f, 1f)] public float rightDimmerAlphaFocusExercise = 0.42f;
    [Range(0f, 1f)] public float rightDimmerAlphaFocusBoard = 0.35f;
    [Range(0f, 1f)] public float rightDimmerAlphaFocusAssistantPanel = 0.08f;
    [Range(0f, 1f)] public float rightDimmerAlphaReadyToSolve = 0.12f;

    [Tooltip("Duración de los cambios suaves entre niveles de oscuro.")]
    public float dimmerTransitionDuration = 0.45f;

    [Header("Oscurecimiento del panel derecho")]
    [Tooltip("Panel oscuro temporal que cubre Canvas_Right durante el onboarding.")]
    public GameObject rightPanelDimmerRoot;

    [Tooltip("Fader del panel oscuro de Canvas_Right.")]
    public CanvasGroupFader rightPanelDimmerFader;

    [Header("Textos guía")]
    public TextMeshProUGUI txtMission;
    public TextMeshProUGUI txtInstruction;
    public TextMeshProUGUI txtAssistantSpeech;

    [TextArea] public string msgArrival = "¡Listo! Ya traje tu ejercicio.";
    [TextArea] public string msgFocusExercise = "Primero mira tu ejercicio.";
    [TextArea] public string msgFocusBoard = "Ahora resuélvelo en la pizarra.";
    [TextArea] public string msgFocusAssistantPanel = "Mira el panel de ayuda.";
    [TextArea] public string msgReadyToSolve = "Toca Comenzar cuando estés listo.";
    [TextArea] public string msgSolving = "Tu misión: resuelve el ejercicio.";
    [TextArea] public string msgChooseAnswer = "Elige la respuesta que encontraste.";
    [TextArea] public string msgCorrect = "¡Muy bien!";
    [TextArea] public string msgWrong = "Casi. Intenta otra vez.";
    [TextArea] public string msgExplanation = "Ahora revisemos el paso a paso.";

    [Header("Instrucciones secundarias")]
    [TextArea] public string instructionArrival = "Vamos a revisar el ejercicio que capturaste.";
    [TextArea] public string instructionFocusExercise = "Mira el panel donde aparece tu ejercicio.";
    [TextArea] public string instructionFocusBoard = "Usa la pizarra para resolverlo paso a paso.";
    [TextArea] public string instructionFocusAssistantPanel = "Aquí aparecerán las pistas de la IA para ayudarte.";
    [TextArea] public string instructionReady = "Cuando estés listo, presiona Comenzar.";

    [Header("Roots / Paneles")]
    [Tooltip("Panel de pasos del lado derecho.")]
    public GameObject panelStepsRoot;

    [Tooltip("Controlador de pasos IA que escribe la explicación letra por letra.")]
    public BoardStepsUI boardStepsUI;

    [Tooltip("Canvas completo del popup de alternativas.")]
    public GameObject canvasQuizPopupRoot;

    [Header("Botones")]
    [Tooltip("Botón Comenzar del Canvas_OnboardingGuide.")]
    public Button btnStart;

    [Tooltip("GameObject raíz del botón Comenzar.")]
    public GameObject btnStartRoot;

    [Tooltip("Botón Terminé el ejercicio del Canvas_Right.")]
    public Button btnImDone;

    [Tooltip("GameObject raíz del botón Terminé el ejercicio.")]
    public GameObject btnImDoneRoot;

    [Tooltip("Botón de ayuda, si existe.")]
    public Button btnHelp;

    [Tooltip("GameObject raíz del botón de ayuda, si existe.")]
    public GameObject btnHelpRoot;

    [Header("Objetos extra")]
    [Tooltip("Objetos que se ocultan durante onboarding y reaparecen al empezar a resolver.")]
    public GameObject[] extraObjectsHiddenUntilSolving;

    [Header("Popup de alternativas")]
    public AlternativesPanel alternativesPanel;

    [Header("Dibujo / interacción")]
    public ControllerRayPainter controllerRayPainter;
    public PencilDrawer pencilDrawer;

    [Header("Highlights")]
    public UIHighlightPulse capturedExerciseHighlight;
    public UIHighlightPulse boardHighlight;

    [Tooltip("Highlight del StepCard / nubesita donde la IA mostrará los pasos.")]
    public UIHighlightPulse assistantPanelHighlight;

    public UIHighlightPulse doneButtonHighlight;
    public UIHighlightPulse popupHighlight;

    [Header("Atenuación de elementos secundarios")]
    [Tooltip("Opcional. Puede quedar vacío porque usamos Canvas_OnboardingGuide y Panel_RightDimmer.")]
    public CanvasGroupFader[] dimDuringIntro;

    [Range(0.1f, 1f)]
    public float dimmedAlpha = 0.45f;

    private Coroutine _introCoroutine;
    private Coroutine _feedbackCoroutine;
    private Coroutine _startSolvingCoroutine;
    private Coroutine _openAlternativesCoroutine;
    private Coroutine _startStepsCoroutine;

    private bool _closingPopupForExplanation;
    private bool _stepsStartedThisSession;

    /// <summary>Avisa cada cambio de estado (lo usa el profesor 3D para animarse).</summary>
    public event System.Action<BoardOnboardingState> StateChanged;
    public BoardOnboardingState CurrentState => currentState;

    void Awake()
    {
        if (boardStepsUI == null && panelStepsRoot != null)
            boardStepsUI = panelStepsRoot.GetComponentInChildren<BoardStepsUI>(true);

        if (btnStart != null)
            btnStart.onClick.AddListener(OnStartPressed);

        if (btnImDone != null)
            btnImDone.onClick.AddListener(OnDonePressed);

        if (btnHelp != null)
            btnHelp.onClick.AddListener(OnHelpPressed);

        if (alternativesPanel != null)
        {
            alternativesPanel.CorrectAnswerSelected += OnCorrectAnswerSelected;
            alternativesPanel.WrongAnswerSelected += OnWrongAnswerSelected;
            alternativesPanel.PanelClosed += OnAlternativesPanelClosed;
        }
    }

    void Start()
    {
        if (playOnStart)
            StartInitialOnboarding();
    }

    void OnDestroy()
    {
        if (btnStart != null)
            btnStart.onClick.RemoveListener(OnStartPressed);

        if (btnImDone != null)
            btnImDone.onClick.RemoveListener(OnDonePressed);

        if (btnHelp != null)
            btnHelp.onClick.RemoveListener(OnHelpPressed);

        if (alternativesPanel != null)
        {
            alternativesPanel.CorrectAnswerSelected -= OnCorrectAnswerSelected;
            alternativesPanel.WrongAnswerSelected -= OnWrongAnswerSelected;
            alternativesPanel.PanelClosed -= OnAlternativesPanelClosed;
        }
    }

    public void StartInitialOnboarding()
    {
        if (_introCoroutine != null)
            StopCoroutine(_introCoroutine);

        _introCoroutine = StartCoroutine(InitialOnboardingCoroutine());
    }

    IEnumerator InitialOnboardingCoroutine()
    {
        PrepareInitialScene();

        SetState(BoardOnboardingState.Arrival);
        SetOnboardingDimmers(backdropAlphaArrival, rightDimmerAlphaArrival, true);
        SetMission(msgArrival);
        SetInstruction(instructionArrival);
        SetAssistantSpeech(msgArrival);
        yield return new WaitForSeconds(arrivalDuration);

        SetState(BoardOnboardingState.FocusCapturedExercise);
        SetOnboardingDimmers(backdropAlphaFocusExercise, rightDimmerAlphaFocusExercise);
        SetMission(msgFocusExercise);
        SetInstruction(instructionFocusExercise);
        SetAssistantSpeech(msgFocusExercise);

        SetActive(panelStepsRoot, false);
        SetHighlight(capturedExerciseHighlight, true);
        SetHighlight(boardHighlight, false);
        SetHighlight(assistantPanelHighlight, false);
        yield return new WaitForSeconds(focusExerciseDuration);

        SetState(BoardOnboardingState.FocusBoard);
        SetOnboardingDimmers(backdropAlphaFocusBoard, rightDimmerAlphaFocusBoard);
        SetMission(msgFocusBoard);
        SetInstruction(instructionFocusBoard);
        SetAssistantSpeech(msgFocusBoard);

        SetHighlight(capturedExerciseHighlight, false);
        SetHighlight(boardHighlight, true);
        SetHighlight(assistantPanelHighlight, false);
        yield return new WaitForSeconds(focusBoardDuration);

        SetState(BoardOnboardingState.FocusAssistantPanel);
        SetOnboardingDimmers(backdropAlphaFocusAssistantPanel, rightDimmerAlphaFocusAssistantPanel);
        SetMission(msgFocusAssistantPanel);
        SetInstruction(instructionFocusAssistantPanel);
        SetAssistantSpeech(msgFocusAssistantPanel);

        SetActive(panelStepsRoot, true);

        if (boardStepsUI != null)
            boardStepsUI.ResetVisuals();

        SetHighlight(capturedExerciseHighlight, false);
        SetHighlight(boardHighlight, false);
        SetHighlight(assistantPanelHighlight, true);
        yield return new WaitForSeconds(focusAssistantPanelDuration);

        SetState(BoardOnboardingState.ReadyToSolve);
        SetOnboardingDimmers(backdropAlphaReadyToSolve, rightDimmerAlphaReadyToSolve);
        SetMission(msgReadyToSolve);
        SetInstruction(instructionReady);
        SetAssistantSpeech(msgReadyToSolve);

        SetActive(panelStepsRoot, true);
        SetHighlight(capturedExerciseHighlight, false);
        SetHighlight(boardHighlight, false);
        SetHighlight(assistantPanelHighlight, false);

        SetActive(btnStartRoot, true);
        SetButtonInteractable(btnStart, true);
    }

    void PrepareInitialScene()
    {
        _closingPopupForExplanation = false;
        _stepsStartedThisSession = false;

        SetActive(onboardingGuideRoot, true);

        if (onboardingGuideFader != null)
            onboardingGuideFader.Show(instant: true);

        if (onboardingBackdropFader != null)
            onboardingBackdropFader.ShowVisual(true, backdropAlphaArrival);

        SetActive(rightPanelDimmerRoot, true);

        if (rightPanelDimmerFader != null)
            rightPanelDimmerFader.ShowVisual(true, rightDimmerAlphaArrival);

        SetActive(panelStepsRoot, false);
        SetActive(canvasQuizPopupRoot, false);

        if (boardStepsUI != null)
            boardStepsUI.ResetVisuals();

        SetActive(btnStartRoot, false);
        SetActive(btnImDoneRoot, false);
        SetActive(btnHelpRoot, false);

        SetObjectsActive(extraObjectsHiddenUntilSolving, false);

        SetDrawingEnabled(false);

        ClearHighlights();
        DimIntroElements(true);

        Debug.Log("[BoardOnboarding] Escena preparada para onboarding.");
    }

    void OnStartPressed()
    {
        if (currentState != BoardOnboardingState.ReadyToSolve)
        {
            Debug.LogWarning("[BoardOnboarding] Btn_Start presionado fuera de ReadyToSolve. Estado actual: " + currentState);
            return;
        }

        if (_startSolvingCoroutine != null)
            StopCoroutine(_startSolvingCoroutine);

        _startSolvingCoroutine = StartCoroutine(StartSolvingAfterClosingGuide());
    }

    IEnumerator StartSolvingAfterClosingGuide()
    {
        SetButtonInteractable(btnStart, false);

        ClearHighlights();

        if (onboardingBackdropFader != null)
            onboardingBackdropFader.HideVisual(false);

        if (onboardingGuideFader != null)
        {
            onboardingGuideFader.FadeTo(
                0f,
                false,
                false,
                onboardingGuideFadeOutDuration
            );
        }

        if (rightPanelDimmerFader != null)
            rightPanelDimmerFader.HideVisual(false);

        yield return new WaitForSeconds(onboardingGuideFadeOutDuration);

        SetActive(onboardingGuideRoot, false);
        SetActive(rightPanelDimmerRoot, false);

        yield return new WaitForSeconds(inputReleaseDelayAfterStart);

        EnterSolvingState();
    }

    void EnterSolvingState()
    {
        SetState(BoardOnboardingState.Solving);

        SetMission(msgSolving);
        SetInstruction("");
        SetAssistantSpeech("Cuando termines, toca el botón Terminé.");

        SetActive(panelStepsRoot, true);

        if (!_stepsStartedThisSession)
        {
            if (_startStepsCoroutine != null)
                StopCoroutine(_startStepsCoroutine);

            _startStepsCoroutine = StartCoroutine(StartBoardStepsAfterPanelIsVisible());
        }

        SetActive(btnStartRoot, false);
        SetActive(btnImDoneRoot, true);
        SetActive(btnHelpRoot, true);

        SetObjectsActive(extraObjectsHiddenUntilSolving, true);

        SetButtonInteractable(btnImDone, true);
        SetButtonInteractable(btnHelp, true);

        SetDrawingEnabled(true);

        DimIntroElements(false);
        ClearHighlights();

        if (doneButtonHighlight != null)
            StartCoroutine(TemporaryHighlight(doneButtonHighlight, 2.0f));

        Debug.Log("[BoardOnboarding] Modo resolución iniciado.");
    }

    IEnumerator StartBoardStepsAfterPanelIsVisible()
    {
        yield return null;

        if (boardStepsUI != null)
        {
            boardStepsUI.InitializeAndPlayFromStart();
            _stepsStartedThisSession = true;

            Debug.Log("[BoardOnboarding] BoardStepsUI iniciado después del onboarding.");
        }
        else
        {
            Debug.LogWarning("[BoardOnboarding] boardStepsUI no está asignado.");
        }
    }

    void OnDonePressed()
    {
        if (currentState != BoardOnboardingState.Solving)
        {
            Debug.LogWarning("[BoardOnboarding] Btn_ImDone presionado fuera de Solving. Estado actual: " + currentState);
            OnHelpPressed();
            return;
        }

        SetState(BoardOnboardingState.ChooseAnswer);

        SetMission(msgChooseAnswer);
        SetInstruction("");
        SetAssistantSpeech(msgChooseAnswer);

        SetDrawingEnabled(false);
        SetButtonInteractable(btnImDone, false);

        ClearHighlights();

        if (_openAlternativesCoroutine != null)
            StopCoroutine(_openAlternativesCoroutine);

        _openAlternativesCoroutine = StartCoroutine(OpenAlternativesAfterInputRelease());
    }

    IEnumerator OpenAlternativesAfterInputRelease()
    {
        yield return new WaitForSeconds(inputReleaseDelayAfterStart);

        if (alternativesPanel != null)
        {
            alternativesPanel.Show();
            Debug.Log("[BoardOnboarding] Popup de alternativas mostrado.");
        }
        else
        {
            Debug.LogWarning("[BoardOnboarding] alternativesPanel no está asignado.");
        }

        if (popupHighlight != null)
            popupHighlight.SetHighlighted(true);
    }

    void OnHelpPressed()
    {
        if (currentState == BoardOnboardingState.Solving)
        {
            SetAssistantSpeech("Primero resuelve. Cuando acabes, toca Terminé.");

            if (doneButtonHighlight != null)
                StartCoroutine(TemporaryHighlight(doneButtonHighlight, 2.0f));
        }
        else if (currentState == BoardOnboardingState.ChooseAnswer ||
                 currentState == BoardOnboardingState.FeedbackWrong)
        {
            SetAssistantSpeech("Toca una alternativa. Si no estás seguro, vuelve a la pizarra.");
        }
        else
        {
            SetAssistantSpeech("Mira el elemento que está brillando.");
        }
    }

    void OnCorrectAnswerSelected()
    {
        SetState(BoardOnboardingState.FeedbackCorrect);

        SetMission(msgCorrect);
        SetInstruction("");
        SetAssistantSpeech("Excelente. Ahora veremos la explicación.");

        SetHighlight(popupHighlight, false);

        if (_feedbackCoroutine != null)
            StopCoroutine(_feedbackCoroutine);

        _feedbackCoroutine = StartCoroutine(GoToExplanationAfterDelay());
    }

    IEnumerator GoToExplanationAfterDelay()
    {
        yield return new WaitForSeconds(afterCorrectDelay);

        _closingPopupForExplanation = true;

        if (alternativesPanel != null)
            alternativesPanel.HideInstant();

        _closingPopupForExplanation = false;

        SetState(BoardOnboardingState.Explanation);

        SetActive(panelStepsRoot, true);
        SetActive(btnImDoneRoot, false);
        SetActive(btnHelpRoot, false);

        SetDrawingEnabled(false);
        ClearHighlights();

        SetMission(msgExplanation);
        SetInstruction("");
        SetAssistantSpeech(msgExplanation);

        Debug.Log("[BoardOnboarding] Explicación paso a paso iniciada.");
    }

    void OnWrongAnswerSelected(int wrongIndex)
    {
        SetState(BoardOnboardingState.FeedbackWrong);

        SetMission(msgWrong);
        SetInstruction("");
        SetAssistantSpeech("No pasa nada. Prueba otra opción.");

        if (popupHighlight != null)
            popupHighlight.SetHighlighted(true);
    }

    void OnAlternativesPanelClosed()
    {
        if (_closingPopupForExplanation)
            return;

        if (currentState == BoardOnboardingState.ChooseAnswer ||
            currentState == BoardOnboardingState.FeedbackWrong)
        {
            EnterSolvingState();
        }
    }

    void SetOnboardingDimmers(float backdropAlpha, float rightAlpha, bool instant = false)
    {
        backdropAlpha = Mathf.Clamp01(backdropAlpha);
        rightAlpha = Mathf.Clamp01(rightAlpha);

        if (onboardingBackdropFader != null)
        {
            if (instant)
                onboardingBackdropFader.ShowVisual(true, backdropAlpha);
            else
                onboardingBackdropFader.FadeVisualTo(backdropAlpha, dimmerTransitionDuration);
        }

        if (rightPanelDimmerFader != null)
        {
            if (instant)
                rightPanelDimmerFader.ShowVisual(true, rightAlpha);
            else
                rightPanelDimmerFader.FadeVisualTo(rightAlpha, dimmerTransitionDuration);
        }
    }

    void SetState(BoardOnboardingState newState)
    {
        currentState = newState;
        Debug.Log("[BoardOnboarding] Estado: " + currentState);
        StateChanged?.Invoke(currentState);
    }

    void SetMission(string text)
    {
        if (txtMission != null)
            txtMission.text = text;
    }

    void SetInstruction(string text)
    {
        if (txtInstruction != null)
            txtInstruction.text = text;
    }

    void SetAssistantSpeech(string text)
    {
        if (txtAssistantSpeech != null)
            txtAssistantSpeech.text = text;
    }

    void SetDrawingEnabled(bool enabled)
    {
        if (controllerRayPainter != null)
            controllerRayPainter.enabled = enabled;

        if (pencilDrawer != null)
            pencilDrawer.enabled = enabled;
    }

    void SetActive(GameObject go, bool active)
    {
        if (go != null)
            go.SetActive(active);
    }

    void SetButtonInteractable(Button button, bool interactable)
    {
        if (button != null)
            button.interactable = interactable;
    }

    void SetHighlight(UIHighlightPulse highlight, bool active)
    {
        if (highlight != null)
            highlight.SetHighlighted(active);
    }

    void ClearHighlights()
    {
        SetHighlight(capturedExerciseHighlight, false);
        SetHighlight(boardHighlight, false);
        SetHighlight(assistantPanelHighlight, false);
        SetHighlight(doneButtonHighlight, false);
        SetHighlight(popupHighlight, false);
    }

    IEnumerator TemporaryHighlight(UIHighlightPulse highlight, float duration)
    {
        if (highlight == null)
            yield break;

        highlight.SetHighlighted(true);
        yield return new WaitForSeconds(duration);
        highlight.SetHighlighted(false);
    }

    void DimIntroElements(bool dim)
    {
        if (dimDuringIntro == null)
            return;

        foreach (var fader in dimDuringIntro)
        {
            if (fader == null)
                continue;

            if (dim)
                fader.Dim(dimmedAlpha, false);
            else
                fader.Restore();
        }
    }

    void SetObjectsActive(GameObject[] objects, bool active)
    {
        if (objects == null)
            return;

        foreach (var obj in objects)
        {
            if (obj != null)
                obj.SetActive(active);
        }
    }
}