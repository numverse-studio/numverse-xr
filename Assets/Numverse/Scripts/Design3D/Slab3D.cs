using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Da cuerpo 3D a un elemento de UI: crea una placa redondeada con el tamaño exacto de su RectTransform.
/// No toca la imagen, el botón ni las superficies táctiles, así que la interacción sigue igual.
/// Medidas en metros. El niño está hacia -Z.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class Slab3D : MonoBehaviour
{
    public enum Shape
    {
        [Tooltip("Bandeja: marco en relieve, aro de luz y fondo hundido.")]
        Panel,
        [Tooltip("Botón: base, aro de luz y cuerpo que sobresale.")]
        Button,
        [Tooltip("Placa lisa con borde redondeado.")]
        Plain,
        [Tooltip("Solo el marco y el aro de luz: se ve a través del centro.")]
        Frame
    }

    [Header("Forma")]
    public Shape shape = Shape.Panel;
    public Material material;
    [Tooltip("Radio de las esquinas.")]
    public float cornerRadius = 0.03f;
    [Tooltip("Cuánto sobresale hacia el niño.")]
    public float depth = 0.012f;
    [Tooltip("Ancho del marco (Panel, Frame) o de la base (Botón).")]
    public float frame = 0.018f;

    [Header("Colores")]
    public Color faceColor = new Color32(0xFF, 0xFA, 0xF0, 0xFF);
    public Color frameColor = new Color32(0xE3, 0xB2, 0x7A, 0xFF);
    public Color glowColor = new Color32(0x22, 0xD3, 0xEE, 0xFF);

    const string BodyName = "Cuerpo3D";
    const int CornerSteps = 7;
    const float GlowWidth = 0.004f;
    const float FaceGap = 0.003f;    // separa la base de un botón del plano del texto
    const float PanelGap = 0.007f;   // el fondo del panel va más atrás, para no chocar con lo que lleva encima

    RectTransform _rt;
    Transform _body;
    MeshRenderer _renderer;
    Mesh _mesh;
    CanvasGroup[] _groups;
    bool _dirty;
    float _press;

    readonly List<Vector3> _verts = new List<Vector3>();
    readonly List<Vector3> _normals = new List<Vector3>();
    readonly List<Color32> _colors = new List<Color32>();
    readonly List<int> _tris = new List<int>();
    readonly List<Vector2> _outline = new List<Vector2>();
    readonly List<Vector2> _outlineNormals = new List<Vector2>();

    /// <summary>Cuánto sobresale ahora mismo, contando la presión del dedo.</summary>
    public float CurrentDepth => depth * (1f - _press);

    /// <summary>0 = suelto, 1 = hundido del todo.</summary>
    public void SetPress(float amount)
    {
        _press = Mathf.Clamp(amount, 0f, 0.9f);
    }

    public void SetFaceColor(Color color)
    {
        if (color == faceColor) return;
        faceColor = color;
        _dirty = true;
    }

    public void SetGlowColor(Color color)
    {
        if (color == glowColor) return;
        glowColor = color;
        _dirty = true;
    }

    void OnEnable()
    {
        _groups = GetComponentsInParent<CanvasGroup>(true);
        _dirty = true;
        if (_renderer != null) _renderer.enabled = true;
    }

    void OnDisable()
    {
        if (_renderer != null) _renderer.enabled = false;
    }

    void OnDestroy()
    {
        if (_mesh == null) return;
        if (Application.isPlaying) Destroy(_mesh);
        else DestroyImmediate(_mesh);
    }

    // Se crea en el primer LateUpdate: Unity no deja colgar hijos mientras el padre se está activando.
    void CreateBody()
    {
        _rt = (RectTransform)transform;

        _body = transform.Find(BodyName);   // en el editor sobrevive a la recarga de scripts
        if (_body == null)
        {
            _body = new GameObject(BodyName, typeof(MeshFilter), typeof(MeshRenderer)).transform;
            _body.gameObject.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
            _body.gameObject.layer = gameObject.layer;
            _body.SetParent(transform, false);
        }

        _mesh = new Mesh { name = BodyName, hideFlags = HideFlags.DontSave };
        _body.GetComponent<MeshFilter>().sharedMesh = _mesh;
        _renderer = _body.GetComponent<MeshRenderer>();
        _renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        _renderer.receiveShadows = false;
        _dirty = true;
    }

    void OnRectTransformDimensionsChange()
    {
        _dirty = true;
    }

    void OnTransformParentChanged()
    {
        _groups = GetComponentsInParent<CanvasGroup>(true);
    }

    void OnValidate()
    {
        _dirty = true;
    }

    void LateUpdate()
    {
        Refresh();
    }

    void Refresh()
    {
        if (_body == null) CreateBody();

        if (_dirty)
        {
            _dirty = false;
            _renderer.sharedMaterial = material;
            Rebuild();
        }

        // Los CanvasGroup solo desvanecen la UI plana; el cuerpo 3D acompaña encogiéndose.
        float alpha = GroupAlpha();
        _renderer.enabled = alpha > 0.35f && material != null;
        float size = Mathf.Lerp(0.9f, 1f, alpha);
        _body.localScale = new Vector3(size, size, 1f - _press);
    }

    float GroupAlpha()
    {
        float alpha = 1f;
        if (_groups == null) return alpha;

        foreach (var group in _groups)
        {
            if (group == null || !group.enabled) continue;
            alpha *= group.alpha;
            if (group.ignoreParentGroups) break;
        }
        return alpha;
    }

    // ------------------------------------------------------------------ malla

    void Rebuild()
    {
        _verts.Clear();
        _normals.Clear();
        _colors.Clear();
        _tris.Clear();

        Rect rect = _rt.rect;
        if (rect.width > 0.0005f && rect.height > 0.0005f)
        {
            switch (shape)
            {
                case Shape.Panel: BuildPanel(rect, true); break;
                case Shape.Button: BuildButton(rect); break;
                case Shape.Frame: BuildPanel(rect, false); break;
                default: BuildPlain(rect); break;
            }
        }

        _mesh.Clear();
        _mesh.SetVertices(_verts);
        _mesh.SetNormals(_normals);
        _mesh.SetColors(_colors);
        _mesh.SetTriangles(_tris, 0);
        _mesh.RecalculateBounds();
    }

    void BuildPanel(Rect r, bool filled)
    {
        float bevel = Mathf.Min(frame * 0.4f, depth * 0.8f);
        float back = PanelGap + 0.008f;
        Color32 frameC = Solid(frameColor), faceC = Solid(faceColor), glowC = Glow(glowColor);

        Wall(r, frame, back, frame, -depth + bevel, 1f, frameC);
        Bevel(r, frame, -depth + bevel, bevel, 1f, frameC);
        Flat(r, frame - bevel, bevel, -depth, frameC);
        Bevel(r, 0f, -depth + bevel, bevel, -1f, frameC);
        Wall(r, 0f, -depth + bevel, 0f, PanelGap, -1f, frameC);
        Flat(r, 0f, -GlowWidth, PanelGap, glowC);
        if (filled) Fill(r, -GlowWidth, PanelGap, faceC);
    }

    void BuildButton(Rect r)
    {
        float baseBevel = Mathf.Min(frame * 0.4f, 0.004f);
        float bevel = Mathf.Min(depth * 0.55f, Mathf.Min(r.width, r.height) * 0.2f);
        Color32 frameC = Solid(frameColor), glowC = Glow(glowColor);
        Color32 faceC = Solid(faceColor);
        Color32 sideC = Solid(Color.Lerp(faceColor, Color.black, 0.18f));

        Wall(r, frame, FaceGap + 0.010f, frame, FaceGap + baseBevel, 1f, frameC);
        Bevel(r, frame, FaceGap + baseBevel, baseBevel, 1f, frameC);
        Flat(r, frame - baseBevel, GlowWidth, FaceGap, frameC);
        Flat(r, GlowWidth, 0f, FaceGap, glowC);
        Wall(r, 0f, FaceGap, 0f, -depth + bevel, 1f, sideC);
        Bevel(r, 0f, -depth + bevel, bevel, 1f, faceC);
        Fill(r, -bevel, -depth, faceC);
    }

    void BuildPlain(Rect r)
    {
        float bevel = Mathf.Min(depth * 0.5f, Mathf.Min(r.width, r.height) * 0.3f);
        Color32 faceC = Solid(faceColor);

        Wall(r, 0f, FaceGap, 0f, -depth + bevel, 1f, faceC);
        Bevel(r, 0f, -depth + bevel, bevel, 1f, faceC);
        Fill(r, -bevel, -depth, faceC);
    }

    static Color32 Solid(Color c)
    {
        c.a = 1f;
        return c;
    }

    static Color32 Glow(Color c)
    {
        c.a = 0f;   // el shader lee alfa 0 como luz propia
        return c;
    }

    // Contorno redondeado, en sentido antihorario visto desde el niño, agrandado o reducido "grow" metros.
    void Outline(Rect r, float grow)
    {
        _outline.Clear();
        _outlineNormals.Clear();

        float w = Mathf.Max(0f, r.width * 0.5f + grow);
        float h = Mathf.Max(0f, r.height * 0.5f + grow);
        float radius = Mathf.Clamp(cornerRadius + grow, 0.0002f, Mathf.Min(w, h));
        Vector2 center = r.center;

        for (int corner = 0; corner < 4; corner++)
        {
            float cx = (corner == 0 || corner == 3) ? w - radius : -w + radius;
            float cy = corner < 2 ? h - radius : -h + radius;

            for (int i = 0; i <= CornerSteps; i++)
            {
                float a = (corner + (float)i / CornerSteps) * Mathf.PI * 0.5f;
                var n = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                _outline.Add(center + new Vector2(cx, cy) + n * radius);
                _outlineNormals.Add(n);
            }
        }
    }

    void Ring(Rect r, float grow, float z, float side, float forward, Color32 color)
    {
        Outline(r, grow);
        for (int i = 0; i < _outline.Count; i++)
        {
            Vector2 n = _outlineNormals[i] * side;
            _verts.Add(new Vector3(_outline[i].x, _outline[i].y, z));
            _normals.Add(new Vector3(n.x, n.y, -forward).normalized);
            _colors.Add(color);
        }
    }

    // Une los dos últimos anillos. El primero es el de afuera (o el de atrás).
    void Stitch(bool flip)
    {
        int n = _outline.Count;
        int a = _verts.Count - 2 * n;
        int b = _verts.Count - n;

        for (int i = 0; i < n; i++)
        {
            int j = (i + 1) % n;
            if (flip) Quad(a + i, a + j, b + j, b + i);
            else Quad(a + i, b + i, b + j, a + j);
        }
    }

    void Quad(int a, int b, int c, int d)
    {
        _tris.Add(a); _tris.Add(b); _tris.Add(c);
        _tris.Add(a); _tris.Add(c); _tris.Add(d);
    }

    // Pared vertical. side = 1 mira hacia afuera, -1 hacia adentro del panel.
    void Wall(Rect r, float growBack, float zBack, float growFront, float zFront, float side, Color32 color)
    {
        Ring(r, growBack, zBack, side, 0f, color);
        Ring(r, growFront, zFront, side, 0f, color);
        Stitch(side < 0f);
    }

    // Borde redondeado que va de la pared a la cara de adelante.
    void Bevel(Rect r, float grow, float z, float size, float side, Color32 color)
    {
        const int steps = 3;
        for (int s = 0; s < steps; s++)
        {
            for (int k = 0; k < 2; k++)
            {
                float a = (float)(s + k) / steps * Mathf.PI * 0.5f;
                float inset = (1f - Mathf.Cos(a)) * size;
                Ring(r, grow - side * inset, z - Mathf.Sin(a) * size, side * Mathf.Cos(a), Mathf.Sin(a), color);
            }
            Stitch(side < 0f);
        }
    }

    // Franja plana que mira al niño, entre dos contornos.
    void Flat(Rect r, float growOuter, float growInner, float z, Color32 color)
    {
        Ring(r, growOuter, z, 0f, 1f, color);
        Ring(r, growInner, z, 0f, 1f, color);
        Stitch(false);
    }

    void Fill(Rect r, float grow, float z, Color32 color)
    {
        Ring(r, grow, z, 0f, 1f, color);
        int n = _outline.Count;
        int first = _verts.Count - n;
        for (int i = 1; i < n - 1; i++)
        {
            _tris.Add(first);
            _tris.Add(first + i + 1);
            _tris.Add(first + i);
        }
    }
}
