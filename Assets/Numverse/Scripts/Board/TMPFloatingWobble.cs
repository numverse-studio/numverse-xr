using UnityEngine;
using TMPro;

/// <summary>
/// Aplica un pequeño “wobble/float” por carácter a un TMP UGUI.
/// Añádelo al mismo GameObject que tu TextMeshProUGUI del globo.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class TMPFloatingWobble : MonoBehaviour
{
    public float amplitude = 2.0f;     // cuánto se desplaza (px)
    public float frequency = 2.0f;     // velocidad de oscilación
    public float perCharPhase = 0.35f; // desfase incremental por carácter

    private TextMeshProUGUI _tmp;
    private TMP_TextInfo _textInfo;

    void Awake()
    {
        _tmp = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        // Fuerza una actualización inicial del mesh
        _tmp.ForceMeshUpdate();
        _textInfo = _tmp.textInfo;
    }

    void LateUpdate()
    {
        if (_tmp == null) return;

        _tmp.ForceMeshUpdate();
        _textInfo = _tmp.textInfo;

        float t = Time.time;

        for (int i = 0; i < _textInfo.characterCount; i++)
        {
            var c = _textInfo.characterInfo[i];
            if (!c.isVisible) continue;

            int vIndex = c.vertexIndex;
            int mIndex = c.materialReferenceIndex;

            var verts = _textInfo.meshInfo[mIndex].vertices;

            // Desfase por carácter para que no se muevan a la vez
            float phase = i * perCharPhase;
            float offsetY = Mathf.Sin(t * frequency + phase) * amplitude;

            // mover los 4 vértices del carácter en Y
            verts[vIndex + 0].y += offsetY;
            verts[vIndex + 1].y += offsetY;
            verts[vIndex + 2].y += offsetY;
            verts[vIndex + 3].y += offsetY;
        }

        // Aplicar los cambios a la malla
        for (int m = 0; m < _textInfo.meshInfo.Length; m++)
        {
            var meshInfo = _textInfo.meshInfo[m];
            meshInfo.mesh.vertices = meshInfo.vertices;
            _tmp.UpdateGeometry(meshInfo.mesh, m);
        }
    }
}