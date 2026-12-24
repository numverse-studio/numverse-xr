using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Botón de juguete: se hunde al tocarlo, brilla al acercarse y se apaga cuando no se puede usar.
/// El color sigue al Button y a su imagen, así los scripts de siempre (GradeButton, OfflineModeManager...)
/// marcan la selección, el acierto o el error sin saber que hay un cuerpo 3D.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Slab3D))]
public class Button3D : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("Qué parte del recorrido baja al tocarlo.")]
    [Range(0f, 0.9f)] public float pressAmount = 0.6f;
    public float speed = 18f;
    public Color hoverGlow = Color.white;

    const float LabelGap = 0.002f;

    Slab3D _slab;
    Selectable _selectable;
    Color _face;
    Color _glow;
    bool _down;
    bool _hover;
    float _press;

    readonly List<RectTransform> _labels = new List<RectTransform>();
    readonly List<float> _labelZ = new List<float>();

    void Awake()
    {
        _slab = GetComponent<Slab3D>();
        _selectable = GetComponent<Selectable>();
        _face = _slab.faceColor;
        _glow = _slab.glowColor;

        foreach (Transform child in transform)
        {
            if (child is RectTransform label)
            {
                _labels.Add(label);
                _labelZ.Add(label.localPosition.z);
            }
        }
    }

    void OnDisable()
    {
        _down = false;
        _hover = false;
        _press = 0f;
    }

    public void OnPointerDown(PointerEventData eventData) => _down = true;
    public void OnPointerUp(PointerEventData eventData) => _down = false;
    public void OnPointerEnter(PointerEventData eventData) => _hover = true;

    public void OnPointerExit(PointerEventData eventData)
    {
        _hover = false;
        _down = false;
    }

    void LateUpdate()
    {
        bool usable = _selectable == null || _selectable.IsInteractable();
        float target = _down && usable ? pressAmount : 0f;
        _press = Mathf.Lerp(_press, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
        _slab.SetPress(_press);

        Color face = _face;
        bool marked = false;
        if (_selectable != null && _selectable.targetGraphic != null)
        {
            Color state = _selectable.targetGraphic.color * _selectable.colors.normalColor;
            marked = state.r + state.g + state.b < 2.9f;   // blanco = sin marcar
            if (marked) face = state;

            // La imagen plana queda solo como zona táctil.
            _selectable.targetGraphic.canvasRenderer.SetAlpha(0f);
        }

        if (!usable && !marked)
            face = Color.Lerp(face, new Color(0.72f, 0.73f, 0.80f), 0.65f);

        _slab.SetFaceColor(face);
        _slab.SetGlowColor(_hover && usable ? hoverGlow : _glow);

        float front = _slab.CurrentDepth + LabelGap;
        for (int i = 0; i < _labels.Count; i++)
        {
            if (_labels[i] == null) continue;
            Vector3 p = _labels[i].localPosition;
            p.z = _labelZ[i] - front;
            _labels[i].localPosition = p;
        }
    }
}
