using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class ProfileDTO
{
    public string user_id;
    public string avatar;  // "boy" | "girl"
    public int grade;      // 1 | 2 | 3
    // El backend también retorna topics_enabled, pero no es obligatorio mapearlo aquí
}

[Serializable]
public class NeedsSetupDTO
{
    public bool needs_setup;
    public string[] missing;
}

// Motivo por el que no se pudo completar una petición; cada pantalla elige su mensaje
public enum ApiError { None, NoInternet, SessionEnded, Server }

public static class ProfileClient
{
    public static string BaseUrl = ApiConfig.BaseUrl;

    // Sin límite, los botones se quedarían desactivados si se corta la conexión
    public const int TimeoutSeconds = 40;

    private static string Url(string path)
    {
        var b = string.IsNullOrEmpty(BaseUrl) ? "" : BaseUrl.TrimEnd('/');
        return b + path;
    }

    private static void AddAuth(UnityWebRequest req)
    {
        var token = AuthUIManager.GetAccessToken();
        if (!string.IsNullOrEmpty(token))
            req.SetRequestHeader("Authorization", $"Bearer {token}");
    }

    // GET /profile/me/needs-setup
    public static IEnumerator NeedsSetup(Action<NeedsSetupDTO> onOk, Action<ApiError> onErr) =>
        Send(() => UnityWebRequest.Get(Url("/profile/me/needs-setup")), onOk, onErr);

    // PUT /profile  (body con { user_id, avatar, grade })
    public static IEnumerator PutProfile(ProfileDTO p, Action<ProfileDTO> onOk, Action<ApiError> onErr) =>
        Send(() =>
        {
            var req = UnityWebRequest.Put(Url("/profile"), JsonUtility.ToJson(p));
            req.SetRequestHeader("Content-Type", "application/json");
            return req;
        }, onOk, onErr);

    // Renueva la sesión si ya venció, envía y, si el servidor responde 401, renueva y reintenta una vez
    private static IEnumerator Send<T>(Func<UnityWebRequest> create, Action<T> onOk, Action<ApiError> onErr) where T : class
    {
        for (bool retry = false; ; retry = true)
        {
            var session = ApiError.None;
            yield return AuthUIManager.EnsureValidSession(e => session = e, force: retry);
            if (session != ApiError.None) { onErr(session); yield break; }

            using var req = create();
            AddAuth(req);
            req.timeout = TimeoutSeconds;
            yield return req.SendWebRequest();

            if (req.responseCode == 401 && !retry) continue;

            T data = null;
            if (req.result == UnityWebRequest.Result.Success)
            {
                try { data = JsonUtility.FromJson<T>(req.downloadHandler.text); }
                catch (ArgumentException) { /* JSON inválido */ }
            }

            if (data != null) { onOk(data); yield break; }

            Debug.LogWarning($"[Profile] {req.method} {req.responseCode} {req.error}");
            onErr(AuthUIManager.IsOffline(req) ? ApiError.NoInternet : ApiError.Server);
            yield break;
        }
    }
}
