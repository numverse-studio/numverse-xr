using UnityEngine;
using UnityEngine.UI;

public class AvatarCard : MonoBehaviour
{
    [Header("Identificador")]
    [SerializeField] public string avatarId = "boy"; // "boy" | "girl"

    [Header("Refs visuales")]
    [SerializeField] private Button button;           // Button del avatar (puede estar en este GO o en un hijo)
    [SerializeField] private Image imageAvatar;       // Image_Avatar (sprite del personaje)
    [SerializeField] private GameObject checkOverlay; // Check_Overlay (contiene Dim + Check_badge)

    [Header("Opcional")]
    [SerializeField] private Image dimOverlay;        // Dim (Image) dentro de Check_Overlay, opcional
    [SerializeField] private Color selectedTint = Color.white;
    [SerializeField] private Color unselectedTint = Color.white;

    // Se inyecta desde SelectionController
    [HideInInspector] public SelectionController controller;

    private void OnValidate()
    {
        // Auto-wire en editor si falta algo
        if (button == null) button = GetComponent<Button>();
        if (button == null) button = GetComponentInChildren<Button>(true);
        if (imageAvatar == null) imageAvatar = GetComponentInChildren<Image>(true);

        if (checkOverlay == null)
        {
            var t = transform.Find("Check_Overlay");
            if (t != null) checkOverlay = t.gameObject;
        }
        if (dimOverlay == null && checkOverlay != null)
        {
            var dim = checkOverlay.transform.Find("Dim")?.GetComponent<Image>();
            if (dim != null) dimOverlay = dim;
        }
    }

    private void Awake()
    {
        // Intento extra de auto-wire en runtime
        if (button == null) button = GetComponent<Button>();
        if (button == null) button = GetComponentInChildren<Button>(true);

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
        }
        else
        {
            Debug.LogWarning($"[AvatarCard] No se encontró Button en '{name}'. Asigna 'button' en el Inspector.");
        }

        // Estado inicial: no seleccionado
        SetSelected(false);
        if (checkOverlay != null) checkOverlay.SetActive(false);
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
        Debug.Log($"[AvatarCard] Click en '{name}' (avatarId={avatarId})");
        if (controller != null)
        {
            controller.SelectAvatar(this);
        }
        else
        {
            Debug.LogWarning($"[AvatarCard] Sin controller asignado en '{name}'. ¿Asignaste SelectionController.avatarBoy/girl?");
        }
    }

    public void SetSelected(bool isSelected)
    {
        if (checkOverlay != null) checkOverlay.SetActive(isSelected);
        if (dimOverlay != null) dimOverlay.enabled = isSelected;

        if (imageAvatar != null)
            imageAvatar.color = isSelected ? selectedTint : unselectedTint;
    }

    // Helpers por si prefieres setear desde Inspector
    public void SetCheckOverlay(GameObject go) => checkOverlay = go;
    public void SetImageAvatar(Image img) => imageAvatar = img;
    public void SetDim(Image img) => dimOverlay = img;
}
