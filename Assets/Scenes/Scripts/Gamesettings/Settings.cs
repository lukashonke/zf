using System;
using Pathfinding;

namespace Assets.Scenes.Scripts.Gamesettings
{
    [Serializable]
    public class Settings
    {
        public ZombieSettings zombie;
        public SoldierSettings soldier;
        public PossessedSettings possessed;

        public PathfindingSettings pathfinding;
    }

    [Serializable]
    public class PathfindingSettings
    {
        public uint PenaltyPerClaimedNode = 100;
        public uint PenaltyReducePerClaimed = 100 * 10;
    }

    [Serializable]
    public class WorkerSettings
    {
        public int hp = 30;
        public float moveSpeed = 1f;

        // character
        public float deadBodySlowOthersMul = 0.5f;
        public float primaryAttackDistance = 10f;
        public float meleeDistance = 0.75f;
        public int meleeDamage = 10;
        public int meleeDamageRandomAdd = 1;
        public float minSeekPathPeriod = 0.5f;
        public float maxSeekPathPeriod = 1.5f;
        public int rotationSpeed = 10;

        public int primaryCriticalHitChance = 100;
        public float primaryCriticalDamageMultiplier = 10;
        public int meleeCriticalHitChance = 500;
        public float meleeCriticalDamageMultiplier = 10;

        public int projectileCollideWithDeadBodyAndStopChance = 20;
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        // player
        public float panicChancePerSingleZombie = 5f;
        public float fastRetreatChance = 100f;

        // worker
        public float aiUpdateInterval = 0.5f;
        public float visibilityRange = 15f;
        public float aggressionReduceInterval = 2f;
        public float meleeAttackInterval = 5f;

        public float workDistance = 0.75f;
        public float reloadTrapSpeed = 2f;
    }

    [Serializable]
    public class SoldierSettings
    {
        public int hp = 30;
        public float moveSpeed = 1f;

        // character
        public float deadBodySlowOthersMul = 0.5f;
        public float primaryAttackDistance = 10f;
        public float meleeDistance = 0.75f;
        public int meleeDamage = 10;
        public int meleeDamageRandomAdd = 1;
        public float minSeekPathPeriod = 0.5f;
        public float maxSeekPathPeriod = 1.5f;
        public int rotationSpeed = 10;

        public int primaryCriticalHitChance = 100;
        public float primaryCriticalDamageMultiplier = 10;
        public int meleeCriticalHitChance = 750;
        public float meleeCriticalDamageMultiplier = 10;

        public int projectileCollideWithDeadBodyAndStopChance = 20;
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        // player
        public float panicChancePerSingleZombie = 5f;
        public float fastRetreatChance = 100f;

        // soldier
        public float shootInterval = 0.75f;
        public float reloadDuration = 5f;
        public float aiUpdateInterval = 0.5f;
        public float visibilityRange = 25f;
        public bool rotateBeforeFiring = false;
        public float aggressionReduceInterval = 2f;
        public float meleeAttackInterval = 5f;

        public int magazineCapacity = 10;
    }

    [Serializable]
    public class ZombieSettings
    {
        public int hp = 100;
        public float moveSpeed = 1f;

        // character
        public float deadBodySlowOthersMul = 0.75f;
        public float primaryAttackDistance = 0.5f;
        public float meleeDistance = 0.5f;
        public int meleeDamage = 10;
        public int meleeDamageRandomAdd = 1;
        public float minSeekPathPeriod = 0.5f;
        public float maxSeekPathPeriod = 1.5f;
        public int rotationSpeed = 10;

        public int primaryCriticalHitChance = 100;
        public float primaryCriticalDamageMultiplier = 10;
        public int meleeCriticalHitChance = 10;
        public float meleeCriticalDamageMultiplier = 10;

        public int projectileCollideWithDeadBodyAndStopChance = 20;
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        // zombie
        public float meleeAttackInterval = 1f;
        public float aiUpdateInterval = 0.5f;
        public float rampageUpdateInterval = 1f;
        public float visibilityRange = 25f;
        public float aggressionReduceInterval = 3f;

        public float howMuchCloserPerTickToNotRampage = 0.5f;
        public float rampageCircleRadius = 9;
        public int minRampageAggroToAdd = 30;

        public float rampageThresholdSeconds = 15f;
    }

    [Serializable]
    public class PossessedSettings
    {
        public int hp = 30;
        public float moveSpeed = 1f;

        // character
        public float deadBodySlowOthersMul = 0.75f;
        public float primaryAttackDistance = 0.5f;
        public float meleeDistance = 0.5f;
        public int meleeDamage = 10;
        public int meleeDamageRandomAdd = 1;
        public float minSeekPathPeriod = 0.5f;
        public float maxSeekPathPeriod = 1.5f;
        public int rotationSpeed = 10;

        public int primaryCriticalHitChance = 100;
        public float primaryCriticalDamageMultiplier = 10;
        public int meleeCriticalHitChance = 10;
        public float meleeCriticalDamageMultiplier = 10;

        public int projectileCollideWithDeadBodyAndStopChance = 20;
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        // zombie
        public float meleeAttackInterval = 1f;
        public float aiUpdateInterval = 0.5f;
        public float rampageUpdateInterval = 1f;
        public float visibilityRange = 25f;
        public float aggressionReduceInterval = 3f;

        public float howMuchCloserPerTickToNotRampage = 0.5f;
        public float rampageCircleRadius = 9;
        public int minRampageAggroToAdd = 30;

        public float rampageThresholdSeconds = 15f;
    }
}
