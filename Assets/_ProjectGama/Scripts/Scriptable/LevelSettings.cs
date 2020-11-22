using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    // TODO delete 
    [CreateAssetMenu(fileName = "Level Settings", menuName = "Gama/Configuration/Level Settings")]
    public class LevelSettings : SerializedScriptableObject
    {
        /// <summary>
        /// Creates predefined rooms in this level
        /// </summary>
        public void ApplyOnStart()
        {
            /*foreach (var room in rooms)
            {
                Gamesystem.Instance.MapEditor.CreateNewRoom(room.roomType, room.tiles.ToArray());
            }

            foreach (var order in workerOrders)
            {
                if (order.worker != null && order.worker.GetEntity() is Worker worker && worker.focus == WorkerFocus.None)
                {
                    worker.SetWorkFocus(order.focus);

                    if (worker.focus == WorkerFocus.ReloadTraps)
                    {
                        foreach (GameObject o in order.trapsToReload)
                        {
                            if (o.GetEntity() != null && o.GetEntity() is Trap trap)
                            {
                                worker.ForceReloadTrap(trap);
                            }
                        }
                    }
                }
            }*/
        }

        public void ApplyPostStart()
        {

        }
    }

    [Serializable]
    public class PrebuiltRoom
    {
        public RoomType roomType;
        public List<Vector3Int> tiles = new List<Vector3Int>();
    }

    [Serializable]
    public class InitialWorkerOrder
    {
        public GameObject worker;

        public WorkerFocus focus;

        public List<GameObject> trapsToReload = new List<GameObject>();
    }
}
