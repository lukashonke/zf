using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using NodeCanvas.BehaviourTrees;
using Sirenix.OdinInspector;
using UnityEngine;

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
        
        [Tooltip("Which prefabs must the player have unlocked.")]
        public List<PrefabIds> requiresUnlocked = new List<PrefabIds>();

        [Tooltip("Player needs to own one of required purchases to be able to purchase this.")]
        public List<Purchasable> requiresPurchased = new List<Purchasable>();
        
        [Tooltip("If player owns one of disabled purchases, this purchasable will be locked.")]
        public List<Purchasable> disabledPurchases = new List<Purchasable>();

        public Sprite icon;
        
        public virtual void Apply(Entity entity)
        {
            
        }
    }
}