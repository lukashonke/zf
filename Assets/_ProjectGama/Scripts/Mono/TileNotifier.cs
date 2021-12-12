using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using Sirenix.Utilities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class TileNotifier : MonoBehaviour
    {
        public Dictionary<Vector3Int, HashSet<Cctv>> cctvs = new Dictionary<Vector3Int, HashSet<Cctv>>();

        public Dictionary<Vector3Int, HashSet<Cctv>> buildableTiles = new Dictionary<Vector3Int, HashSet<Cctv>>();
        
        public Dictionary<Vector3Int, List<ITileNotified>> tileNotified = new Dictionary<Vector3Int, List<ITileNotified>>();

        public List<PlaceholderUpdater> placeholderIndicators = new List<PlaceholderUpdater>();

        public bool displayingOverlay = false;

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

        public void NotifyCharacterTileChange(Vector3Int oldTile, Vector3Int newTile, Character character)
        {
            if (character is Zombie zombie)
            {
                NotifyZombieOnTile(newTile, zombie);
            }

            if (tileNotified.TryGetValue(newTile, out var tileEnterNotifieds))
            {
                foreach (ITileNotified notified in tileEnterNotifieds)
                {
                    notified.NotifyCharacterTileEnter(character);
                }
            }
            
            if (tileNotified.TryGetValue(oldTile, out var tileLeaveNotifieds))
            {
                foreach (ITileNotified notified in tileLeaveNotifieds)
                { // na zacatku se odregistruje proc?
                    notified.NotifyCharacterTileLeave(character);
                }
            }
        }

        public void AddTemporaryBuildingIndicators(PlaceholderUpdater tiles)
        {
            if (placeholderIndicators.Contains(tiles))
            {
                return;
            }

            placeholderIndicators.Add(tiles);
        }

        public void RemoveTemporaryBuildingIndicator(PlaceholderUpdater tiles)
        {
            if (placeholderIndicators.Contains(tiles))
            {
                placeholderIndicators.Remove(tiles);
            }
        }

        public void Start()
        {
            StartCoroutine(PrespawnIndicators());
        }

        private IEnumerator PrespawnIndicators()
        {
            int batch = 0;
            for (int i = 0; i < 2500; i++)
            {
                var indicator = Instantiate(Gamesystem.Instance.references.buildableTileIndicator, Vector3.zero,
                    Quaternion.identity, Gamesystem.Instance.TileNotifier.transform);

                indicator.SetActive(false);

                indicators.Add(indicator);

                if (++batch == 10)
                {
                    yield return null;
                }
            }

            for (int i = 0; i < 500; i++)
            {
                var indicator = Instantiate(Gamesystem.Instance.references.temporaryBuildableTileIndicator, Vector3.zero, Quaternion.identity, Gamesystem.Instance.TileNotifier.transform);

                indicator.SetActive(false);

                temporaryIndicators.Add(indicator);

                if (++batch == 10)
                {
                    yield return null;
                }
            }
        }

        private float nextOverlayUpdate = 0;

        private List<GameObject> indicators = new List<GameObject>();
        private List<GameObject> temporaryIndicators = new List<GameObject>();

        public void Update()
        {
            if (Gamesystem.Instance.MapEditor.automaticContinousConstruction && displayingOverlay && Time.unscaledTime > nextOverlayUpdate)
            {
                nextOverlayUpdate = Time.unscaledTime + 0.1f;

                //TODO massively optimize !!! lowers FPS by 10
                var allTiles = buildableTiles.Keys.Distinct().ToArray();
                var placeholderTiles = placeholderIndicators.SelectMany(s => s.effectingTilesFunc(s.transform.position)).Distinct().Except(allTiles).ToArray();

                int index = 0;

                foreach (Vector3Int tile in allTiles)
                {
                    var pos = TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap);
                    if (Utils.IsAreaWalkable(pos))
                    {
                        if (indicators.Count <= index) // ran out of indicators
                        {
                            break;
                        }

                        indicators[index].SetActive(true);
                        indicators[index].transform.position = pos;

                        index++;
                    }
                }
                
                for (int i = index; i < indicators.Count; i++)
                {
                    indicators[i].SetActive(false);
                }

                index = 0;

                foreach (var tile in placeholderTiles)
                {
                    var pos = TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap);
                    if (Utils.IsAreaWalkable(pos))
                    {
                        if (temporaryIndicators.Count <= index) // ran out of indicators
                        {
                            break;
                        }

                        temporaryIndicators[index].SetActive(true);
                        temporaryIndicators[index].transform.position = pos;
                        
                        index++;
                    }
                }

                for (int i = index; i < temporaryIndicators.Count; i++)
                {
                    temporaryIndicators[i].SetActive(false);
                }
            }
        }

        private void HideIndicators()
        {
            foreach (GameObject o in indicators)
            {
                o.SetActive(false);
            }
            
            foreach (GameObject o in temporaryIndicators)
            {
                o.SetActive(false);
            }
        }

        public void ToggleOverlay(bool b)
        {
            displayingOverlay = b;

            if (!b)
            {
                HideIndicators();
            }
        }

        public bool CanBuildOn(Vector3Int tile)
        {
            if (buildableTiles.ContainsKey(tile))
            {
                return true;
            }

            return false;
        }

        public void RegisterBuildableTile(Vector3Int tile, Cctv cctv)
        {
            if (!buildableTiles.ContainsKey(tile))
            {
                buildableTiles.Add(tile, new HashSet<Cctv>() { cctv });
            }
            else
            {
                buildableTiles[tile].Add(cctv);
            }
        }

        public void UnregisterBuildableTile(Vector3Int tile, Cctv cctv)
        {
            if (buildableTiles.ContainsKey(tile))
            {
                buildableTiles[tile].Remove(cctv);

                if (buildableTiles[tile].Count == 0)
                {
                    buildableTiles.Remove(tile);
                }
            }
        }

        public void RegisterWatchedTile(Vector3Int tile, Cctv cctv)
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

        public void UnregisterWatchedTile(Vector3Int tile, Cctv cctv)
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
        
        public void RegisterTileNotified(Vector3Int tile, ITileNotified entity)
        {
            if (!tileNotified.ContainsKey(tile))
            {
                tileNotified.Add(tile, new List<ITileNotified>() { entity });
            }
            else
            {
                tileNotified[tile].Add(entity);
            }
        }

        public void UnregisterTileNotified(Vector3Int tile, ITileNotified entity)
        {
            if (tileNotified.ContainsKey(tile))
            {
                tileNotified[tile].Remove(entity);

                if (tileNotified[tile].Count == 0)
                {
                    tileNotified.Remove(tile);
                }
            }
        }

        /*public bool IsTileSafe(Vector3Int tile)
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
        }*/
    }
}
