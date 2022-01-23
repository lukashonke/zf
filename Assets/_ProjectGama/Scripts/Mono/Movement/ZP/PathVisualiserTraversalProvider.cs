using Assets._ProjectGama.Scripts.Scriptable;
using Pathfinding;

namespace Assets._ProjectGama.Scripts.Mono.Movement.ZP
{
    public class PathVisualiserTraversalProvider : ITraversalProvider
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
                var claimed = ((GridNode) node).HasClaimedPathVisualiser(path.claimedObject);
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
                       + ((uint)((GridNode) node).claimedCountPathVisualiser * PathfindingSettings.penaltyPerClaimedNodePathVisualiserStatic)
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
        }
    }
}