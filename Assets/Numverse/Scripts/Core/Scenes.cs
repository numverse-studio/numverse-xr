using System.Collections.Generic;
using UnityEngine;

public enum SceneId
{
    Login,
    Capture,
    Board,
    AIProblem,
    Loading,
    ProfileSetup
}

public static class Scenes
{
    // Mapa único de Enum -> NombreEnBuildSettings
    private static readonly Dictionary<SceneId, string> _names = new()
    {
        { SceneId.Login,    "SCN_Login" },
        { SceneId.Capture,  "SCN_Capture" },
        { SceneId.Board,    "SCN_Board" },
        { SceneId.AIProblem,"SCN_AIProblem" },
        { SceneId.Loading,  "SCN_Loading" },
        { SceneId.ProfileSetup, "SCN_ProfileSetup" }
    };

    public static bool TryGetName(SceneId id, out string name) => _names.TryGetValue(id, out name);

    // Validación robusta: ¿está en BuildSettings?
    public static bool IsAvailable(SceneId id)
    {
        if (!TryGetName(id, out var name)) return false;
        return Application.CanStreamedLevelBeLoaded(name);
    }

    // Útil para logs/métricas
    public static string Name(SceneId id) => _names[id];
}
