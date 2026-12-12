using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Zf.TestBridge;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

/// <summary>Entities a level keeps in its scene, such as the trees Level1 kept from map generation, carry their prefab's id.</summary>
public class SceneEntityTests
{
    [UnityTest]
    public IEnumerator Scene_entities_carry_the_id_of_the_prefab_they_copy([Values("Level1", "Level4")] string level)
    {
        LogAssert.ignoreFailingMessages = true; // the level logs its own errors; this test is about ids
#if UNITY_EDITOR
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode($"Assets/_ProjectGama/Scenes/{level}.unity", new LoadSceneParameters(LoadSceneMode.Single));
#else
        yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Single);
#endif
        yield return null;

        var errors = GameBridge.RequireDriver().ValidateSceneEntities();

        Assert.That(errors, Is.Empty, string.Join("\n", errors));
    }
}
