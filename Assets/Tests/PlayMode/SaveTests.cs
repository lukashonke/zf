using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Entities written and read through Gamesaver's JSON (no save file is touched).</summary>
public class SaveTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Entity_with_upgrades_survives_a_save_and_load()
    {
        var trap = Game.Spawn("RotatingGunTrap", At(0, 0));
        var copy = Game.Spawn("RotatingGunTrap", At(2, 0));
        yield return null;
        Assert.That(Game.BuyUpgrade(trap, "RotatingGunTrap_SnipingKit"), Is.True, "The trap must offer the Sniping Kit and accept it.");

        var json = Game.SaveEntityJson(trap);
        // The format existing save files have: sets as {"$type": ..., "$values": [...]}.
        Assert.That(json, Does.Contain("\"upgrades\":{\"$type\":\"System.Collections.Generic.HashSet`1").And.Contain("\"$values\":[\"RotatingGunTrap_SnipingKit\"]"), json);

        Game.LoadEntityJson(copy, json);

        Assert.That(Game.ReadField(copy, "upgrades"), Is.EqualTo("RotatingGunTrap_SnipingKit"));
    }

    [UnityTest]
    public IEnumerator Soldier_survives_a_save_and_load()
    {
        // A soldier saves its guardTarget, a Vector3.
        var soldier = Game.Spawn("Gunman", At(0, 0));
        var copy = Game.Spawn("Gunman", At(2, 0));
        yield return null;
        Game.Damage(soldier, 7);

        var json = Game.SaveEntityJson(soldier);
        var guardTarget = Regex.Match(json, "\"guardTarget\":\\{[^}]*\\}");
        Assert.That(guardTarget.Success, Is.True, "guardTarget must be saved as {\"x\", \"y\", \"z\"}: " + json);
        json = json.Replace(guardTarget.Value, "\"guardTarget\":{\"x\":1.5,\"y\":-2.0,\"z\":0.0}");

        Game.LoadEntityJson(copy, json);

        Assert.That(Game.Get(copy).Hp, Is.EqualTo(Game.Get(soldier).Hp), json);
        Assert.That(Game.ReadField(copy, "guardTarget"), Is.EqualTo("(1.50, -2.00, 0.00)"), json);
    }

    [UnityTest]
    public IEnumerator Variant_prefab_loads_back_as_itself([Values("DemonicLeshy", "StoneDoor", "ZombieCorpse")] string prefabId)
    {
        // These shared their prefabId with another prefab (Leshy, BearTrap, Zombie), and loading looks the prefab up by that id.
        var entity = Game.Spawn(prefabId, At(0, 0));
        yield return null;
        var saved = Game.Get(entity);

        var loaded = Game.SaveAndLoadEntity(entity);
        yield return null;

        Assert.That(Game.Get(loaded).PrefabId, Is.EqualTo(prefabId), Game.Get(loaded).ToString());
        Assert.That(Game.Get(loaded).Prefab, Is.EqualTo(saved.Prefab), Game.Get(loaded).ToString());
    }
}
