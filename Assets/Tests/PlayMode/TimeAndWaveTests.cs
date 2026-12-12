using System.Collections;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine;
using Zf.TestBridge;

/// <summary>The game clock and the attack waves of Content/levels/&lt;scene&gt;/waves.json (AttackSettings).</summary>
public class TimeAndWaveTests : ArenaTest
{
    // TimeManager.secondsPerSecond: game seconds per simulated second.
    const double GameSecondsPerSecond = 144;

    [UnityTest]
    public IEnumerator Game_clock_advances_with_simulated_time()
    {
        var start = Game.GameTimeSeconds;
        yield return Simulate(5f);
        var elapsed = Game.GameTimeSeconds - start;

        // Five simulated seconds; allow one frame of slack on each side.
        Assert.That(elapsed, Is.InRange(GameSecondsPerSecond * 4.5, GameSecondsPerSecond * 5.5));
    }

    /// <summary>A waves.json with one scripted wave of <paramref name="count"/> enemies.</summary>
    static string OneWave(string id, double at, string spawn, int count, string more = "") =>
        $@"{{ ""waves"": [ {Wave(id, at, spawn, count)}{more} ] }}";

    static string Wave(string id, double at, string spawn, int count) =>
        $@"{{ ""id"": ""{id}"", ""at"": {at.ToString(CultureInfo.InvariantCulture)}, ""spawnedGroups"": [ {{ ""spawnPosition"": ""{spawn}"", " +
        $@"""entitiesToSpawn"": [ {{ ""enemy"": ""ZombieWeak"", ""minCount"": {count}, ""maxCount"": {count} }} ] }} ] }}";

    [UnityTest]
    public IEnumerator Json_wave_spawns_its_enemies_at_its_named_spawn_point_when_its_time_comes()
    {
        Assume.That(Game.AliveIds(Side.Enemy), Is.Empty, "PrepareArena should leave no enemies.");
        // Level1's ScenarioSettings names three spawn points; waves.json refers to them by name.
        var points = Game.MonsterSpawnPoints;
        Assert.That(points.Keys, Is.EqualTo(new[] { "zombie1", "zombie2", "zombie3" }));
        var target = points["zombie3"];
        Assume.That(Vector3.Distance(target, points["zombie1"]), Is.GreaterThan(5f), "The test needs spawn points far apart.");

        Assert.That(Game.LoadLevelWaves(OneWave("test", 6, "zombie3", 3)), Is.Null);

        yield return Simulate(4f);
        Assert.That(Game.AliveIds(Side.Enemy), Is.Empty, "The wave spawned before its time.");

        yield return SimulateUntil(() => Game.AliveIds(Side.Enemy).Count > 0, 5f, "The wave never spawned.");
        Assert.That(Game.ScenarioSeconds, Is.GreaterThanOrEqualTo(6));
        Assert.That(Game.AliveIds(Side.Enemy).Count, Is.EqualTo(3));
        foreach (var id in Game.AliveIds(Side.Enemy))
        {
            Assert.That(Game.Get(id).PrefabId, Is.EqualTo("ZombieWeak"));
            Assert.That(Vector3.Distance(Game.Get(id).Position, target), Is.LessThan(3f),
                $"Enemy {Game.Get(id)} spawned away from zombie3 at {target}.");
        }
    }

    [UnityTest]
    public IEnumerator Scenario_clock_stands_while_a_wave_is_alive()
    {
        Assert.That(Game.LoadLevelWaves(OneWave("first", 1, "zombie1", 1, ", " + Wave("second", 3, "zombie2", 2))), Is.Null);
        yield return SimulateUntil(() => Game.AliveIds(Side.Enemy).Count == 1, 5f, "The first wave never spawned.");
        var first = Game.AliveIds(Side.Enemy).Single();

        yield return Simulate(5f);
        Assert.That(Game.AliveIds(Side.Enemy), Is.EqualTo(new[] { first }), "The second wave spawned while the first was alive.");
        Assert.That(Game.ScenarioSeconds, Is.LessThan(3), "The scenario clock ran on while a wave was alive.");

        Game.Damage(first, 100000);
        yield return SimulateUntil(() => Game.AliveIds(Side.Enemy).Count == 2, 10f, "The second wave never spawned after the first died.");
    }

    [UnityTest]
    public IEnumerator Json_wave_with_an_unknown_spawn_point_is_rejected()
    {
        var error = Game.LoadLevelWaves(OneWave("test", 1, "zombie9", 1));
        Assert.That(error, Is.Not.Null, "A wave at an unknown spawn point loaded.");
        Assert.That(error, Does.Contain("levels/Level1/waves.json").And.Contain("waves[0].spawnedGroups[0].spawnPosition").And.Contain("zombie9"));
        yield return Simulate(3f);
        Assert.That(Game.AliveIds(Side.Enemy), Is.Empty, "The rejected wave spawned.");
    }
}
