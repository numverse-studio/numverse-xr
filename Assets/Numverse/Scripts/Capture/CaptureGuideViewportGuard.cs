using UnityEngine;

[DefaultExecutionOrder(100)] // asegura que corra después de BindCanvasToMainCamera
public class CaptureGuideViewportGuard : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Cámara del jugador (se asigna automáticamente si no está vinculada)")]
    public Camera cam;

    [Tooltip("RectTransform del marco guía")]
    public RectTransform guide;

    [Range(0f, 0.4f)]
    [Tooltip("Margen de seguridad (en coordenadas de viewport)")]
    public float margin = 0.08f;

    [Header("Estado (solo lectura)")]
    [SerializeField] private bool isFullyVisible;
    public bool IsFullyVisible => isFullyVisible;

    private readonly Vector3[] _corners = new Vector3[4];

    void Reset()
    {
        if (!guide) guide = GetComponent<RectTransform>();
    }

    void Start()
    {
        // intenta asignar cámara en Start
        TryFindCamera();
    }

    void Update()
    {
        // si la cámara aún no se ha asignado (por escenas persistentes)
        if (cam == null)
            TryFindCamera();

        isFullyVisible = CheckVisible();
    }

    /// <summary>
    /// Busca una cámara válida (la principal de XR o la asignada por BindCanvasToMainCamera)
    /// </summary>
    void TryFindCamera()
    {
        // Primero intenta con la MainCamera
        cam = Camera.main;
        if (cam != null) return;

        // Si no hay MainCamera, busca alguna activa (ej. XR Rig)
        Camera[] allCams = GameObject.FindObjectsOfType<Camera>();
        foreach (var c in allCams)
        {
            if (c.enabled && c.isActiveAndEnabled)
            {
                cam = c;
                Debug.Log($"📷 Cámara detectada automáticamente: {c.name}");
                return;
            }
        }

        // Si no encuentra nada
        Debug.LogWarning("⚠️ CaptureGuideViewportGuard aún no tiene cámara asignada.");
    }

    /// <summary>
    /// Verifica si el marco está completamente dentro del frustum visible de la cámara.
    /// </summary>
    public bool CheckVisible()
    {
        if (!cam || !guide) return false;

        guide.GetWorldCorners(_corners);
        for (int i = 0; i < 4; i++)
        {
            Vector3 v = cam.WorldToViewportPoint(_corners[i]);
            if (v.z <= 0f) return false; // detrás de la cámara
            if (v.x < margin || v.x > 1f - margin) return false;
            if (v.y < margin || v.y > 1f - margin) return false;
        }
        return true;
    }

    /// <summary>
    /// Permite vincular la cámara manualmente desde otros scripts (por ejemplo, BindCanvasToMainCamera)
    /// </summary>
    public void SetCamera(Camera c)
    {
        cam = c;
        Debug.Log($"🎯 Cámara vinculada manualmente: {c.name}");
    }
}
