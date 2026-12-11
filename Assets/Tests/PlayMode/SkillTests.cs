using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Skills units cast, defined in Content/skills.</summary>
public class SkillTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Area_skill_from_content_frightens_enemies_and_its_additional_skill_buffs_soldiers()
    {
        // VanDinci_PerfectHuman_Lv1: FearEffect on enemies within 3 tiles; it also calls
        // VanDinci_PerfectHuman_Lv1_Buff, which gives soldiers and workers within 3 tiles a ReloadSpeedBuffEffect.
        var caster = Game.Spawn("VanDinci", At(0, 0));
        var ally = Game.Spawn("Bowman", At(-1, 0));
        var enemy = Game.Spawn("Zombie", At(2, 0));
        yield return null;

        Assert.That(Game.UseSkill(caster, "VanDinci_PerfectHuman_Lv1"), Is.True, "VanDinci must be able to cast the skill.");

        yield return SimulateUntil(() => Game.ActiveEffects(enemy).Contains("FearEffect"), 5f,
            () => $"The enemy was not frightened. Enemy effects: [{string.Join(", ", Game.ActiveEffects(enemy))}]");
        Assert.That(Game.ActiveEffects(ally), Has.Member("ReloadSpeedBuffEffect"), "The additional skill must buff the nearby soldier.");
        Assert.That(Game.UseSkill(caster, "VanDinci_PerfectHuman_Lv1"), Is.False, "The 45 s reuse delay from the JSON must block a second cast.");
    }
}
