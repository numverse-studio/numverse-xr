using PassthroughCameraSamples;
using UnityEngine;

public class HeadsetCameraService : MonoBehaviour
{
    public static HeadsetCameraService I { get; private set; }

    [SerializeField] WebCamTextureManager mgr;   // arrástralo desde la escena
    WebCamTexture WCT => mgr != null ? mgr.WebCamTexture : null;

    public bool IsRunning => WCT != null && WCT.isPlaying;
    public int FrameWidth => WCT ? WCT.width : 0;
    public int FrameHeight => WCT ? WCT.height : 0;
    public bool HasPermission => PassthroughCameraPermissions.HasCameraPermission == true;

    const float PermissionCheckSeconds = 0.5f;
    float _nextPermissionCheck;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

#if UNITY_ANDROID
    // Si un adulto activa el permiso en Configuracion, el visor no avisa: hay que volver a consultarlo.
    // Al detectarlo, WebCamTextureManager arranca solo.
    void Update()
    {
        if (!mgr || HasPermission || Time.unscaledTime < _nextPermissionCheck) return;
        _nextPermissionCheck = Time.unscaledTime + PermissionCheckSeconds;

        if (PassthroughCameraUtils.IsPassthroughEnabled())
            PassthroughCameraPermissions.RefreshCameraPermission();
    }
#endif

    /// <summary>
    /// Muestra otra vez el dialogo del visor. Devuelve false si el visor ya no lo muestra
    /// (se nego con "Guardar mi preferencia") y solo queda activarlo en Configuracion.
    /// </summary>
    public bool RequestPermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!mgr) return false;

        using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
        {
            foreach (var permission in PassthroughCameraPermissions.CameraPermissions)
            {
                if (UnityEngine.Android.Permission.HasUserAuthorizedPermission(permission)) continue;
                if (!activity.Call<bool>("shouldShowRequestPermissionRationale", permission)) return false;
            }
        }

        mgr.CameraPermissions.AskCameraPermissions();
        return true;
#else
        return false;
#endif
    }

    public bool StartHeadsetCamera()
    {
        if (!mgr) mgr = FindObjectOfType<WebCamTextureManager>();
        if (!mgr)
        {
            Debug.LogError("[HCS] No se encontró WebCamTextureManager en la escena.");
            return false;
        }

        // WebCamTextureManager se auto-inicia en OnEnable cuando tiene permiso.
        // Aquí solo comprobamos estado:
        if (!IsRunning)
        {
            Debug.Log("[HCS] Esperando a que WebCamTextureManager inicialice la cámara...");
        }
        return true; // el arranque lo hace el manager
    }

    public void StopHeadsetCamera()
    {
        if (WCT != null) WCT.Stop();
    }

    /// <summary>Devuelve una copia CPU del último frame (Texture2D RGBA32).</summary>
    public Texture2D CaptureFullFrame()
    {
        if (!IsRunning) return null;

        int w = WCT.width;
        int h = WCT.height;
        if (w <= 16 || h <= 16) return null; // aún no listo

        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var buf = WCT.GetPixels32();   // copia desde WebCamTexture
        tex.SetPixels32(buf);
        tex.Apply();
        return tex; // el caller debe Destroy() cuando no lo use
    }

    public WebCamTexture GetWCT() => WCT;

}
