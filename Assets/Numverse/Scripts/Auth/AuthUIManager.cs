using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;                 // InputField + Text (Legacy)
using UnityEngine.SceneManagement;    // (solo si necesitas algo puntual, no lo usamos para navegación)

// =====================================================
// AuthUIManager
// -----------------------------------------------------
// Gestiona login, registro y verificación del perfil,
// incluyendo selección del grado si no se ha definido.
// Compatible con SceneFlow y GameState persistente.
// =====================================================

public class AuthUIManager : MonoBehaviour
{
    [Header("Backend")]
    [Tooltip("URL base de tu FastAPI (sin / al final). Ej: https://xxxx.ngrok-free.app")]
    public string baseUrl = "http://127.0.0.1:8000";

    [Tooltip("Timeout de requests en segundos")]
    public int timeoutSeconds = 15;

    [Header("Login UI")]
    public InputField inputEmail;
    public InputField inputPassword;
    public Text txtStatus;

    [Header("Register UI (opcional)")]
    public InputField inputEmail_R;
    public InputField inputPassword_R;
    public InputField inputConfirm_R;

    // ====== Modelos JSON mínimos ======
    [System.Serializable]
    private class Req { public string email; public string password; }

    [System.Serializable]
    private class TokenResp
    {
        public string access_token;
        public string token_type;
        public int expires_in;
        public string refresh_token;
        public string uid;
    }
    // ===================================

    void Start()
    {
        // Si ya existe sesión, verificamos si tiene grado
        if (HasSession())
        {
            var uid = PlayerPrefs.GetString("uid", "");
            if (GameState.I != null)
                GameState.I.userId = uid;

            SetStatus("Sesión activa. UID: " + uid);
            EnsureGradeAndContinue();
        }
    }

    // ================== BOTONES ==================
    public void OnClickLogin()
    {
        var email = (inputEmail ? inputEmail.text.Trim() : "");
        var pass = (inputPassword ? inputPassword.text : "");

        if (!IsValidEmail(email)) { SetStatus("Correo inválido."); return; }
        if (pass.Length < 6) { SetStatus("Contraseña muy corta."); return; }

        SetStatus("Ingresando...");
        StartCoroutine(PostAuth("/auth/login", email, pass));
    }

    public void OnClickRegister()
    {
        if (!inputEmail_R || !inputPassword_R || !inputConfirm_R)
        {
            SetStatus("UI de registro no configurada.");
            return;
        }

        var email = inputEmail_R.text.Trim();
        var pass = inputPassword_R.text;
        var conf = inputConfirm_R.text;

        if (!IsValidEmail(email)) { SetStatus("Correo inválido."); return; }
        if (pass.Length < 6) { SetStatus("La contraseña debe tener al menos 6 caracteres."); return; }
        if (pass != conf) { SetStatus("Las contraseñas no coinciden."); return; }

        SetStatus("Creando cuenta...");
        StartCoroutine(PostAuth("/auth/register", email, pass));
    }

    public void OnClickLogout()
    {
        ClearSession();
        SetStatus("Sesión cerrada.");
        // Si usas overlays o quieres volver al login:
        // _ = SceneFlow.I.SwapContent("SCN_Login");
    }
    // =============================================


    // ================== NETWORK ==================
    private IEnumerator PostAuth(string path, string email, string pass)
    {
        var baseTrim = string.IsNullOrEmpty(baseUrl) ? "" : baseUrl.TrimEnd('/');
        var url = baseTrim + path;

        var payload = JsonUtility.ToJson(new Req { email = email, password = pass });
        using var req = new UnityWebRequest(url, "POST");
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(payload);
        req.uploadHandler = new UploadHandlerRaw(bytes);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = Mathf.Max(5, timeoutSeconds);

        yield return req.SendWebRequest();

        // Network/HTTP errors
        if (req.result != UnityWebRequest.Result.Success)
        {
            SetStatus("Error de red: " + req.error);
            yield break;
        }
        if (req.responseCode >= 400)
        {
            SetStatus("Error del servidor: " + req.responseCode + " → " + req.downloadHandler.text);
            yield break;
        }

        TokenResp resp = null;
        try { resp = JsonUtility.FromJson<TokenResp>(req.downloadHandler.text); }
        catch { /* JSON inválido */ }

        if (resp == null || string.IsNullOrEmpty(resp.access_token))
        {
            SetStatus("Respuesta inválida del servidor.");
            yield break;
        }

        SaveSession(resp);
        SetStatus("Login correcto.");

        // 🔹 Flujo unificado → verifica grado
        EnsureGradeAndContinue();
    }
    // =============================================


    // ================== PERFIL / GRADO ==================
    private void EnsureGradeAndContinue()
    {
        // Configura el baseUrl del cliente de perfil
        ProfileClient.BaseUrl = baseUrl;

        StartCoroutine(ProfileClient.NeedsSetup((ns) =>
        {
            if (ns != null && ns.needs_setup)
            {
                // Falta avatar o grado → mandar a onboarding
                _ = SceneFlow.I.SwapContent("SCN_ProfileSetup");
            }
            else
            {
                // Todo correcto → ir a captura
                _ = SceneFlow.I.SwapContent("SCN_Capture");
            }
        },
        (err) =>
        {
            Debug.LogWarning("[Profile Guard] " + err);
            // Fallback amigable si hay problema de red
            _ = SceneFlow.I.SwapContent("SCN_Capture");
        }));
    }




    // ====================================================


    // ================== HELPERS ==================
    private void SetStatus(string msg)
    {
        if (txtStatus) txtStatus.text = msg;
        Debug.Log(msg);
    }

    private static bool IsValidEmail(string e) =>
        !string.IsNullOrEmpty(e) &&
        System.Text.RegularExpressions.Regex.IsMatch(e, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    // ================== SESSION ==================
    private void SaveSession(TokenResp t)
    {
        PlayerPrefs.SetString("access_token", t.access_token);
        PlayerPrefs.SetString("refresh_token", t.refresh_token ?? "");
        PlayerPrefs.SetString("uid", t.uid ?? "");

        long now = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long expAt = now + Mathf.Max(0, t.expires_in - 30);
        PlayerPrefs.SetString("access_expires_at", expAt.ToString());
        PlayerPrefs.Save();

        if (GameState.I != null)
            GameState.I.userId = t.uid ?? "";
    }

    public static string GetAccessToken() => PlayerPrefs.GetString("access_token", "");
    public static string GetRefreshToken() => PlayerPrefs.GetString("refresh_token", "");

    public static bool IsAccessTokenExpired()
    {
        var s = PlayerPrefs.GetString("access_expires_at", "0");
        if (!long.TryParse(s, out long expAt)) return true;
        long now = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        return now >= expAt;
    }

    public static bool HasSession() =>
        !string.IsNullOrEmpty(PlayerPrefs.GetString("access_token", ""));

    public static void ClearSession()
    {
        PlayerPrefs.DeleteKey("access_token");
        PlayerPrefs.DeleteKey("uid");
    }
    // =============================================

    // ================== MODO OFFLINE (con pantalla de carga 5s) ==================
    public void OnClickOfflineMode()
    {
        ClearSession();
        PlayerPrefs.SetInt("offline_mode", 1);
        PlayerPrefs.Save();

        SetStatus("Entrando en modo offline...");

        if (SceneFlow.I != null)
        {
            // 1) Muestra inmediatamente la escena de carga
            _ = SceneFlow.I.SwapContent("SCN_LoadingOffline");

            // 2) Espera 5s desde un objeto persistente (SceneFlow) y luego cambia a la escena offline
            SceneFlow.I.StartCoroutine(LoadOfflineAfterDelay(5f));
        }
        else
        {
            Debug.LogError("SceneFlow no disponible. Evita usar SceneManager con tu flujo actual.");
        }
    }

    private IEnumerator LoadOfflineAfterDelay(float delaySeconds)
    {
        yield return new WaitForSecondsRealtime(delaySeconds);

        if (SceneFlow.I != null)
            _ = SceneFlow.I.SwapContent("SCN_Offline_Setup");
    }
}
