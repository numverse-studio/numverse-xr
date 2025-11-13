using UnityEngine;

/// <summary>
/// Hace que un Canvas en World Space siga la cámara del jugador,
/// manteniéndose siempre delante de la vista, tipo notificación del sistema.
/// </summary>
[DefaultExecutionOrder(200)]
[RequireComponent(typeof(Canvas))]
public class HeadLockedCanvas : MonoBehaviour
{
    [Header("Configuración")]
    public float distance = 1.2f;          // Distancia delante de la cabeza (en metros)
    public Vector3 offset = new Vector3(0f, -0.1f, 0f);  // Ajuste vertical (ligeramente bajo la mirada)
    [Range(1f, 20f)]
    public float followSpeed = 10f;        // Qué tan rápido sigue (más alto = más pegado)

    private Canvas _canvas;
    private Camera _cam;

    void Awake()
    {
        _canvas = GetComponent<Canvas>();
        _canvas.renderMode = RenderMode.WorldSpace;
    }

    void Start()
    {
        TryFindCamera();
    }

    void LateUpdate()
    {
        if (_cam == null)
        {
            TryFindCamera();
            return;
        }

        // Posición objetivo delante de la cámara
        Vector3 forward = _cam.transform.forward;
        Vector3 targetPos = _cam.transform.position + forward * distance
                            + _cam.transform.TransformVector(offset);

        // Suavizado de movimiento
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);

        // Mirar hacia la cámara (billboard)
        var lookDir = transform.position - _cam.transform.position;
        transform.rotation = Quaternion.LookRotation(lookDir, _cam.transform.up);
    }

    void TryFindCamera()
    {
        // usamos la misma lógica que en tus otros scripts: Camera.main
        _cam = Camera.main;
        if (_cam != null)
        {
            _canvas.worldCamera = _cam;
            Debug.Log($"📌 HeadLockedCanvas vinculado a cámara: {_cam.name}");
        }
        else
        {
            Debug.LogWarning("HeadLockedCanvas: aún no encontró Camera.main");
        }
    }
}
