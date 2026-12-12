using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Zf.TestBridge;

/// <summary>
/// The game starts at the Menu scene (build index 0); its level buttons load their level by scene name.
/// Not an ArenaTest: the arena loads Level1 itself.
/// </summary>
public class MenuTests
{
    const float RealTimeLimit = 60f;

    readonly List<string> exceptions = new List<string>();

    void OnLog(string condition, string stackTrace, LogType type)
    {
        // The game catches exceptions in its update loop and logs them as errors.
        if (type == LogType.Exception || (type == LogType.Error && condition.Contains("Exception")))
        {
            exceptions.Add(condition);
        }
    }

    [UnityTest]
    public IEnumerator Menu_button_starts_its_level([Values("Level1", "Level4")] string levelName)
    {
        var buttonName = levelName + "Button";
        LogAssert.ignoreFailingMessages = true;
        exceptions.Clear();
        Application.logMessageReceived += OnLog;
        try
        {
            var game = GameBridge.RequireDriver();
            Assert.That(SceneUtility.GetScenePathByBuildIndex(0), Does.EndWith("/Menu.unity"), "The build must start at the menu.");

            yield return SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
            var button = GameObject.Find(buttonName);
            Assert.That(button, Is.Not.Null, $"The menu has no {buttonName}.");

            button.GetComponent<Button>().onClick.Invoke();

            var realEnd = Time.realtimeSinceStartup + RealTimeLimit;
            while (!(SceneManager.GetActiveScene().name == levelName && game.IsLevelReady))
            {
                if (Time.realtimeSinceStartup > realEnd)
                {
                    Assert.Fail($"{buttonName} did not start {levelName}; active scene: {SceneManager.GetActiveScene().name}, level ready: {game.IsLevelReady}.");
                }
                yield return null;
            }

            // Let the level run past Gamesystem's one-second settings step.
            yield return new WaitForSecondsRealtime(2f); // the mission intro window pauses game time
            LogAssert.ignoreFailingMessages = true;
            Assert.That(Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsSortMode.None), Has.Length.EqualTo(1), "The menu's EventSystem outlived the menu.");

            var level = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("after-" + levelName));
            yield return SceneManager.UnloadSceneAsync(level);
        }
        finally
        {
            Application.logMessageReceived -= OnLog;
            Time.timeScale = 1f;
        }

        Assert.IsEmpty(exceptions, "The game logged exceptions:\n" + string.Join("\n", exceptions));
    }
}
