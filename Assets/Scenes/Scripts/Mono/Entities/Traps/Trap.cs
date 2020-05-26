using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    public class Trap : Character
    {
        public bool parentInitialized = false;

        public bool isInTilemap = true;

        public Trap()
        {
            this.Team = Team.Settlers;
        }

        public override void Start()
        {
            base.Start();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();

            if (!parentInitialized)
            {
                InitializeParentEntity();
            }
        }

        private void InitializeParentEntity()
        {
            if (this.parentEntity == null)
            {
                GridInformation gridInformation = Gamesystem.Instance.GridInformation;
                var tilemap = Gamesystem.Instance.StructuresTilemap;
                var posInt = tilemap.WorldToCell(this.GetPosition());

                var objectAtTile = gridInformation.GetPositionProperty<GameObject>(posInt, "Structure", null);
                if (objectAtTile != null)
                {
                    this.parentEntity = objectAtTile;

                    var objectAtTileStructure = objectAtTile.GetStructure();
                    if (objectAtTileStructure != null)
                    {
                        objectAtTileStructure.AddChildObject(this);
                    }
                }
            }

            parentInitialized = true;
        }

        public override bool CanGenerateAggressionInOthers()
        {
            return false;
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            if (isInTilemap)
            {
                var tilemap = Gamesystem.Instance.TrapsTilemap;
                var posInt = tilemap.WorldToCell(this.GetPosition());

                tilemap.SetTile(posInt, null);
            }

            //TODO unregister from tilemap
        }
    }
}
