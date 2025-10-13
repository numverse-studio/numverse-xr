using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class BindCanvasToMainCamera : MonoBehaviour
{
    private Canvas _canvas;

    void Awake()
    {
        _canvas = GetComponent<Canvas>();
        _canvas.renderMode = RenderMode.WorldSpace;
    }

    void Start()
    {
        TryBind();
    }

    void Update()
    {
        // Si la cámara se recarga o entra más tarde
        if (_canvas.worldCamera == null)
            TryBind();
    }

    void TryBind()
    {
        Camera cam = Camera.main; // busca la MainCamera del Rig
        if (cam != null)
        {
            _canvas.worldCamera = cam;
            Debug.Log($"✅ Canvas '{name}' vinculado a cámara: {cam.name}");
        }
        else
        {
            Debug.LogWarning("⚠️ No se encontró MainCamera aún");
        }
    }
}
