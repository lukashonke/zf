using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Util;
using Pathfinding;
using Debug = UnityEngine.Debug;

namespace Assets.Scenes.Scripts.Mono.Movement.ZP
{
    /// <summary>
    /// modifier for pathfinding for soldiers
    /// applies penalties on certain nodes, etc.
    /// </summary>
    public class SoldierTraversalProvider : ITraversalProvider 
    {
        public bool CanTraverse (Path path, GraphNode node)
        {
            return node.Walkable && (path.enabledTags >> (int)node.Tag & 0x1) != 0;
        }

        public uint GetTraversalCost (Path path, GraphNode node)
        {
            return path.GetTagPenalty((int)node.Tag) 
                   + node.Penalty
                   + GetDeadBodyPenalty(((GridNode) node).corpseCount)
                ;

            //TODO add zombie dead body penalty

            /*var pathsSoldier = path.claimedObject;
            if (pathsSoldier != null)
            {
                unchecked
                {
                    if (((GridNode) node).hasZombie)
                    {
                        return path.GetTagPenalty((int)node.Tag) + node.Penalty + 5000;
                    }
                    else
                    {
                        return path.GetTagPenalty((int)node.Tag) + node.Penalty;
                    }
                }
            }
            else
            {
                unchecked
                {
                    return path.GetTagPenalty((int)node.Tag) + node.Penalty;
                }
            }*/
        }

        private static uint GetDeadBodyPenalty(uint count)
        {
            return count * GridNode.penaltyPerDeadBody;

            // 1x250 (1-1)
            // 1x250 + 2x250 = 750 (2-3)
            // 1x250 + 2x250 + 3x250 = 1500 (3-6)
            // 1x250 + 2X250 + 3x250 + 4x250 = 2500 (4-10)
            // 5->15
            // 6->21
            // 7->21

            /*int mul = (int) ((1 + count) * (count/2f));
            return (uint) (mul * GridNode.penaltyPerDeadBody);*/
        }
    }
}
