using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState I;
    void Awake() { if (I == null) { I = this; DontDestroyOnLoad(gameObject); } else Destroy(gameObject); }

    public Texture2D capturedTexture;
    public string[] aiSteps;
    public string userId;
}
