using UnityEngine;
using System.Collections;

public class CameraFlash : MonoBehaviour
{
    public CanvasGroup flashGroup;
    public float flashIn = 0.05f;   // tiempo de subida (rápido)
    public float flashOut = 0.20f;  // tiempo de bajada (más suave)

    public void TriggerFlash()
    {
        if (flashGroup == null) return;

        // asegúrate de que esté visible en la jerarquía
        if (!flashGroup.gameObject.activeSelf)
            flashGroup.gameObject.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        // siempre empezamos desde alpha 0
        flashGroup.alpha = 0f;

        // Fade In
        float t = 0f;
        while (t < flashIn)
        {
            t += Time.deltaTime;
            flashGroup.alpha = Mathf.Lerp(0f, 1f, t / flashIn);
            yield return null;
        }

        // Fade Out
        t = 0f;
        while (t < flashOut)
        {
            t += Time.deltaTime;
            flashGroup.alpha = Mathf.Lerp(1f, 0f, t / flashOut);
            yield return null;
        }

        // quedamos en 0 pero dejamos el objeto activo
        flashGroup.alpha = 0f;
    }
}
