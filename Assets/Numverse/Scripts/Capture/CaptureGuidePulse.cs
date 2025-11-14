using UnityEngine;

public class CaptureGuidePulse : MonoBehaviour
{
    [Header("Referencias")]
    public CaptureGuideViewportGuard guard;   // el mismo script del GuideFrame

    [Header("Pulso")]
    [Tooltip("Escala base del marco")]
    public float baseScale = 1f;

    [Tooltip("Intensidad del pulso (0.05 = 5%)")]
    public float pulseAmplitude = 0.08f;      // 8% más grande en el pico

    [Tooltip("Velocidad del pulso (ciclos por segundo)")]
    public float pulseFrequency = 1.5f;       // 1.5 latidos por segundo

    [Tooltip("Velocidad para volver al tamaño normal")]
    public float recoverSpeed = 6f;

    float _time;
    Vector3 _baseScaleVec;

    void Start()
    {
        if (!guard)
            guard = GetComponent<CaptureGuideViewportGuard>();

        _baseScaleVec = Vector3.one * baseScale;
        transform.localScale = _baseScaleVec;
    }

    void Update()
    {
        if (!guard)
            return;

        if (!guard.IsFullyVisible)
        {
            // acumula tiempo para el sin
            _time += Time.deltaTime * pulseFrequency * Mathf.PI * 2f;

            // t va de 0 a 1 de forma suave (0.5 + 0.5*sin)
            float t = 0.5f + 0.5f * Mathf.Sin(_time);

            float scaleFactor = baseScale * (1f + pulseAmplitude * t);
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                Vector3.one * scaleFactor,
                Time.deltaTime * recoverSpeed
            );
        }
        else
        {
            // si está bien alineado, volver a la escala normal suavemente
            _time = 0f;
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                _baseScaleVec,
                Time.deltaTime * recoverSpeed
            );
        }
    }
}
