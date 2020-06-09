using System;
using Pathfinding;

namespace Assets.Scenes.Scripts.Gamesettings
{
    [Serializable]
    public class Settings
    {
        public ZombieSettings zombie;
        public PossessedSettings possessed;
        public SoldierSettings soldier;
        public WorkerSettings worker;
        public ZombieBaitSettings zombieBait;
        public ZombieHoleSettings zombieHole;

        public WoodenWallSettings woodenWall;

        public PathfindingSettings pathfinding;
    }

    [Serializable]
    public class PathfindingSettings
    {
        public uint PenaltyPerClaimedNode = 100;
        public uint PenaltyReducePerClaimed = 100 * 10;
    }

    [Serializable]
    public class ZombieBaitSettings
    {
        // maximani pocet HP
        public int hp = 200;

        // jak casto vygeneruje ve vsech zombikach agresi
        public float baitSendInterval = 5f;
        // nahodne cislo (od -baitSendIntervalRandom do baitSendIntervalRandom) co se k intervalu pricte
        public float baitSendIntervalRandom = 1f;
        // kolik agrese vygeneruje
        public int aggroGenerated = 10;
        // jak daleko ovlivnuje zombiki
        public float range = 15;
    }

    [Serializable]
    public class ZombieHoleSettings
    {
        // jak casto spawnuje
        public float zombieSpawnInterval = 10;
        // nahodne cislo (od -zombieSpawnIntervalRandomAdd do zombieSpawnIntervalRandomAdd) co se k intervalu pricte
        public float zombieSpawnIntervalRandomAdd = 5;

        // sance ze spawne zombika, jinak possessed (max 100 = 100%)
        public int zombieChance = 20;
        // kolik se jich spawne vzdy s kazdym vyprselym intervalem
        public int numberToSpawn = 1;
    }

    [Serializable]
    public class WoodenWallSettings
    {
        // maximani pocet HP
        public int hp = 30;
    }

    [Serializable]
    public class WorkerSettings
    {
        // maximani pocet HP
        public int hp = 30;

        // rychlost pohybu
        public float moveSpeed = 1f;

        // --- character
        // o kolik zpomali ty, co prochazej pres tuhle mrtvolu (0.5 = 50%)
        public float deadBodySlowOthersMul = 0.5f;
        // vzdalenost primarniho utoku (worker nema)
        public float primaryAttackDistance = 10f;
        // vzdalenost utoku na blizko
        public float meleeDistance = 0.75f;
        // damage utokem nablizko
        public int meleeDamage = 10;
        // nahodna hodnota co se muze prics/odecist k damage
        // (vezme se nahodny cislo mezi -meleeDamageRandomAdd a meleeDamageRandomAdd)
        public int meleeDamageRandomAdd = 1;
        // minimalni interval jak casto hleda se prepocita cesta v pathfindingu (v sekundach)
        public float minSeekPathPeriod = 0.5f;
        // maximalni interval jak casto hleda se prepocita cesta v pathfindingu (v sekundach)
        public float maxSeekPathPeriod = 1.5f;
        // rychost otaceni
        public int rotationSpeed = 10;
        // critical sance primarnim utokem (max je 1000, 100 = 10%)
        public int primaryCriticalHitChance = 100;
        // cislo kterym se vynasobi damage kdyz je critical
        public float primaryCriticalDamageMultiplier = 10;
        // critical sance melee utokem (max je 1000, 100 = 10%)
        public int meleeCriticalHitChance = 500;
        // cislo kterym se vynasobi melee damage kdyz je critical
        public float meleeCriticalDamageMultiplier = 10;

        // sance ze mrtvola zastavi projektil (max 100, 20 = 20%)
        public int projectileCollideWithDeadBodyAndStopChance = 20;
        // sance ze mrtvola zpomali projektil (max 100, 20 = 20%)
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        // o kolik mrtvola zpomali projektil (0.8 = o 20%)
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        // --- player
        // sance, ze zpanikari za KAZDYHO zombie, kteryho vidi
        // kdyz vidi 5 zombie, sance se vynasobi peti
        public float panicChancePerSingleZombie = 5f;
        // sance, ze kdyz je zombie moc blizko, tak udela rychlej ustup (bez strelby a nabijeni)
        public float fastRetreatChance = 100f;

        // --- worker
        // interval update AI v sekundach
        public float aiUpdateInterval = 0.5f;
        // jak daleko vidi
        public float visibilityRange = 15f;
        // jak rychle klesa nenavist k nepratelum ktere predtim zahledl
        public float aggressionReduceInterval = 3f;
        // jak casto muze utocit nablizko v sekundach
        public float meleeAttackInterval = 5f;

        // jak maximalne daleko muze stat od zdroje prace (napr. nabijeni pasti)
        public float workDistance = 0.75f;
        // jak dlouho trva nabiti pasti (v sekundach)
        public float reloadTrapSpeed = 2f;
    }

    [Serializable]
    public class SoldierSettings
    {
        // maximani pocet HP
        public int hp = 30;
        // rychlost pohybu
        public float moveSpeed = 1f;

        // --- character
        // o kolik zpomali ty, co prochazej pres tuhle mrtvolu (0.5 = 50%)
        public float deadBodySlowOthersMul = 0.5f;
        // vzdalenost primarniho utoku (worker nema)
        public float primaryAttackDistance = 10f;
        // vzdalenost utoku na blizko
        public float meleeDistance = 0.75f;
        // damage utokem nablizko
        public int meleeDamage = 10;
        // nahodna hodnota co se muze prics/odecist k damage
        // (vezme se nahodny cislo mezi -meleeDamageRandomAdd a meleeDamageRandomAdd)
        public int meleeDamageRandomAdd = 1;
        // minimalni interval jak casto hleda se prepocita cesta v pathfindingu (v sekundach)
        public float minSeekPathPeriod = 0.5f;
        // maximalni interval jak casto hleda se prepocita cesta v pathfindingu (v sekundach)
        public float maxSeekPathPeriod = 1.5f;
        // rychost otaceni
        public int rotationSpeed = 10;
        // critical sance primarnim utokem (max je 1000, 100 = 10%)
        public int primaryCriticalHitChance = 100;
        // cislo kterym se vynasobi damage kdyz je critical
        public float primaryCriticalDamageMultiplier = 10;
        // critical sance melee utokem (max je 1000, 100 = 10%)
        public int meleeCriticalHitChance = 750;
        // cislo kterym se vynasobi melee damage kdyz je critical
        public float meleeCriticalDamageMultiplier = 10;

        // sance ze mrtvola zastavi projektil (max 100, 20 = 20%)
        public int projectileCollideWithDeadBodyAndStopChance = 20;
        // sance ze mrtvola zpomali projektil (max 100, 20 = 20%)
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        // o kolik mrtvola zpomali projektil (0.8 = o 20%)
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        // --- player
        // sance, ze zpanikari za KAZDYHO zombie, kteryho vidi
        // kdyz vidi 5 zombie, sance se vynasobi peti
        public float panicChancePerSingleZombie = 10f;
        // sance, ze kdyz je zombie moc blizko, tak udela rychlej ustup (bez strelby a nabijeni)
        public float fastRetreatChance = 100f;

        // --- soldier
        // jak rychle strili (v sekundach)
        public float shootInterval = 0.75f;
        // jak dlouho nabiji (v sekundach)
        public float reloadDuration = 5f;
        // interval update AI v sekundach
        public float aiUpdateInterval = 0.5f;
        // jak daleko vidi
        public float visibilityRange = 25f;
        // instantni rotace na cil behem strileni
        public bool rotateBeforeFiring = false;
        // jak rychle klesa nenavist k nepratelum ktere predtim zahledl
        public float aggressionReduceInterval = 3f;
        // jak casto muze utocit nablizko v sekundach
        public float meleeAttackInterval = 5f;
        // velikost zasobniku
        public int magazineCapacity = 10;
    }

    [Serializable]
    public class ZombieSettings
    {
        // maximani pocet HP
        public int hp = 100;
        // rychlost pohybu
        public float moveSpeed = 1f;

        // --- character
        // o kolik zpomali ty, co prochazej pres tuhle mrtvolu (0.5 = 50%)
        public float deadBodySlowOthersMul = 0.75f;
        // vzdalenost primarniho utoku (worker nema)
        public float primaryAttackDistance = 0.5f;
        // vzdalenost utoku na blizko
        public float meleeDistance = 0.5f;
        // damage utokem nablizko
        public int meleeDamage = 10;
        // nahodna hodnota co se muze prics/odecist k damage
        // (vezme se nahodny cislo mezi -meleeDamageRandomAdd a meleeDamageRandomAdd)
        public int meleeDamageRandomAdd = 1;
        // minimalni interval jak casto hleda se prepocita cesta v pathfindingu (v sekundach)
        public float minSeekPathPeriod = 0.5f;
        // maximalni interval jak casto hleda se prepocita cesta v pathfindingu (v sekundach)
        public float maxSeekPathPeriod = 1.5f;
        // rychost otaceni
        public int rotationSpeed = 10;
        // critical sance primarnim utokem (max je 1000, 100 = 10%)
        public int primaryCriticalHitChance = 100;
        // cislo kterym se vynasobi damage kdyz je critical
        public float primaryCriticalDamageMultiplier = 10;
        // critical sance melee utokem (max je 1000, 100 = 10%)
        public int meleeCriticalHitChance = 10;
        // cislo kterym se vynasobi melee damage kdyz je critical
        public float meleeCriticalDamageMultiplier = 10;

        // sance ze mrtvola zastavi projektil (max 100, 20 = 20%)
        public int projectileCollideWithDeadBodyAndStopChance = 20;
        // sance ze mrtvola zpomali projektil (max 100, 20 = 20%)
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        // o kolik mrtvola zpomali projektil (0.8 = o 20%)
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        // ---zombie
        // delay mezi melee utoky
        public float meleeAttackInterval = 1f;
        // // interval update AI v sekundach
        public float aiUpdateInterval = 0.5f;
        // jak casto se updatuje rampage
        public float rampageUpdateInterval = 1f;
        // jak daleko vidi
        public float visibilityRange = 25f;
        // jak rychle klesa nenavist k nepratelum ktere predtim zahledl
        public float aggressionReduceInterval = 3f;

        // o kolik se musi priblizit kazdych 'rampageUpdateInterval' sekund, aby se nezvysovalo rampage
        public float howMuchCloserPerTickToNotRampage = 0.5f;
        // vzdalenost na kterou vybira v rampage targety na utok
        public float rampageCircleRadius = 9;
        // TODO
        public int minRampageAggroToAdd = 30;
        // jak rychle se buduje rampage, kdyz se nepriblizuje k cili utoku (v sekundach)
        public float rampageThresholdSeconds = 15f;
    }

    [Serializable]
    public class PossessedSettings
    {
        // maximani pocet HP
        public int hp = 30;
        // rychlost pohybu
        public float moveSpeed = 1f;

        // --- character
        // o kolik zpomali ty, co prochazej pres tuhle mrtvolu (0.5 = 50%)
        public float deadBodySlowOthersMul = 0.75f;
        // vzdalenost primarniho utoku (worker nema)
        public float primaryAttackDistance = 0.5f;
        // vzdalenost utoku na blizko
        public float meleeDistance = 0.5f;
        // damage utokem nablizko
        public int meleeDamage = 10;
        // nahodna hodnota co se muze prics/odecist k damage
        // (vezme se nahodny cislo mezi -meleeDamageRandomAdd a meleeDamageRandomAdd)
        public int meleeDamageRandomAdd = 1;
        // minimalni interval jak casto hleda se prepocita cesta v pathfindingu (v sekundach)
        public float minSeekPathPeriod = 0.5f;
        // maximalni interval jak casto hleda se prepocita cesta v pathfindingu (v sekundach)
        public float maxSeekPathPeriod = 1.5f;
        // rychost otaceni
        public int rotationSpeed = 10;
        // critical sance primarnim utokem (max je 1000, 100 = 10%)
        public int primaryCriticalHitChance = 100;
        // cislo kterym se vynasobi damage kdyz je critical
        public float primaryCriticalDamageMultiplier = 10;
        // critical sance melee utokem (max je 1000, 100 = 10%)
        public int meleeCriticalHitChance = 10;
        // cislo kterym se vynasobi melee damage kdyz je critical
        public float meleeCriticalDamageMultiplier = 10;

        // sance ze mrtvola zastavi projektil (max 100, 20 = 20%)
        public int projectileCollideWithDeadBodyAndStopChance = 20;
        // sance ze mrtvola zpomali projektil (max 100, 20 = 20%)
        public int projectileColliderWithDeadBodyAndAlterDamageChance = 100;
        // o kolik mrtvola zpomali projektil (0.8 = o 20%)
        public float projectileCollideWithDeadBodyAlterMul = 0.8f;

        // ---zombie
        // delay mezi melee utoky
        public float meleeAttackInterval = 1f;
        // // interval update AI v sekundach
        public float aiUpdateInterval = 0.5f;
        // jak casto se updatuje rampage
        public float rampageUpdateInterval = 1f;
        // jak daleko vidi
        public float visibilityRange = 25f;
        // jak rychle klesa nenavist k nepratelum ktere predtim zahledl
        public float aggressionReduceInterval = 3f;

        // o kolik se musi priblizit kazdych 'rampageUpdateInterval' sekund, aby se nezvysovalo rampage
        public float howMuchCloserPerTickToNotRampage = 0.5f;
        // vzdalenost na kterou vybira v rampage targety na utok
        public float rampageCircleRadius = 9;
        // TODO
        public int minRampageAggroToAdd = 30;
        // jak rychle se buduje rampage, kdyz se nepriblizuje k cili utoku (v sekundach)
        public float rampageThresholdSeconds = 15f;
    }
}
