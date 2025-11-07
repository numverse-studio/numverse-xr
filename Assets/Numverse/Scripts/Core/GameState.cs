using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState I;
    void Awake()
    {
        if (I == null) { I = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    public Texture2D capturedTexture;
    public string[] aiSteps;
    public string userId;

    // Nuevo
    public string displayName;
    public int grade;
    public string[] topicsEnabled = { "addition", "subtraction" };

    public bool HasGrade => grade >= 1 && grade <= 3;
}
