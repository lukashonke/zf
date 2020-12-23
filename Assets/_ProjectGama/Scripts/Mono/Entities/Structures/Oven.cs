using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Newtonsoft.Json;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Oven : WorkshopBench
    {
        public Oven()
        {
            craftedResource = GameResource.Food;
        }

        public override void SaveReferences()
        {
            base.SaveReferences();

            if (assignedWorker != null)
            {
                assignedWorkerId = assignedWorker.GetEntityId();
            }
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();

            if (assignedWorkerId > 0)
            {
                assignedWorker = (Worker)Gamesystem.Instance.GetEntityById(assignedWorkerId);
            }
        }

        public bool IsFunctional()
        {
            return isAlive;
        }
    }
}
