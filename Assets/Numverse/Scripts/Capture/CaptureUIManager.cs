using UnityEngine;
using TMPro;

public class CaptureUIManager : MonoBehaviour
{
    public TMP_Text txtUID;

    void Start()
    {
        if (PlayerPrefs.HasKey("name"))
        {
            var name = PlayerPrefs.GetString("name", "Usuario");
            if (txtUID) txtUID.text = $"Bienvenido, {name}! 😊";
        }
        else if (PlayerPrefs.HasKey("uid"))
        {
            if (txtUID) txtUID.text = "Bienvenido";
        }
        else
        {
            if (txtUID) txtUID.text = "No autenticado";
            Debug.LogWarning("No hay sesión activa.");
        }
    }
}