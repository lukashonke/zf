using System.Collections.Generic;
using Assets.Scenes.Scripts.Extensions;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    /// <summary>
    /// represents a static structure, eg. piece of wall
    /// </summary>
    public abstract class Structure : Entity
    {
        public Vector3Int tilePosition;

        // objects built on this structure, eg. traps
        public List<Entity> childObjects = null;

        public bool tileable = true;

        public override void Start()
        {
            base.Start();

            if (tileable)
            {
                GridInformation gridInformation = Gamesystem.Instance.GridInformation;

                var tilemap = Gamesystem.Instance.StructuresTilemap;
                tilePosition = tilemap.WorldToCell(this.GetPosition());

                gridInformation.SetPositionProperty(tilePosition, "Structure", (Object) this.gameObject);
            }

            UpdatePathfindingGraph(GetPathfindingBounds());
        }

        public override void Update()
        {
            base.Update();

            if (!isAlive)
            {
                DeleteMe();
            }
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);
        }

        public override void DeleteMe()
        {
            var bounds = GetPathfindingBounds();

            base.DeleteMe();

            if (tileable)
            {
                Gamesystem.Instance.StructuresTilemap.SetTile(tilePosition, null);
                Gamesystem.Instance.GridInformation.SetPositionProperty(tilePosition, "Structure", (Object) null);
            }

            if (childObjects != null)
            {
                foreach (Entity o in childObjects)
                {
                    o.DeleteMe();
                }
            }

            UpdatePathfindingGraph(bounds);
        }

        public void AddChildObject(Entity obj)
        {
            if(childObjects == null) childObjects = new List<Entity>();

            childObjects.Add(obj);
        }
    }
}
