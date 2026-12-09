using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Resources: income, spending and storage capacity (Gamestatus).</summary>
public class EconomyTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Money_is_added_and_spent_only_when_affordable()
    {
        var start = Game.GetResource("Money");
        yield return null;

        Game.AddResource("Money", 100);
        Assert.That(Game.GetResource("Money"), Is.EqualTo(start + 100));

        Assert.That(Game.Pay("Money", 30), Is.True);
        Assert.That(Game.GetResource("Money"), Is.EqualTo(start + 70));

        Assert.That(Game.Pay("Money", start + 71), Is.False, "Paying more than the player has must be refused.");
        Assert.That(Game.GetResource("Money"), Is.EqualTo(start + 70), "A refused payment must not change the balance.");
    }

    [UnityTest]
    public IEnumerator Resources_are_capped_by_storage_capacity()
    {
        var capacity = Game.GetResourceCapacity("Wood");
        yield return null;
        Assume.That(capacity, Is.GreaterThan(0), "Level1 is expected to limit wood by storage capacity.");

        Game.AddResource("Wood", capacity + 500);
        Assert.That(Game.GetResource("Wood"), Is.EqualTo(capacity));

        Game.AddResource("Wood", 10);
        Assert.That(Game.GetResource("Wood"), Is.EqualTo(capacity), "Adding to a full storage must not exceed capacity.");
    }
}
