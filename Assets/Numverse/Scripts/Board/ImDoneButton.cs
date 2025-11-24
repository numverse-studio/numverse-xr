using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ImDoneButton : MonoBehaviour
{
    [Header("Referencia al panel script")]
    [Tooltip("Arrastra aquí el Panel_AlternativesPopup (donde está AlternativesPanel).")]
    public AlternativesPanel alternativesPanel;

    Button _btn;
    bool _opening;

    void Awake()
    {
        _btn = GetComponent<Button>();
        _btn.onClick.AddListener(OnClickDone);
    }

    void OnClickDone()
    {
        if (_opening) return; // evita doble disparo
        if (alternativesPanel == null)
        {
            Debug.LogWarning("[ImDoneButton] No asignaste alternativesPanel.");
            return;
        }

        _opening = true;
        StartCoroutine(ShowNextFrame());
    }

    IEnumerator ShowNextFrame()
    {
        // Espera 1 frame para que XR suelte el input
        yield return null;

        alternativesPanel.Show();
        Debug.Log("[ImDoneButton] Mostrando popup de alternativas.");

        _opening = false;
    }
}
