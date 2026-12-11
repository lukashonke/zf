using System.Collections;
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
}
