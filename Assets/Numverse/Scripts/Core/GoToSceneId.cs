using UnityEngine;

public class GoToSceneId : MonoBehaviour
{
    [Header("Destino")]
    [SerializeField] private SceneId sceneId = SceneId.Board;

    [Header("Overlay de carga (opcional)")]
    [SerializeField] private bool showLoadingOverlay = true;
    [SerializeField] private SceneId loadingScene = SceneId.Loading;

    public async void Go()
    {
        if (SceneFlow.I == null)
        {
            Debug.LogError("[GoToSceneId] SceneFlow no está inicializado.");
            return;
        }

        if (!Scenes.IsAvailable(sceneId))
        {
            Debug.LogError($"[GoToSceneId] La escena '{sceneId}' no está en Build Settings o el nombre es incorrecto.");
            return;
        }

        // Overlay de carga opcional
        if (showLoadingOverlay && Scenes.IsAvailable(loadingScene))
        {
            await SceneFlow.I.PushOverlay(Scenes.Name(loadingScene));
        }

        try
        {
            await SceneFlow.I.SwapContent(Scenes.Name(sceneId));
        }
        finally
        {
            if (showLoadingOverlay && Scenes.IsAvailable(loadingScene))
            {
                await SceneFlow.I.PopOverlay(Scenes.Name(loadingScene));
            }
        }
    }
}
