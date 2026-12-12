using System.IO;
using NUnit.Framework;
using Zf.TestBridge;

// Content/ is loaded through the game's own ContentDatabase; no level is needed.
public class ContentTests
{
    static IGameDriver Game => GameBridge.RequireDriver();

    [Test]
    public void All_content_loads()
    {
        var error = Game.ReloadContent();
        Assert.That(error, Is.Null, error);
    }

    [TestCase("{ \"$type\": \"UpgradeDef\", \"nmae\": \"Typo\" }", "nmae", TestName = "Broken_content_is_rejected(unknown field)")]
    [TestCase("{ \"$type\": \"NoSuchDef\" }", "NoSuchDef", TestName = "Broken_content_is_rejected(unknown type)")]
    [TestCase("{ \"$type\": \"UpgradeDef\", \"requiresUnlocked\": [\"NoSuchPrefab\"] }", "NoSuchPrefab", TestName = "Broken_content_is_rejected(unknown enum name)")]
    [TestCase("{ \"$type\": \"UpgradeDef\", \"icon\": \"_ProjectGama/NoSuch.png#x\" }", "_ProjectGama/NoSuch.png#x", TestName = "Broken_content_is_rejected(missing asset)")]
    [TestCase("{ \"$type\": \"UpgradeDef\", \"requiresPurchased\": [\"NoSuchItem\"] }", "NoSuchItem", TestName = "Broken_content_is_rejected(dangling id)")]
    [TestCase("{ \"$type\": \"UpgradeDef\", ", "Broken.json", TestName = "Broken_content_is_rejected(syntax error)")]
    public void Broken_content_is_rejected(string json, string expectedInMessage)
    {
        var folder = Path.Combine(Path.GetTempPath(), "zf-content-test-" + Path.GetRandomFileName());
        Directory.CreateDirectory(Path.Combine(folder, "purchasables"));
        try
        {
            File.WriteAllText(Path.Combine(folder, "purchasable-settings.json"), "[]");
            File.WriteAllText(Path.Combine(folder, "purchasables", "Broken.json"), json);

            var error = Game.ReloadContent(folder);

            Assert.That(error, Is.Not.Null, "Broken content loaded without an error.");
            Assert.That(error, Does.Contain("purchasables/Broken.json").And.Contain(expectedInMessage));
            Assert.That(Game.ReloadContent(), Is.Null, "Content/ no longer loads after loading a broken folder.");
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [TestCase("[ { \"prefabId\": \"NoSuchPrefab\", \"name\": \"X\" } ]", "NoSuchPrefab", "Path 'prefabId', line 1", TestName = "Broken_texts_are_rejected(unknown prefab)")]
    [TestCase("[ { \"prefabId\": \"Bowman\" }, { \"prefabId\": \"Bowman\" } ]", "Bowman is already listed at [0]", "[1].prefabId", TestName = "Broken_texts_are_rejected(duplicate prefab)")]
    public void Broken_texts_are_rejected(string json, string expectedInMessage, string expectedPath)
    {
        var folder = Path.Combine(Path.GetTempPath(), "zf-content-test-" + Path.GetRandomFileName());
        Directory.CreateDirectory(folder);
        try
        {
            File.WriteAllText(Path.Combine(folder, "texts.json"), json);

            var error = Game.ReloadContent(folder);

            Assert.That(error, Is.Not.Null, "Broken texts loaded without an error.");
            Assert.That(error, Does.Contain("texts.json").And.Contain(expectedInMessage).And.Contain(expectedPath));
            Assert.That(Game.ReloadContent(), Is.Null, "Content/ no longer loads after loading a broken folder.");
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [TestCase(@"{ ""waves"": [ { ""id"": ""a"", ""at"": 5 }, { ""id"": ""a"", ""at"": 9 } ] }", "waves[1].id", TestName = "Broken_waves_are_rejected(duplicate id)")]
    [TestCase(@"{ ""continuousAttacks"": [ { ""id"": ""c"", ""start"": -1, ""duration"": 10, ""defaultSpawns"": [""zombie1""] } ] }", "continuousAttacks[0].start", TestName = "Broken_waves_are_rejected(negative time)")]
    [TestCase(@"{ ""waves"": [ { ""id"": ""a"", ""spawnedGroups"": [ { ""spawnPosition"": ""zombie1"", ""entitiesToSpawn"": [ { ""enemy"": ""NoSuchEnemy"" } ] } ] } ] }", "NoSuchEnemy", TestName = "Broken_waves_are_rejected(unknown enemy)")]
    public void Broken_waves_are_rejected(string json, string expectedInMessage)
    {
        var folder = Path.Combine(Path.GetTempPath(), "zf-content-test-" + Path.GetRandomFileName());
        Directory.CreateDirectory(Path.Combine(folder, "purchasables"));
        Directory.CreateDirectory(Path.Combine(folder, "levels", "Test"));
        try
        {
            File.WriteAllText(Path.Combine(folder, "purchasable-settings.json"), "[]");
            File.WriteAllText(Path.Combine(folder, "levels", "Test", "waves.json"), json);

            var error = Game.ReloadContent(folder);

            Assert.That(error, Is.Not.Null, "Broken waves loaded without an error.");
            Assert.That(error, Does.Contain("levels/Test/waves.json").And.Contain(expectedInMessage));
            Assert.That(Game.ReloadContent(), Is.Null, "Content/ no longer loads after loading a broken folder.");
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [TestCase("[ { \"monsterClass\": \"Zombie\", \"enemies\": [\"Bowman\"] } ]", "[0].enemies[0]: Bowman is not the id of an enemy prefab", TestName = "Broken_continuous_attacks_are_rejected(not an enemy)")]
    [TestCase("[ { \"monsterClass\": \"Zombie\", \"enemies\": [\"NoSuchPrefab\"] } ]", "NoSuchPrefab", TestName = "Broken_continuous_attacks_are_rejected(unknown prefab)")]
    [TestCase("[ { \"monsterClass\": \"Zombie\", \"enemies\": [\"Zombie\"] } ]", "CrippledZombie is not listed", TestName = "Broken_continuous_attacks_are_rejected(missing class)")]
    public void Broken_continuous_attacks_are_rejected(string json, string expectedInMessage)
    {
        var folder = Path.Combine(Path.GetTempPath(), "zf-content-test-" + Path.GetRandomFileName());
        Directory.CreateDirectory(folder);
        try
        {
            File.WriteAllText(Path.Combine(folder, "continuous-attacks.json"), json);

            var error = Game.ReloadContent(folder);

            Assert.That(error, Is.Not.Null, "Broken continuous attacks loaded without an error.");
            Assert.That(error, Does.Contain("continuous-attacks.json").And.Contain(expectedInMessage));
            Assert.That(Game.ReloadContent(), Is.Null, "Content/ no longer loads after loading a broken folder.");
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }
}
