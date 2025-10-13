using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFlow : MonoBehaviour
{
    public static SceneFlow I;
    void Awake() {
        if (I == null) { I = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    public async Task LoadAdditive(string scene) {
        if (!SceneManager.GetSceneByName(scene).isLoaded) {
            // Espera a que la operación de carga termine usando un bucle
            AsyncOperation asyncOp = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
            while (!asyncOp.isDone) {
                await Task.Yield();
            }
        }
    }

    public async Task Unload(string scene) {
        if (SceneManager.GetSceneByName(scene).isLoaded) {
            // Espera a que la operación de descarga termine usando un bucle
            AsyncOperation asyncOp = SceneManager.UnloadSceneAsync(scene);
            while (!asyncOp.isDone) {
                await Task.Yield();
            }
        }
    }

    // Cambia la escena “de contenido” y mantiene SYS_Persistent
    public async Task SwapContent(string nextScene) {
        for (int i = 0; i < SceneManager.sceneCount; i++) {
            var s = SceneManager.GetSceneAt(i);
            if (s.name != "SYS_Persistent") await Unload(s.name);
        }
        await LoadAdditive(nextScene);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(nextScene));
    }

    public Task PushOverlay(string overlay) => LoadAdditive(overlay);
    public Task PopOverlay(string overlay)  => Unload(overlay);
}
