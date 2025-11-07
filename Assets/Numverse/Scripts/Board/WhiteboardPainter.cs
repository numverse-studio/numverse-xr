using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Collider))]
public class WhiteboardPainter : MonoBehaviour
{
    [Header("Texture")]
    public Renderer targetRenderer;           // El material visible del frente (BoardBody)
    public string textureProperty = "_MainTex";
    public int textureSize = 2048;

    [Header("Brush")]
    [Range(1, 64)] public int brushSize = 12;
    public Color brushColor = Color.black;
    public bool eraser = false;

    private Texture2D _tex;
    private Color32[] _pixels;
    private bool _dirty;
    private Collider _col;

    void Awake()
    {
        _col = GetComponent<Collider>();
        InitTexture();
    }

    void InitTexture()
    {
        _tex = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false, false);
        _tex.wrapMode = TextureWrapMode.Clamp;
        _pixels = _tex.GetPixels32();
        ClearTexture(); // fondo tipo pizarra (ligeramente verdoso)
        if (targetRenderer != null)
        {
            var mat = targetRenderer.material;
            mat.SetTexture(textureProperty, _tex);
        }
    }

    public void ClearTexture()
    {
        var bg = new Color32(28, 60, 42, 255);
        for (int i = 0; i < _pixels.Length; i++) _pixels[i] = bg;
        _tex.SetPixels32(_pixels);
        _tex.Apply(false);
        _dirty = false;
    }

    public void SetBrushColor(Color c) { brushColor = c; eraser = false; }
    public void SetEraser(bool on) { eraser = on; }

    // Llamado por el lápiz al raycastear sobre esta superficie
    public void DrawUV(Vector2 uv, Vector2? lastUV = null)
    {
        if (_tex == null) return;
        Vector2 a = Clamp01(uv);
        if (lastUV.HasValue)
        {
            Vector2 b = Clamp01(lastUV.Value);
            DrawLine(a, b);
        }
        else
        {
            Stamp(a);
        }
        if (!_dirty)
        {
            _dirty = true;
            // Aplica al final del frame para agrupar escrituras
            StartCoroutine(ApplyEndOfFrame());
        }
    }

    System.Collections.IEnumerator ApplyEndOfFrame()
    {
        yield return new WaitForEndOfFrame();
        _tex.SetPixels32(_pixels);
        _tex.Apply(false);
        _dirty = false;
    }

    void Stamp(Vector2 uv)
    {
        int cx = Mathf.RoundToInt(uv.x * (textureSize - 1));
        int cy = Mathf.RoundToInt(uv.y * (textureSize - 1));
        int r = Mathf.Max(1, brushSize);
        Color32 col = eraser ? new Color32(28, 60, 42, 255) : (Color32)brushColor;

        for (int y = -r; y <= r; y++)
        {
            int py = cy + y; if (py < 0 || py >= textureSize) continue;
            for (int x = -r; x <= r; x++)
            {
                if (x * x + y * y > r * r) continue;
                int px = cx + x; if (px < 0 || px >= textureSize) continue;
                _pixels[py * textureSize + px] = col;
            }
        }
    }

    void DrawLine(Vector2 a, Vector2 b)
    {
        // Interpola para evitar huecos
        float dist = Vector2.Distance(a, b);
        int steps = Mathf.CeilToInt(dist * textureSize * 1.5f);
        Vector2 p = a;
        for (int i = 0; i <= steps; i++)
        {
            float t = (steps == 0) ? 0f : i / (float)steps;
            p = Vector2.Lerp(a, b, t);
            Stamp(p);
        }
    }

    Vector2 Clamp01(Vector2 uv) => new Vector2(Mathf.Clamp01(uv.x), Mathf.Clamp01(uv.y));
}
