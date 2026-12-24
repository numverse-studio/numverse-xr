using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoardStepsUI : MonoBehaviour
{
    [Header("Inicio")]
    [Tooltip("Si está activo, los pasos se inician automáticamente en Start(). Para SCN_Board con onboarding, debe estar desactivado.")]
    public bool autoStart = false;

    [Header("Referencias de UI")]
    [Tooltip("Muestra 'Paso X de N'")]
    public TextMeshProUGUI txtStepNumber;

    [Tooltip("Texto del contenido del paso")]
    public TextMeshProUGUI txtStepBody;

    [Header("Dots de paginación")]
    public Transform dotsRoot;
    public GameObject dotPrefab;
    public Color dotInactiveColor = new Color(1f, 1f, 1f, 0.35f);
    public Color dotActiveColor = Color.white;
    public float activeDotScale = 1.4f;

    [Header("Botones")]
    public Button btnPrev;
    public Button btnNext;

    [Header("Animación de escritura")]
    [Tooltip("Caracteres por segundo (0 = sin animación).")]
    public float charsPerSecond = 40f;

    private string[] _steps;
    private int _currentIndex;
    private Coroutine _typingCo;
    private bool _initialized;

    /// <summary>Verdadero mientras el texto del paso se escribe letra por letra.</summary>
    public bool IsTyping { get; private set; }

    void Awake()
    {
        if (btnPrev != null)
            btnPrev.onClick.AddListener(OnPrevClicked);

        if (btnNext != null)
            btnNext.onClick.AddListener(OnNextClicked);
    }

    void Start()
    {
        if (autoStart)
            InitializeAndPlayFromStart();
        else
            ResetVisuals();
    }

    void OnDisable()
    {
        StopTyping();
    }

    void OnDestroy()
    {
        if (btnPrev != null)
            btnPrev.onClick.RemoveListener(OnPrevClicked);

        if (btnNext != null)
            btnNext.onClick.RemoveListener(OnNextClicked);
    }

    // --------------------------------------------------------------------
    // API pública para que BoardOnboardingManager controle cuándo iniciar
    // --------------------------------------------------------------------

    public void InitializeAndPlayFromStart()
    {
        LoadStepsFromGameState();

        BuildDots();

        _currentIndex = 0;
        _initialized = true;

        ShowStep(_currentIndex, instant: false);

        Debug.Log("[BoardStepsUI] Pasos inicializados desde el inicio.");
    }

    public void ResetVisuals()
    {
        StopTyping();

        _initialized = false;
        _currentIndex = 0;

        if (txtStepNumber != null)
            txtStepNumber.text = "";

        if (txtStepBody != null)
            txtStepBody.text = "";

        if (btnPrev != null)
            btnPrev.interactable = false;

        if (btnNext != null)
            btnNext.interactable = false;

        ClearDots();
    }

    public void ReplayCurrentStep()
    {
        if (!_initialized)
        {
            InitializeAndPlayFromStart();
            return;
        }

        ShowStep(_currentIndex, instant: false);
    }

    // --------------------------------------------------------------------
    // Carga de datos
    // --------------------------------------------------------------------

    void LoadStepsFromGameState()
    {
        if (GameState.I != null && GameState.I.aiSteps != null && GameState.I.aiSteps.Length > 0)
        {
            _steps = GameState.I.aiSteps;
        }
        else
        {
            _steps = new string[]
            {
                "No tengo pasos para este ejercicio todavía. Intenta volver a capturar el problema."
            };
        }
    }

    // --------------------------------------------------------------------
    // UI principal
    // --------------------------------------------------------------------

    void BuildDots()
    {
        if (dotsRoot == null || dotPrefab == null)
            return;

        ClearDots();

        if (_steps == null)
            return;

        for (int i = 0; i < _steps.Length; i++)
        {
            Instantiate(dotPrefab, dotsRoot);
        }

        UpdateDots();
    }

    void ClearDots()
    {
        if (dotsRoot == null)
            return;

        for (int i = dotsRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(dotsRoot.GetChild(i).gameObject);
        }
    }

    void ShowStep(int index, bool instant)
    {
        if (_steps == null || _steps.Length == 0)
            return;

        _currentIndex = Mathf.Clamp(index, 0, _steps.Length - 1);

        if (txtStepNumber != null)
        {
            if (_steps.Length == 1)
                txtStepNumber.text = "Paso único";
            else
                txtStepNumber.text = $"Paso {_currentIndex + 1} de {_steps.Length}";
        }

        if (txtStepBody != null)
        {
            StopTyping();
            _typingCo = StartCoroutine(TypeTextCoroutine(_steps[_currentIndex], instant));
        }

        UpdateDots();
        UpdateButtons();
    }

    IEnumerator TypeTextCoroutine(string fullText, bool instant)
    {
        if (txtStepBody == null)
            yield break;

        if (string.IsNullOrEmpty(fullText))
        {
            txtStepBody.text = "";
            yield break;
        }

        if (instant || charsPerSecond <= 0f)
        {
            txtStepBody.text = fullText;
            txtStepBody.ForceMeshUpdate();
            yield break;
        }

        txtStepBody.text = "";
        txtStepBody.ForceMeshUpdate();

        float delay = 1f / charsPerSecond;
        IsTyping = true;

        for (int i = 0; i < fullText.Length; i++)
        {
            txtStepBody.text = fullText.Substring(0, i + 1);
            txtStepBody.ForceMeshUpdate();

            yield return new WaitForSeconds(delay);
        }

        txtStepBody.text = fullText;
        txtStepBody.ForceMeshUpdate();

        IsTyping = false;
        _typingCo = null;
    }

    void StopTyping()
    {
        IsTyping = false;
        if (_typingCo != null)
        {
            StopCoroutine(_typingCo);
            _typingCo = null;
        }
    }

    void UpdateDots()
    {
        if (dotsRoot == null)
            return;

        for (int i = 0; i < dotsRoot.childCount; i++)
        {
            Transform dot = dotsRoot.GetChild(i);
            Image img = dot.GetComponent<Image>();

            if (img == null)
                continue;

            bool isActive = (i == _currentIndex);

            img.color = isActive ? dotActiveColor : dotInactiveColor;
            dot.localScale = isActive ? Vector3.one * activeDotScale : Vector3.one;
        }
    }

    void UpdateButtons()
    {
        if (_steps == null || _steps.Length == 0)
        {
            if (btnPrev != null) btnPrev.interactable = false;
            if (btnNext != null) btnNext.interactable = false;
            return;
        }

        if (btnPrev != null)
            btnPrev.interactable = (_currentIndex > 0);

        if (btnNext != null)
            btnNext.interactable = (_currentIndex < _steps.Length - 1);
    }

    // --------------------------------------------------------------------
    // Eventos de botones
    // --------------------------------------------------------------------

    void OnPrevClicked()
    {
        if (!_initialized)
            InitializeAndPlayFromStart();

        if (_currentIndex <= 0)
            return;

        ShowStep(_currentIndex - 1, instant: false);
    }

    void OnNextClicked()
    {
        if (!_initialized)
            InitializeAndPlayFromStart();

        if (_steps == null || _currentIndex >= _steps.Length - 1)
            return;

        ShowStep(_currentIndex + 1, instant: false);
    }
}