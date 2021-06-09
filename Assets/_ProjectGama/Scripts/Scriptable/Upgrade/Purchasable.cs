using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using NodeCanvas.BehaviourTrees;
using Sirenix.OdinInspector;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    public class Purchasable : SerializedScriptableObject
    {
        [Required]
        public string name;

        [MultiLineProperty(3)][Required]
        public string shortDescription;

        [MultiLineProperty(6)]
        public string longDescription;
        
        [TableList(AlwaysExpanded = true)]
        public List<ItemCost> buyCosts;

        [Required]
        public BehaviourTree behaviourTree;

        public bool behaviourTreeRepeated = false;

        public void Apply(Entity entity)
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