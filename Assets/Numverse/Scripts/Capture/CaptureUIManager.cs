using UnityEngine;
using UnityEngine.UI;

public class CaptureUIManager : MonoBehaviour
{
    public Text txtUID; // Asigna el Text Legacy desde el Canvas

    void Start()
    {
        if (PlayerPrefs.HasKey("uid"))
        {
            var uid = PlayerPrefs.GetString("uid", "(sin uid)");
            if (txtUID) txtUID.text = $"UID activo: {uid}";
            Debug.Log("UID actual: " + uid);
        }
        else
        {
            if (txtUID) txtUID.text = "No autenticado";
            Debug.LogWarning("No hay sesión activa.");
        }
    }
}
