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

    [Header("Colores")]
    public Color normalColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    private List<OfflineExercise> exercises;
    private int currentIndex = 0;
    private bool isWaitingNext = false;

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
            var colors = btn.colors;
            colors.normalColor = normalColor;
            btn.colors = colors;
        }

        OfflineExercise ex = exercises[currentIndex];
        txtStatement.text = ex.statement;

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
            if (correctClip != null && audioSource != null)
                audioSource.PlayOneShot(correctClip);

            // Pasar a la siguiente pregunta
            isWaitingNext = true;
            currentIndex++;

            // Pequeño delay antes de mostrar la siguiente (para que se vea el color)
            Invoke(nameof(ShowCurrentExercise), 0.7f);
        }
        else
        {
            if (errorClip != null && audioSource != null)
                audioSource.PlayOneShot(errorClip);
            // NO pasamos a la siguiente, solo se marca en rojo
        }
    }
}
