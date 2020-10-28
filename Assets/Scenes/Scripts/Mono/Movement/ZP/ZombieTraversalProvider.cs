using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Pathfinding;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Movement.ZP
{
    /// <summary>
    /// modifier for pathfinding for zombies
    /// applies penalties on certain nodes, etc.
    /// </summary>
    public class ZombieTraversalProvider : ITraversalProvider
    {
        public bool CanTraverse (Path path, GraphNode node) 
        {
            return node.Walkable && (path.enabledTags >> (int)node.Tag & 0x1) != 0;
        }

        public uint GetTraversalCost (Path path, GraphNode node)
        {
            if (path.claimedObject > 0)
            {
                var claimed = ((GridNode) node).HasClaimed(path.claimedObject);
                if (claimed)
                {
                    unchecked
                    {
                        return (path.GetTagPenalty((int)node.Tag) 
                            + node.Penalty 
                            + ((uint)((GridNode) node).claimedCount * PathfindingConstants.PenaltyPerClaimedNode) 
                            - PathfindingConstants.PenaltyReducePerClaimed
                            + GetDeadBodyPenalty(((GridNode) node).corpseCount)
                            );
                    }
                }
                else
                {
                    unchecked
                    {
                        return path.GetTagPenalty((int)node.Tag) 
                               + node.Penalty 
                               + ((uint)((GridNode) node).claimedCount * PathfindingConstants.PenaltyPerClaimedNode)
                               + GetDeadBodyPenalty(((GridNode) node).corpseCount)
                            ;
                    }        
                }
            }

            unchecked
            {
                return path.GetTagPenalty((int)node.Tag) 
                       + node.Penalty 
                       + ((uint)((GridNode) node).claimedCount * PathfindingConstants.PenaltyPerClaimedNode)
                       + GetDeadBodyPenalty(((GridNode) node).corpseCount)
                    ;
            }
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

            /*if (count > GridNode.maxDeadBodyCount)
            {
                return GridNode.maxPenaltyDeadBody;
            }

            int mul = (int) ((1 + count) * (count/2f));
            return (uint) (mul * GridNode.penaltyPerDeadBody);*/
        }
    }
}
