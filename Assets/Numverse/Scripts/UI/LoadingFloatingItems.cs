using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Genera NÚMEROS y ESTRELLAS que flotan por toda la pantalla de carga
/// (SCN_Loading) y van cambiando de color mientras se mueven.
/// Se coloca en el Canvas; los elementos se crean en tiempo de ejecución.
/// La estrella se dibuja por código, así que siempre se ve (no depende del font).
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class LoadingFloatingItems : MonoBehaviour
{
    [Header("Cantidad y tipo")]
    [Tooltip("Cuántos elementos flotantes se crean.")]
    public int count = 28;
    [Range(0f, 1f)]
    [Tooltip("Proporción estrellas/números (0 = solo números, 1 = solo estrellas).")]
    public float starRatio = 0.5f;

    [Header("Fuente de los números (opcional)")]
    [Tooltip("Si se deja vacío, usa la fuente TMP por defecto.")]
    public TMP_FontAsset numberFont;

    [Header("Movimiento")]
    public float minSpeed = 60f;
    public float maxSpeed = 160f;
    [Tooltip("Giro de las estrellas (grados por segundo).")]
    public float starSpin = 90f;

    [Header("Tamaño")]
    public float minSize = 40f;
    public float maxSize = 90f;

    [Header("Color cambiante")]
    [Tooltip("Velocidad del cambio de color (ciclos de tono por segundo).")]
    public float colorSpeed = 0.35f;
    [Range(0f, 1f)] public float saturation = 0.85f;
    [Range(0f, 1f)] public float brightness = 1f;
    [Range(0f, 1f)] public float alpha = 0.9f;

    private RectTransform _rt;
    private Sprite _starSprite;
    private readonly List<Item> _items = new List<Item>();

    private class Item
    {
        public RectTransform rt;
        public TMP_Text tmp;
        public Image img;
        public Vector2 vel;
        public float huePhase;
        public bool isStar;
        public float spin;
    }

    private void Awake()
    {
        _rt = GetComponent<RectTransform>();
        _starSprite = BuildStarSprite();
    }

    private void OnEnable()
    {
        Spawn();
    }

    private void OnDisable()
    {
        Clear();
    }

    private void Spawn()
    {
        Clear();

        Rect r = _rt.rect;
        float halfW = r.width * 0.5f;
        float halfH = r.height * 0.5f;

        for (int i = 0; i < count; i++)
        {
            bool isStar = Random.value < starRatio;
            float size = Random.Range(minSize, maxSize);

            GameObject go = new GameObject(isStar ? "FloatStar" : "FloatNumber", typeof(RectTransform));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(transform, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);
            rt.anchoredPosition = new Vector2(Random.Range(-halfW, halfW), Random.Range(-halfH, halfH));
            rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            rt.SetAsFirstSibling(); // Detrás del texto, para no tapar el mensaje.

            Item item = new Item { rt = rt, isStar = isStar, huePhase = Random.value };

            if (isStar)
            {
                Image img = go.AddComponent<Image>();
                img.sprite = _starSprite;
                img.raycastTarget = false;
                item.img = img;
                item.spin = Random.Range(-starSpin, starSpin);
            }
            else
            {
                TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
                if (numberFont != null)
                    tmp.font = numberFont;
                tmp.text = Random.Range(0, 10).ToString();
                tmp.fontSize = size;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.raycastTarget = false;
                item.tmp = tmp;
            }

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(minSpeed, maxSpeed);
            item.vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;

            _items.Add(item);
        }
    }

    private void Clear()
    {
        for (int i = 0; i < _items.Count; i++)
            if (_items[i] != null && _items[i].rt != null)
                Destroy(_items[i].rt.gameObject);
        _items.Clear();
    }

    private void Update()
    {
        if (_items.Count == 0)
            return;

        Rect r = _rt.rect;
        float halfW = r.width * 0.5f;
        float halfH = r.height * 0.5f;
        float t = Time.unscaledTime;
        float dt = Time.unscaledDeltaTime;

        for (int i = 0; i < _items.Count; i++)
        {
            Item it = _items[i];
            if (it.rt == null)
                continue;

            // Movimiento + envoltura: si sale por un borde, reaparece por el opuesto.
            Vector2 p = it.rt.anchoredPosition + it.vel * dt;
            float margin = it.rt.sizeDelta.x;
            if (p.x > halfW + margin) p.x = -halfW - margin;
            else if (p.x < -halfW - margin) p.x = halfW + margin;
            if (p.y > halfH + margin) p.y = -halfH - margin;
            else if (p.y < -halfH - margin) p.y = halfH + margin;
            it.rt.anchoredPosition = p;

            if (it.isStar && it.spin != 0f)
                it.rt.Rotate(0f, 0f, it.spin * dt);

            // Color cambiante: cada elemento con su fase => colores distintos a la vez.
            float hue = Mathf.Repeat(t * colorSpeed + it.huePhase, 1f);
            Color c = Color.HSVToRGB(hue, saturation, brightness);
            c.a = alpha;

            if (it.tmp != null) it.tmp.color = c;
            else if (it.img != null) it.img.color = c;
        }
    }

    // Dibuja una estrella de 5 puntas blanca (tintable) como Sprite, sin assets externos.
    private Sprite BuildStarSprite()
    {
        const int S = 64;
        Texture2D tex = new Texture2D(S, S, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        Vector2 center = new Vector2(S / 2f, S / 2f);
        float outer = S * 0.48f;
        float inner = outer * 0.42f;
        Vector2[] pts = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float ang = Mathf.PI / 2f + i * Mathf.PI / 5f; // Punta hacia arriba.
            float rad = (i % 2 == 0) ? outer : inner;
            pts[i] = center + new Vector2(Mathf.Cos(ang) * rad, Mathf.Sin(ang) * rad);
        }

        Color32 clear = new Color32(255, 255, 255, 0);
        Color32 white = new Color32(255, 255, 255, 255);
        Color32[] cols = new Color32[S * S];
        for (int y = 0; y < S; y++)
            for (int x = 0; x < S; x++)
                cols[y * S + x] = PointInPolygon(new Vector2(x + 0.5f, y + 0.5f), pts) ? white : clear;

        tex.SetPixels32(cols);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f);
    }

    private static bool PointInPolygon(Vector2 p, Vector2[] poly)
    {
        bool inside = false;
        int n = poly.Length;
        for (int i = 0, j = n - 1; i < n; j = i++)
        {
            if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x))
                inside = !inside;
        }
        return inside;
    }
}
