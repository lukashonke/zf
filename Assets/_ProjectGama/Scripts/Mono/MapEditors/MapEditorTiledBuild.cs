using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorTiledBuild
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;

        public static void Handle(BuildMenuItem activeBuildingItem, TiledBuildEntity buildingTile, Vector3 mousePositionWorld, bool force=false)
        {
            var tilemap = Gamesystem.Instance.StructuresTilemap;
            var tilePos = tilemap.WorldToCell(mousePositionWorld);

            // BUILD TILE
            if (GameInput.LeftButton.WasPressedThisFrame() || force)
            {
                if (activeBuildingItem.tool == BuildTool.Single || force)
                {
                    if (MapEditor.CanBuildAtPosition(activeBuildingItem, mousePositionWorld, false, true))
                    {
                        if (MapEditor.CanBuy(activeBuildingItem))
                        {
                            MapEditor.Buy(activeBuildingItem);

                            MapEditor.IsUpgradingExistingEntity(activeBuildingItem, out var entityToUpgrade, tilePos);

                            MapEditor.SpawnObject(TilemapUtils.TileCenter(tilePos, tilemap), buildingTile.prefab, MapEditor.placeholder?.transform.rotation ?? Quaternion.identity, null, activeBuildingItem, entityToUpgrade);

                            var xpos = tilemap.CellToWorld(tilePos);
                            var bounds = new Bounds(xpos, new Vector3(1, 1));
                            MapEditor.StartCoroutine(MapEditor.UpdatePathfinding(bounds));
                        }
                        else
                        {
                            Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough resources", false);

                            MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                        }
                    }
                    else
                    {
                        Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot build here", false);

                        MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                    }
                }
                else if (activeBuildingItem.tool == BuildTool.Line || activeBuildingItem.tool == BuildTool.RectWalls)
                {
                    MapEditor.mouseClickFrom = mousePositionWorld;
                    MapEditor.isDragging = true;
                    MapEditor.isDeleteDragging = false;
                }
            }
            else if (GameInput.RightButton.WasPressedThisFrame())
            {
                if (activeBuildingItem.tool == BuildTool.Single)
                {
                    // single delete
                    var xpos = tilemap.CellToWorld(tilePos);
                    if (MapEditor.CanBuildAtPosition(activeBuildingItem, xpos, true, true))
                    {
                        MapEditor.RemoveTile(tilePos, true);

                        MasterAudio.PlaySound3DAtVector3AndForget(Gamesystem.References.deleteSoundEffect, mousePositionWorld);

                        var bounds = new Bounds(xpos, new Vector3(1, 1));
                        MapEditor.StartCoroutine(MapEditor.UpdatePathfinding(bounds));
                    }
                    else
                    {
                        Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot build here", false);

                        MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                    }
                }
                else if (activeBuildingItem.tool == BuildTool.Line || activeBuildingItem.tool == BuildTool.RectWalls)
                {
                    MapEditor.mouseClickFrom = mousePositionWorld;
                    MapEditor.isDragging = true;
                    MapEditor.isDeleteDragging = true;
                }
            }
            else if (GameInput.LeftButton.WasReleasedThisFrame() || GameInput.RightButton.WasReleasedThisFrame())
            {
                if (MapEditor.isDragging)
                {
                    Vector3Int[] tiles = null;
                    if (activeBuildingItem.tool == BuildTool.Line)
                    {
                        tiles = TilemapUtils.GetTilePositionsInLine(Gamesystem.Instance.StructuresTilemap, MapEditor.mouseClickFrom, mousePositionWorld);
                    }
                    else if (activeBuildingItem.tool == BuildTool.RectWalls)
                    {
                        tiles = TilemapUtils.GetTilePositionsInRect(Gamesystem.Instance.StructuresTilemap, MapEditor.mouseClickFrom, mousePositionWorld, true);
                    }
                    else if (activeBuildingItem.tool == BuildTool.Rect)
                    {
                        tiles = TilemapUtils.GetTilePositionsInRect(Gamesystem.Instance.StructuresTilemap, MapEditor.mouseClickFrom, mousePositionWorld, false);
                    }

                    List<Vector3Int> toBuildOn = new List<Vector3Int>();

                    if (MapEditor.isDeleteDragging)
                    {
                        List<Bounds> boundsList = new List<Bounds>();

                        // filter only empty tiles
                        foreach (Vector3Int tile in tiles)
                        {
                            var xpos = tilemap.CellToWorld(tile);

                            if (MapEditor.CanBuildAtPosition(activeBuildingItem, xpos, true, true))
                            {
                                MapEditor.RemoveTile(tile, true);
                                var bounds = new Bounds(xpos, new Vector3(1, 1));

                                boundsList.Add(bounds);
                            }
                        }

                        if (tiles.Any())
                        {
                            MasterAudio.PlaySound3DAtVector3AndForget(Gamesystem.References.deleteSoundEffect, mousePositionWorld);
                        }

                        var hoverSelected = Gamesystem.Instance.HoverSelectorManager.currentlyHoverSelectedEntity;

                        if (hoverSelected != null)
                        {
                            if (hoverSelected is PlayerObject)
                            {
                                hoverSelected.OnPlayerDestroy();
                                hoverSelected.DeleteMe();
                                Gamesystem.Instance.HoverSelectorManager.currentlyHoverSelectedEntity = null;
                            }
                        }

                        if (tiles.Length > 0 && boundsList.Count == 0)
                        {
                            Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot build here", false);

                            MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                        }

                        MapEditor.StartCoroutine(MapEditor.UpdatePathfinding(boundsList));
                    }
                    else
                    {
                        Dictionary<GameResource, ItemCost> costs = new Dictionary<GameResource, ItemCost>();

                        // filter only empty tiles
                        foreach (Vector3Int tile in tiles)
                        {
                            var worldPos = TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap);

                            if (MapEditor.CanBuildOn(activeBuildingItem, worldPos) && MapEditor.CanBuildAtPosition(activeBuildingItem, worldPos, false))
                            {
                                foreach (ItemCost cost in activeBuildingItem.priceItems)
                                {
                                    if (!costs.ContainsKey(cost.resource))
                                    {
                                        costs.Add(cost.resource, new ItemCost(cost.resource, cost.ammount));
                                    }
                                    else
                                    {
                                        costs[cost.resource].ammount += cost.ammount;
                                    }
                                }

                                toBuildOn.Add(tile);
                            }
                        }

                        bool canBuyAll = true;
                        foreach (KeyValuePair<GameResource, ItemCost> kp in costs)
                        {
                            if (!MapEditor.CanBuy(kp.Value.ammount, kp.Value.resource))
                            {
                                canBuyAll = false;
                                break;
                            }
                        }

                        if (canBuyAll)
                        {
                            foreach (var kp in costs)
                            {
                                MapEditor.Buy(kp.Value.ammount, kp.Value.resource);
                            }

                            GameObject lastGo = null;
                            foreach (Vector3Int vector3Int in toBuildOn)
                            {
                                MapEditor.IsUpgradingExistingEntity(activeBuildingItem, out var entityToUpgrade, vector3Int);
                                
                                lastGo = MapEditor.SpawnObject(TilemapUtils.TileCenter(vector3Int, tilemap), buildingTile.prefab, MapEditor.placeholder?.transform.rotation ?? Quaternion.identity, null, activeBuildingItem, entityToUpgrade);
                            }

                            if (!lastGo?.GetEntity()?.PlayOnPlacedByPlayerSound() ?? false)
                            {
                                MasterAudio.PlaySoundAndForget(Gamesystem.References.buildSoundEffect);
                            }
                        }
                        else
                        {
                            Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough resources", false);

                            MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                        }
                    }

                    MapEditor.DeletePlaceholders();

                    MapEditor.isDragging = false;
                    MapEditor.isDeleteDragging = false;
                }
            }
            else
            {
                if (buildingTile.prefab != null)
                {
                    if (MapEditor.placeholder == null)
                    {
                        MapEditor.placeholder = MapEditor.CreatePlaceholder(buildingTile.prefab);
                    }

                    if (MapEditor.isDragging)
                    {
                        Vector3Int[] tiles = null;
                        if (activeBuildingItem.tool == BuildTool.Line)
                        {
                            tiles = TilemapUtils.GetTilePositionsInLine(Gamesystem.Instance.StructuresTilemap, MapEditor.mouseClickFrom, mousePositionWorld);
                        }
                        else if (activeBuildingItem.tool == BuildTool.RectWalls)
                        {
                            tiles = TilemapUtils.GetTilePositionsInRect(Gamesystem.Instance.StructuresTilemap, MapEditor.mouseClickFrom, mousePositionWorld, true);
                        }
                        else if (activeBuildingItem.tool == BuildTool.Rect)
                        {
                            tiles = TilemapUtils.GetTilePositionsInRect(Gamesystem.Instance.StructuresTilemap, MapEditor.mouseClickFrom, mousePositionWorld, false);
                        }

                        MapEditor.CreateAndUpdatePlaceholders(activeBuildingItem, buildingTile.prefab, tiles, Gamesystem.Instance.StructuresTilemap, true);
                    }
                    else
                    {
                        if (buildingTile.snapToTileCenter)
                        {
                            var newPos = TilemapUtils.TileCenter(tilePos, tilemap);
                            MapEditor.placeholder.transform.position = newPos;
                        }
                        else
                        {
                            MapEditor.placeholder.transform.position = mousePositionWorld;
                        }
                    }
                }
                //Mark(tilePos, tilemap, buildingTile.tile);
            }
        }
    }
}