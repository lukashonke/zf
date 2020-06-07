using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pathfinding;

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
            var pathsZombie = path.claimedObject;
            if (pathsZombie != null)
            {
                var claimed = ((GridNode) node).HasClaimed(pathsZombie);
                if (claimed)
                {
                    unchecked
                    {
                        return path.GetTagPenalty((int)node.Tag) + node.Penalty - (Gamesettings.Instance.settings.pathfinding.PenaltyReducePerClaimed);
                    }
                }
                else
                {
                    unchecked
                    {
                        return path.GetTagPenalty((int)node.Tag) + node.Penalty;
                    }        
                }
            }

            unchecked
            {
                return path.GetTagPenalty((int)node.Tag) + node.Penalty;
            }
        }
    }
}
