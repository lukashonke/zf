using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace Assets._ProjectGama.Scripts.Util
{
    /// <summary>Runtime settings a phone or tablet player needs and the desktop does not.</summary>
    public static class MobilePlayerSettings
    {
        /// <summary>Android's large screen threshold: the shorter side of the window is at least this many dp.</summary>
        public const int LargeScreenMinDp = 600;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply()
        {
            if (!Application.isMobilePlatform) return;
            // Mobile players default to 30 fps, and the screen would dim while the player only watches the game.
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

#if UNITY_ANDROID && !UNITY_EDITOR
            ApplyOrientation(AndroidApplication.currentConfiguration);
            // Unfolding or folding a foldable changes the display under the running game.
            AndroidApplication.onConfigurationChanged -= ApplyOrientation;
            AndroidApplication.onConfigurationChanged += ApplyOrientation;
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        /// <summary>
        /// Landscape on a phone-sized screen (a foldable's cover display included); any orientation on a large one,
        /// such as a foldable's nearly square inner display, which Android would otherwise letterbox when it is held
        /// in portrait.
        /// </summary>
        private static void ApplyOrientation(AndroidConfiguration configuration)
        {
            var large = configuration.smallestScreenWidthDp >= LargeScreenMinDp;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.autorotateToPortrait = large;
            Screen.autorotateToPortraitUpsideDown = large;
            Screen.orientation = ScreenOrientation.AutoRotation;
        }
#endif
    }
}
