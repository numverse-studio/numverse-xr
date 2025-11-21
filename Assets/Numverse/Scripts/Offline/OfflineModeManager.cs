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

    [Header("Animación de botones")]
    [Tooltip("Animadores de pop para cada botón de opción (mismo orden que optionButtons).")]
    public ButtonPopAnimator[] optionButtonAnimators;

    [Header("GIFs de error")]
    public GameObject[] wrongGifObjects; // 4 elementos, uno por cada botón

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
        // Confetti: obtener PS si existe
        if (confettiObject != null)
        {
            confettiPS = confettiObject.GetComponent<ParticleSystem>();
            // Si quieres que empiece apagado en runtime, desactiva el GO en el editor,
            // no lo apagamos aquí para no cortar la simulación.
        }

        // Obtener el grado seleccionado
        OfflineGrade grade = OfflineRuntimeState.GetGrade();

        // Cargar ejercicios de la base offline (ya te devuelve 5 aleatorios)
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
            if (txtStatement != null)
            {
                txtStatement.gameObject.SetActive(true);
                txtStatement.text = "¡Muy bien! Has completado todos los ejercicios.";
            }

            foreach (var btn in optionButtons)
            {
                btn.gameObject.SetActive(false);
            }
            return;
        }

        isWaitingNext = false;

        // Reactivar texto de la pregunta
        if (txtStatement != null)
            txtStatement.gameObject.SetActive(true);

        // Resetear botones
        for (int i = 0; i < optionButtons.Length; i++)
        {
            Button btn = optionButtons[i];
            btn.gameObject.SetActive(true);
            btn.interactable = true;

            // Reset ColorBlock
            var colors = btn.colors;
            colors.normalColor = normalColor;
            btn.colors = colors;

            // Reset color visual inmediato
            if (btn.targetGraphic != null)
                btn.targetGraphic.color = normalColor;
        }

        // Apagar todos los GIF de error
        if (wrongGifObjects != null)
        {
            for (int i = 0; i < wrongGifObjects.Length; i++)
            {
                if (wrongGifObjects[i] != null)
                    wrongGifObjects[i].SetActive(false);
            }
        }

        // Obtener ejercicio y mostrar enunciado
        OfflineExercise ex = exercises[currentIndex];

        if (questionAnimator != null)
        {
            questionAnimator.ShowText(ex.statement);
        }
        else if (txtStatement != null)
        {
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

        // Lanzar animación de pop de los botones
        if (optionButtonAnimators != null && optionButtonAnimators.Length == optionButtons.Length)
        {
            for (int i = 0; i < optionButtonAnimators.Length; i++)
            {
                if (optionButtonAnimators[i] != null)
                {
                    optionButtonAnimators[i].PlayPop();
                }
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

        // Cambiar color visual inmediato del botón clicado
        if (clickedButton.targetGraphic != null)
        {
            clickedButton.targetGraphic.color = isCorrect ? correctColor : wrongColor;
        }

        if (isCorrect)
        {
            // Sonido correcto (si hay)
            if (correctClip != null && audioSource != null)
                audioSource.PlayOneShot(correctClip);

            // Reproducir confetti si lo tienes configurado
            PlayConfetti();

            // Ocultar botones
            foreach (var btn in optionButtons)
            {
                btn.interactable = false;
                btn.gameObject.SetActive(false);
            }

            // Ocultar también el texto de la pregunta
            if (txtStatement != null)
                txtStatement.gameObject.SetActive(false);

            // Preparar para siguiente pregunta
            isWaitingNext = true;
            currentIndex++;

            // Mostrar la siguiente pregunta después de 'nextQuestionDelay' segundos
            Invoke(nameof(GoToNextQuestion), nextQuestionDelay);
        }
        else
        {
            if (errorClip != null && audioSource != null)
                audioSource.PlayOneShot(errorClip);

            // Bloquear el botón incorrecto
            clickedButton.interactable = false;

            // Encender el GIF de error debajo de este botón
            if (wrongGifObjects != null && index < wrongGifObjects.Length)
            {
                wrongGifObjects[index].SetActive(true);
            }
        }
    }

    private void GoToNextQuestion()
    {
        ShowCurrentExercise();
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

        if (confettiPS != null)
        {
            // Reiniciar correctamente sin apagar el GO
            confettiPS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            confettiPS.Clear(true);
            confettiPS.time = 0f;
            confettiPS.Play(true);
        }
    }
}
