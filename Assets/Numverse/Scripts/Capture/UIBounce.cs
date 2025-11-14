using UnityEngine;

public class UIBounce : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.05f; // qué tanto escala
    [SerializeField] private float speed = 2f;        // qué tan rápido

    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void Update()
    {
        // usamos Time.unscaledTime para que no se afecte por Time.timeScale
        float s = 1f + Mathf.Sin(Time.unscaledTime * speed) * amplitude;
        transform.localScale = baseScale * s;
    }
}
