using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    public abstract class Structure : Entity
    {
        public Vector3Int tilePosition;

        public override void Start()
        {
            base.Start();

            GridInformation gridInformation = Gamesystem.Instance.GridInformation;

            var tilemap = Gamesystem.Instance.StructuresTilemap;
            tilePosition = tilemap.WorldToCell(this.GetPosition());

            gridInformation.SetPositionProperty(tilePosition, "Structure", (Object) this.gameObject);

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

            Gamesystem.Instance.StructuresTilemap.SetTile(tilePosition, null);
            Gamesystem.Instance.GridInformation.SetPositionProperty(tilePosition, "Structure", (Object) null);

            UpdatePathfindingGraph(bounds);
        }
    }
}
