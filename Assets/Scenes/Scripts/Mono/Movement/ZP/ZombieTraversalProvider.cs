using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pathfinding;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Movement.ZP
{
    public class ZombieTraversalProvider : ITraversalProvider 
    {
        public bool CanTraverse (Path path, GraphNode node) 
        {
            // Override the default logic of which nodes can be traversed
            return DefaultITraversalProvider.CanTraverse(path, node);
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
                        return (path.GetTagPenalty((int)node.Tag) + node.Penalty + ((uint)((GridNode) node).claimedCount * Gamesettings.Instance.settings.pathfinding.PenaltyPerClaimedNode) - Gamesettings.Instance.settings.pathfinding.PenaltyReducePerClaimed);
                    }
                }
                else
                {
                    unchecked
                    {
                        return path.GetTagPenalty((int)node.Tag) + node.Penalty + ((uint)((GridNode) node).claimedCount * Gamesettings.Instance.settings.pathfinding.PenaltyPerClaimedNode);
                    }        
                }
            }

            unchecked
            {
                return path.GetTagPenalty((int)node.Tag) + node.Penalty + ((uint)((GridNode) node).claimedCount * Gamesettings.Instance.settings.pathfinding.PenaltyPerClaimedNode);
            }
        }
    }
}
