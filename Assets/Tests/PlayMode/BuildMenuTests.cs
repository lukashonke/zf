using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using Zf.TestBridge;

/// <summary>The build menu, defined in Content/build-menu.json.</summary>
public class BuildMenuTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Soldier_from_the_menu_gets_the_type_its_item_names()
    {
        // Soldiers / Spearman: "soldierType": "Spearman".
        var soldier = Game.BuildFromMenu("Soldiers", "Spearman", At(0, 0));
        yield return null;

        Assert.That(Game.Get(soldier).PrefabId, Is.EqualTo("Spearman"));
        Assert.That(Game.ReadField(soldier, "soldierType"), Is.EqualTo("Spearman"), "The spawned soldier must get the soldierType of its menu item.");
    }

    [UnityTest]
    public IEnumerator Horde_item_spawns_its_horde_around_the_first_enemy()
    {
        // AdminHordes / Crippled Zombies: "hordeSize": 10.
        var first = Game.BuildFromMenu("AdminHordes", "Crippled Zombies", At(0, 0));
        yield return null;

        var enemies = Game.AliveIds(Side.Enemy);
        Assert.That(enemies, Has.Member(first));
        Assert.That(enemies.Count, Is.EqualTo(11), () => $"The first zombie and a horde of 10 must spawn.\n{Game.DescribeLevel()}");
    }
}
