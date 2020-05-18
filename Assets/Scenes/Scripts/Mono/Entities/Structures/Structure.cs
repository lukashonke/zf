using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    public abstract class Structure : Entity
    {
        public override void Start()
        {
            base.Start();

            GridInformation gridInformation = GameObject.Find("Grid").GetComponent<GridInformation>();

            var tilemap = GameObject.Find("Structures").GetComponent<Tilemap>();
            var posInt = tilemap.WorldToCell(this.transform.position);

            gridInformation.SetPositionProperty(posInt, "Structure", (Object) this.gameObject);

            UpdatePathfindingGraph();
        }
    }
}
