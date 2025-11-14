using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class PopupFollowHead : MonoBehaviour
{
    [Header("Head / Camera")]
    public Transform head; // Asigna aquí la Camera del XR Rig; si es null, usa Camera.main

    [Header("Positioning")]
    public float distance = 1.5f;           // metros delante de la cabeza
    public float verticalOffset = -0.1f;    // un poco por debajo del centro
    public float horizontalOffset = 0f;     // lateral (normalmente 0)
    public float positionSmooth = 8f;       // mayor = más rígido
    public float rotationSmooth = 10f;

    void Start()
    {
        if (head == null && Camera.main != null)
            head = Camera.main.transform;

        if (head == null)
            Debug.LogWarning("PopupFollowHead: no se encontró cámara. Asigna la Camera del XR Rig en el inspector.");
    }

    void LateUpdate()
    {
        if (head == null) return;

        Vector3 headPos = head.position;
        Vector3 headForward = head.forward;
        Vector3 headUp = head.up;

        // posición objetivo delante de la cabeza
        Vector3 targetPos =
            headPos +
            headForward * distance +
            headUp * verticalOffset +
            head.right * horizontalOffset;

        // suavizar movimiento
        transform.position = Vector3.Lerp(
            transform.position,
            targetPos,
            1f - Mathf.Exp(-positionSmooth * Time.deltaTime)
        );

        // mirar hacia la cabeza
        Quaternion targetRot =
            Quaternion.LookRotation(transform.position - headPos, headUp);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            1f - Mathf.Exp(-rotationSmooth * Time.deltaTime)
        );
    }
}
