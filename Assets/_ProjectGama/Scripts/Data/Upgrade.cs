using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data
{
    /// <summary>
    /// represents an Upgrade that can be added to Soldier, Worker, Trap,...
    /// </summary>
    [Serializable]
    public abstract class Upgrade
    {
        protected List<Type[]> conditionUpgrades = null;
        protected Type[] disjunctiveUpgrades = null;

        public virtual string GetName()
        {
            return "Unknown";
        }

        public virtual string GetShortDescription()
        {
            return "";
        }

        public virtual string GetLongDescription()
        {
            return "";
        }

        public virtual void Apply(Entity ch)
        {

        }

        public virtual bool CanApply(Entity ch)
        {
            return true;
        }

        public abstract UpgradeBranch GetUpgradeBranch();

        public abstract int GetUpgradeIndex();

        public virtual Upgrade Clone()
        {
            return (Upgrade) Activator.CreateInstance(this.GetType());
        }

        public virtual List<Type[]> GetConditionUpgrades()
        {
            return conditionUpgrades;
        }

        public virtual Type[] GetDisjunctiveUpgrades()
        {
            return disjunctiveUpgrades;
        }

        protected virtual void SetConditionUpgrades(Type[] upgrades)
        {
            this.conditionUpgrades = new List<Type[]>() { upgrades };
        }

        protected virtual void SetConditionUpgrades(List<Type[]> upgrades)
        {
            this.conditionUpgrades = upgrades;
        }

        protected virtual void SetDisjunctiveUpgrades(Type[] upgrades)
        {
            this.disjunctiveUpgrades = upgrades;
        }

        private bool hovered = false;
        private bool hoverCoroutineStarted = false;

        public virtual void OnHoverEnter(Entity entity)
        {
            hovered = true;
            if (!hoverCoroutineStarted)
            {
                entity.StartCoroutine(HoverCoroutine(entity));
            }
        }

        protected virtual IEnumerator HoverCoroutine(Entity entity)
        {
            hoverCoroutineStarted = true;
            while (hovered)
            {
                OnHoverUpdate(entity);
                yield return null;
            }
            hoverCoroutineStarted = false;
        }

        public virtual void OnHoverUpdate(Entity entity)
        {
            //TODO
        }

        public virtual void OnHoverEnd(Entity entity)
        {
            hovered = false;
        }

        public virtual bool OnApplyUpgradeCloseContextMenu()
        {
            return false;
        }

        public virtual bool IsGlobal()
        {
            return false;
        }

        public abstract ItemCost[] GetResourceCost();
    }

    public enum UpgradeBranch
    {
        Branch1,
        Branch2,
    }
}
