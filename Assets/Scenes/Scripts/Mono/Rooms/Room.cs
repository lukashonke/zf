using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Scenes.Scripts.Mono.Rooms
{
    public class Room : MonoBehaviour
    {
        public List<Vector3Int> tiles = new List<Vector3Int>();

        public Room()
        {

        }

        public void Initialize(List<Vector3Int> tiles)
        {
            this.tiles = tiles;
        }
    }
}
