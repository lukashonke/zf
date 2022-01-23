using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Scriptable;
using Pathfinding;

namespace Assets._ProjectGama.Scripts.Mono.Movement.ZP
{
    /// <summary>
    /// modifier for pathfinding for zombies
    /// applies penalties on certain nodes, etc.
    /// Makes it possible for zombies to modify their rules for finding paths
    /// </summary>
    public class ZombieTraversalProvider : ITraversalProvider
    {
        public bool CanTraverse (Path path, GraphNode node) 
        {
            return node.Walkable && (path.enabledTags >> (int)node.Tag & 0x1) != 0;
        }

        public bool CanTraverse(Path path, GraphNode @from, GraphNode to)
        {
            return CanTraverse(path, to);
        }

        public uint GetTraversalCost (Path path, GraphNode node)
        {
            int tag = (int) node.Tag;

            if (path.claimedObject > 0)
            {
                var claimed = ((GridNode) node).HasClaimed(path.claimedObject);
                if (claimed)
                {
                    return SumPenaltyWhenPathClaimed(path, node, tag);
                }
                else
                {
                    return SumPenaltyWhenPathUnclaimed(path, node, tag);
                }
            }

            return SumPenaltyWhenPathUnclaimed(path, node, tag);
        }

        private uint SumPenaltyWhenPathUnclaimed(Path path, GraphNode node, int tag)
        {
            unchecked
            {
                return path.GetTagPenalty(tag) 
                       + node.Penalty 
                       + GetDeadBodyPenalty(((GridNode) node).corpseCount)
                       + GetRepulsorPenalty(((GridNode)node), path.entityClass)
                       + ((uint)((GridNode) node).claimedCount * PathfindingSettings.penaltyPerClaimedNodeStatic)
                       + NegativeBasePenalty(path, (GridNode) node);
                    ;
            }
        }
        
        private uint SumPenaltyWhenPathClaimed(Path path, GraphNode node, int tag)
        {
            unchecked
            {
                return (path.GetTagPenalty((int)node.Tag) 
                        + node.Penalty 
                        + GetDeadBodyPenalty(((GridNode) node).corpseCount)
                        + GetRepulsorPenalty(((GridNode)node), path.entityClass)
                        + NegativeBasePenalty(path, (GridNode) node)
                    );
            }
        }
        
        private uint NegativeBasePenalty(Path path, GridNode node)
        {
            if (node.Tag == PathfindingSettings.pathfindingDefaultPenaltyIgnoreTagStatic)
            {
                return 0;
            }
            
            if (node.pathBaitEntityClasses != null && node.pathBaitEntityClasses.ContainsKey(path.entityClass))
            {
                return 0;
            }

            return PathfindingSettings.defaultTilePenaltyStatic;
            //return Gamesystem.Instance.pathfindingSettings.defaultTilePenalty;
        }

        private static uint GetRepulsorPenalty(GridNode node, int entityClass)
        {
            if (entityClass == -1 || node.repulsorEntityClasses == null) return 0;

            if (node.repulsorEntityClasses.ContainsKey(entityClass))
            {
                return node.repulsorEntityClasses[entityClass];
            }

            return 0;
        }

        private uint GetDeadBodyPenalty(uint count)
        {
            return count * PathfindingSettings.penaltyPerDeadBodyStatic;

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
