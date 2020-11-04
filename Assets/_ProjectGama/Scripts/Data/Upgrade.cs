using System;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data
{
    /// <summary>
    /// represents an Upgrade that can be added to Soldier, Worker, Trap,...
    /// </summary>
    public abstract class Upgrade
    {
        public virtual string GetName()
        {
            return "Unknown";
        }

        public virtual string GetDescription()
        {
            return "";
        }

        public virtual void Apply(Character ch)
        {

        }

        public virtual void Revert(Character ch)
        {

        }

        public virtual Upgrade Clone()
        {
            throw new NotImplementedException();
        }

        public virtual Type[] GetConditionUpgrades()
        {
            return null;
        }

        public abstract ItemCost[] GetResourceCost();
    }
}
