using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

/// <summary>Popup and encyclopedia pages, defined in Content/pages.</summary>
public class PageTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Popup_page_renders_its_header_and_sections()
    {
        // Content/pages/Win.json: header "Mission Victory", a Title and a TitleWithLeftImage section.
        var texts = Game.ShowPopupPage("Win");
        yield return null;

        Assert.That(texts[0], Is.EqualTo("Mission Victory"), "The popup header must be the page's header.");
        Assert.That(texts, Has.Member("You have finished the mission!").And.Member("Thank you, here's a gift for you. "),
            () => "Every section of the page must be rendered: " + string.Join(" | ", texts));
    }
}
