using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;                 // InputField (Legacy) + Button
using UnityEngine.SceneManagement;    // (solo si necesitas algo puntual, no lo usamos para navegación)

// =====================================================
// AuthUIManager
// -----------------------------------------------------
// Gestiona login y verificación del perfil,
// incluyendo selección del grado si no se ha definido.
// Compatible con SceneFlow y GameState persistente.
// =====================================================

public class AuthUIManager : MonoBehaviour
{
    [Header("Backend")]
    [Tooltip("Timeout de requests en segundos")]
    public int timeoutSeconds = 15;

    private string baseUrl => ApiConfig.BaseUrl;

    [Header("Login UI")]
    public InputField inputEmail;
    public InputField inputPassword;
    public TMP_Text txtStatus;

    [Tooltip("Se desactivan mientras se espera la respuesta del servidor")]
    public Button btnSignIn;
    public Button btnSignUp;

    // Mensajes en pantalla (los usa también SignUpUIManager)
    public const string MsgNoInternet = "No hay conexión. Revisa el internet y prueba otra vez.";
    public const string MsgShortPassword = "La contraseña debe tener al menos 6 caracteres.";
    const string MsgSession = "Tu sesión terminó. Escribe tu correo y contraseña otra vez.";
    const string MsgServer = "El servidor no respondió. Espera un momento y prueba otra vez.";
    const string MsgWrongLogin = "El correo o la contraseña no coinciden. Prueba otra vez.";
    const string MsgTooManyAttempts = "Muchos intentos seguidos. Espera unos minutos.";
    const string MsgCheckEmail = "Revisa que el correo esté bien escrito.";

    private bool _busy;   // hay un ingreso en curso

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
        public string name;
    }
    // ===================================

    void Start()
    {
        // Si ya existe sesión, verificamos si tiene grado
        if (HasSession())
            ContinueSession();
    }

    // Entra con la sesión guardada, sin pedir la contraseña
    private void ContinueSession()
    {
        if (GameState.I != null)
            GameState.I.userId = PlayerPrefs.GetString("uid", "");

        SetBusy(true);
        SetStatus("Ingresando...");
        EnsureGradeAndContinue();
    }

    // ================== BOTONES ==================
    public void OnClickLogin()
    {
        // Dos toques seguidos no deben enviar dos ingresos
        if (_busy) return;

        var email = (inputEmail ? inputEmail.text.Trim() : "");
        var pass = (inputPassword ? inputPassword.text : "");

        // Si falló la revisión del perfil, la sesión sigue guardada: se reintenta con los campos vacíos
        if (email == "" && pass == "" && HasSession()) { ContinueSession(); return; }

        if (!IsValidEmail(email)) { SetStatus(MsgCheckEmail); return; }
        if (pass.Length < 6) { SetStatus(MsgShortPassword); return; }

        SetBusy(true);
        SetStatus("Ingresando...");
        StartCoroutine(PostAuth("/auth/login", email, pass));
    }

    public void OnClickGoToSignUp()
    {
        if (SceneFlow.I != null)
        {
            _ = SceneFlow.I.SwapContent("SCN_Sign_Up");
        }
        else
        {
            Debug.LogError("SceneFlow no disponible. No se puede ir a SCN_Sign_Up.");
        }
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

        // Sin conexión, tiempo agotado o respuesta 4xx/5xx
        if (req.result != UnityWebRequest.Result.Success)
        {
            Fail(MessageFor(req), $"[Login] {req.responseCode} {req.error}");
            yield break;
        }

        TokenResp resp = null;
        try { resp = JsonUtility.FromJson<TokenResp>(req.downloadHandler.text); }
        catch { /* JSON inválido */ }

        if (resp == null || string.IsNullOrEmpty(resp.access_token))
        {
            Fail(MsgServer, "[Login] Respuesta inválida del servidor.");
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
            if (ns.needs_setup)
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
        // Sin confirmar el grado no se pasa a la captura: la IA lo usa para explicar
        (err) => Fail(MessageFor(err), "[Profile Guard] " + err)));
    }




    // ====================================================


    // ================== HELPERS ==================
    private void SetBusy(bool busy)
    {
        _busy = busy;
        if (btnSignIn) btnSignIn.interactable = !busy;
        if (btnSignUp) btnSignUp.interactable = !busy;
    }

    // Muestra el mensaje y permite reintentar. El detalle técnico va solo al registro.
    private void Fail(string message, string logMessage)
    {
        SetBusy(false);
        SetStatus(message);
        Debug.LogWarning(logMessage);
    }

    // Unity avisa el tiempo agotado también como ConnectionError
    public static bool IsOffline(UnityWebRequest req) =>
        req.result == UnityWebRequest.Result.ConnectionError && req.error != "Request timeout";

    private static string MessageFor(ApiError err) =>
        err == ApiError.NoInternet ? MsgNoInternet :
        err == ApiError.SessionEnded ? MsgSession : MsgServer;

    private static string MessageFor(UnityWebRequest req)
    {
        if (IsOffline(req)) return MsgNoInternet;
        if (req.responseCode == 422) return MsgCheckEmail;

        // El backend responde 401 con el motivo que da Firebase
        var body = req.downloadHandler.text;
        if (body.Contains("TOO_MANY_ATTEMPTS")) return MsgTooManyAttempts;
        if (body.Contains("INVALID_LOGIN_CREDENTIALS") || body.Contains("INVALID_PASSWORD") ||
            body.Contains("EMAIL_NOT_FOUND")) return MsgWrongLogin;

        return MsgServer;
    }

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
        ClearSession();   // por si el niño anterior no cerró sesión

        PlayerPrefs.SetString("uid", t.uid ?? "");

        if (!string.IsNullOrEmpty(t.name))
            PlayerPrefs.SetString("name", t.name);

        SaveTokens(t);

        if (GameState.I != null)
            GameState.I.userId = t.uid ?? "";
    }

    private static void SaveTokens(TokenResp t)
    {
        PlayerPrefs.SetString("access_token", t.access_token);
        if (!string.IsNullOrEmpty(t.refresh_token))
            PlayerPrefs.SetString("refresh_token", t.refresh_token);

        long now = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long expAt = now + Mathf.Max(0, t.expires_in - 30);
        PlayerPrefs.SetString("access_expires_at", expAt.ToString());
        PlayerPrefs.Save();
    }

    // Renueva la sesión si ya venció (dura 15 minutos) o si force = true.
    // La usan el login, el perfil y la captura.
    public static IEnumerator EnsureValidSession(System.Action<ApiError> onDone, bool force = false)
    {
        if (!force && !IsAccessTokenExpired()) { onDone(ApiError.None); yield break; }

        var refresh = GetRefreshToken();
        if (string.IsNullOrEmpty(refresh))
        {
            Debug.LogWarning("[Session] No hay refresh_token guardado.");
            PlayerPrefs.DeleteKey("access_token");
            onDone(ApiError.SessionEnded);
            yield break;
        }

        using var req = new UnityWebRequest(ApiConfig.BaseUrl.TrimEnd('/') + "/auth/refresh", "POST");
        var payload = "{\"refresh_token\":\"" + refresh + "\"}";
        req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(payload));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = ProfileClient.TimeoutSeconds;

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            // La respuesta no se escribe en el registro: puede repetir el refresh_token
            Debug.LogWarning($"[Session] No se pudo renovar: {req.responseCode} {req.error}");

            // Solo se borra la sesión si el servidor la rechazó. Si no hubo internet, se puede reintentar.
            bool rejected = req.responseCode >= 400 && req.responseCode < 500;
            if (rejected) PlayerPrefs.DeleteKey("access_token");
            onDone(rejected ? ApiError.SessionEnded : IsOffline(req) ? ApiError.NoInternet : ApiError.Server);
            yield break;
        }

        TokenResp resp = null;
        try { resp = JsonUtility.FromJson<TokenResp>(req.downloadHandler.text); }
        catch { /* JSON inválido */ }

        if (resp == null || string.IsNullOrEmpty(resp.access_token))
        {
            Debug.LogWarning("[Session] Respuesta inválida al renovar.");
            onDone(ApiError.Server);
            yield break;
        }

        SaveTokens(resp);
        Debug.Log("[Session] Sesión renovada.");
        onDone(ApiError.None);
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

    // Borra todo lo del niño anterior: el visor se comparte
    public static void ClearSession()
    {
        PlayerPrefs.DeleteKey("access_token");
        PlayerPrefs.DeleteKey("refresh_token");
        PlayerPrefs.DeleteKey("access_expires_at");
        PlayerPrefs.DeleteKey("uid");
        PlayerPrefs.DeleteKey("name");
        ProfilePrefs.Clear();   // avatar y grado
        PlayerPrefs.Save();

        if (GameState.I != null)
            GameState.I.ClearUserData();
    }
    // =============================================

    // ================== MODO OFFLINE (con pantalla de carga 2s) ==================
    public void OnClickOfflineMode()
    {
        StopAllCoroutines();   // cancela un ingreso en curso
        ClearSession();
        PlayerPrefs.SetInt("offline_mode", 1);
        PlayerPrefs.Save();

        SetStatus("Entrando en modo offline...");

        if (SceneFlow.I != null)
        {
            // 1) Muestra inmediatamente la escena de carga
            var loading = SceneFlow.I.SwapContent("SCN_LoadingOffline");

            // 2) Espera 2s desde un objeto persistente (SceneFlow) y luego cambia a la escena offline
            SceneFlow.I.StartCoroutine(LoadOfflineAfterDelay(loading, 2f));
        }
        else
        {
            Debug.LogError("SceneFlow no disponible. Evita usar SceneManager con tu flujo actual.");
        }
    }

    private IEnumerator LoadOfflineAfterDelay(Task loading, float delaySeconds)
    {
        // La pantalla de carga debe estar lista antes de cambiar otra vez de escena
        while (!loading.IsCompleted) yield return null;
        yield return new WaitForSecondsRealtime(delaySeconds);

        if (SceneFlow.I != null)
            _ = SceneFlow.I.SwapContent("SCN_Offline_Setup");
    }
}
