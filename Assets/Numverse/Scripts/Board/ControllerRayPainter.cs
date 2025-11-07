using UnityEngine;

public class ControllerRayPainter : MonoBehaviour
{
    public Transform rayOrigin;                 // puede quedar vacío en el Inspector
    public float rayDistance = 3f;
    public LayerMask whiteboardLayer;

    public OVRInput.Controller controller = OVRInput.Controller.RTouch;
    [Range(0f, 1f)] public float triggerThreshold = 0.2f;

    public int brushSize = 12;
    public Color brushColor = Color.white;
    public bool eraser = false;

    private WhiteboardPainter _board;
    private Vector2? _lastUV;
    private RaycastHit _hitInfo;

    void Awake()
    {
        // Autoresolver si no está asignado manualmente
        if (rayOrigin == null)
        {
            var go = GameObject.FindWithTag("RightRayOrigin");
            if (go != null) rayOrigin = go.transform;
        }
    }

    void Update()
    {
        if (!rayOrigin) return;

        var ray = new Ray(rayOrigin.position, rayOrigin.forward);
        bool hit = Physics.Raycast(ray, out _hitInfo, rayDistance, whiteboardLayer);

        float trigger = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, controller);
        bool wantDraw = trigger > triggerThreshold;

        if (!hit) { _board = null; _lastUV = null; return; }

        if (_board == null) _board = _hitInfo.collider.GetComponent<WhiteboardPainter>();
        if (_board == null) return;

        _board.brushSize = brushSize;
        _board.brushColor = brushColor;
        _board.SetEraser(eraser);

        if (wantDraw)
        {
            Vector2 uv = _hitInfo.textureCoord;
            _board.DrawUV(uv, _lastUV);
            _lastUV = uv;
        }
        else
        {
            _lastUV = null;
        }
    }

    public void SetColor(Color c) { eraser = false; brushColor = c; }
    public void SetEraser(bool on) { eraser = on; }
    public void SetBrushSize(int s) { brushSize = s; }
}
