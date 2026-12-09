using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

// Loads a level, lets the simulation run and fails on any exception.
// The game code lives in Assembly-CSharp, which a test assembly cannot reference,
// so the test only observes the log and the rendered frame.
public class LevelSmokeTest
{
    const float SimulatedSeconds = 60f;
    const float RealTimeLimit = 120f;

    // Odin Inspector 2.x serializes its data again while Unity imports an asset and drops
    // references to assets that are imported later. On a fresh Library the gunman and the
    // hero lose their projectile prefab that way, so every shot throws. The files on disk
    // are correct. Remove this entry once Odin is updated.
    static readonly string[] KnownExceptions = { "PathologicalGames.SpawnPool.Spawn" };


    [UnityTest, Timeout(300000)]
    public IEnumerator Level1_runs_without_exceptions()
    {
        yield return RunLevel("Assets/_ProjectGama/Scenes/Level1.unity", "Level1");
    }

    [UnityTest, Timeout(300000)]
    public IEnumerator Level4_runs_without_exceptions()
    {
        yield return RunLevel("Assets/_ProjectGama/Scenes/Level4.unity", "Level4");
    }

    static IEnumerator RunLevel(string scenePath, string name)
    {
        var exceptions = new Dictionary<string, int>();
        var known = new Dictionary<string, int>();
        void OnLog(string condition, string stackTrace, LogType type)
        {
            // The game catches exceptions in its update loop and logs them as errors.
            var isException = type == LogType.Exception || (type == LogType.Error && condition.Contains("Exception"));
            if (!isException) return;
            var lines = (condition + "\n" + stackTrace).Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();
            var key = string.Join(" | ", lines.Take(2));
            var bucket = KnownExceptions.Any(k => key.Contains(k)) ? known : exceptions;
            bucket[key] = bucket.TryGetValue(key, out var n) ? n + 1 : 1;
        }

        // The game logs its own errors; exceptions are collected and asserted below.
        LogAssert.ignoreFailingMessages = true;
        Application.logMessageReceived += OnLog;
        try
        {
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(scenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            yield return SceneManager.LoadSceneAsync(name, LoadSceneMode.Single);
#endif
            // Let Start() run, then make sure the simulation is not paused by the intro window.
            for (var i = 0; i < 30; i++) yield return null;
            if (Time.timeScale <= 0f) Time.timeScale = 1f;
            Time.timeScale = Mathf.Max(Time.timeScale, 3f);

            var simulatedEnd = Time.time + SimulatedSeconds;
            var realEnd = Time.realtimeSinceStartup + RealTimeLimit;
            while (Time.time < simulatedEnd && Time.realtimeSinceStartup < realEnd) yield return null;

            SaveCameraFrame(Path.Combine("Logs", "smoke-" + name + ".png"));

            // Stop the level so it cannot log into the next test.
            var level = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("after-" + name));
            yield return SceneManager.UnloadSceneAsync(level);
        }
        finally
        {
            Application.logMessageReceived -= OnLog;
            Time.timeScale = 1f;
        }

        var report = string.Join("\n", exceptions.OrderByDescending(e => e.Value).Select(e => e.Value + "x " + e.Key));
        var knownReport = string.Join("\n", known.Select(e => e.Value + "x (known) " + e.Key));
        File.WriteAllText(Path.Combine("Logs", "smoke-" + name + "-exceptions.txt"), report + "\n" + knownReport);
        Assert.IsEmpty(exceptions, "Exceptions while running " + name + ":\n" + report);
    }

    static void SaveCameraFrame(string path)
    {
        var camera = Camera.main != null ? Camera.main : Object.FindAnyObjectByType<Camera>();
        if (camera == null) return;

        var target = new RenderTexture(1280, 720, 24);
        var previousTarget = camera.targetTexture;
        var previousActive = RenderTexture.active;
        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;
        var frame = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        frame.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        frame.Apply();
        camera.targetTexture = previousTarget;
        RenderTexture.active = previousActive;
        File.WriteAllBytes(path, frame.EncodeToPNG());
        Object.Destroy(frame);
        target.Release();
    }
}
