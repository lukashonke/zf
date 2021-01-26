using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class TileNotifier : MonoBehaviour
    {
        public Dictionary<Vector3Int, HashSet<Cctv>> cctvs = new Dictionary<Vector3Int, HashSet<Cctv>>();

        public void NotifyZombieOnTile(Vector3Int tile, Zombie zombie)
        {
            if (!Constants.cctvSpotUsingRaycast)
            {
                if (cctvs.ContainsKey(tile)) // only if a cctv is overlooking tile
                {
                    foreach (Cctv cctv in cctvs[tile])
                    {
                        cctv.NotifyZombieOnTile(zombie, tile);
                    }
                }
            }
        }

        public void RegisterTile(Vector3Int tile, Cctv cctv)
        {
            if (!cctvs.ContainsKey(tile))
            {
                cctvs.Add(tile, new HashSet<Cctv>() { cctv });
            }
            else
            {
                cctvs[tile].Add(cctv);
            }
        }

        public void UnregisterTile(Vector3Int tile, Cctv cctv)
        {
            if (cctvs.ContainsKey(tile))
            {
                cctvs[tile].Remove(cctv);

                if (cctvs[tile].Count == 0)
                {
                    cctvs.Remove(tile);
                }
            }
        }

        public bool IsTileSafe(Vector3Int tile)
        {
            if (!cctvs.ContainsKey(tile))
            {
                // actually, we dont know, but thats okay
                return true;
            }

            var cctvsOverlookingTile = cctvs[tile];
            if (cctvsOverlookingTile.Count == 0)
            {
                // actually, we dont know, but thats okay
                return true;
            }

            foreach (Cctv cctv in cctvsOverlookingTile)
            {
                if (!cctv.IsTileSafe(tile))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
