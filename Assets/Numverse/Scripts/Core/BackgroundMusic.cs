using System.Collections;
using UnityEngine;


public class BackgroundMusic : MonoBehaviour
{
    public static BackgroundMusic I;

    [Header("Música")]
    [Tooltip("Clip a reproducir. Si se deja vacío, se carga 'musicResourceName' desde una carpeta Resources.")]
    public AudioClip musicClip;

    [Tooltip("Nombre del archivo dentro de Assets/Resources (sin la extensión).")]
    public string musicResourceName = "music_app";

    [Range(0f, 1f)]
    [Tooltip("Volumen de la música de fondo.")]
    public float volume = 0.4f;

    [Header("Ducking (bajar la música con los efectos)")]
    [Range(0f, 1f)]
    [Tooltip("Nivel al que baja la música mientras suena un efecto.")]
    public float duckVolume = 0.12f;
    [Tooltip("Segundos para bajar la música al iniciar el efecto.")]
    public float duckFadeIn = 0.08f;
    [Tooltip("Segundos para volver a subir la música al terminar el efecto.")]
    public float duckFadeOut = 0.5f;
    [Tooltip("Margen extra que la música se mantiene baja tras el efecto.")]
    public float duckHold = 0.1f;

    private AudioSource _source;
    private float _duckEndTime;
    private Coroutine _duckRoutine;

    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoCreate()
    {
        if (I != null)
            return;

        GameObject go = new GameObject("BackgroundMusic");
        go.AddComponent<BackgroundMusic>();
    }

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        DontDestroyOnLoad(gameObject);

        _source = GetComponent<AudioSource>();
        if (_source == null)
            _source = gameObject.AddComponent<AudioSource>();

        if (musicClip == null && !string.IsNullOrEmpty(musicResourceName))
            musicClip = Resources.Load<AudioClip>(musicResourceName);

        _source.clip = musicClip;
        _source.loop = true;          
        _source.playOnAwake = false;
        _source.spatialBlend = 0f;    // 2D: se escucha igual en toda la app (ideal para VR).
        _source.volume = volume;

        if (musicClip != null)
            _source.Play();
        else
            Debug.LogWarning($"[BackgroundMusic] No se encontró el clip. Coloca el audio en Assets/Resources/{musicResourceName}.mp3");
    }

    
    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
       
        if (_source != null && _duckRoutine == null)
            _source.volume = volume;
    }

    
    public void ToggleMute()
    {
        if (_source != null)
            _source.mute = !_source.mute;
    }

    
    public void SetPlaying(bool play)
    {
        if (_source == null)
            return;

        if (play && !_source.isPlaying)
            _source.UnPause();
        else if (!play && _source.isPlaying)
            _source.Pause();
    }

    
    public void Duck(float duration)
    {
        if (_source == null)
            return;

        
        float end = Time.unscaledTime + Mathf.Max(0f, duration) + duckHold;
        if (end > _duckEndTime)
            _duckEndTime = end;

        if (_duckRoutine == null)
            _duckRoutine = StartCoroutine(DuckRoutine());
    }

    private IEnumerator DuckRoutine()
    {
        while (true)
        {
            if (Time.unscaledTime < _duckEndTime)
            {
                
                float target = Mathf.Min(duckVolume, volume);
                float downSpeed = 1f / Mathf.Max(0.0001f, duckFadeIn);
                _source.volume = Mathf.MoveTowards(_source.volume, target, downSpeed * Time.unscaledDeltaTime);
            }
            else
            {
                
                float upSpeed = 1f / Mathf.Max(0.0001f, duckFadeOut);
                _source.volume = Mathf.MoveTowards(_source.volume, volume, upSpeed * Time.unscaledDeltaTime);
                if (_source.volume >= volume)
                    break;
            }

            yield return null;
        }

        _source.volume = volume;
        _duckRoutine = null;
    }
}
