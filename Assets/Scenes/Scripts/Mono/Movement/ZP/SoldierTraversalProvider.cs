using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Util;
using Pathfinding;

namespace Assets.Scenes.Scripts.Mono.Movement.ZP
{
    public class SoldierTraversalProvider : ITraversalProvider 
    {
        public bool CanTraverse (Path path, GraphNode node)
        {
            return DefaultITraversalProvider.CanTraverse(path, node);
        }

        public uint GetTraversalCost (Path path, GraphNode node)
        {
            return DefaultITraversalProvider.GetTraversalCost(path, node);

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
    }
}
