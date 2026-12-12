using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Prefab ids are strings that live in the prefabs and content; saves write them and still read the old numbers.</summary>
public class PrefabIdTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Prefab_named_only_in_data_spawns_and_saves_its_string_id()
    {
        // No code names VodyanoyMiniBoss: its id is only on its prefab and in Content/.
        var entity = Game.Spawn("VodyanoyMiniBoss", At(0, 0));
        yield return null;
        var saved = Game.Get(entity);
        var json = Game.SaveEntityJson(entity);
        Assert.That(json, Does.Contain("\"prefabId\":\"VodyanoyMiniBoss\""), json);

        var loaded = Game.SaveAndLoadEntity(entity);
        yield return null;

        Assert.That(Game.Get(loaded).PrefabId, Is.EqualTo("VodyanoyMiniBoss"), Game.Get(loaded).ToString());
        Assert.That(Game.Get(loaded).Prefab, Is.EqualTo(saved.Prefab), Game.Get(loaded).ToString());
    }

    [UnityTest]
    public IEnumerator Entity_from_a_save_with_the_old_prefab_number_loads_back_as_its_prefab()
    {
        // Saves from before December 2026 hold the PrefabIds number: 120 was DemonicLeshy.
        var entity = Game.Spawn("DemonicLeshy", At(0, 0));
        yield return null;
        var saved = Game.Get(entity);

        var loaded = Game.LoadEntityFromLegacySave(entity, 120);
        yield return null;

        Assert.That(Game.Get(loaded).PrefabId, Is.EqualTo("DemonicLeshy"), Game.Get(loaded).ToString());
        Assert.That(Game.Get(loaded).Prefab, Is.EqualTo(saved.Prefab), Game.Get(loaded).ToString());
    }
}
