using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public enum ContinousAttacksEnemyClass
    {
        CrippledZombie,
        WeakZombie,
        Zombie,
        EnhancedZombie,
        BloaterZombie,
        Werewolf,
        Wolf,
        ArmoredSkeleton,
        Vampires,
        Dryads,
        WoodDemons,
        BloaterZombieWeak,
        BloaterZombieEnhanced,
        Skeleton
    }
    
    /// <summary>The enemy prefabs continuous attacks spawn per monster class, from Content/continuous-attacks.json.</summary>
    public class ContinousAttacksPrefabSettings
    {
        public static Dictionary<ContinousAttacksEnemyClass, List<GameObject>> prefabs;

        public static void Initialize()
        {
            if (prefabs != null) return;

            prefabs = ContentDatabase.LoadContinuousAttackEnemies()
                .ToDictionary(kv => kv.Key, kv => kv.Value.Select(Gamesystem.Instance.GetPrefab).ToList());
        }
    }
}
