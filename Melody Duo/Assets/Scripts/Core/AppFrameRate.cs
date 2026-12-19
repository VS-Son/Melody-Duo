using UnityEngine;

namespace Core
{
    /// <summary>Mobile builds run at 30 fps unless a target is set.</summary>
    public static class AppFrameRate
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply() => Application.targetFrameRate = 60;
    }
}
