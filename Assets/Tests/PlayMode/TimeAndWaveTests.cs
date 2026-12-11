using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine;
using Zf.TestBridge;

/// <summary>The game clock and the attack waves it triggers (TimeManager -> AttackSettings).</summary>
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

    [UnityTest]
    public IEnumerator Attack_wave_spawns_its_enemies_when_its_time_comes()
    {
        Assume.That(Game.AliveIds(Side.Enemy), Is.Empty, "PrepareArena should leave no enemies.");
        var dueAt = (int) Game.SecondsSinceLevelStart + 6;
        Game.ScheduleAttackWave("ZombieWeak", 3, dueAt);

        yield return Simulate(4f);
        Assert.That(Game.AliveIds(Side.Enemy), Is.Empty, "The wave spawned before its time.");

        yield return SimulateUntil(() => Game.AliveIds(Side.Enemy).Count > 0, 5f, "The wave never spawned.");
        Assert.That(Game.SecondsSinceLevelStart, Is.GreaterThanOrEqualTo(dueAt));
        Assert.That(Game.AliveIds(Side.Enemy).Count, Is.EqualTo(3));
        foreach (var id in Game.AliveIds(Side.Enemy))
        {
            Assert.That(Game.Get(id).PrefabId, Is.EqualTo("ZombieWeak"));
        }
    }

    [UnityTest]
    public IEnumerator Attack_wave_spawns_at_its_named_monster_spawn_point()
    {
        // Level1's ScenarioSettings names three spawn points (Unity-serialized since the Odin removal).
        var points = Game.MonsterSpawnPoints;
        Assert.That(points.Keys, Is.EqualTo(new[] { "zombie1", "zombie2", "zombie3" }));
        var target = points["zombie3"];
        Assume.That(Vector3.Distance(target, points["zombie1"]), Is.GreaterThan(5f), "The test needs spawn points far apart.");

        Game.ScheduleAttackWave("ZombieWeak", 2, (int) Game.SecondsSinceLevelStart + 1, "zombie3");
        yield return SimulateUntil(() => Game.AliveIds(Side.Enemy).Count == 2, 5f, "The wave never spawned.");

        foreach (var id in Game.AliveIds(Side.Enemy))
        {
            Assert.That(Vector3.Distance(Game.Get(id).Position, target), Is.LessThan(3f),
                $"Enemy {Game.Get(id)} spawned away from zombie3 at {target}.");
        }
    }
}
