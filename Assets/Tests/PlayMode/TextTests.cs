using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Display names and descriptions of prefabs, defined in Content/texts.json.</summary>
public class TextTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Context_menu_shows_the_name_and_descriptions_of_the_prefab()
    {
        var bowman = Game.Spawn("Bowman", At(0, 0));
        yield return null;

        var info = Game.ShowContextMenuInfo(bowman);

        // texts.json, Bowman.
        Assert.That(info[0], Is.EqualTo("Bowman"), "Title");
        Assert.That(info[1], Is.EqualTo("Quick soldier equipped with bow which excels in high numbers."), "Short description");
        Assert.That(info[2], Is.EqualTo("- Generates little noise when shooting\n- Light Armor"), "Additional description");
    }
}
