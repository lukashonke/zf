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
            //TODO apply this only to zombies
            var pathsGameobject = path.claimedObject;
            if (pathsGameobject != null)
            {
                var claimed = ((GridNode) node).HasClaimed(pathsGameobject);
                if (claimed)
                {
                    unchecked
                    {
                        return path.GetTagPenalty((int)node.Tag) + node.Penalty - (Gamesystem.Instance.PenaltyReducePerClaimed);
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
