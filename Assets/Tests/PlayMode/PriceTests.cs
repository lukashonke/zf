using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Prices of buildable prefabs, defined in Content/prices.json.</summary>
public class PriceTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Menu_item_charges_the_price_of_its_prefab()
    {
        Game.AddResource("Money", 1000);
        Game.AddResource("Wood", 100);
        yield return null;
        var money = Game.GetResource("Money");
        var wood = Game.GetResource("Wood");

        // prices.json, Bowman: 100 Money and 50 Wood.
        Assert.That(Game.PayForMenuItem("Soldiers", "Bowman"), Is.True, "The player can afford a Bowman.");
        Assert.That(money - Game.GetResource("Money"), Is.EqualTo(100), "Money paid for a Bowman");
        Assert.That(wood - Game.GetResource("Wood"), Is.EqualTo(50), "Wood paid for a Bowman");
    }

    [UnityTest]
    public IEnumerator Items_of_the_same_prefab_share_its_price()
    {
        Game.AddResource("Money", 1000);
        yield return null;
        var money = Game.GetResource("Money");

        // The Vampire and Wood Demon attack baits build a SkeletonBait, so they cost what prices.json gives SkeletonBait: 300 Money.
        Assert.That(Game.PayForMenuItem("Baits", "Attack Bait (Vampire)"), Is.True);
        Assert.That(money - Game.GetResource("Money"), Is.EqualTo(300), "Money paid for Attack Bait (Vampire)");
    }
}
