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
    public ButtonPopAnimator[] optionButtonAnimators;

    [Header("GIFs de error")]
    public GameObject[] wrongGifObjects; // 4 elementos

    [Header("Colores")]
    public Color normalColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    [Header("Confetti FX")]
    public GameObject confettiObject;
    public float nextQuestionDelay = 3f;


    [Header("Mensajes motivacionales")]
    public TextMeshProUGUI txtMotivation;

    [Header("Animación final")]
    public GameObject completionAnimationObject;

    private List<OfflineExercise> exercises;
    private int currentIndex = 0;
    private bool isWaitingNext = false;


    private static readonly string[] motivationalPhrases = new[]
    {
        "¡Muy bien por intentarlo, inténtalo otra vez!",
        "Equivocarse es parte de aprender, tú puedes.",
        "No te rindas, cada intento te hace más fuerte.",
        "¡Buen esfuerzo! Prueba otra opción.",
        "Los genios también se equivocan, sigue adelante.",
        "Cada error te acerca a la respuesta correcta.",
        "Respira hondo y vuelve a intentarlo.",
        "Tu cerebro se está ejercitando, ¡sigue así!",
        "Estás haciendo un gran trabajo, no pares ahora.",
        "Una más, tú puedes lograrlo.",
        "Las mates se dominan practicando, vamos una vez más.",
        "Confío en ti, prueba de nuevo!",
        "¡Eso fue un buen intento!",
        "No pasa nada, fallar es avanzar.",
        "Mira bien el problema, tú sabes hacerlo.",
        "Poquito a poquito se llega lejos.",
        "Tu esfuerzo vale mucho, sigue intentando.",
        "Aprender es como un juego, inténtalo otra vez.",
        "¡Te está saliendo muy bien, sigue jugando!",
        "Cada intento suma, vamos por la correcta."
    };

    private ParticleSystem confettiPS;

    private void Start()
    {
        if (confettiObject != null)
            confettiPS = confettiObject.GetComponent<ParticleSystem>();

        if (txtMotivation != null)
            txtMotivation.gameObject.SetActive(false);

        if (completionAnimationObject != null)
            completionAnimationObject.SetActive(false);

        OfflineGrade grade = OfflineRuntimeState.GetGrade();
        exercises = OfflineExerciseDatabase.GetExercisesForGrade(grade);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int capturedIndex = i;
            optionButtons[i].onClick.AddListener(() => OnOptionClicked(capturedIndex));
        }

        ShowCurrentExercise();
    }

    private void ShowCurrentExercise()
    {
        if (currentIndex >= exercises.Count)
        {
            txtStatement.text = "¡Muy bien! Has completado todos los ejercicios.";
            txtStatement.gameObject.SetActive(true);

            foreach (var btn in optionButtons)
                btn.gameObject.SetActive(false);

            if (txtMotivation != null)
                txtMotivation.gameObject.SetActive(false);

            if (completionAnimationObject != null)
                completionAnimationObject.SetActive(true);

            return;
        }

        isWaitingNext = false;

        txtStatement.gameObject.SetActive(true);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            Button btn = optionButtons[i];
            btn.gameObject.SetActive(true);
            btn.interactable = true;

            var colors = btn.colors;
            colors.normalColor = normalColor;
            btn.colors = colors;

            if (btn.targetGraphic != null)
                btn.targetGraphic.color = normalColor;
        }

        if (wrongGifObjects != null)
        {
            foreach (var g in wrongGifObjects)
                if (g != null)
                    g.SetActive(false);
        }

        if (txtMotivation != null)
            txtMotivation.gameObject.SetActive(false);

        OfflineExercise ex = exercises[currentIndex];

        if (questionAnimator != null)
            questionAnimator.ShowText(ex.statement);
        else
            txtStatement.text = ex.statement;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            TextMeshProUGUI txt = optionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null)
                txt.text = ex.options[i];
        }

        if (optionButtonAnimators != null)
            foreach (var anim in optionButtonAnimators)
                if (anim != null)
                    anim.PlayPop();
    }

    private void OnOptionClicked(int index)
    {
        if (isWaitingNext)
            return;

        OfflineExercise ex = exercises[currentIndex];
        bool isCorrect = (index == ex.correctIndex);

        Button clickedButton = optionButtons[index];

        if (clickedButton.targetGraphic != null)
            clickedButton.targetGraphic.color = isCorrect ? correctColor : wrongColor;

        if (isCorrect)
        {
            if (correctClip != null && audioSource != null)
                audioSource.PlayOneShot(correctClip);

            PlayConfetti();

            // NUEVO: YA NO SE OCULTAN LOS BOTONES AL INSTANTE
            foreach (var btn in optionButtons)
                btn.interactable = false;

            if (txtStatement != null)
                txtStatement.gameObject.SetActive(false);

            if (txtMotivation != null)
                txtMotivation.gameObject.SetActive(false);

            isWaitingNext = true;
            currentIndex++;

            // MANTENER BOTÓN VERDE 3s
            Invoke(nameof(GoToNextQuestion), nextQuestionDelay);
        }
        else
        {
            if (errorClip != null && audioSource != null)
                audioSource.PlayOneShot(errorClip);

            clickedButton.interactable = false;

            if (wrongGifObjects != null && index < wrongGifObjects.Length)
                wrongGifObjects[index].SetActive(true);

            // NUEVO  frase motivacional
            if (txtMotivation != null)
            {
                txtMotivation.text = motivationalPhrases[Random.Range(0, motivationalPhrases.Length)];
                txtMotivation.gameObject.SetActive(true);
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

        if (!confettiObject.activeSelf)
            confettiObject.SetActive(true);

        if (confettiPS == null)
            confettiPS = confettiObject.GetComponent<ParticleSystem>();

        if (confettiPS != null)
        {
            confettiPS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            confettiPS.Clear(true);
            confettiPS.time = 0f;
            confettiPS.Play(true);
        }
    }
}
