using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace _ProjectGama.Scripts.Editor
{
    /// <summary>
    /// The Android player: its player settings and the APK build that tools/build-android.sh runs.
    /// The settings are applied before every build, so the committed ProjectSettings and a build always agree.
    /// </summary>
    public static class AndroidBuild
    {
        public const string ApplicationIdentifier = "com.projectgama.zf";
        public const string DefaultOutput = "Builds/Android/zf.apk";

        [MenuItem("Gama/Android/Apply Player Settings")]
        public static void ApplyPlayerSettings()
        {
            var android = NamedBuildTarget.Android;
            var standalone = NamedBuildTarget.Standalone;

            PlayerSettings.SetApplicationIdentifier(android, ApplicationIdentifier);
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetIl2CppCompilerConfiguration(android, Il2CppCompilerConfiguration.Release);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            // Android 8.0.
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            // No custom keystore: Gradle signs with the debug keystore (~/.android/debug.keystore), enough for sideloading.
            PlayerSettings.Android.useCustomKeystore = false;
            EditorUserBuildSettings.buildAppBundle = false;

            // The same code as the desktop player: compiler defines (Easy Save, Master Audio and Feel read some)
            // and the .NET profile, so nothing compiles differently on the phone.
            PlayerSettings.SetScriptingDefineSymbols(android, PlayerSettings.GetScriptingDefineSymbols(standalone));
            PlayerSettings.SetApiCompatibilityLevel(android, PlayerSettings.GetApiCompatibilityLevel(standalone));
            PlayerSettings.SetManagedStrippingLevel(android, PlayerSettings.GetManagedStrippingLevel(standalone));

            // Fill any window: a resizable activity gets the whole display (a foldable's cover and inner screens,
            // split screen) and follows fold, unfold and rotation without a restart. A non-resizable one is
            // letterboxed on large screens and keeps the size of the display it started on. Android ignores the
            // aspect ratio limits (Supported Aspect Ratio, min / max) of a resizable activity.
            PlayerSettings.Android.resizeableActivity = true;

            // Landscape, either way up, in the manifest, so a phone never starts in portrait. These are shared with
            // iOS; desktop players ignore them. On a large screen (a foldable's inner display, a tablet)
            // MobilePlayerSettings also allows portrait at runtime, so a nearly square display is filled whichever
            // way it is held.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            AssetDatabase.SaveAssets();
            Debug.Log($"AndroidBuild: applied the Android player settings ({ApplicationIdentifier}, IL2CPP, ARM64, API {(int) PlayerSettings.Android.minSdkVersion}+).");
        }

        /// <summary>Builds every enabled scene of the build settings into an APK.</summary>
        public static BuildReport Build(string output, bool development)
        {
            ApplyPlayerSettings();
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output)));
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = output,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = development ? BuildOptions.Development : BuildOptions.None,
            };
            return BuildPipeline.BuildPlayer(options);
        }

        [MenuItem("Gama/Android/Build APK")]
        private static void BuildFromMenu() => Log(Build(DefaultOutput, development: false), DefaultOutput);

        /// <summary>
        /// For tools/build-android.sh: -executeMethod _ProjectGama.Scripts.Editor.AndroidBuild.BuildFromCommandLine
        /// [-apkPath &lt;file&gt;] [-zfDevelopment]. Exits with 0 only when the APK was built.
        /// </summary>
        public static void BuildFromCommandLine()
        {
            var args = Environment.GetCommandLineArgs();
            var i = Array.IndexOf(args, "-apkPath");
            var output = i >= 0 && i + 1 < args.Length ? args[i + 1] : DefaultOutput;
            var succeeded = false;
            try
            {
                succeeded = Log(Build(output, args.Contains("-zfDevelopment")), output);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            EditorApplication.Exit(succeeded ? 0 : 1);
        }

        private static bool Log(BuildReport report, string output)
        {
            var summary = report.summary;
            if (summary.result == BuildResult.Succeeded && File.Exists(output))
            {
                Debug.Log($"AndroidBuild: SUCCEEDED {Path.GetFullPath(output)} ({new FileInfo(output).Length} bytes) in {summary.totalTime}.");
                return true;
            }
            Debug.LogError($"AndroidBuild: FAILED ({summary.result}, {summary.totalErrors} error(s)). The errors are above in the log.");
            return false;
        }
    }
}
