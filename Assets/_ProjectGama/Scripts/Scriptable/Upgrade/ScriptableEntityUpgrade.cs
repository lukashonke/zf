using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using NodeCanvas.BehaviourTrees;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    [CreateAssetMenu(fileName = "Entity Upgrade", menuName = "Gama/Upgrades/Entity (Trap) Upgrade")]
    public class ScriptableEntityUpgrade : Purchasable
    {
        [BoxGroup("METADATA")]
        [ValueDropdown("upgradeIndexValues")]
        public int upgradeIndex;
        
        [BoxGroup("METADATA")]
        [ValueDropdown("upgradeBranchValues")]
        public UpgradeBranch upgradeBranch;

        [TabGroup("A) ADD COMPLETELY CUSTOM BEHAVIOUR TREE")]
        public BehaviourTree behaviourTree;

        [TabGroup("A) ADD COMPLETELY CUSTOM BEHAVIOUR TREE")]
        [ShowIf("@behaviourTree != null")]
        public bool behaviourTreeRepeated = false;

        [TabGroup("B) CHANGE STATS")]
        [TableList(AlwaysExpanded = true)]
        public List<StatChange> statChanges = new List<StatChange>();

        [TabGroup("C) PREBUILT EFFECTS")]
        [TableList(AlwaysExpanded = true)]
        public List<UpgradeEffect> upgradeEffects = new List<UpgradeEffect>();
        
        public override void Apply(Entity entity)
        {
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
        }
        
        public void OnHoverEnter(Entity entity)
        {
        }
        
        public void OnHoverUpdate(Entity entity)
        {
        }

        public void OnHoverEnd(Entity entity)
        {
        }
        
        private static IEnumerable upgradeIndexValues = new ValueDropdownList<int>()
        {
            {"1 (low tier)", 0},
            {"2 (mid tier)", 1},
            {"3 (top tier)", 2},
        };
        
        private static IEnumerable upgradeBranchValues = new ValueDropdownList<UpgradeBranch>()
        {
            {"LEFT", UpgradeBranch.Branch1},
            {"RIGHT", UpgradeBranch.Branch2},
        };
    }
}