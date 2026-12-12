using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>The entity prefabs under Assets/_ProjectGama/Prefabs, Gamesystem's prefab lookup built from them, and the content that names them.</summary>
public class PrefabTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Every_entity_prefab_has_its_own_id_and_the_lookup_and_content_agree()
    {
        var errors = Game.ValidatePrefabs();
        yield return null;

        Assert.That(errors, Is.Empty, string.Join("\n", errors));
    }
}
