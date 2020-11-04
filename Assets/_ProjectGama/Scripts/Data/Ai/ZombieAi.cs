using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;

namespace Assets._ProjectGama.Scripts.Data.Ai
{
    public class ZombieAi : BaseAi
    {
        public ZombieAi(Character owner, float aggressionReduceInterval, int aggressionReduceAmmount = 1, int aggressionReduceAmmountWhenNoMovementPathPossible = 2) : base(owner, aggressionReduceInterval, aggressionReduceAmmount, aggressionReduceAmmountWhenNoMovementPathPossible)
        {
            if(!(owner is Zombie)) throw new Exception("Zombie AI must be given to a zombie");
        }

        /// <summary>
        /// add entity target as zombie rampage target
        /// </summary>
        public override void AddRampageAttackTarget(Entity target)
        {
            var zombie = (Zombie) owner;
            if (zombie.rampageAttackTargets == null)
            {
                zombie.rampageAttackTargets = new List<Entity>();
            }

            zombie.rampageAttackTargets.Add(target);
        }

        /// <summary>
        /// reset aggression towards all zombie rampage targets
        /// </summary>
        public override void ForgetRampageAttackTargets()
        {
            var zombie = (Zombie) owner;
            if (zombie.rampageAttackTargets == null) return;

            foreach (Entity target in zombie.rampageAttackTargets)
            {
                ResetAggression(target);
            }
        }
    }
}
