using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CaptureUtil
{
    // Convierte el rectangulo del Canvas (World Space) a una "ventana" en píxeles sobre el frame
    public static RectInt WorldRectToFrameRect(RectTransform frameRT, Camera cam, int frameW, int frameH)
    {
        // 1) Toma los 4 vertices del rectangulo del Canvas en mundo
        Vector3[] corners = new Vector3[4];
        frameRT.GetWorldCorners(corners);
        // 2) Proyéctalos a pantalla del HMD con la MainCamera
        Vector3 p0 = cam.WorldToScreenPoint(corners[0]);
        Vector3 p2 = cam.WorldToScreenPoint(corners[2]);

        // 3) Normaliza a viewport [0..1]
        var minX = Mathf.Min(p0.x, p2.x) / Screen.width;
        var maxX = Mathf.Max(p0.x, p2.x) / Screen.width;
        var minY = Mathf.Min(p0.y, p2.y) / Screen.height;
        var maxY = Mathf.Max(p0.y, p2.y) / Screen.height;

        // 4) Mapea a pixeles del frame de camara
        int x = Mathf.RoundToInt(minX * frameW);
        int y = Mathf.RoundToInt(minY * frameH);
        int w = Mathf.RoundToInt((maxX - minX) * frameW);
        int h = Mathf.RoundToInt((maxY - minY) * frameH);

        // Ajusta limites
        x = Mathf.Clamp(x, 0, Mathf.Max(0, frameW - 1));
        y = Mathf.Clamp(y, 0, Mathf.Max(0, frameH - 1));
        w = Mathf.Clamp(w, 1, frameW - x);
        h = Mathf.Clamp(h, 1, frameH - y);

        return new RectInt(x, y, w, h);
    }

    // Recorta un Texture2D con coordenadas en pixel (RectInt)
    public static Texture2D Crop(Texture2D src, RectInt crop)
    {
        var dst = new Texture2D(crop.width, crop.height, TextureFormat.RGB24, false);
        var colors = src.GetPixels(crop.x, crop.y, crop.width, crop.height);
        dst.SetPixels(0, 0, crop.width, crop.height, colors);
        dst.Apply(false, false);
        return dst;
    }
}
