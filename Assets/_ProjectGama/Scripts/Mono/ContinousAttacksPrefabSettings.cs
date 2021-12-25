using System.Collections.Generic;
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
        Skeleton,
        Vampires,
        Dryads,
        WoodDemons,
        BloaterZombieWeak,
        BloaterZombieEnhanced
    }
    
    public class ContinousAttacksPrefabSettings
    {
        public static Dictionary<ContinousAttacksEnemyClass, List<GameObject>> prefabs;

        public static void Initialize()
        {
            if (prefabs != null) return;
            
            prefabs = new Dictionary<ContinousAttacksEnemyClass, List<GameObject>>();
            
            prefabs.Add(ContinousAttacksEnemyClass.CrippledZombie, new List<GameObject>()
            {
                Gamesystem.Instance.references.zombieCrippledPrefab, 
                Gamesystem.Instance.references.zombieCrippledFatPrefab,
                Gamesystem.Instance.references.zombieCrippledSkinnyPrefab
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.WeakZombie, new List<GameObject>()
            {
                Gamesystem.Instance.references.zombieWeakPrefab, 
                Gamesystem.Instance.references.zombieWeakFatPrefab,
                Gamesystem.Instance.references.zombieWeakSkinnyPrefab
            });

            prefabs.Add(ContinousAttacksEnemyClass.Zombie, new List<GameObject>()
            {
                Gamesystem.Instance.references.zombiePrefab, 
                Gamesystem.Instance.references.zombieFatPrefab,
                Gamesystem.Instance.references.zombieSkinnyPrefab
            });

            prefabs.Add(ContinousAttacksEnemyClass.EnhancedZombie, new List<GameObject>()
            {
                Gamesystem.Instance.references.zombieEnhancedPrefab, 
                Gamesystem.Instance.references.zombieEnhancedFatPrefab,
                Gamesystem.Instance.references.zombieEnhancedSkinnyPrefab
            });

            prefabs.Add(ContinousAttacksEnemyClass.Werewolf, new List<GameObject>()
            {
                Gamesystem.Instance.references.werewolfPrefab,
                Gamesystem.Instance.references.werewolfPrefab,
                Gamesystem.Instance.references.werewolfPrefab,
                Gamesystem.Instance.references.werewolfPrefab,
                Gamesystem.Instance.references.lycanSpreader,
            });

            prefabs.Add(ContinousAttacksEnemyClass.Skeleton, new List<GameObject>()
            {
                Gamesystem.Instance.references.armoredSkeleton,
                Gamesystem.Instance.references.skeleton, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.Wolf, new List<GameObject>()
            {
                Gamesystem.Instance.references.wolf, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.WoodDemons, new List<GameObject>()
            {
                Gamesystem.Instance.references.leshyPrefab, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.BloaterZombieEnhanced, new List<GameObject>()
            {
                Gamesystem.Instance.references.bloaterZombieEnhanced, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.BloaterZombieWeak, new List<GameObject>()
            {
                Gamesystem.Instance.references.bloaterZombieWeak, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.Dryads, new List<GameObject>()
            {
                Gamesystem.Instance.references.dryad, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.Vampires, new List<GameObject>()
            {
                Gamesystem.Instance.references.vampire, 
            });
            
            prefabs.Add(ContinousAttacksEnemyClass.BloaterZombie, new List<GameObject>()
            {
                Gamesystem.Instance.references.bloaterZombie, 
            });
        }
    }
}