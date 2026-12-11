using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Unit levels, experience and level-up rewards, defined in Content/progress.json.</summary>
public class ProgressTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Experience_levels_a_unit_up_and_unlocks_its_skills_and_upgrades()
    {
        var vanDinci = Game.Spawn("VanDinci", At(0, 0));
        yield return null;
        var level = int.Parse(Game.ReadField(vanDinci, "level"));
        var shootDamage = int.Parse(Game.ReadField(vanDinci, "shootDamage"));
        Assume.That(level, Is.EqualTo(1), "A spawned Van Dinci starts at level 1.");
        Assume.That(Game.SkillIds(vanDinci), Has.No.Member("VanDinci_QuickModification_Lv1"));

        // progress.json: level 2 needs 50 experience and gives VanDinci_QuickModification_Lv1.
        Game.AddExperience(vanDinci, 49);
        Assert.That(Game.ReadField(vanDinci, "level"), Is.EqualTo("1"), "49 experience is not enough for level 2");
        Game.AddExperience(vanDinci, 1);
        Assert.That(Game.ReadField(vanDinci, "level"), Is.EqualTo("2"), "50 experience reaches level 2");
        Assert.That(Game.SkillIds(vanDinci), Has.Member("VanDinci_QuickModification_Lv1"), "Skill unlocked at level 2");

        // progress.json: level 3 needs 200 and applies VanDinci_Level3, which adds 20 shoot damage.
        Game.AddExperience(vanDinci, 150);
        Assert.That(Game.ReadField(vanDinci, "level"), Is.EqualTo("3"), "200 experience reaches level 3");
        Assert.That(int.Parse(Game.ReadField(vanDinci, "shootDamage")), Is.EqualTo(shootDamage + 20), "Upgrade applied at level 3");
    }
}
