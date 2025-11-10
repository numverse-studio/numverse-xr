using UnityEngine;
using UnityEngine.SceneManagement;

public class OfflineUIManager : MonoBehaviour
{
    [Tooltip("Nombre exacto de la escena de login registrada en SceneFlow")]
    public string loginSceneName = "SCN_Login";

    // Llamado desde el botón
    public void OnClickReturnToLogin()
    {
        Debug.Log("[OfflineUIManager] Regresando al login...");

        // Limpia modo offline
        PlayerPrefs.DeleteKey("offline_mode");
        PlayerPrefs.Save();

        // Usa SceneFlow para cambiar de escena sin romper el flujo persistente
        if (SceneFlow.I != null)
        {
            _ = SceneFlow.I.SwapContent(loginSceneName);
        }
        else
        {
            Debug.LogWarning("SceneFlow no encontrado, usando LoadScene como fallback.");
            UnityEngine.SceneManagement.SceneManager.LoadScene(loginSceneName);
        }
    }
}
