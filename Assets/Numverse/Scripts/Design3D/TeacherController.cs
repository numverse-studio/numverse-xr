using System.Collections;
using UnityEngine;

/// <summary>
/// Mueve al profesor 3D según lo que pasa en SCN_Board: saluda, señala, explica, espera y celebra.
/// Solo escucha a BoardOnboardingManager y BoardStepsUI; no cambia el flujo ni la pizarra.
/// </summary>
public class TeacherController : MonoBehaviour
{
    [Header("Escena")]
    public BoardOnboardingManager onboarding;
    public BoardStepsUI steps;

    [Header("Animación")]
    public RuntimeAnimatorController animations;
    public float blend = 0.25f;
    [Tooltip("Cada cuántos segundos hace un gesto mientras el niño resuelve.")]
    public float idleGestureEvery = 14f;

    static readonly int Idle = Animator.StringToHash("Reposo");
    static readonly int Greet = Animator.StringToHash("Saludo");
    static readonly int PointExercise = Animator.StringToHash("SenalaEjercicio");
    static readonly int PointBoard = Animator.StringToHash("SenalaPizarra");
    static readonly int Explain = Animator.StringToHash("Explica");
    static readonly int CountFingers = Animator.StringToHash("CuentaConDedos");
    static readonly int Ask = Animator.StringToHash("Pregunta");
    static readonly int Celebrate = Animator.StringToHash("Celebra");
    static readonly int Encourage = Animator.StringToHash("Anima");

    Animator _animator;
    Coroutine _routine;
    bool _busy;
    bool _wasTyping;
    float _quiet;

    void Awake()
    {
        _animator = GetComponentInChildren<Animator>(true);
        if (_animator == null || animations == null)
        {
            Debug.LogWarning("[TeacherController] Falta el Animator del modelo o el controlador de animaciones.");
            enabled = false;
            return;
        }

        _animator.runtimeAnimatorController = animations;
        _animator.applyRootMotion = false;
    }

    void OnEnable()
    {
        if (onboarding == null) return;
        onboarding.StateChanged += OnStateChanged;
        OnStateChanged(onboarding.CurrentState);
    }

    void OnDisable()
    {
        if (onboarding != null) onboarding.StateChanged -= OnStateChanged;
    }

    void OnStateChanged(BoardOnboardingState state)
    {
        switch (state)
        {
            case BoardOnboardingState.Arrival: Play(Greet, 1); break;
            case BoardOnboardingState.FocusCapturedExercise: Play(PointExercise, 1); break;
            case BoardOnboardingState.FocusBoard: Play(PointBoard, 1); break;
            case BoardOnboardingState.FocusAssistantPanel: Play(Explain, 1); break;
            case BoardOnboardingState.ChooseAnswer: Play(Ask, 1); break;
            case BoardOnboardingState.FeedbackCorrect: Play(Celebrate, 2); break;
            case BoardOnboardingState.FeedbackWrong: Play(Encourage, 1); break;
            case BoardOnboardingState.Explanation: Play(CountFingers, 1); break;
            default: Rest(); break;
        }
    }

    void Update()
    {
        // Habla mientras el texto del paso se escribe.
        bool typing = steps != null && steps.IsTyping;
        if (typing != _wasTyping)
        {
            _wasTyping = typing;
            if (!_busy) CrossFade(typing ? Explain : Idle);
        }

        _quiet = typing || _busy ? 0f : _quiet + Time.deltaTime;
        if (_quiet > idleGestureEvery)
        {
            _quiet = 0f;
            Play(CountFingers, 1);
        }
    }

    void Play(int clip, int times)
    {
        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(PlayRoutine(clip, times));
    }

    void Rest()
    {
        if (_routine != null) StopCoroutine(_routine);
        _busy = false;
        CrossFade(_wasTyping ? Explain : Idle);
    }

    IEnumerator PlayRoutine(int clip, int times)
    {
        _busy = true;
        for (int i = 0; i < times; i++)
        {
            CrossFade(clip);
            yield return new WaitForSeconds(blend);
            yield return null;
            float length = _animator.GetCurrentAnimatorStateInfo(0).length;
            yield return new WaitForSeconds(Mathf.Max(0.1f, length - blend));
        }

        _busy = false;
        _routine = null;
        CrossFade(_wasTyping ? Explain : Idle);
    }

    void CrossFade(int clip)
    {
        _animator.CrossFadeInFixedTime(clip, blend, 0, 0f);
    }
}
