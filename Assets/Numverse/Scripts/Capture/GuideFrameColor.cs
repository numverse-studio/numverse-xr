using UnityEngine;
using UnityEngine.UI;

public class GuideFrameColor : MonoBehaviour
{
    public CaptureGuideViewportGuard guard;
    public Image[] edges; // arrastra Edge_Top, Edge_Bottom, Edge_Left, Edge_Right
    public Color ok = new Color32(0x34, 0xC7, 0x59, 0xFF);   // verde
    public Color bad = new Color32(0xFF, 0x3B, 0x30, 0xFF);  // rojo
    public float speed = 10f;

    void Update()
    {
        if (guard == null || edges == null) return;
        var target = guard.IsFullyVisible ? ok : bad;
        foreach (var img in edges)
            if (img) img.color = Color.Lerp(img.color, target, Time.deltaTime * speed);
    }
}
