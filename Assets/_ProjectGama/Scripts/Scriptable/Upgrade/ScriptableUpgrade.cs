using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using NodeCanvas.BehaviourTrees;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    [CreateAssetMenu(fileName = "Upgrade", menuName = "Gama/Upgrades/Action Grid Upgrade")]
    public class ScriptableUpgrade : Purchasable
    {
        [BoxGroup("REQUIREMENTS")]
        [Title("Player can buy one in the whole level.")]
        public bool canBuyOnlyOneGlobally = false;

        [BoxGroup("METADATA")]
        [Tooltip("Who receives this upgrade's effects")]
        public ScriptableUpgradeTarget target;

        [BoxGroup("METADATA")]
        [HideIf("target", ScriptableUpgradeTarget.EntityWhoBoughtUpgrade)]
        public HashSet<PrefabIds> filterTargetPrefabIds = new HashSet<PrefabIds>();

        [BoxGroup("METADATA")]
        [ButtonGroup("METADATA/QuickPrefabIds")]
        [HideIf("target", ScriptableUpgradeTarget.EntityWhoBoughtUpgrade)]
        private void AddAllSoldiers()
        {
            foreach (GameObject prefab in Gamesystem.Instance.GetAllPrefabs())
                if (prefab.GetEntity() is Entity entity && entity is Soldier)
                    filterTargetPrefabIds.Add(entity.prefabId);
        }

        [BoxGroup("METADATA")]
        [ButtonGroup("METADATA/QuickPrefabIds")]
        [HideIf("target", ScriptableUpgradeTarget.EntityWhoBoughtUpgrade)]
        private void AddWorker()
        {
            foreach (GameObject prefab in Gamesystem.Instance.GetAllPrefabs())
                if (prefab.GetEntity() is Entity entity && entity is Worker)
                    filterTargetPrefabIds.Add(entity.prefabId);
        }

        [BoxGroup("METADATA")]
        [ButtonGroup("METADATA/QuickPrefabIds")]
        [HideIf("target", ScriptableUpgradeTarget.EntityWhoBoughtUpgrade)]
        private void AddAllTraps()
        {
            foreach (GameObject prefab in Gamesystem.Instance.GetAllPrefabs())
                if (prefab.GetEntity() is Entity entity && entity is Trap)
                    filterTargetPrefabIds.Add(entity.prefabId);
        }

        [BoxGroup("METADATA")]
        [ButtonGroup("METADATA/QuickPrefabIds")]
        [HideIf("target", ScriptableUpgradeTarget.EntityWhoBoughtUpgrade)]
        private void AddWallsAndDoors()
        {
            foreach (GameObject prefab in Gamesystem.Instance.GetAllPrefabs())
                if (prefab.GetEntity() is Entity entity && (entity is Wall || entity is Door))
                    filterTargetPrefabIds.Add(entity.prefabId);
        }

        [BoxGroup("METADATA")]
        [ButtonGroup("METADATA/QuickPrefabIds")]
        [HideIf("target", ScriptableUpgradeTarget.EntityWhoBoughtUpgrade)]
        private void AddStructures()
        {
            foreach (GameObject prefab in Gamesystem.Instance.GetAllPrefabs())
                if (prefab.GetEntity() is Entity entity && (entity is Structure))
                    filterTargetPrefabIds.Add(entity.prefabId);
        }

        [BoxGroup("METADATA")]
        [ButtonGroup("METADATA/QuickPrefabIds")]
        [HideIf("target", ScriptableUpgradeTarget.EntityWhoBoughtUpgrade)]
        private void AddMonsters()
        {
            foreach (GameObject prefab in Gamesystem.Instance.GetAllPrefabs())
                if (prefab.GetEntity() is Entity entity && (entity is Zombie))
                    filterTargetPrefabIds.Add(entity.prefabId);
        }

        [BoxGroup("METADATA")]
        [ButtonGroup("METADATA/QuickPrefabIds")]
        [HideIf("target", ScriptableUpgradeTarget.EntityWhoBoughtUpgrade)]
        private void Clear()
        { 
            filterTargetPrefabIds.Clear();
        }

        [TabGroup("A) ADD COMPLETELY CUSTOM BEHAVIOUR TREE")]
        public BehaviourTree behaviourTree;

        [TabGroup("A) ADD COMPLETELY CUSTOM BEHAVIOUR TREE")]
        public bool behaviourTreeRepeated = false;

        [TabGroup("B) CHANGE STATS")]
        [TableList(AlwaysExpanded = true)][LabelText("Stat Changes")]
        public List<StatChange> statChanges = new List<StatChange>();

        [TabGroup("C) PREBUILT EFFECTS")]
        [TableList(AlwaysExpanded = true)]
        public List<UpgradeEffect> upgradeEffects = new List<UpgradeEffect>();
        
        [TabGroup("D) UNLOCK")]
        [TableList(AlwaysExpanded = true)]
        public List<PrefabIds> unlocks = new List<PrefabIds>();
        
        public override void Apply(Entity entity)
        {
            if (entity != null && filterTargetPrefabIds != null && filterTargetPrefabIds.Any() && !filterTargetPrefabIds.Contains(entity.prefabId))
            {
                return;
            }
            
            if (behaviourTree != null)
            {
                var agent = entity.gameObject.AddComponent<BehaviourTreeOwner>();
                agent.StartBehaviour(behaviourTree);

                if (!behaviourTreeRepeated)
                {
                    entity.gameObject.GetComponent<BehaviourTreeOwner>().repeat = false;
                }
            }

            if (statChanges != null)
            {
                foreach (StatChange statChange in statChanges)
                {
                    statChange.Apply(entity);
                }
            }

            if (upgradeEffects != null)
            {
                foreach (var effect in upgradeEffects)
                {
                    effect.Apply(entity);
                }
            }

            if (unlocks != null && unlocks.Any())
            {
                foreach (var unlock in unlocks)
                {
                    if (Gamestatus.Instance.IsLocked(unlock))
                    {
                        Gamestatus.Instance.Unlock(unlock);
                    }
                }
                
                Gamesystem.Instance.GameobjectSelector.RedrawSelection();
            }
        }
    }

    public enum ScriptableUpgradeTarget
    {
        EntityWhoBoughtUpgrade,
        AllCurrentAndFutureEntities,
        AllCurrentEntities,
    }
}