using UnityEngine;

/// <summary>
/// Muñeco 3D del avatar en SCN_ProfileSetup. Da un salto cuando lo eligen y gira un poco para saludar.
/// Se entera por el Check_Overlay que ya enciende AvatarCard.
/// </summary>
public class AvatarModel3D : MonoBehaviour
{
    public GameObject checkOverlay;
    public float jumpHeight = 0.035f;
    public float jumpTime = 0.45f;
    [Tooltip("Cuánto se acerca al niño mientras está elegido, en metros.")]
    public float stepForward = 0.04f;

    Vector3 _position;
    Quaternion _rotation;
    bool _selected;
    float _since = 10f;
    float _step;

    void Awake()
    {
        _position = transform.localPosition;
        _rotation = transform.localRotation;
    }

    void Update()
    {
        bool selected = checkOverlay != null && checkOverlay.activeSelf;
        if (selected && !_selected) _since = 0f;
        _selected = selected;

        _since += Time.deltaTime;
        _step = Mathf.Lerp(_step, selected ? 1f : 0f, 1f - Mathf.Exp(-8f * Time.deltaTime));

        float k = Mathf.Clamp01(_since / jumpTime);
        float jump = Mathf.Sin(k * Mathf.PI) * jumpHeight;
        float sway = Mathf.Sin(Time.time * (selected ? 3f : 1.2f)) * (selected ? 8f : 3f);

        transform.localPosition = _position + new Vector3(0f, jump, -stepForward * _step);
        transform.localRotation = _rotation * Quaternion.Euler(0f, sway + 360f * Mathf.SmoothStep(0f, 1f, k), 0f);
    }
}
