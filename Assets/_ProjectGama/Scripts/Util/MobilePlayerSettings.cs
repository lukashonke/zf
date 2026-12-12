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
            // Mobile players run at 30 fps unless told otherwise, and the screen dims while nobody touches it,
            // which in a game the player mostly watches is most of the time.
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
