using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Attack types against armor types, defined in Content/damage.json.</summary>
public class DamageTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Attack_type_multiplier_scales_damage_against_the_armor_type()
    {
        // A Skeleton has Skeleton armor and no armor strength.
        var skeleton = Game.Spawn("Skeleton", At(0, 0));
        yield return null;
        var hp = Game.Get(skeleton).Hp;

        // damage.json, Skeleton: Arrow 0.25.
        Game.DamageAs(skeleton, 100, "Arrow");
        Assert.That(hp - Game.Get(skeleton).Hp, Is.EqualTo(25), "Arrow damage to a Skeleton");
        hp = Game.Get(skeleton).Hp;

        // damage.json, Skeleton: MeleeSmashing 2.
        Game.DamageAs(skeleton, 40, "MeleeSmashing");
        Assert.That(hp - Game.Get(skeleton).Hp, Is.EqualTo(80), "Smashing damage to a Skeleton");
        hp = Game.Get(skeleton).Hp;

        // Not listed for Skeleton, so 1.
        Game.DamageAs(skeleton, 30, "Magic");
        Assert.That(hp - Game.Get(skeleton).Hp, Is.EqualTo(30), "Magic damage to a Skeleton");
    }
}
