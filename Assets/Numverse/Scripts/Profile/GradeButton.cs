using UnityEngine;
using UnityEngine.UI;

public class GradeButton : MonoBehaviour
{
    [Header("Datos")]
    [SerializeField] public int grade = 1; // 1 | 2 | 3

    [Header("Refs visuales")]
    [SerializeField] private Button button;           // Button del grado
    [SerializeField] private GameObject selectedFx;   // Algún highlight (puede ser un borde/imagen). Opcional.

    [Header("Opcional")]
    [SerializeField] private Image bg;                // Si quieres tintar el fondo
    [SerializeField] private Color selectedColor = new Color(0.8f, 1f, 0.8f, 1f);
    [SerializeField] private Color normalColor = Color.white;

    [HideInInspector] public SelectionController controller;

    private void Reset()
    {
        button = GetComponent<Button>();
    }

    private void Awake()
    {
        if (button == null) button = GetComponent<Button>();
        if (button != null) button.onClick.AddListener(OnClick);
        SetSelected(false);
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
        if (controller != null)
            controller.SelectGrade(this);
    }

    public void SetSelected(bool isSelected)
    {
        if (selectedFx != null) selectedFx.SetActive(isSelected);
        if (bg != null) bg.color = isSelected ? selectedColor : normalColor;
    }

    // Helpers
    public void SetSelectedFx(GameObject fx) => selectedFx = fx;
    public void SetBg(Image img) => bg = img;
}
