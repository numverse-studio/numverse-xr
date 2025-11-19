using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OfflineModeManager : MonoBehaviour
{
    [Header("UI de Preguntas")]
    public TextMeshProUGUI txtStatement;
    public Button[] optionButtons; // tamaño 4

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip errorClip;
    public AudioClip correctClip; // opcional

    [Header("Animación de texto")]
    public QuestionTextAnimator questionAnimator;

    [Header("Colores")]
    public Color normalColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    [Header("Confetti FX")]
    [Tooltip("Objeto del confetti ya colocado en la escena (Particle System).")]
    public GameObject confettiObject;
    public float nextQuestionDelay = 3f;

    private List<OfflineExercise> exercises;
    private int currentIndex = 0;
    private bool isWaitingNext = false;
    private ParticleSystem confettiPS;

    private void Start()
    {
        

        // Obtener el grado seleccionado
        OfflineGrade grade = OfflineRuntimeState.GetGrade();

        // Cargar ejercicios de la base offline
        exercises = OfflineExerciseDatabase.GetExercisesForGrade(grade);

        // Configurar listeners de los 4 botones
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int capturedIndex = i;
            optionButtons[i].onClick.AddListener(() => OnOptionClicked(capturedIndex));
        }

        ShowCurrentExercise();
    }

    private void ShowCurrentExercise()
    {
        if (currentIndex < 0 || currentIndex >= exercises.Count)
        {
            // Se acabaron las preguntas
            txtStatement.text = "¡Muy bien! Has completado todos los ejercicios.";
            foreach (var btn in optionButtons)
            {
                btn.gameObject.SetActive(false);
            }
            return;
        }

        isWaitingNext = false;

        // Resetear colores
        foreach (var btn in optionButtons)
        {
            btn.gameObject.SetActive(true);
            btn.interactable = true;

            var colors = btn.colors;
            colors.normalColor = normalColor;
            btn.colors = colors;
        }

        OfflineExercise ex = exercises[currentIndex];

        if (questionAnimator != null)
        {
            questionAnimator.ShowText(ex.statement);
        }
        else
        {
            // Fallback por si no se asignó el animador
            txtStatement.text = ex.statement;
        }

        // Asignar textos de las 4 opciones
        for (int i = 0; i < optionButtons.Length; i++)
        {
            TextMeshProUGUI txt = optionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null && i < ex.options.Length)
            {
                txt.text = ex.options[i];
            }
        }
    }

    private void OnOptionClicked(int index)
    {
        if (isWaitingNext)
            return;

        OfflineExercise ex = exercises[currentIndex];
        bool isCorrect = (index == ex.correctIndex);

        Button clickedButton = optionButtons[index];

        // Cambiar color del botón presionado
        var colors = clickedButton.colors;
        colors.normalColor = isCorrect ? correctColor : wrongColor;
        clickedButton.colors = colors;

        // Reproducir sonido
        if (isCorrect)
        {
            // Sonido correcto (si hay)
            if (correctClip != null && audioSource != null)
                audioSource.PlayOneShot(correctClip);


            // Aquí debes llamar PlayConfetti()
            PlayConfetti();

            // Pasar a la siguiente pregunta
            isWaitingNext = true;
            currentIndex++;

            // Ocultar botones durante el delay
            foreach (var btn in optionButtons)
            {
                btn.gameObject.SetActive(false);
            }

            // Mostrar la siguiente pregunta después de 'nextQuestionDelay' segundos
            Invoke(nameof(GoToNextQuestion), nextQuestionDelay);
        }
        else
        {
            if (errorClip != null && audioSource != null)
                audioSource.PlayOneShot(errorClip);
            // NO pasamos a la siguiente, solo se marca en rojo
            // Permitir que vuelva a intentar la misma pregunta
            foreach (var btn in optionButtons)
            {
                btn.interactable = true;
            }
        }
    }

    private void PlayConfetti()
    {
        if (confettiObject == null)
            return;

        // Asegurar que el GO esté encendido
        if (!confettiObject.activeSelf)
            confettiObject.SetActive(true);

        if (confettiPS == null)
            confettiPS = confettiObject.GetComponent<ParticleSystem>();

        // Reiniciar correctamente sin apagar el GameObject
        confettiPS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        confettiPS.Clear(true);
        confettiPS.time = 0f;

        confettiPS.Play(true);
    }

    private void GoToNextQuestion()
    {
        ShowCurrentExercise();
    }
}
