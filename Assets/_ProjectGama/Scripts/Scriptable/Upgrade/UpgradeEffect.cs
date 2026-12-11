using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Plugins.Gama.Tools;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    [Serializable]
    public abstract class UpgradeEffect
    {
        public abstract void Apply(Entity e);
    }

    [Serializable]
    public class AmmoEffectUpgradeEffect : UpgradeEffect
    {
        public BaseAmmoEffect ammoEffect;

        public override void Apply(Entity e)
        {
            if (e is Character ch)
            {
                ch.selectedAmmoEffect = ammoEffect;
            }
        }
    }
    
    [Serializable]
    public class HealEffect : UpgradeEffect
    {
        public int hpToAdd;
        
        public override void Apply(Entity e)
        {
            if (e is Character ch)
            {
                ch.hp = Math.Min(ch.maxHp, ch.hp + hpToAdd);
            }
        }
    }
    
    [Serializable]
    public class BoostFieldOfView : UpgradeEffect
    {
        public float valueToAdd;
        
        public override void Apply(Entity e)
        {
            if (e is Character ch)
            {
                if (ch.fowUnit != null)
                {
                    ch.fowUnit.circleRadius += valueToAdd;
                }
            }
        }
    }
    
    [Serializable]
    public class SetAttackType : UpgradeEffect
    {
        public AttackType attackType;
        
        public override void Apply(Entity e)
        {
            if (e is Character ch)
            {
                ch.attackType = attackType;
            }
        }
    }
    
    [Serializable]
    public class HealFullyEffect : UpgradeEffect
    {
        public override void Apply(Entity e)
        {
            if (e is Character ch)
            {
                ch.hp = ch.maxHp;
            }
        }
    }

    [Serializable]
    public class AddSkillUpgradeEffect : UpgradeEffect
    {
        /// <summary>Id of the skill in Content/skills.</summary>
        public string skill;

        [Tooltip("Index (position) in the player grid where this skill will be.")]
        public int slot;
        
        public Hotkeys hotkey;

        public override void Apply(Entity e)
        {
            if (e is Player p)
            {
                p.AddSkill(Gamesystem.Instance.SkillSystem.CreateEntitySkill(e, skill, slot, hotkey));
            }
        }
    }

    [Serializable]
    public class PrefabReferenceUpgradeEffect : UpgradeEffect
    {
        public CustomSerializedFieldInfo field;

        public GameObject value;

        private FieldInfo targetField => field;

        public override void Apply(Entity e)
        {
            targetField.SetValue(e, value);
        }
    }
    
    [Serializable]
    public class ChangeRayEffect : UpgradeEffect
    {
        public GameObject rayEffect;
        
        public override void Apply(Entity e)
        {
            if (e is SolarBurnerTrap sb)
            {
                sb.laserEffect = rayEffect;
            }
            else if (e is CorpsePullTrap cp)
            {
                cp.laserEffect = rayEffect;
            }
        }
    }
}
