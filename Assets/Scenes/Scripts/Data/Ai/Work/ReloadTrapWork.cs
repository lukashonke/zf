using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Newtonsoft.Json;

namespace Assets.Scenes.Scripts.Data.Ai.Work
{
    /*public class ReloadTrapWork : WorkerWork
    {
        public long assignedTrapId;
        [JsonIgnore]
        [ES3NonSerializable]
        public Trap assignedTrap { get; private set; }

        public ReloadTrapWork()
        {
        }

        public ReloadTrapWork(Trap t)
        {
            this.assignedTrap = t;
        }

        public override void SaveReferences(Character owner)
        {
            if (assignedTrap != null)
            {
                assignedTrapId = assignedTrap.GetSavedEntityId();
            }
        }

        public override void RestoreReferences(Character owner)
        {
            if (assignedTrapId > 0)
            {
                assignedTrap = (Trap) Gamesystem.Instance.GetEntityById(assignedTrapId);
                Assign(owner);
            }
        }

        public override void Release(Character owner)
        {
            if (assignedTrap != null)
            {
                assignedTrap.assignedWorkers.Remove(owner);
                assignedTrap = null;
            }
        }

        public override void Assign(Character owner)
        {
            if (assignedTrap != null)
            {
                assignedTrap.assignedWorkers.Add(owner);
            }
        }
    }*/
}
