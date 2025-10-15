using UnityEngine;

public class LoginUI : MonoBehaviour
{
    // Botón "Ingresar"
    public void OnClickIngresar()
    {
        // Llamada asíncrona sin bloquear el hilo de UI
        _ = SceneFlow.I.SwapContent("SCN_Capture");
    }

    // (Opcional) Botón "Crear cuenta"
    public void OnClickCrearCuenta()
    {
        // _ = SceneFlow.I.SwapContent("SCN_Register");
    }
}
