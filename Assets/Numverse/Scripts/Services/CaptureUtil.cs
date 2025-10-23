using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CaptureUtil
{
    /// <summary>
    /// Convierte un RectTransform en mundo (del Canvas World Space) a un rect en píxeles sobre el frame de la cámara,
    /// corrigiendo aspect ratio, rotación y espejo del WebCamTexture.
    /// </summary>
    public static RectInt WorldRectToFrameRect(
        RectTransform frameRT,
        Camera cam,
        int frameW, int frameH,
        WebCamTexture wct) // 👈 pásame el WebCamTexture para leer rotación/espejo
    {
        // === 1) Proyectar a viewport [0..1] usando la cámara del HMD ===
        Vector3[] corners = new Vector3[4];
        frameRT.GetWorldCorners(corners);
        Vector3 pMin = cam.WorldToScreenPoint(corners[0]);
        Vector3 pMax = cam.WorldToScreenPoint(corners[2]);

        float vx0 = Mathf.Min(pMin.x, pMax.x) / Screen.width;
        float vx1 = Mathf.Max(pMin.x, pMax.x) / Screen.width;
        float vy0 = Mathf.Min(pMin.y, pMax.y) / Screen.height;
        float vy1 = Mathf.Max(pMin.y, pMax.y) / Screen.height;

        // Clampear a viewport
        vx0 = Mathf.Clamp01(vx0); vx1 = Mathf.Clamp01(vx1);
        vy0 = Mathf.Clamp01(vy0); vy1 = Mathf.Clamp01(vy1);

        // === 2) Ajustar diferencias de aspecto entre viewport del HMD y el frame de la cámara ===
        float screenAspect = (float)Screen.width / Screen.height;
        float frameAspect = (float)frameW / frameH;

        // Área "usable" del frame donde cae el viewport del HMD
        float usedX = 0f, usedY = 0f, usedW = frameW, usedH = frameH;

        if (frameAspect > screenAspect)
        {
            // El frame es más "ancho": sobran filas (letterbox vertical)
            usedW = frameW;
            usedH = frameW / screenAspect;
            usedY = (frameH - usedH) * 0.5f;
        }
        else if (frameAspect < screenAspect)
        {
            // El frame es más "alto": sobran columnas (letterbox horizontal)
            usedH = frameH;
            usedW = frameH * screenAspect;
            usedX = (frameW - usedW) * 0.5f;
        }

        // Mapear viewport → coordenadas dentro del área usada
        float px0 = usedX + vx0 * usedW;
        float px1 = usedX + vx1 * usedW;
        float py0 = usedY + vy0 * usedH;
        float py1 = usedY + vy1 * usedH;

        // === 3) Aplicar rotación/espejo propios del WebCamTexture ===
        // NOTA: el orden importa: primero rotación, luego espejo si aplica.
        int ang = 0;
        bool mirrored = false;
        if (wct != null)
        {
            ang = wct.videoRotationAngle;           // 0 / 90 / 180 / 270
            mirrored = wct.videoVerticallyMirrored; // suele ser true
        }

        // Construimos el rect antes del ajuste final
        float rx = px0, ry = py0, rw = (px1 - px0), rh = (py1 - py0);

        // Rotación alrededor del centro del frame
        Rect r = new Rect(rx, ry, rw, rh);
        r = RotateRectInFrame(r, frameW, frameH, ang);

        // Espejo vertical (en WebCamTexture suele ser vertical)
        if (mirrored)
        {
            r.y = frameH - (r.y + r.height);
        }

        // Redondear + clamp
        int ix = Mathf.Clamp(Mathf.RoundToInt(r.x), 0, frameW - 1);
        int iy = Mathf.Clamp(Mathf.RoundToInt(r.y), 0, frameH - 1);
        int iw = Mathf.Clamp(Mathf.RoundToInt(r.width), 1, frameW - ix);
        int ih = Mathf.Clamp(Mathf.RoundToInt(r.height), 1, frameH - iy);

        return new RectInt(ix, iy, iw, ih);
    }

    private static Rect RotateRectInFrame(Rect r, int W, int H, int angle)
    {
        angle = ((angle % 360) + 360) % 360;
        if (angle == 0) return r;

        // Centro del rect y del frame
        Vector2 c = new Vector2(r.x + r.width * 0.5f, r.y + r.height * 0.5f);
        Vector2 f = new Vector2(W * 0.5f, H * 0.5f);

        // Llevar a coords relativas al centro del frame
        Vector2 d = c - f;
        Vector2 dRot;
        switch (angle)
        {
            case 90: dRot = new Vector2(-d.y, d.x); break;
            case 180: dRot = new Vector2(-d.x, -d.y); break;
            case 270: dRot = new Vector2(d.y, -d.x); break;
            default: dRot = d; break;
        }

        // Nuevo centro
        Vector2 c2 = f + dRot;

        // En rotaciones de 90/270, ancho y alto se intercambian
        float w = r.width, h = r.height;
        if (angle == 90 || angle == 270)
        {
            float tmp = w; w = h; h = tmp;
        }

        return new Rect(c2.x - w * 0.5f, c2.y - h * 0.5f, w, h);
    }

    // Mantén tu Crop igual
    public static Texture2D Crop(Texture2D src, RectInt crop)
    {
        var dst = new Texture2D(crop.width, crop.height, TextureFormat.RGB24, false);
        var colors = src.GetPixels(crop.x, crop.y, crop.width, crop.height);
        dst.SetPixels(0, 0, crop.width, crop.height, colors);
        dst.Apply(false, false);
        return dst;
    }
}
