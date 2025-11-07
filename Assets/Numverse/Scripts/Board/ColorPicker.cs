using UnityEngine;

public class ColorPicker : MonoBehaviour
{
    public WhiteboardPainter board;            // DrawSurface (para Clear o set eraser base)
    public ControllerRayPainter rayPainter;    // Nuevo

    public void PickYellow() { Apply(new Color(1f, 0.9f, 0.27f)); }
    public void PickBlue() { Apply(new Color(0.3f, 0.6f, 1f)); }
    public void PickRed() { Apply(new Color(0.94f, 0.27f, 0.27f)); }
    public void PickBlack() { Apply(Color.black); }

    public void PickEraser()
    {
        if (board) board.SetEraser(true);
        if (rayPainter) rayPainter.SetEraser(true);
    }

    void Apply(Color c)
    {
        if (board) { board.SetEraser(false); board.SetBrushColor(c); }
        if (rayPainter) { rayPainter.SetColor(c); }
    }

    public void ClearBoard() { if (board) board.ClearTexture(); }
}
