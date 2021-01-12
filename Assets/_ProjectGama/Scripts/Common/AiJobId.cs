using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets._ProjectGama.Scripts.Common
{
    public enum AiJobId
    {
        Unknown = 0,
        FindConstructionEntity,
        CarryResourcesToStorage,
        FindAndChopTree,
        FindClosestBoxToCarryResourcesTo,
        FindRock,
        FindFood,
        WorkOnFarm,
        FindDeadZombiesToCarry,
        FindResourcesToCarry,
        WorkerWorkshopCoroutine,
        ExtractMonsters

    }
}
