using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState I;

    void Awake()
    {
        // Singleton global para toda la app
        if (I == null)
        {
            I = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // =====================
    // 📸 CAPTURA
    // =====================
    [Header("Captura")]
    [Tooltip("Textura recortada del ejercicio dentro del marco (la que se muestra en el Board).")]
    public Texture2D capturedTexture;

    [Tooltip("Foto completa de la passthrough (opcional, por si quieres usarla luego).")]
    public Texture2D fullCapturedTexture;


    // =====================
    // 🧠 RESPUESTA IA
    // =====================
    [Header("Respuesta IA")]
    [Tooltip("Pasos devueltos por la IA para explicar el ejercicio.")]
    public string[] aiSteps;

    [Tooltip("Ecuación limpia o enunciado principal detectado por la IA (ej: \"7 + 5\").")]
    public string exerciseEquation;


    // =====================
    // 👤 USUARIO / PERFIL
    // =====================
    [Header("Usuario")]
    [Tooltip("ID del usuario (viene del backend / token).")]
    public string userId;

    [Tooltip("Nombre para mostrar del niño/niña.")]
    public string displayName;

    [Tooltip("Grado escolar (por ejemplo: 1, 2, 3).")]
    public int grade;

    [Tooltip("Temas habilitados para este usuario.")]
    public string[] topicsEnabled = { "addition", "subtraction" };


    // Propiedad de conveniencia
    public bool HasGrade => grade >= 1 && grade <= 3;
}
