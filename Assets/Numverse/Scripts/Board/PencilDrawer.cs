using UnityEngine;
// Quita using UnityEngine.InputSystem si no lo usas

public class PencilDrawer : MonoBehaviour
{
    public OVRInput.Controller controller = OVRInput.Controller.RTouch; // o LTouch
    public Transform tip;
    public float rayDistance = 0.05f;
    public LayerMask whiteboardLayer;
    public int brushSize = 12;
    public Color color = Color.black;

    private WhiteboardPainter _currentBoard;
    private Vector2? _lastUV;

    void Update()
    {
        float trigger = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, controller);
        bool wantDraw = trigger > 0.2f;

        Ray ray = new Ray(tip.position, tip.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, whiteboardLayer))
        {
            _currentBoard = hit.collider.GetComponent<WhiteboardPainter>();
            if (_currentBoard != null && wantDraw)
            {
                _currentBoard.brushSize = brushSize;
                _currentBoard.brushColor = color;
                Vector2 uv = hit.textureCoord;
                _currentBoard.DrawUV(uv, _lastUV);
                _lastUV = uv;
            }
            else _lastUV = null;
        }
        else { _currentBoard = null; _lastUV = null; }
    }

    public void SetColor(Color c) { color = c; }
    public void SetBrushSize(int s) { brushSize = s; }
}
