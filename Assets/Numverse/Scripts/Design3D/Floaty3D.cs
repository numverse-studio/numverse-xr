using UnityEngine;

/// <summary>Hace que un objeto flote y gire despacio.</summary>
public class Floaty3D : MonoBehaviour
{
    [Tooltip("Cuánto sube y baja, en metros.")]
    public float amplitude = 0.012f;
    [Tooltip("Subidas y bajadas por segundo.")]
    public float frequency = 0.25f;
    [Tooltip("Grados que se ladea a cada lado.")]
    public float sway = 4f;
    [Tooltip("Giro continuo alrededor de su eje vertical, en grados por segundo.")]
    public float spin = 0f;

    Vector3 _position;
    Quaternion _rotation;
    float _phase;

    void Awake()
    {
        _position = transform.localPosition;
        _rotation = transform.localRotation;
        _phase = (_position.x * 7.3f + _position.y * 3.1f) % 1f;
    }

    void Update()
    {
        float t = (Time.time * frequency + _phase) * Mathf.PI * 2f;
        transform.localPosition = _position + Vector3.up * (Mathf.Sin(t) * amplitude);
        transform.localRotation = _rotation
            * Quaternion.Euler(0f, spin * Time.time, Mathf.Sin(t * 0.7f) * sway);
    }
}
