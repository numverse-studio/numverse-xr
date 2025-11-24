using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoardStepsUI : MonoBehaviour
{
    [Header("Referencias de UI")]
    [Tooltip("Muestra 'Paso X de N'")]
    public TextMeshProUGUI txtStepNumber;

    [Tooltip("Texto del contenido del paso")]
    public TextMeshProUGUI txtStepBody;

    [Header("Dots de paginación")]
    public Transform dotsRoot;          // objeto Dots
    public GameObject dotPrefab;        // hijo Dot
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

    void Awake()
    {
        if (btnPrev) btnPrev.onClick.AddListener(OnPrevClicked);
        if (btnNext) btnNext.onClick.AddListener(OnNextClicked);
    }

    void Start()
    {
        // Obtener pasos desde GameState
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

        BuildDots();
        _currentIndex = 0;
        ShowStep(_currentIndex, instant: false);
    }

    void OnDestroy()
    {
        if (btnPrev) btnPrev.onClick.RemoveListener(OnPrevClicked);
        if (btnNext) btnNext.onClick.RemoveListener(OnNextClicked);
    }

    // --------- UI PRINCIPAL ---------

    void BuildDots()
    {
        if (!dotsRoot || !dotPrefab) return;

        // Limpiar dots anteriores
        for (int i = dotsRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(dotsRoot.GetChild(i).gameObject);
        }

        // Crear uno por paso
        for (int i = 0; i < _steps.Length; i++)
        {
            Instantiate(dotPrefab, dotsRoot);
        }
    }

    void ShowStep(int index, bool instant)
    {
        if (_steps == null || _steps.Length == 0) return;

        _currentIndex = Mathf.Clamp(index, 0, _steps.Length - 1);

        // Actualizar texto de cabecera
        if (txtStepNumber)
        {
            if (_steps.Length == 1)
                txtStepNumber.text = "Paso único";
            else
                txtStepNumber.text = $"Paso {_currentIndex + 1} de {_steps.Length}";
        }

        // Actualizar cuerpo (con animación)
        if (txtStepBody)
        {
            if (_typingCo != null) StopCoroutine(_typingCo);
            _typingCo = StartCoroutine(TypeTextCoroutine(_steps[_currentIndex], instant));
        }

        // Actualizar dots
        UpdateDots();

        // Habilitar / deshabilitar botones
        if (btnPrev) btnPrev.interactable = (_currentIndex > 0);
        if (btnNext) btnNext.interactable = (_currentIndex < _steps.Length - 1);
    }

    IEnumerator TypeTextCoroutine(string fullText, bool instant)
    {
        if (instant || charsPerSecond <= 0f)
        {
            txtStepBody.text = fullText;
            yield break;
        }

        txtStepBody.text = string.Empty;
        float delay = 1f / charsPerSecond;

        for (int i = 0; i < fullText.Length; i++)
        {
            txtStepBody.text += fullText[i];
            yield return new WaitForSeconds(delay);
        }
    }

    void UpdateDots()
    {
        if (!dotsRoot) return;

        for (int i = 0; i < dotsRoot.childCount; i++)
        {
            var dot = dotsRoot.GetChild(i);
            var img = dot.GetComponent<Image>();
            if (!img) continue;

            bool isActive = (i == _currentIndex);
            img.color = isActive ? dotActiveColor : dotInactiveColor;
            dot.localScale = isActive ? Vector3.one * activeDotScale : Vector3.one;
        }
    }

    // --------- EVENTOS DE BOTONES ---------

    void OnPrevClicked()
    {
        if (_currentIndex <= 0) return;
        ShowStep(_currentIndex - 1, instant: false);
    }

    void OnNextClicked()
    {
        if (_currentIndex >= _steps.Length - 1) return;
        ShowStep(_currentIndex + 1, instant: false);
    }
}
