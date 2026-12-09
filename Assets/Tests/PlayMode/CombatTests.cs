using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>Units and traps acquire targets, fire pooled projectiles that deal damage, and enemies close in to fight.</summary>
public class CombatTests : ArenaTest
{
    // ShootingTarget is an enemy-side dummy with 101000 hp that stands still, so it survives any test and never
    // fights back. Shooters hold their position and fire only within their range (Soldier.maxShootDistance, 5 tiles
    // for the bowman), so the dummy is placed 4 tiles away.
    const string Dummy = "ShootingTarget";

    // Guards the bug where shooter prefabs lost their projectile reference and every shot threw.
    [UnityTest]
    public IEnumerator Shooting_soldier_damages_an_enemy([Values("Bowman", "Gunman", "VanDinci")] string shooter)
    {
        var soldier = Game.Spawn(shooter, At(-2, 0));
        var dummy = Game.Spawn(Dummy, At(2, 0));
        yield return null;
        var startHp = Game.Get(dummy).Hp;

        yield return SimulateUntil(
            () => Game.Get(dummy).Hp < startHp && Game.DamagedBy(dummy).Contains(soldier),
            20f,
            () => $"{shooter} never damaged the target. Shooter: {Game.Get(soldier)}; target: {Game.Get(dummy)}");
    }

    // Rotating traps aim on their own. The fixed GunTrap and ArrowTrap fire only when an enemy steps on the trap
    // triggers the player paints in front of them, which tests cannot set up yet.
    [UnityTest]
    public IEnumerator Shooting_trap_damages_an_enemy([Values("RotatingGunTrap", "RotatingArrowTrap")] string trapId)
    {
        // Traps only shoot enemies revealed from the fog of war and do not reveal it themselves; in the game,
        // nearby units and buildings do.
        Game.RevealMap();
        var trap = Game.Spawn(trapId, At(-1, 0));
        var dummy = Game.Spawn(Dummy, At(2, 0));
        yield return null;
        var startHp = Game.Get(dummy).Hp;

        yield return SimulateUntil(
            () => Game.Get(dummy).Hp < startHp && Game.DamagedBy(dummy).Contains(trap),
            20f,
            () => $"{trapId} never damaged the target. Trap: {Game.Get(trap)}; target: {Game.Get(dummy)}");
    }

    [UnityTest]
    public IEnumerator Fired_projectiles_return_to_the_pool()
    {
        Assume.That(Game.ActiveProjectiles, Is.Zero, "PrepareArena should leave no projectiles in flight.");
        var soldier = Game.Spawn("Bowman", At(-2, 0));
        var dummy = Game.Spawn(Dummy, At(2, 0));

        yield return SimulateUntil(() => Game.ActiveProjectiles > 0, 20f, "The bowman never fired a projectile.");

        // Stop shooting; every projectile in flight must hit or expire and be despawned.
        Game.Remove(soldier);
        Game.Remove(dummy);
        yield return SimulateUntil(() => Game.ActiveProjectiles == 0, 10f,
            () => $"{Game.ActiveProjectiles} projectiles were never despawned.");
    }

    [UnityTest]
    public IEnumerator Enemy_walks_to_its_target_and_attacks_it()
    {
        var worker = Game.Spawn("Worker", At(-5, 0));
        var zombie = Game.Spawn("Zombie", At(5, 0));
        yield return null;
        var workerHp = Game.Get(worker).Hp;
        var startDistance = Vector3.Distance(Game.Get(worker).Position, Game.Get(zombie).Position);
        Assume.That(startDistance, Is.GreaterThan(6f), "The zombie must have to walk to reach its target.");

        Game.OrderAttack(zombie, worker);

        yield return SimulateUntil(() => Game.Get(worker).Hp < workerHp, 30f,
            () => $"The zombie never hurt its target. Zombie: {Game.Get(zombie)}; target: {Game.Get(worker)}");
        Assert.That(Vector3.Distance(Game.Get(worker).Position, Game.Get(zombie).Position), Is.LessThan(2.5f),
            "The target was hurt but the zombie is not next to it.");
    }
}
