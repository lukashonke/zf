using System.Collections;
using System.Globalization;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Upgrades bought on entities, defined in Content/purchasables.</summary>
public class UpgradeTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Trap_upgrade_from_content_changes_the_traps_stats()
    {
        // RotatingGunTrap_SnipingKit: projectileDamage x2, maxTriggerDistanceFromTrap = 11.
        var trap = Game.Spawn("RotatingGunTrap", At(0, 0));
        yield return null;
        var damage = float.Parse(Game.ReadField(trap, "projectileDamage"), CultureInfo.InvariantCulture);

        Assert.That(Game.BuyUpgrade(trap, "RotatingGunTrap_SnipingKit"), Is.True, "The trap must offer the Sniping Kit and accept it.");

        Assert.That(float.Parse(Game.ReadField(trap, "projectileDamage"), CultureInfo.InvariantCulture), Is.EqualTo(damage * 2).Within(0.001f));
        Assert.That(float.Parse(Game.ReadField(trap, "maxTriggerDistanceFromTrap"), CultureInfo.InvariantCulture), Is.EqualTo(11f).Within(0.001f));
    }

    [UnityTest]
    public IEnumerator Excluding_upgrade_cannot_be_bought_after_its_rival()
    {
        // The Sniping Kit lists RotatingGunTrap_ReloadSpeed in disabledPurchases.
        var trap = Game.Spawn("RotatingGunTrap", At(0, 0));
        yield return null;

        Assume.That(Game.AvailableUpgrades(trap), Has.Member("RotatingGunTrap_SnipingKit"));

        Assert.That(Game.BuyUpgrade(trap, "RotatingGunTrap_ReloadSpeed"), Is.True);
        Assert.That(Game.AvailableUpgrades(trap), Has.No.Member("RotatingGunTrap_SnipingKit"),
            "An upgrade whose rival the trap owns must not be offered.");
    }
}
