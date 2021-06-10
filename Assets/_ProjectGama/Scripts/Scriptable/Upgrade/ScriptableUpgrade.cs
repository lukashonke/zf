using Assets._ProjectGama.Scripts.Mono.Entities;
using NodeCanvas.BehaviourTrees;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    [CreateAssetMenu(fileName = "Upgrade", menuName = "Gama/Upgrades/Action Grid Upgrade")]
    public class ScriptableUpgrade : Purchasable
    {
        [Required]
        public BehaviourTree behaviourTree;

        public bool behaviourTreeRepeated = false;
        
        [Title("Player can buy one in the whole level.")]
        public bool canBuyOnlyOneGlobally = false;

        public override void Apply(Entity entity)
        {
            var agent = entity.gameObject.AddComponent<BehaviourTreeOwner>();
            agent.StartBehaviour(behaviourTree);

            if (!behaviourTreeRepeated)
            {
                entity.gameObject.GetComponent<BehaviourTreeOwner>().repeat = false;
            }
        }
    }
}