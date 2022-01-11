using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Wall : Structure
    {
        public bool canSurroundRooms = true;

        public int pathfindingTag = 2;

        public int pathfindingTagWhenAnyChildObject = 2;

        public WallType wallType;
        
        public override void AddChildObject(Entity obj)
        {
            base.AddChildObject(obj);

            if (pathfindingTagWhenAnyChildObject != pathfindingTag)
            {
                UpdatePathfindingGraph(GetPathfindingBounds(), false);
            }
        }

        public override void RemoveChildObject(Entity obj)
        {
            base.RemoveChildObject(obj);
            
            if (pathfindingTagWhenAnyChildObject != pathfindingTag)
            {
                UpdatePathfindingGraph(GetPathfindingBounds(), false);
            }
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            uint value = 0;
            if (!destroying)
            {
                value = (uint) (childObjects != null && childObjects.Count > 0 && childObjects.Any(e => e.WhenBuiltOnWallOccupiesFullWall()) ? pathfindingTagWhenAnyChildObject : pathfindingTag);
            }
            else
            {
                value = 0;
            }

            Utils.UpdatePathfindingGraph(GetPathfindingBounds(), (node) => node.Tag = value);

            /*var update = new GraphUpdateObject(GetPathfindingBounds());
            if (!destroying)
            {
                update.modifyTag = true;
                update.setTag = childObjects != null && childObjects.Count > 0 && childObjects.Any(e => e.WhenBuiltOnWallOccupiesFullWall()) ? pathfindingTagWhenAnyChildObject : pathfindingTag;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
            }
            
            AstarPath.active.UpdateGraphs(update);*/

            /*if (isWalkable)
            {
                //RemoveGraphConnections();
            }*/
        }

        /*protected void RemoveGraphConnections()
        {
            var tilePosition = startPosition;
            var positions = new Vector3Int[]
            {
                new Vector3Int(tilePosition.x + 1, tilePosition.y, tilePosition.z), 
                new Vector3Int(tilePosition.x - 1, tilePosition.y, tilePosition.z), 
                new Vector3Int(tilePosition.x, tilePosition.y + 1, tilePosition.z), 
                new Vector3Int(tilePosition.x, tilePosition.y - 1, tilePosition.z)
            };

            var gi = Gamesystem.Instance.GridInformation;

            foreach (Vector3Int vector3Int in positions)
            {
                if (TilemapUtils.GetStructureAtTile(gi, vector3Int) == null)
                {
                    var wallWorldPos = Gamesystem.Instance.StructuresTilemap.CellToWorld(startPosition);
                    var otherWorldPos = Gamesystem.Instance.StructuresTilemap.CellToWorld(vector3Int);
                    
                    AstarPath.active.AddWorkItem(new AstarWorkItem(ctx => {
                        // Connect two nodes
                        var node1 = AstarPath.active.GetNearest(wallWorldPos, NNConstraint.None).node;
                        var node2 = AstarPath.active.GetNearest(otherWorldPos, NNConstraint.None).node;
                        
                        var cost = (uint)(node2.position - node1.position).costMagnitude;
                        node1.AddConnection(node2, cost);
                        node2.AddConnection(node1, cost);

                        node1.ContainsConnection(node2); // True

                        
                        node1.RemoveConnection(node2);
                        node2.RemoveConnection(node1);
                    }));
                }
            }
        }*/

        public override void Start()
        {
            base.Start();

            NotifyNeighbourWalls();
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            NotifyNeighbourWalls();
        }

        public List<Wall> neighbourWalls = new List<Wall>();

        public void NotifyNeighbourWalls()
        {
            GetNeighbourWalls();

            foreach (Wall wall in neighbourWalls)
            {
                wall.OnNeighbourWallChange();
            }
        }

        public override int GetCollisionDamage(Entity collidedWith, float collisionVelocity)
        {
            if (childObjects != null)
            {
                foreach (Entity childObject in childObjects)
                {
                    if (childObject is WallSpikesTrap wallSpikesTrap)
                    {
                        if (wallSpikesTrap.Affects(collidedWith))
                        {
                            return wallSpikesTrap.GetCollisionDamage(collidedWith, collisionVelocity);
                        }
                    }
                }
            }
            
            return base.GetCollisionDamage(collidedWith, collisionVelocity);
        }

        public void OnNeighbourWallChange()
        {
            GetNeighbourWalls();
        }

        public List<Wall> GetNeighbourWalls()
        {
            neighbourWalls.Clear();

            var tilePosition = startPosition;
            var positions = new Vector3Int[]
            {
                new Vector3Int(tilePosition.x + 1, tilePosition.y, tilePosition.z), 
                new Vector3Int(tilePosition.x - 1, tilePosition.y, tilePosition.z), 
                new Vector3Int(tilePosition.x, tilePosition.y + 1, tilePosition.z), 
                new Vector3Int(tilePosition.x, tilePosition.y - 1, tilePosition.z)
            };

            var gi = Gamesystem.Instance.GridInformation;

            foreach (Vector3Int vector3Int in positions)
            {
                if (TilemapUtils.GetStructureAtTile(gi, vector3Int) is Wall wall && wall.wallType == this.wallType)
                {
                    neighbourWalls.Add(wall);
                }
            }

            return neighbourWalls;
        }
        
        public override bool AllowRoomOnTiles()
        {
            return false;
        }

        public bool CanSurroundRooms()
        {
            return canSurroundRooms;
        }

        public enum WallType
        {
            Wall,
            Barricade
        }

        public bool HasTrap()
        {
            if (childObjects != null && childObjects.Any())
            {
                return true;
            }

            return false;
        }
    }
}
