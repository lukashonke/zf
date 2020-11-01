using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scenes.Scripts.Common
{
    public static class PathfindingConstants
    {
        public const uint PenaltyPerClaimedNode = 100;
        public const uint PenaltyReducePerClaimed = 100 * 10;
    }
}
