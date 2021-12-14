using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using NodeCanvas.BehaviourTrees;
using ParadoxNotion;
using ParadoxNotion.Serialization;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    public class Purchasable : SerializedScriptableObject
    {
        [BoxGroup("METADATA")]
        [Required]
        public string name;

        [BoxGroup("METADATA")]
        [MultiLineProperty(3)][Required]
        public string shortDescription;

        [BoxGroup("METADATA")]
        [MultiLineProperty(6)]
        public string longDescription;
        
        [BoxGroup("METADATA")]
        public Sprite icon;

        [BoxGroup("REQUIREMENTS")]
        [Tooltip("Which prefabs must the player have unlocked.")]
        public List<PrefabIds> requiresUnlocked = new List<PrefabIds>();

        [BoxGroup("REQUIREMENTS")]
        [Tooltip("Player needs to own one of required purchases to be able to purchase this.")]
        public List<Purchasable> requiresPurchased = new List<Purchasable>();

        [BoxGroup("REQUIREMENTS")]
        [Tooltip("If player owns one of disabled purchases, this purchasable will be locked.")]
        public List<Purchasable> disabledPurchases = new List<Purchasable>();
        
        [BoxGroup("REQUIREMENTS")]
        [Tooltip("Player needs to build all of these builds or this purchasable will be locked.")]
        public List<PrefabIds> requiresBuiltBuildings = new List<PrefabIds>();
        
        public virtual void Apply(Entity entity)
        {
            
        }
    }

    public enum SetType
    {
        Set,
        Add,
        Multiply
    }
}