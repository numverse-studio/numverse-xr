using UnityEngine;
using UnityEngine.EventSystems;   // <- importante para hover en UI

public class UIButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Ajustes de hover")]
    [Tooltip("Cuánto aumenta el tamaño al pasar el puntero")]
    public float hoverScale = 1.07f;

    [Tooltip("Qué tan rápido hace la transición")]
    public float lerpSpeed = 10f;

    Vector3 baseScale;     // escala normal del botón
    Vector3 targetScale;   // escala objetivo (normal o hover)

    void Awake()
    {
        // Guardamos escala original del botón
        baseScale = transform.localScale;
        targetScale = baseScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Cuando el puntero entra, apuntamos a una escala un poco mayor
        targetScale = baseScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Cuando sale, volvemos a la escala normal
        targetScale = baseScale;
    }

    void Update()
    {
        // Interpolación suave hacia la escala objetivo
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            1f - Mathf.Exp(-lerpSpeed * Time.deltaTime)); // easing suave
    }
}
