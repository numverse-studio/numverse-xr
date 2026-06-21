using TMPro;
using UnityEngine;

/// <summary>
/// Anima el mensaje de la pantalla de carga (objeto CARGANDO):
/// mantiene el texto, le añade puntos suspensivos animados y mueve
/// las letras en una onda suave. Los números/estrellas que flotan por
/// la pantalla los gestiona LoadingFloatingItems (en el Canvas).
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class LoadingTextAnimator : MonoBehaviour
{
    [Header("Texto")]
    public TextMeshProUGUI label;
    [TextArea]
    [Tooltip("Mensaje base que se mantiene visible.")]
    public string baseMessage = "Un momento, se está cargando el ejercicio";

    [Header("Puntos suspensivos animados")]
    public bool animateDots = true;
    public int maxDots = 4;
    public float dotsInterval = 0.35f;

    [Header("Onda de las letras")]
    public bool waveLetters = true;
    [Tooltip("Cuánto suben/bajan las letras (unidades de la malla del texto).")]
    public float waveAmplitude = 8f;
    public float waveSpeed = 4f;
    [Tooltip("Desfase de la onda entre letra y letra.")]
    public float wavePhasePerChar = 0.4f;

    private int _dots;
    private string _lastApplied;
    private float _dotsTimer;

    private void Awake()
    {
        if (label == null)
            label = GetComponent<TextMeshProUGUI>();

        ApplyText(true);
    }

    private void OnEnable()
    {
        _dotsTimer = 0f;
        ApplyText(true);
    }

    private void Update()
    {
        if (label == null || !animateDots)
            return;

        _dotsTimer += Time.unscaledDeltaTime;
        if (_dotsTimer >= dotsInterval)
        {
            _dotsTimer = 0f;
            _dots = (_dots + 1) % (Mathf.Max(0, maxDots) + 1);
            ApplyText(false);
        }
    }

    private void ApplyText(bool force)
    {
        string dots = (_dots > 0) ? new string('.', _dots) : "";
        string full = baseMessage + dots;

        if (!force && full == _lastApplied)
            return;

        _lastApplied = full;
        label.text = full;
        label.ForceMeshUpdate();
    }

    private void LateUpdate()
    {
        if (!waveLetters || label == null)
            return;

        label.ForceMeshUpdate();
        TMP_TextInfo textInfo = label.textInfo;
        int count = textInfo.characterCount;
        if (count == 0)
            return;

        for (int i = 0; i < count; i++)
        {
            TMP_CharacterInfo ci = textInfo.characterInfo[i];
            if (!ci.isVisible)
                continue;

            int vIndex = ci.vertexIndex;
            int mIndex = ci.materialReferenceIndex;
            Vector3[] verts = textInfo.meshInfo[mIndex].vertices;

            float offsetY = Mathf.Sin(Time.unscaledTime * waveSpeed + i * wavePhasePerChar) * waveAmplitude;
            Vector3 off = new Vector3(0f, offsetY, 0f);

            verts[vIndex + 0] += off;
            verts[vIndex + 1] += off;
            verts[vIndex + 2] += off;
            verts[vIndex + 3] += off;
        }

        for (int m = 0; m < textInfo.meshInfo.Length; m++)
        {
            TMP_MeshInfo mi = textInfo.meshInfo[m];
            mi.mesh.vertices = mi.vertices;
            label.UpdateGeometry(mi.mesh, m);
        }
    }
}
