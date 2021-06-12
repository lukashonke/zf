using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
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

        [Space]
        [BoxGroup("A) ADD COMPLETELY CUSTOM BEHAVIOUR TREE")]
        public BehaviourTree behaviourTree;

        [BoxGroup("A) ADD COMPLETELY CUSTOM BEHAVIOUR TREE")]
        public bool behaviourTreeRepeated = false;

        [BoxGroup("B) CHANGE STATS")]
        [TableList(AlwaysExpanded = true)][LabelText("Stat Changes")]
        public List<StatChange> statChanges = new List<StatChange>();

        [BoxGroup("C) PREBUILT EFFECTS")]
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
    }
}