using System.Collections;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Util;
using FoW;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Environment
{
    [JsonObject(MemberSerialization.OptIn)]
    public class Cctv : PlayerObject
    {
        public int visibilityRangeTiles = 10;

        public List<GridNode> nodes = new List<GridNode>();
        public List<Vector3Int> tiles = new List<Vector3Int>();

        public override void Start()
        {
            base.Start();


        }

        //TODO finish

        private Collider2D[] buffer = new Collider2D[2048];

        private IEnumerator InitializeVisibleTiles()
        {
            FogOfWarUnit unit = GetComponent<FogOfWarUnit>();

            int visible = Utils.GetObjectsAtPosition(GetPosition(), buffer, visibilityRangeTiles);

            yield return null;

            for (int i = 0; i < visible; i++)
            {
                var collider = buffer[i];


            }
        }
    }
}
