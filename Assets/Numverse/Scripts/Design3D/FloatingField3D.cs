using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pantallas de carga: los hijos de "source" (números y signos 3D) flotan y dan vueltas por un volumen
/// alrededor del mensaje. Reemplaza a los números planos de LoadingFloatingItems.
/// </summary>
public class FloatingField3D : MonoBehaviour
{
    [Tooltip("Modelo cuyos hijos se reparten por el espacio.")]
    public Transform source;
    [Tooltip("Cuántos objetos se ven a la vez.")]
    public int count = 20;
    [Tooltip("Tamaño del volumen, en metros.")]
    public Vector3 volume = new Vector3(1.5f, 0.9f, 0.3f);
    [Tooltip("Hueco del centro para no tapar el mensaje, en metros.")]
    public Vector2 clearCenter = new Vector2(0.62f, 0.26f);
    public float minSpeed = 0.02f;
    public float maxSpeed = 0.06f;
    public float maxSpin = 40f;

    struct Item
    {
        public Transform body;
        public Quaternion rest;   // giro propio del modelo al importarlo
        public Vector3 position;
        public Vector3 velocity;
        public Vector3 tilt;
        public float phase;
        public float spin;
    }

    readonly List<Item> _items = new List<Item>();

    void Start()
    {
        if (source == null || source.childCount == 0) return;

        int models = source.childCount;
        for (int i = 0; i < count; i++)
        {
            Transform body = i < models ? source.GetChild(i) : Instantiate(source.GetChild(i % models), source);
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(minSpeed, maxSpeed);

            _items.Add(new Item
            {
                body = body,
                rest = body.localRotation,
                position = RandomPoint(),
                velocity = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * speed,
                tilt = new Vector3(Random.Range(-15f, 15f), 0f, Random.Range(-20f, 20f)),
                phase = Random.value * Mathf.PI * 2f,
                spin = Random.Range(0.4f, 1f)
            });
        }

        for (int i = count; i < models; i++)
            source.GetChild(i).gameObject.SetActive(false);
    }

    Vector3 RandomPoint()
    {
        Vector3 p = Vector3.zero;
        for (int tries = 0; tries < 20; tries++)
        {
            p = new Vector3(
                Random.Range(-0.5f, 0.5f) * volume.x,
                Random.Range(-0.5f, 0.5f) * volume.y,
                Random.Range(0f, 1f) * volume.z);
            if (Mathf.Abs(p.x) > clearCenter.x * 0.5f || Mathf.Abs(p.y) > clearCenter.y * 0.5f) break;
        }
        return p;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        float time = Time.unscaledTime;

        for (int i = 0; i < _items.Count; i++)
        {
            Item item = _items[i];
            item.position += item.velocity * dt;

            // Rebota en los bordes del volumen y en el hueco del mensaje.
            if (Mathf.Abs(item.position.x) > volume.x * 0.5f) item.velocity.x = -Mathf.Sign(item.position.x) * Mathf.Abs(item.velocity.x);
            if (Mathf.Abs(item.position.y) > volume.y * 0.5f) item.velocity.y = -Mathf.Sign(item.position.y) * Mathf.Abs(item.velocity.y);
            if (Mathf.Abs(item.position.x) < clearCenter.x * 0.5f && Mathf.Abs(item.position.y) < clearCenter.y * 0.5f)
                item.velocity.y = Mathf.Sign(item.position.y) * Mathf.Max(Mathf.Abs(item.velocity.y), minSpeed);

            _items[i] = item;

            item.body.position = transform.TransformPoint(item.position);
            // Los modelos miran hacia +Z: media vuelta para que miren al niño, más un vaivén.
            item.body.rotation = transform.rotation
                * Quaternion.Euler(0f, 180f + Mathf.Sin(time * item.spin + item.phase) * maxSpin, 0f)
                * Quaternion.Euler(item.tilt)
                * item.rest;
        }
    }
}
