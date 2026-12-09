using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using Zf.TestBridge;

/// <summary>Spawning, damage, death and removal of entities: the bookkeeping every other system relies on.</summary>
public class EntityLifecycleTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Spawned_entities_get_unique_ids_and_are_registered()
    {
        var zombie = Game.Spawn("Zombie", At(0, 0));
        var bowman = Game.Spawn("Bowman", At(-6, 0));
        yield return null; // Entity.Start adds the entity to the update list on its first frame.

        Assert.That(zombie, Is.GreaterThan(0));
        Assert.That(bowman, Is.Not.EqualTo(zombie));

        var z = Game.Get(zombie);
        Assert.That(z.Exists && z.IsRegistered && z.IsAlive, z.ToString());
        Assert.That(z.PrefabId, Is.EqualTo("Zombie"));
        Assert.That(z.Side, Is.EqualTo(Side.Enemy));
        Assert.That(z.Hp, Is.EqualTo(z.MaxHp).And.GreaterThan(0));

        var b = Game.Get(bowman);
        Assert.That(b.Exists && b.IsRegistered && b.IsAlive, b.ToString());
        Assert.That(b.Side, Is.EqualTo(Side.Player));

        Assert.That(Game.AliveIds(Side.Enemy), Has.Member(zombie).And.No.Member(bowman));
        Assert.That(Game.AliveIds(Side.Player), Has.Member(bowman));
    }

    [UnityTest]
    public IEnumerator Damage_reduces_hp_and_a_lethal_hit_kills()
    {
        var zombie = Game.Spawn("Zombie", At(0, 0));
        yield return null;
        var before = Game.Get(zombie);
        Assume.That(before.Armor, Is.Zero, "This test expects an unarmored zombie: " + before);

        Game.Damage(zombie, 10);
        Assert.That(Game.Get(zombie).Hp, Is.EqualTo(before.Hp - 10));
        Assert.That(Game.Get(zombie).IsAlive);

        Game.Damage(zombie, before.Hp);
        var dead = Game.Get(zombie);
        Assert.That(dead.IsAlive, Is.False, dead.ToString());
        Assert.That(Game.AliveIds(Side.Enemy), Has.No.Member(zombie));

        // A dead character stays in the world as a body (workers carry bodies away).
        yield return Simulate(1f);
        Assert.That(Game.Get(zombie).Exists, "The dead body disappeared immediately.");
    }

    [UnityTest]
    public IEnumerator Removed_entity_is_destroyed_and_unregistered()
    {
        var zombie = Game.Spawn("Zombie", At(0, 0));
        yield return null;
        Assume.That(Game.Get(zombie).IsRegistered);

        Game.Remove(zombie);
        yield return null; // Unity destroys objects at the end of the frame.

        Assert.That(Game.Get(zombie).Exists, Is.False);
        Assert.That(Game.AliveIds(Side.Enemy), Has.No.Member(zombie));
    }
}
