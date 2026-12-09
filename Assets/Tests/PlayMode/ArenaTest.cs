using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Zf.TestBridge;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Base class for gameplay tests. Before each test it loads Level1, waits until the level has started and turns it
/// into a quiet arena (no waves, spawners, units or traps; see IGameDriver.PrepareArena). After each test it unloads
/// the level, restores Time.timeScale and fails the test if the game logged an exception.
/// Tests drive and observe the game only through <see cref="Game"/> (the IGameDriver seam).
/// </summary>
public abstract class ArenaTest
{
    protected const string LevelPath = "Assets/_ProjectGama/Scenes/Level1.unity";
    protected const string LevelName = "Level1";

    /// <summary>Simulation speed during tests. Physics and AI still step at their normal fixed rate.</summary>
    protected const float TimeScale = 4f;

    /// <summary>Real seconds any single wait may take before the test gives up, whatever the simulated budget.</summary>
    const float RealTimeLimitPerWait = 60f;

    /// <summary>
    /// The seam to the game. Reading it also relaxes LogAssert for the current test step, because Unity resets
    /// LogAssert.ignoreFailingMessages between set-up and the test body; game errors are reported by the tear-down.
    /// </summary>
    protected IGameDriver Game
    {
        get
        {
            LogAssert.ignoreFailingMessages = true;
            return game;
        }
    }

    IGameDriver game;

    readonly List<string> exceptions = new List<string>();

    [UnitySetUp]
    public IEnumerator LoadArena()
    {
        // The game logs its own errors. LogAssert must be relaxed inside the coroutine, every time.
        LogAssert.ignoreFailingMessages = true;
        exceptions.Clear();
        Application.logMessageReceived += OnLog;

        game = GameBridge.RequireDriver();

#if UNITY_EDITOR
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(LevelPath, new LoadSceneParameters(LoadSceneMode.Single));
#else
        yield return SceneManager.LoadSceneAsync(LevelName, LoadSceneMode.Single);
#endif

        var realEnd = Time.realtimeSinceStartup + RealTimeLimitPerWait;
        while (!Game.IsLevelReady)
        {
            if (Time.realtimeSinceStartup > realEnd) Assert.Fail("Level1 did not become ready in time.");
            yield return null;
        }

        // Let every Start() run (Gamesystem applies level settings one second in), then clear the level.
        Time.timeScale = 1f;
        yield return new WaitForSeconds(1.2f);
        Game.PrepareArena();
        yield return null;
        yield return null;

        Time.timeScale = TimeScale;
        LogAssert.ignoreFailingMessages = true;
    }

    [UnityTearDown]
    public IEnumerator UnloadArena()
    {
        LogAssert.ignoreFailingMessages = true;
        Time.timeScale = 1f;

        // Unload the level so it cannot act or log into the next test.
        var level = SceneManager.GetActiveScene();
        if (level.name == LevelName)
        {
            SceneManager.SetActiveScene(SceneManager.CreateScene("after-" + TestContext.CurrentContext.Test.Name));
            yield return SceneManager.UnloadSceneAsync(level);
        }

        Application.logMessageReceived -= OnLog;

        if (exceptions.Count > 0)
        {
            Assert.Fail("The game logged exceptions:\n" + string.Join("\n", exceptions.Distinct().Take(10)));
        }
    }

    void OnLog(string condition, string stackTrace, LogType type)
    {
        // The game catches exceptions in its update loop and logs them as errors.
        var isException = type == LogType.Exception || (type == LogType.Error && condition.Contains("Exception"));
        if (!isException) return;
        // The game logs caught exceptions with their own stack trace inside the message; prefer the first game frame.
        var lines = (condition + "\n" + stackTrace).Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
        var frame = lines.Skip(1).FirstOrDefault(l => l.Contains("_ProjectGama")) ?? lines.Skip(1).FirstOrDefault();
        exceptions.Add(lines.FirstOrDefault() + (frame != null ? " | " + frame : ""));
    }

    /// <summary>Lets the game run for the given simulated seconds.</summary>
    protected IEnumerator Simulate(float simulatedSeconds)
    {
        LogAssert.ignoreFailingMessages = true;
        var simulatedEnd = Time.time + simulatedSeconds;
        var realEnd = Time.realtimeSinceStartup + RealTimeLimitPerWait;
        while (Time.time < simulatedEnd && Time.realtimeSinceStartup < realEnd) yield return null;
        if (Time.time < simulatedEnd) Assert.Fail($"Only {simulatedSeconds - (simulatedEnd - Time.time):F1} of {simulatedSeconds} simulated seconds passed within {RealTimeLimitPerWait} real seconds.");
    }

    /// <summary>
    /// Lets the game run until the condition holds, and fails the test with the message (plus a level summary)
    /// if it does not hold within the simulated-seconds budget.
    /// </summary>
    protected IEnumerator SimulateUntil(Func<bool> condition, float maxSimulatedSeconds, Func<string> failureMessage)
    {
        LogAssert.ignoreFailingMessages = true;
        var simulatedEnd = Time.time + maxSimulatedSeconds;
        var realEnd = Time.realtimeSinceStartup + RealTimeLimitPerWait;
        while (!condition())
        {
            if (Time.time >= simulatedEnd || Time.realtimeSinceStartup >= realEnd)
            {
                Assert.Fail($"{failureMessage()}\n(gave up after {maxSimulatedSeconds} simulated seconds)\nLevel: {Game.DescribeLevel()}");
            }

            yield return null;
        }
    }

    protected IEnumerator SimulateUntil(Func<bool> condition, float maxSimulatedSeconds, string failureMessage)
    {
        return SimulateUntil(condition, maxSimulatedSeconds, () => failureMessage);
    }

    /// <summary>A point in the arena, offset from its center by the given number of tiles.</summary>
    protected Vector3 At(float x, float y) => Game.NearestWalkable(Game.ArenaCenter + new Vector3(x, y, 0f));
}
