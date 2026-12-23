using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using System.Collections;
using System.IO;
using System.Text;

public class CaptureController : MonoBehaviour
{
    [Header("UI")]
    public RectTransform framingRect;
    public Button btnCapturar;
    public Button btnEnviarIA;
    public TextMeshProUGUI debugText;

    [Header("Backend")]
    [Tooltip("Tiempo máximo de espera en segundos")]
    public int timeoutSeconds = 120;

    private string baseUrl => ApiConfig.BaseUrl;

    [Header("SFX Captura")]
    public AudioSource captureAudioSource;
    public AudioClip captureShutterClip;

    [Header("Feedback Visual")]
    public CameraFlash cameraFlash;

    [Header("UX Marco")]
    public CaptureGuidePulse guidePulse;

    [Header("UX Transición")]
    public UICaptureOutro captureOutro;

    [Header("UX Avisos")]
    [Tooltip("Muestra los mensajes de error al niño (UXCapture)")]
    public CaptureUXController captureUX;

    // Mensajes para el niño
    const string MsgCameraStarting = "Estoy preparando la cámara. Espera un poquito y toca otra vez.";
    const string MsgNoPermission = "Necesito permiso para usar la cámara. Pide ayuda a un adulto.";
    const string MsgEnableInSettings = "Pide a un adulto que active “Cámaras del visor” en Configuración.";
    const string MsgNoInternet = "¡Ups! No pude enviar tu foto. Revisa el internet y prueba otra vez.";
    const string MsgServer = "¡Ups! No pude leer tu tarea. Toca “Resolver juntos” otra vez.";
    const string MsgSession = "Tu sesión terminó. Pide a un adulto que vuelva a entrar.";

    Camera _cam;
    Texture2D _lastFullFrame, _lastCrop;
    bool _cameraReady;
    bool _sending;          // hay una captura en camino a la IA
    string _refreshError;   // mensaje para el niño si no se pudo renovar la sesión

    void Start()
    {
        _cam = Camera.main;
        if (_cam == null) { Log("❌ No MainCamera (carga SYS_Persistent primero)"); return; }

        if (!HeadsetCameraService.I)
        {
            var go = new GameObject("HeadsetCameraService");
            go.AddComponent<HeadsetCameraService>();
        }

        bool ok = HeadsetCameraService.I.StartHeadsetCamera();
        if (!ok) { Log("❌ No se pudo iniciar la Headset Camera"); return; }

        btnCapturar.onClick.AddListener(DoCapture);
        btnEnviarIA.onClick.AddListener(DoSendToAI);
        btnEnviarIA.interactable = false;

        Log("⏳ Esperando la cámara...");
    }

    void Update()
    {
        if (_cameraReady || !HeadsetCameraService.I || !HeadsetCameraService.I.IsRunning) return;

        _cameraReady = true;
        Log("✅ Cámara lista.");
        if (captureUX) captureUX.HideNotice();
    }

    void OnDestroy()
    {
        HeadsetCameraService.I?.StopHeadsetCamera();

        // Podemos liberar el frame completo (no lo usamos después)
        if (_lastFullFrame)
            Destroy(_lastFullFrame);

        // Nota: la textura recortada se usa en SCN_Board, no destruir aquí.

        // 👇 IMPORTANTE:
        // NO destruir _lastCrop porque GameState.I.capturedTexture apunta a esta textura
        // y la necesitamos en SCN_Board.
        // if (_lastCrop) Destroy(_lastCrop);
    }



    // --------------- CAPTURA -----------------
    void DoCapture()
    {
        // La foto no puede cambiar mientras la IA está leyendo la anterior
        if (_sending) return;
        if (captureUX) captureUX.HideNotice();

        var full = HeadsetCameraService.I.CaptureFullFrame();
        if (full == null) { ShowCameraNotReady(); return; }

        if (_lastFullFrame) Destroy(_lastFullFrame);
        _lastFullFrame = full;

        var wct = HeadsetCameraService.I.GetWCT();
        var r = CaptureUtil.WorldRectToFrameRect(framingRect, _cam, full.width, full.height, wct);

        if (_lastCrop) Destroy(_lastCrop);
        _lastCrop = CaptureUtil.Crop(full, r);

        GameState.I.fullCapturedTexture = full;      // NUEVO
        GameState.I.capturedTexture = _lastCrop;
        btnEnviarIA.interactable = true;

        // 🔊 Sonido de cámara
        if (captureAudioSource != null && captureShutterClip != null)
        {
            captureAudioSource.PlayOneShot(captureShutterClip);
        }

        // ✨ Flash visual
        if (cameraFlash != null)
        {
            cameraFlash.TriggerFlash();
        }

        // 💥 Snap del marco al capturar
        if (guidePulse != null)
        {
            guidePulse.SnapOnce();
        }

        Log($"📸 Capturado {full.width}x{full.height} → crop {r.width}x{r.height}");
    }

    void ShowCameraNotReady()
    {
        if (HeadsetCameraService.I.HasPermission)
        {
            Fail(MsgCameraStarting, "⏳ La cámara todavía no entrega imagen.");
            return;
        }

        if (HeadsetCameraService.I.RequestPermission())
            Fail(MsgNoPermission, "❌ Falta el permiso de cámara. Se vuelve a pedir.");
        else
            Fail(MsgEnableInSettings, "❌ Falta el permiso de cámara. El visor ya no muestra el diálogo.");
    }



    // --------------- ENVÍO A IA -----------------
    public void DoSendToAI()
    {
        // Dos toques seguidos no deben hacer dos llamadas a la IA
        if (_sending) return;

        if (!GameState.I || !GameState.I.capturedTexture)
        {
            Log("❌ No hay captura disponible.");
            return;
        }

        StartCoroutine(SendOnce());
    }

    IEnumerator SendOnce()
    {
        _sending = true;
        btnEnviarIA.interactable = false;
        if (captureUX) captureUX.HideNotice();

        yield return SendCaptureToAI();

        // Solo llega aquí si no se pasó a la pizarra: se puede reintentar con la misma foto
        _sending = false;
        btnEnviarIA.interactable = true;
    }

    [System.Serializable]
    class AIResp
    {
        public string request_id;
        public string[] steps;
        public int duration_ms;
        public string uid;
        public string source_scene;

        public string exercise_equation;

        // 4 alternativas como texto ("37", "3/4", "triángulo")
        public string[] choices_text;

        // Versión en enteros: solo se usa si el backend todavía no envía choices_text
        public int[] choices;

        // NUEVO — índice correcto (0-3)
        public int correct_index;

        public string[] GetChoices()
        {
            if (choices_text != null && choices_text.Length == 4)
                return choices_text;

            return choices != null ? System.Array.ConvertAll(choices, c => c.ToString()) : null;
        }
    }




    IEnumerator SendCaptureToAI()
    {
        // 👇 0) Asegura token válido
        yield return EnsureValidAccessToken();
        if (_refreshError != null) { Fail(_refreshError, "❌ No se pudo renovar la sesión."); yield break; }

        var token = PlayerPrefs.GetString("access_token", "");
        if (string.IsNullOrEmpty(token))
        {
            Fail(MsgSession, "❌ Sesión inválida. Inicia sesión nuevamente.");
            yield break;
        }

        // 1) Preparar bytes + form
        var tex = GameState.I.capturedTexture;
        byte[] bytes = tex.EncodeToJPG(85);
        var form = new WWWForm();
        form.AddField("source_scene", "SCN_Capture");
        form.AddBinaryData("file", bytes, "capture.jpg", "image/jpeg");

        string url = baseUrl.TrimEnd('/') + "/ai/analyze";
        using var req = UnityWebRequest.Post(url, form);
        req.SetRequestHeader("Authorization", "Bearer " + token);
        req.timeout = Mathf.Max(10, timeoutSeconds);

        if (SceneFlow.I != null)
            yield return WaitTask(SceneFlow.I.PushOverlay("SCN_Loading"));

        Debug.Log("[AI] Enviando captura a /ai/analyze");
        yield return req.SendWebRequest();

        if (SceneFlow.I != null)
            yield return WaitTask(SceneFlow.I.PopOverlay("SCN_Loading"));

        // 2) Si falló por 401, intenta refrescar 1 vez y reintentar la llamada
        if (req.responseCode == 401)
        {
            Debug.LogWarning("⚠️ 401 en /ai/analyze, intentando refresh...");
            yield return EnsureValidAccessToken(force: true);
            if (_refreshError != null) { Fail(_refreshError, "❌ No se pudo renovar la sesión."); yield break; }

            token = PlayerPrefs.GetString("access_token", "");
            if (!string.IsNullOrEmpty(token))
            {
                using var retry = UnityWebRequest.Post(url, form);
                retry.SetRequestHeader("Authorization", "Bearer " + token);
                retry.timeout = Mathf.Max(10, timeoutSeconds);
                if (SceneFlow.I != null) yield return WaitTask(SceneFlow.I.PushOverlay("SCN_Loading"));
                yield return retry.SendWebRequest();
                if (SceneFlow.I != null) yield return WaitTask(SceneFlow.I.PopOverlay("SCN_Loading"));

                if (retry.result != UnityWebRequest.Result.Success || retry.responseCode >= 400)
                {
                    Fail(MessageFor(retry), $"❌ Error AI (retry): {retry.responseCode} {retry.error} {retry.downloadHandler.text}");
                    yield break;
                }
                // usar retry como respuesta oficial
                var jsonR = retry.downloadHandler.text;
                var respR = ParseResponse(jsonR);
                if (respR == null) { Fail(MsgServer, "⚠️ Respuesta vacía o ilegible del servidor (retry)."); yield break; }
                GameState.I.aiSteps = respR.steps;
                GameState.I.exerciseEquation = respR.exercise_equation;
                GameState.I.aiChoices = respR.GetChoices();
                GameState.I.aiCorrectIndex = respR.correct_index;

                Debug.Log($"[CaptureController] (retry) exercise_equation: '{GameState.I.exerciseEquation}'");

                // ✨ Animación de salida antes de ir al pizarrón (en el flujo de retry)
                if (captureOutro != null)
                {
                    yield return captureOutro.PlayOutro();
                }

                if (SceneFlow.I != null)
                {
                    yield return WaitTask(SceneFlow.I.SwapContent("SCN_Board"));
                }
                yield break;

            }
            Fail(MsgSession, "❌ Refresh falló. Inicia sesión de nuevo.");
            yield break;
        }

        if (req.result != UnityWebRequest.Result.Success || req.responseCode >= 400)
        {
            Fail(MessageFor(req), $"❌ Error AI: {req.responseCode} {req.error} {req.downloadHandler.text}");
            yield break;
        }

        // 3) OK
        var json = req.downloadHandler.text;
        var resp = ParseResponse(json);
        if (resp == null)
        {
            Fail(MsgServer, "⚠️ Respuesta vacía o ilegible del servidor.");
            yield break;
        }

        // Guardar pasos en GameState
        GameState.I.aiSteps = resp.steps;
        // guardar ecuación limpia
        GameState.I.exerciseEquation = resp.exercise_equation;

        // guadar nuevas alternativas
        GameState.I.aiChoices = resp.GetChoices();
        // guardar índice correcto de la alternativa
        GameState.I.aiCorrectIndex = resp.correct_index;

        Debug.Log($"[CaptureController] exercise_equation: '{GameState.I.exerciseEquation}'");
        Debug.Log($"[AI] eq: {resp.exercise_equation}");
        Debug.Log($"[AI] choices: {string.Join(" | ", GameState.I.aiChoices ?? new string[0])}  correct={resp.correct_index}");

        // ✨ Animación de salida antes de ir al pizarrón
        if (captureOutro != null)
        {
            yield return captureOutro.PlayOutro();
        }

        if (SceneFlow.I != null)
        {
            yield return WaitTask(SceneFlow.I.SwapContent("SCN_Board"));
        }

    }

    // ===== Helpers =====

    // Mensaje amigable para el niño + detalle técnico en el registro
    void Fail(string childMessage, string logMessage)
    {
        Log(logMessage);
        if (captureUX) captureUX.ShowNotice(childMessage);
    }

    static string MessageFor(UnityWebRequest req)
    {
        // ConnectionError: sin internet o se agotó el tiempo de espera
        if (req.result == UnityWebRequest.Result.ConnectionError) return MsgNoInternet;
        return req.responseCode == 401 ? MsgSession : MsgServer;
    }

    // null si la respuesta no trae pasos
    static AIResp ParseResponse(string json)
    {
        var resp = ParseJson<AIResp>(json);
        return resp != null && resp.steps != null && resp.steps.Length > 0 ? resp : null;
    }

    // null si no es JSON (por ejemplo, la página de acceso de un Wi-Fi público)
    static T ParseJson<T>(string json) where T : class
    {
        try { return JsonUtility.FromJson<T>(json); }
        catch (System.ArgumentException e)
        {
            Debug.LogWarning($"La respuesta no es JSON: {e.Message}");
            return null;
        }
    }

    // Espera Tasks en coroutines (ya lo usamos antes)
    IEnumerator WaitTask(System.Threading.Tasks.Task t)
    {
        while (!t.IsCompleted) yield return null;
        if (t.IsFaulted) Debug.LogException(t.Exception);
    }

    // Refresca el access_token si está vencido (o si force=true)
    // Si falla, deja en _refreshError el mensaje para el niño
    IEnumerator EnsureValidAccessToken(bool force = false)
    {
        _refreshError = null;

        // Si no está vencido y no forzamos, salir
        if (!force && !AuthUIManager.IsAccessTokenExpired()) yield break;

        var refresh = PlayerPrefs.GetString("refresh_token", "");
        if (string.IsNullOrEmpty(refresh))
        {
            Debug.LogWarning("No hay refresh_token guardado.");
            PlayerPrefs.DeleteKey("access_token");
            _refreshError = MsgSession;
            yield break;
        }

        string url = baseUrl.TrimEnd('/') + "/auth/refresh";
        var payload = "{\"refresh_token\":\"" + refresh + "\"}";

        using var req = new UnityWebRequest(url, "POST");
        byte[] body = Encoding.UTF8.GetBytes(payload);
        req.uploadHandler = new UploadHandlerRaw(body);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = Mathf.Max(10, timeoutSeconds);

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success || req.responseCode >= 400)
        {
            Debug.LogError($"Refresh error: {req.responseCode} {req.error} {req.downloadHandler.text}");

            // Solo se borra la sesión si el servidor la rechazó. Si no hubo internet, se puede reintentar.
            bool rejected = req.responseCode >= 400 && req.responseCode < 500;
            if (rejected) PlayerPrefs.DeleteKey("access_token");
            _refreshError = rejected ? MsgSession : MessageFor(req);
            yield break;
        }

        // Reusar el mismo modelo del login
        var json = req.downloadHandler.text;
        var newTok = ParseJson<AIRespRefresh>(json);
        if (newTok == null || string.IsNullOrEmpty(newTok.access_token))
        {
            Debug.LogError("Refresh parse error.");
            _refreshError = MsgServer;
            yield break;
        }

        // Guardar nuevos valores
        PlayerPrefs.SetString("access_token", newTok.access_token);
        PlayerPrefs.SetString("refresh_token", newTok.refresh_token ?? refresh);

        long now = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long expAt = now + Mathf.Max(0, newTok.expires_in - 30);
        PlayerPrefs.SetString("access_expires_at", expAt.ToString());
        PlayerPrefs.Save();

        Debug.Log("✅ Access token refrescado.");
    }

    // Modelo para /auth/refresh (mismo shape que login)
    [System.Serializable]
    class AIRespRefresh
    {
        public string access_token;
        public string token_type;
        public int expires_in;
        public string refresh_token;
        public string uid;
    }


    // --------------- UTILIDAD OPCIONAL -----------------
    void SaveCaptureAsPng()
    {
        var tex = GameState.I.capturedTexture;
        if (!tex) { Log("❌ No hay captura para guardar."); return; }
        var png = tex.EncodeToPNG();
        string path = Path.Combine(Application.persistentDataPath, $"capture_{System.DateTime.Now:yyyyMMdd_HHmmss}.png");
        File.WriteAllBytes(path, png);
        Log($"✅ PNG guardado: {path}");
    }

    void Log(string msg)
    {
        if (debugText) debugText.text = msg;
        Debug.Log(msg);
    }
}
