using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LogoutButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Escena de login a la que volver")]
    public string loginSceneName = "SCN_Login";

    [Header("Mantener presionado")]
    [Tooltip("Segundos que hay que mantener presionado para cerrar la sesión.")]
    public float holdSeconds = 2f;
    public TMP_Text label;
    [TextArea] public string idleText = "Cerrar sesión\n(mantén presionado)";
    [TextArea] public string holdingText = "No sueltes...";

    private Button button;
    private bool _holding;
    private float _held;

    void Awake()
    {
        button = GetComponent<Button>();
        if (label == null) label = GetComponentInChildren<TMP_Text>(true);
    }

    void OnEnable()
    {
        // Si por error el botón está en la escena de login, ocultarlo
        var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (active == loginSceneName) gameObject.SetActive(false);

        CancelHold();
    }

    void OnDisable() => CancelHold();

    void Update()
    {
        if (!_holding) return;

        _held += Time.unscaledDeltaTime;
        if (_held < holdSeconds) return;

        CancelHold();
        Logout();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;

        _holding = true;
        _held = 0f;
        if (label != null) label.text = holdingText;
    }

    public void OnPointerUp(PointerEventData eventData) => CancelHold();

    public void OnPointerExit(PointerEventData eventData) => CancelHold();

    private void CancelHold()
    {
        _holding = false;
        _held = 0f;
        if (label != null) label.text = idleText;
    }

    private void Logout()
    {
        // (Opcional) aquí podrías llamar a tu backend /auth/logout

        // 1) limpiar sesión
        AuthUIManager.ClearSession();

        // 2) volver a login SIN destruir SYS_Persistent
        if (SceneFlow.I != null)
            _ = SceneFlow.I.SwapContent(loginSceneName);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(loginSceneName);

        Debug.Log("[LogoutButton] Sesión cerrada → SCN_Login");
    }
}
