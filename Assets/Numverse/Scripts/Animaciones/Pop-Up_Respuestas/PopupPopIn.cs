using System.Collections;
using UnityEngine;

public class PopupPopIn : MonoBehaviour
{
    [Header("Pop In Settings")]
    public float duration = 0.18f;
    public float overshoot = 1.08f;

    Vector3 _baseScale;
    Coroutine _co;

    void Awake()
    {
        _baseScale = transform.localScale;
    }

    void OnEnable()
    {
        if (_co != null) StopCoroutine(_co);
        _co = StartCoroutine(PopIn());
    }

    IEnumerator PopIn()
    {
        transform.localScale = Vector3.zero;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);

            // ease out
            float eased = 1f - Mathf.Pow(1f - k, 3f);
            transform.localScale = _baseScale * Mathf.Lerp(0f, overshoot, eased);

            yield return null;
        }

        // volver al tamaño normal suave
        transform.localScale = _baseScale;
    }
}
