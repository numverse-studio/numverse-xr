using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Threading.Tasks;

public class CaptureController : MonoBehaviour
{
    [Header("UI")]
    public RectTransform framingRect;
    public Button btnCapturar;
    public Button btnEnviarIA;
    public TextMeshProUGUI debugText;

    Camera _cam;
    Texture2D _lastFullFrame, _lastCrop;

    async void Start()
    {
        _cam = Camera.main;
        if (_cam == null) { Log("❌ No MainCamera (carga SYS_Persistent primero)"); return; }

        if (!HeadsetCameraService.I)
        {
            var go = new GameObject("HeadsetCameraService");
            go.AddComponent<HeadsetCameraService>();
        }

        // Solo verificamos que el manager exista; él inicia la cámara.
        bool ok = HeadsetCameraService.I.StartHeadsetCamera();
        if (!ok) { Log("❌ No se pudo iniciar la Headset Camera"); return; }

        btnCapturar.onClick.AddListener(DoCapture);
        btnEnviarIA.onClick.AddListener(DoSendToAI);
        btnEnviarIA.interactable = false;

        Log("✅ Cámara lista (cuando el manager termine de inicializar).");
    }

    void OnDestroy()
    {
        HeadsetCameraService.I?.StopHeadsetCamera();
        if (_lastFullFrame) Destroy(_lastFullFrame);
        if (_lastCrop) Destroy(_lastCrop);
    }

    void DoCapture()
    {
        var full = HeadsetCameraService.I.CaptureFullFrame();
        if (full == null) { Log("⏳ Aún sin frame (espera 1-2s y reintenta)"); return; }

        if (_lastFullFrame) Destroy(_lastFullFrame);
        _lastFullFrame = full;

        // 👇 Obtener el WCT activo para leer rotación/espejo
        var wct = HeadsetCameraService.I.GetWCT(); // añade este getter

        var r = CaptureUtil.WorldRectToFrameRect(
                    framingRect, _cam, full.width, full.height, wct);

        if (_lastCrop) Destroy(_lastCrop);
        _lastCrop = CaptureUtil.Crop(full, r);

        GameState.I.capturedTexture = _lastCrop;
        btnEnviarIA.interactable = true;

        Log($"📸 Capturado {full.width}x{full.height} → crop {r.width}x{r.height} @({r.x},{r.y}) rot:{wct?.videoRotationAngle} mir:{wct?.videoVerticallyMirrored}");
    }


    void DoSendToAI()
    {
        SaveCaptureAsPng();   // 👈 agrega esta línea
        Log("📁 Validación: imagen convertida a PNG y guardada localmente.");
    }

    void SaveCaptureAsPng()
    {
        // 1️⃣ Verificamos si hay una imagen capturada
        var tex = GameState.I.capturedTexture;
        if (tex == null)
        {
            Log("❌ No hay captura para guardar.");
            return;
        }

        // 2️⃣ Convertimos la textura en bytes PNG
        byte[] pngBytes = tex.EncodeToPNG();

        // 3️⃣ Definimos una ruta segura donde guardar
        string fileName = $"capture_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
        string path = Path.Combine(Application.persistentDataPath, fileName);

        // 4️⃣ Escribimos el archivo en disco
        File.WriteAllBytes(path, pngBytes);

        // 5️⃣ Mostramos resultado en consola
        Log($"✅ Imagen guardada como PNG en:\n{path}");
        Debug.Log($"✅ Imagen guardada como PNG en: {path}");
    }

    void Log(string msg) { if (debugText) debugText.text = msg; Debug.Log(msg); }
}
