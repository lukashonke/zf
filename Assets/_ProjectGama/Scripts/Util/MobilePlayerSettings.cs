using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util
{
    /// <summary>Runtime settings a phone or tablet player needs and the desktop does not.</summary>
    public static class MobilePlayerSettings
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply()
        {
            if (!Application.isMobilePlatform) return;
            // Mobile players default to 30 fps, and the screen would dim while the player only watches the game.
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
