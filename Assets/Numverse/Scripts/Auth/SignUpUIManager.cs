using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class SignUpUIManager : MonoBehaviour
{
    [Header("Backend")]
    public int timeoutSeconds = 40;

    private string baseUrl => ApiConfig.BaseUrl;

    [Header("Sign Up UI")]
    public InputField inputName;
    public InputField inputEmail;
    public InputField inputPassword;
    public InputField inputConfirmPassword;
    public TMP_Text txtStatus;

    [Tooltip("Se desactivan mientras se crea la cuenta")]
    public Button btnCreateAccount;
    public Button btnBackToLogin;

    const string MsgEmailInUse = "Ese correo ya tiene una cuenta. Toca “Ya tengo cuenta”.";
    const string MsgMaybeCreated = "Puede que tu cuenta ya esté creada. Toca “Ya tengo cuenta” e ingresa.";
    const string MsgCheckData = "Revisa que el nombre y el correo estén bien escritos.";

    private bool _busy;   // hay una cuenta creándose

    [System.Serializable]
    private class RegisterReq
    {
        public string name;
        public string email;
        public string password;
    }

    [System.Serializable]
    private class TokenResp
    {
        public string access_token;
        public string token_type;
        public int expires_in;
        public string refresh_token;
        public string uid;
        public string name; // NUEVO
    }

    public void OnClickCreateAccount()
    {
        // Dos toques seguidos no deben crear la cuenta dos veces
        if (_busy) return;

        string name = inputName ? inputName.text.Trim() : "";
        string email = inputEmail ? inputEmail.text.Trim() : "";
        string password = inputPassword ? inputPassword.text : "";
        string confirm = inputConfirmPassword ? inputConfirmPassword.text : "";

        if (name.Length < 2)
        {
            SetStatus("Ingresa tu nombre, con 2 letras o más.");
            return;
        }

        if (!IsValidEmail(email))
        {
            SetStatus("Ingresa un correo válido.");
            return;
        }

        if (password.Length < 6)
        {
            SetStatus(AuthUIManager.MsgShortPassword);
            return;
        }

        if (password != confirm)
        {
            SetStatus("Las contraseñas no coinciden.");
            return;
        }

        SetBusy(true);
        SetStatus("Creando cuenta...");
        StartCoroutine(Register(name, email, password));
    }

private IEnumerator Register(string name, string email, string password)
{
    string url = baseUrl.TrimEnd('/') + "/auth/register";

    string payload = JsonUtility.ToJson(new RegisterReq
    {
        name = name,
        email = email,
        password = password
    });

    using var req = new UnityWebRequest(url, "POST");

    byte[] bytes = System.Text.Encoding.UTF8.GetBytes(payload);
    req.uploadHandler = new UploadHandlerRaw(bytes);
    req.downloadHandler = new DownloadHandlerBuffer();
    req.SetRequestHeader("Content-Type", "application/json");
    req.timeout = Mathf.Max(5, timeoutSeconds);

    yield return req.SendWebRequest();

    // Sin conexión, tiempo agotado o respuesta 4xx/5xx.
    // La respuesta no se escribe en el registro: puede repetir el nombre, el correo o la contraseña.
    if (req.result != UnityWebRequest.Result.Success)
    {
        Fail(MessageFor(req), $"[SignUp] {req.responseCode} {req.error}");
        yield break;
    }

    TokenResp resp = null;

    try
    {
        resp = JsonUtility.FromJson<TokenResp>(req.downloadHandler.text);
    }
    catch { /* JSON inválido */ }

    if (resp == null || string.IsNullOrEmpty(resp.access_token))
    {
        Fail(MsgMaybeCreated, "[SignUp] Respuesta sin sesión.");
        yield break;
    }

    SaveSession(resp);

    SetStatus("¡Cuenta creada!");

    if (SceneFlow.I != null)
        _ = SceneFlow.I.SwapContent("SCN_ProfileSetup");
}

    public void OnClickBackToLogin()
    {
        if (SceneFlow.I != null)
            _ = SceneFlow.I.SwapContent("SCN_Login");
    }

    private void SaveSession(TokenResp t)
    {
        AuthUIManager.ClearSession();   // por si el niño anterior no cerró sesión

        PlayerPrefs.SetString("access_token", t.access_token);
        PlayerPrefs.SetString("refresh_token", t.refresh_token ?? "");
        PlayerPrefs.SetString("uid", t.uid ?? "");

        if (!string.IsNullOrEmpty(t.name))
            PlayerPrefs.SetString("name", t.name);

        long now = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long expAt = now + Mathf.Max(0, t.expires_in - 30);

        PlayerPrefs.SetString("access_expires_at", expAt.ToString());
        PlayerPrefs.Save();

        if (GameState.I != null)
            GameState.I.userId = t.uid ?? "";
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        if (btnCreateAccount) btnCreateAccount.interactable = !busy;
        if (btnBackToLogin) btnBackToLogin.interactable = !busy;
    }

    // Muestra el mensaje y permite reintentar. El detalle técnico va solo al registro.
    private void Fail(string message, string logMessage)
    {
        SetBusy(false);
        SetStatus(message);
        Debug.LogWarning(logMessage);
    }

    private static string MessageFor(UnityWebRequest req)
    {
        if (AuthUIManager.IsOffline(req)) return AuthUIManager.MsgNoInternet;
        if (req.downloadHandler.text.Contains("EMAIL_ALREADY_IN_USE")) return MsgEmailInUse;
        if (req.responseCode == 400 || req.responseCode == 422) return MsgCheckData;

        // Tiempo agotado o error a mitad: el backend crea la cuenta en el primer paso
        return MsgMaybeCreated;
    }

    private void SetStatus(string msg)
    {
        if (txtStatus != null)
            txtStatus.text = msg;

        Debug.Log("[SignUp] " + msg);
    }

    private static bool IsValidEmail(string email)
    {
        return !string.IsNullOrEmpty(email) &&
               System.Text.RegularExpressions.Regex.IsMatch(
                   email,
                   @"^[^@\s]+@[^@\s]+\.[^@\s]+$"
               );
    }
}