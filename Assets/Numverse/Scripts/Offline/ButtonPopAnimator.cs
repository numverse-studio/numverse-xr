using UnityEngine;

public class ButtonPopAnimator : MonoBehaviour
{
    [Header("Pop al aparecer")]
    public float duration = 0.25f;
    public float startScale = 0.3f;  // tamaño inicial (30%)
    public float endScale = 1f;      // tamaño final (100%)

    private Vector3 baseScale;
    private float timer;
    private bool isPlaying = false;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        // Por si se re-activa, mantenemos el scale final correctamente
        if (!isPlaying)
            transform.localScale = baseScale;
    }

    public void PlayPop()
    {
        timer = 0f;
        isPlaying = true;
        transform.localScale = baseScale * startScale;
    }

    private void Update()
    {
        if (!isPlaying)
            return;

        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / duration);

        // Animación suave de 0.3x a 1x
        float scale = Mathf.SmoothStep(startScale, endScale, t);
        transform.localScale = baseScale * scale;

        if (t >= 1f)
        {
            isPlaying = false;
            transform.localScale = baseScale;
        }
    }
}
