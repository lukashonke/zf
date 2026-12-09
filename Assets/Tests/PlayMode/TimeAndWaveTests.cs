using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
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
}
