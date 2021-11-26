using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Pathfinding;

namespace Assets._ProjectGama.Scripts.Mono.Movement.ZP
{
    /// <summary>
    /// modifier for pathfinding for soldiers
    /// applies penalties on certain nodes, etc.
    /// Makes it possible for soldiers to modify their rules for finding paths
    /// </summary>
    public class PlayerTraversalProvider : ITraversalProvider 
    {
        public bool CanTraverse (Path path, GraphNode node, GraphNode fromNode=null)
        {
            const bool canTravelBetweenWalkableWalls = false;
            
            if (node.Tag == Gamesystem.Instance.pathfindingSettings.walkableWallLayer) // 7 = walkable wall
            {
                if (fromNode is GridNode fromGridNode)
                {
                    if (((canTravelBetweenWalkableWalls && fromGridNode.Tag == Gamesystem.Instance.pathfindingSettings.walkableWallLayer) || fromGridNode.Tag == Gamesystem.Instance.pathfindingSettings.stairsLayer)) // must be going from stairs or other walkable wall
                    {
                        return node.Walkable && (path.enabledTags >> (int)node.Tag & 0x1) != 0;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            else
            {
                if (fromNode is GridNode fromGridNode)
                {
                    if (fromGridNode.Tag == Gamesystem.Instance.pathfindingSettings.walkableWallLayer) // going from walkable wall
                    {
                        if ((canTravelBetweenWalkableWalls && node.Tag == Gamesystem.Instance.pathfindingSettings.walkableWallLayer) || node.Tag == Gamesystem.Instance.pathfindingSettings.stairsLayer) // can only go to other walkable wall or stairs
                        {
                            return node.Walkable && (path.enabledTags >> (int)node.Tag & 0x1) != 0;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            
            if (path.avoidDangerousAreas)
            {
                return node.Walkable && (path.enabledTags >> (int)node.Tag & 0x1) != 0 && !((GridNode) node).isDangerous;
            }
            else
            {
                return node.Walkable && (path.enabledTags >> (int)node.Tag & 0x1) != 0;
            }
        }
        
        public uint GetTraversalCost (Path path, GraphNode node, GraphNode fromNode=null)
        {
            //var negativePenalty = NegativeBasePenalty((GridNode) node);
            
            // 1 - zkusit vypnout optimalizaci
            // 2 udelat single tiles s nulovou penalty, ostatni budou mit min 1000-2000
            // 3 zkusit uint na int a pracovat i se zapornou delkou cesty (jen nizka zaporna hodnota aby se to nechovalo divne)

            return path.GetTagPenalty((int) node.Tag)
                   + node.Penalty
                   + GetDeadBodyPenalty(((GridNode) node).corpseCount)
                   //+ NegativeBasePenalty(path, (GridNode) node);
                ;
        }

        private static uint NegativeBasePenalty(Path path, GridNode node)
        {
            if (node.monsterPathBait)
            {
                return 0;
            }

            return 2000;

            //TODO filter only specific entity type
            /*if (node.pathBaitEntityClasses != null && node.pathBaitEntityClasses.Any())
            {
                return 0;
            }

            return 100000;*/
        }

        private uint GetDeadBodyPenalty(uint count)
        {
            return count * Gamesystem.Instance.pathfindingSettings.penaltyPerDeadBody;

            /*int mul = (int) ((1 + count) * (count/2f));
            return (uint) (mul * GridNode.penaltyPerDeadBody);*/
            
            // 1x250 (1-1)
            // 1x250 + 2x250 = 750 (2-3)
            // 1x250 + 2x250 + 3x250 = 1500 (3-6)
            // 1x250 + 2X250 + 3x250 + 4x250 = 2500 (4-10)
            // 5->15
            // 6->21
            // 7->21
        }
    }
}
