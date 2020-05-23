using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    public class Trap : Character
    {
        public bool parentInitialized = false;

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
                GridInformation gridInformation = GameObject.Find("Grid").GetComponent<GridInformation>();
                var tilemap = GameObject.Find("Structures").GetComponent<Tilemap>();
                var posInt = tilemap.WorldToCell(this.GetPosition());

                var objectAtTile = gridInformation.GetPositionProperty<GameObject>(posInt, "Structure", null);
                if (objectAtTile != null)
                {
                    this.parentEntity = objectAtTile;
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

            //TODO unregister from tilemap
        }
    }
}
