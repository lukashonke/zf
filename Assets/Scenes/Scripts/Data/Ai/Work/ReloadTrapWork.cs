using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Traps;

namespace Assets.Scenes.Scripts.Data.Ai.Work
{
    public class ReloadTrapWork : IWork
    {
        public Trap assignedTrap;

        public ReloadTrapWork()
        {
        }

        public ReloadTrapWork(Trap t)
        {
            this.assignedTrap = t;
        }

        public void Release(Character owner)
        {
            if (assignedTrap != null)
            {
                assignedTrap.assignedWorkers.Remove(owner);
                assignedTrap = null;
            }
        }

        public void Assign(Character owner)
        {
            if (assignedTrap != null)
            {
                assignedTrap.assignedWorkers.Add(owner);
            }
        }
    }
}
