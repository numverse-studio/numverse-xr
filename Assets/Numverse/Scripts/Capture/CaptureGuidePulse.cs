using UnityEngine;
using System.Collections;

public class CaptureGuidePulse : MonoBehaviour
{
    [Header("Referencias")]
    public CaptureGuideViewportGuard guard;   // el mismo de siempre

    [Header("Pulso cuando NO está visible")]
    [Tooltip("Escala base del marco")]
    public float baseScale = 1f;

    [Tooltip("Intensidad del pulso (0.05 = 5%)")]
    public float pulseAmplitude = 0.08f;

    [Tooltip("Velocidad del pulso (ciclos por segundo)")]
    public float pulseFrequency = 1.5f;

    [Tooltip("Velocidad para volver al tamaño normal")]
    public float recoverSpeed = 6f;

    Vector3 _baseScaleVec;
    float _time;

    bool _snapping;   // si estamos en snap, no hacemos pulso normal

    void Start()
    {
        if (!guard)
            guard = GetComponent<CaptureGuideViewportGuard>();

        _baseScaleVec = Vector3.one * baseScale;
        transform.localScale = _baseScaleVec;
    }

    void Update()
    {
        if (!guard) return;

        // Si estamos haciendo SNAP, no aplicamos el pulso normal
        if (_snapping)
            return;

        if (!guard.IsFullyVisible)
        {
            // pulso cuando está mal alineado
            _time += Time.deltaTime * pulseFrequency * Mathf.PI * 2f;
            float t = 0.5f + 0.5f * Mathf.Sin(_time);

            float scaleFactor = baseScale * (1f + pulseAmplitude * t);
            Vector3 target = Vector3.one * scaleFactor;

            transform.localScale = Vector3.Lerp(
                transform.localScale,
                target,
                Time.deltaTime * recoverSpeed
            );
        }
        else
        {
            // cuando está bien alineado, volver a la escala base
            _time = 0f;
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                _baseScaleVec,
                Time.deltaTime * recoverSpeed
            );
        }
    }

    /// <summary>
    /// Llamar justo cuando se toma la foto. Hace un snap rápido 1 → 1.1 → 1
    /// </summary>
    public void SnapOnce()
    {
        if (!gameObject.activeInHierarchy)
            return;

        StopAllCoroutines();
        StartCoroutine(SnapRoutine());
    }

    IEnumerator SnapRoutine()
    {
        _snapping = true;

        Vector3 start = _baseScaleVec;
        Vector3 peak = _baseScaleVec * 1.10f;   // 10% más grande

        float upTime = 0.06f;   // subida rápida
        float downTime = 0.10f; // bajada un poco más suave

        float t = 0f;

        // subida: base -> peak
        while (t < upTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / upTime);
            transform.localScale = Vector3.Lerp(start, peak, k);
            yield return null;
        }

        // bajada: peak -> base
        t = 0f;
        while (t < downTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / downTime);
            transform.localScale = Vector3.Lerp(peak, start, k);
            yield return null;
        }

        // aseguramos estado final coherente
        transform.localScale = start;
        _snapping = false;
    }
}
