using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    async void Start()
    {
        Debug.Log("BOOTSTRAP: cargando SCN_Login...");
        await SceneFlow.I.LoadAdditive("SCN_Login");
    }

}
