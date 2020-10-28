using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data
{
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
