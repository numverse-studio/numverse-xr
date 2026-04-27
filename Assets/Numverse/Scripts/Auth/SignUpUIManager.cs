using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class SignUpUIManager : MonoBehaviour
{
    [Header("Backend")]
    public string baseUrl = "http://127.0.0.1:8000";
    public int timeoutSeconds = 15;

    [Header("Sign Up UI")]
    public InputField inputName;
    public InputField inputEmail;
    public InputField inputPassword;
    public InputField inputConfirmPassword;
    public Text txtStatus;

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
        string name = inputName ? inputName.text.Trim() : "";
        string email = inputEmail ? inputEmail.text.Trim() : "";
        string password = inputPassword ? inputPassword.text : "";
        string confirm = inputConfirmPassword ? inputConfirmPassword.text : "";

        if (string.IsNullOrEmpty(name))
        {
            SetStatus("Ingresa tu nombre");
            return;
        }

        if (!IsValidEmail(email))
        {
            SetStatus("Ingresa un correo válido.");
            return;
        }

        if (password.Length < 6)
        {
            SetStatus("La contraseña debe tener al menos 6 caracteres.");
            return;
        }

        if (password != confirm)
        {
            SetStatus("Las contraseñas no coinciden.");
            return;
        }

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

    if (req.result != UnityWebRequest.Result.Success)
    {
        SetStatus("No se pudo conectar con el servidor.");
        Debug.LogError(req.error);
        yield break;
    }

    if (req.responseCode >= 400)
    {
        SetStatus("No se pudo crear la cuenta.");
        Debug.LogWarning(req.downloadHandler.text);
        yield break;
    }

    TokenResp resp = null;

    try
    {
        resp = JsonUtility.FromJson<TokenResp>(req.downloadHandler.text);
    }
    catch
    {
        SetStatus("Respuesta inválida del servidor.");
        yield break;
    }

    if (resp == null || string.IsNullOrEmpty(resp.access_token))
    {
        SetStatus("Cuenta creada, pero no se recibió sesión.");
        yield break;
    }

    SaveSession(resp);

    SetStatus("Cuenta creada correctamente 🎉");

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