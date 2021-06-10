using System.Collections;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using NodeCanvas.BehaviourTrees;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    [CreateAssetMenu(fileName = "Entity Upgrade", menuName = "Gama/Upgrades/Entity Upgrade")]
    public class ScriptableEntityUpgrade : Purchasable
    {
        [Required]
        public BehaviourTree behaviourTree;

        public bool behaviourTreeRepeated = false;

        [ValueDropdown("upgradeIndexValues")]
        public int upgradeIndex;
        
        [ValueDropdown("upgradeBranchValues")]
        public UpgradeBranch upgradeBranch;
        
        public override void Apply(Entity entity)
        {
            var agent = entity.gameObject.AddComponent<BehaviourTreeOwner>();
            agent.StartBehaviour(behaviourTree);

            if (!behaviourTreeRepeated)
            {
                entity.gameObject.GetComponent<BehaviourTreeOwner>().repeat = false;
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