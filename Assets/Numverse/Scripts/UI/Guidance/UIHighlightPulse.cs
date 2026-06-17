using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Aplica un pulso visual simple a un objeto.
/// Funciona con UI porque puede modificar un Graphic.
/// También funciona con objetos 3D porque puede hacer pulso de escala.
/// </summary>
public class UIHighlightPulse : MonoBehaviour
{
    [Header("Activación")]
    public bool playOnEnable = false;

    [Header("Pulso de escala")]
    public bool useScalePulse = true;
    public float scaleMultiplier = 1.05f;
    public float pulseSpeed = 4f;

    [Header("Pulso de color UI")]
    public bool useColorPulse = true;
    public Graphic targetGraphic;
    public Color highlightColor = new Color(1f, 0.95f, 0.2f, 1f);

    private bool _isHighlighted;
    private Vector3 _initialScale;
    private Color _initialColor;
    private bool _hasGraphic;

    void Awake()
    {
        _initialScale = transform.localScale;

        if (targetGraphic == null)
            targetGraphic = GetComponent<Graphic>();

        _hasGraphic = targetGraphic != null;

        if (_hasGraphic)
            _initialColor = targetGraphic.color;
    }

    void OnEnable()
    {
        if (playOnEnable)
            SetHighlighted(true);
    }

    void OnDisable()
    {
        Restore();
    }

    void Update()
    {
        if (!_isHighlighted) return;

        float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;

        if (useScalePulse)
        {
            Vector3 targetScale = _initialScale * scaleMultiplier;
            transform.localScale = Vector3.Lerp(_initialScale, targetScale, t);
        }

        if (useColorPulse && _hasGraphic)
        {
            targetGraphic.color = Color.Lerp(_initialColor, highlightColor, t);
        }
    }

    public void SetHighlighted(bool active)
    {
        _isHighlighted = active;

        if (!active)
            Restore();
    }

    public void Restore()
    {
        _isHighlighted = false;
        transform.localScale = _initialScale;

        if (_hasGraphic)
            targetGraphic.color = _initialColor;
    }
}