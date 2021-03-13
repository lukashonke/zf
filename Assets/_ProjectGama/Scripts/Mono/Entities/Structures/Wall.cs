using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Upgrades.StunTrap;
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

        public override bool CanWalkOnThisEntity()
        {
            return false;
        }
        
        public override List<Upgrade> GetAvailableUpgrades()
        {
            switch (prefabId)
            {
                case PrefabIds.ThinWoodenWall:
                {
                    return new List<Upgrade>()
                    {
                        new WoodenWallToPlatformUpgrade(),
                    };
                }
            }
            return null;
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            var update = new GraphUpdateObject(GetPathfindingBounds());

            if (!destroying)
            {
                update.modifyTag = true;
                update.setTag = pathfindingTag;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 0;
            }

            AstarPath.active.UpdateGraphs(update, Single.MinValue);
        }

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
                if (TilemapUtils.GetStructureAtTile(gi, vector3Int) is Wall wall)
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
    }
}
