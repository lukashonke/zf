using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    [Serializable]
    public class PrebuiltRoom
    {
        public RoomType roomType;
        public List<Vector3Int> tiles = new List<Vector3Int>();
    }
}