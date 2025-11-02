using UnityEngine;
using UnityEngine.UI;

public class LogoutButton : MonoBehaviour
{
    [Header("Escena de login a la que volver")]
    public string loginSceneName = "SCN_Login";

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        if (button) button.onClick.AddListener(OnLogoutClicked);
    }

    void OnEnable()
    {
        // Si por error el botón está en la escena de login, ocultarlo
        var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (active == loginSceneName) gameObject.SetActive(false);
    }

    private void OnLogoutClicked()
    {
        // (Opcional) aquí podrías llamar a tu backend /auth/logout

        // 1) limpiar sesión
        PlayerPrefs.DeleteKey("access_token");
        PlayerPrefs.DeleteKey("uid");
        PlayerPrefs.Save();

        // 2) volver a login SIN destruir SYS_Persistent
        if (SceneFlow.I != null)
            _ = SceneFlow.I.SwapContent(loginSceneName);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(loginSceneName);

        Debug.Log("[LogoutButton] Sesión cerrada → SCN_Login");
    }
}
