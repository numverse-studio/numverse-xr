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
    // El backend tambi�n retorna topics_enabled, pero no es obligatorio mapearlo aqu�
}

[Serializable]
public class NeedsSetupDTO
{
    public bool needs_setup;
    public string[] missing;
}

public static class ProfileClient
{
    public static string BaseUrl = ApiConfig.BaseUrl;

    // Sin límite, los botones se quedarían desactivados si se corta la conexión
    private const int TimeoutSeconds = 40;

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
    public static IEnumerator NeedsSetup(Action<NeedsSetupDTO> onOk, Action<string> onErr)
    {
        var url = Url("/profile/me/needs-setup");
        using var req = UnityWebRequest.Get(url);
        AddAuth(req);
        req.timeout = TimeoutSeconds;
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            onErr?.Invoke(req.error);
            yield break;
        }
        if (req.responseCode >= 400)
        {
            onErr?.Invoke($"HTTP {req.responseCode}: {req.downloadHandler.text}");
            yield break;
        }

        try
        {
            var data = JsonUtility.FromJson<NeedsSetupDTO>(req.downloadHandler.text);
            onOk?.Invoke(data);
        }
        catch (Exception ex)
        {
            onErr?.Invoke("JSON parse error: " + ex.Message);
        }
    }

    // PUT /profile  (body con { user_id, avatar, grade })
    public static IEnumerator PutProfile(ProfileDTO p, Action<ProfileDTO> onOk, Action<string> onErr)
    {
        var url = Url("/profile");
        var body = JsonUtility.ToJson(p);

        using var req = new UnityWebRequest(url, "PUT");
        req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(body));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        AddAuth(req);
        req.timeout = TimeoutSeconds;

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            onErr?.Invoke(req.error);
            yield break;
        }
        if (req.responseCode >= 400)
        {
            onErr?.Invoke($"HTTP {req.responseCode}: {req.downloadHandler.text}");
            yield break;
        }

        try
        {
            var data = JsonUtility.FromJson<ProfileDTO>(req.downloadHandler.text);
            onOk?.Invoke(data);
        }
        catch (Exception ex)
        {
            onErr?.Invoke("JSON parse error: " + ex.Message);
        }
    }
}
