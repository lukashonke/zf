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
        public bool CanTraverse (Path path, GraphNode node, GraphNode fromNode=null) 
        {
            return node.Walkable && (path.enabledTags >> (int)node.Tag & 0x1) != 0;
        }
        
        static long entity = -1;

        public uint GetTraversalCost (Path path, GraphNode node, GraphNode fromNode=null)
        {
            int tag = (int) node.Tag;

            // TODO finish following code to allow zombies run on walls?
            /*if (node.Tag == PathfindingConstants.walkableWallLayer) // 7 = walkable wall
            {
                if (fromNode is GridNode fromGridNode)
                {
                    if ((fromGridNode.Tag == PathfindingConstants.walkableWallLayer || fromGridNode.Tag == PathfindingConstants.stairsLayer)) // must be going from stairs or other walkable wall
                    {
                        // no change
                    }
                    else
                    {
                        tag = PathfindingConstants.unwalkableWallLayer;
                    }
                }
                else
                {
                    tag = PathfindingConstants.unwalkableWallLayer;
                }
            }
            else
            {
                if (fromNode is GridNode fromGridNode)
                {
                    if (fromGridNode.Tag == PathfindingConstants.walkableWallLayer) // going from walkable wall
                    {
                        if (node.Tag == PathfindingConstants.walkableWallLayer || node.Tag == PathfindingConstants.stairsLayer) // can only go to other walkable wall or stairs
                        {
                            // no change
                        }
                        else
                        {
                            tag = PathfindingConstants.unwalkableWallLayer;
                        }
                    }
                }
            }*/
            
            if (path.claimedObject > 0)
            {
                var claimed = ((GridNode) node).HasClaimed(path.claimedObject);
                if (claimed)
                {
                    return SumPenaltyWhenPathClaimed(path, node, tag, fromNode);
                }
                else
                {
                    return SumPenaltyWhenPathUnclaimed(path, node, tag, fromNode);
                }
            }

            return SumPenaltyWhenPathUnclaimed(path, node, tag, fromNode);
        }

        private uint SumPenaltyWhenPathUnclaimed(Path path, GraphNode node, int tag, GraphNode fromNode=null)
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
        
        private uint SumPenaltyWhenPathClaimed(Path path, GraphNode node, int tag, GraphNode fromNode=null)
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
            if (node.monsterPathBait)
            {
                return 0;
            }

            return PathfindingSettings.defaultTilePenaltyStatic;

            //TODO filter only specific entity type
            /*if (node.pathBaitEntityClasses != null && node.pathBaitEntityClasses.Any())
            {
                return 0;
            }

            return 100000;*/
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
