using System;
using Assets._ProjectGama.Scripts.Common;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.UI
{
    /// <summary>
    /// Which UI the screen gets. Phones (mobile players) get the phone profile: the UI is scaled to 0.8 dp per canvas
    /// unit, so a 60-unit button is 48 dp, and laid out for a small landscape screen; desktops keep the UI as it was
    /// made. "-ui-profile phone" and "-ui-dpi &lt;n&gt;" on the command line force the phone profile at a given screen density
    /// (screenshots of the phone UI from a desktop player); tests use <see cref="Force"/>.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class UiProfile
    {
        /// <summary>Canvas units per dp of the phone profile is 1 / this: a 60-unit button is 48 dp.</summary>
        private const float DpPerUnit = 0.8f;

        private static bool? forcedPhone;
        private static float? forcedDpi;
        private static Rect? forcedSafeArea;

        /// <summary>Raised when a test or the command line changes the profile, so canvases apply it again.</summary>
        public static event Action Changed;

        public static bool IsPhone => forcedPhone ?? Application.isMobilePlatform;

        public static float Dpi => forcedDpi ?? GamePointer.ScreenDpi;

        /// <summary>Scale factor of the canvases: 1 on desktop; on a phone 0.8 dp per unit (2.2 at 440 dpi), never below 1.</summary>
        public static float Scale => IsPhone ? Mathf.Max(1f, Dpi / 160f * DpPerUnit) : 1f;

        /// <summary>The part of the screen no notch or rounded corner covers, in screen pixels.</summary>
        public static Rect SafeArea => forcedSafeArea ?? Screen.safeArea;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ReadCommandLine()
        {
            forcedPhone = null;
            forcedDpi = null;
            forcedSafeArea = null;

            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-ui-profile")
                {
                    forcedPhone = args[i + 1] == "phone";
                }
                else if (args[i] == "-ui-dpi" && float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var dpi))
                {
                    forcedDpi = dpi;
                }
            }
        }

        /// <summary>Forces a profile (null: back to what the platform says), a density and a safe area (null: the screen's).</summary>
        public static void Force(bool? phone, float? dpi = null, Rect? safeArea = null)
        {
            forcedPhone = phone;
            forcedDpi = dpi;
            forcedSafeArea = safeArea;
            Changed?.Invoke();
        }
    }
}
