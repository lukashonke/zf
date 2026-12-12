using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorPassageBuild
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;

        public static void Handle(BuildMenuItem activeBuildingItem, PassageBuildEntity passageTile, Vector3 mousePositionWorld)
        {
            Tilemap tilemap;
                switch (passageTile.tileType)
                {
                    case TileType.CustomFloor:
                        tilemap = Gamesystem.Instance.CustomFloorsTilemap;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                var tilePos = tilemap.WorldToCell(mousePositionWorld);

                if (GameInput.LeftButton.WasPressedThisFrame())
                {
                    MapEditor.mouseClickFrom = mousePositionWorld;
                    MapEditor.isDragging = true;
                    MapEditor.isDeleteDragging = false;
                }
                else if (GameInput.RightButton.WasPressedThisFrame())
                {
                    MapEditor.mouseClickFrom = mousePositionWorld;
                    MapEditor.isDragging = true;
                    MapEditor.isDeleteDragging = true;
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

                        if (MapEditor.isDeleteDragging)
                        {
                            foreach (Vector3Int tile in tiles)
                            {
                                tilemap.SetTile(tile, null);
                                Gamesystem.Instance.GameobjectHolder.customFloors.Remove(tile);

                                var cEntity = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, tile);
                                if (cEntity != null)
                                {
                                    cEntity.Abort(true);
                                }
                            }

                            MasterAudio.PlaySound3DAtVector3AndForget(Gamesystem.References.removeTileSoundEffect, mousePositionWorld);
                        }
                        else
                        {
                            var tileId = Gamesystem.Instance.GetTileId(passageTile.tile);

                            bool success = true;

                            if (passageTile.encloseWith != null)
                            {
                                var surroundTiles = TilemapUtils.GetRectangleNextToBorderTilePositionsIncludeCorner(tiles, 1);
                                var surroundTilesResult = new List<Vector3Int>();
                                var constructionEntitiesToAbort = new List<ConstructionEntity>();

                                foreach (var tile in surroundTiles)
                                {
                                    if (tilemap.GetTile(tile) == passageTile.tile)
                                    {
                                        continue;
                                    }

                                    var cEntity = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, tile);
                                    if (cEntity != null)
                                    {
                                        if (cEntity.prefab != passageTile.passagePrefab)
                                        {
                                            constructionEntitiesToAbort.Add(cEntity);
                                        }
                                        else
                                        {
                                            continue;
                                        }
                                    }

                                    surroundTilesResult.Add(tile);
                                }

                                success = MapEditor.SurroundWallsAtTiles(activeBuildingItem, surroundTilesResult.ToArray(), passageTile.encloseWith, true);

                                if (success)
                                {
                                    foreach (ConstructionEntity cEntity in constructionEntitiesToAbort)
                                    {
                                        cEntity.Abort(true);
                                    }

                                    success = MapEditor.SurroundWallsAtTiles(activeBuildingItem, surroundTilesResult.ToArray(), passageTile.encloseWith, false);
                                }
                            }

                            if (success)
                            {
                                foreach (Vector3Int tile in tiles)
                                {
                                    var cEntity = TilemapUtils.GetConstructionEntityAtTile(Gamesystem.Instance.GridInformation, tile);
                                    if (cEntity != null)
                                    {
                                        if (cEntity.prefab != passageTile.passagePrefab)
                                        {
                                            cEntity.Abort(true);
                                        }
                                    }

                                    tilemap.SetTile(tile, passageTile.tile);
                                    Gamesystem.Instance.GameobjectHolder.customFloors[tile] = tileId;
                                }
                            }

                            MasterAudio.PlaySound3DAtVector3AndForget(Gamesystem.References.drawTileSoundEffect, mousePositionWorld);
                        }

                        MapEditor.DeletePlaceholders();

                        MapEditor.isDragging = false;
                        MapEditor.isDeleteDragging = false;
                    }
                }
                else
                {
                    if (passageTile.placeholder != null)
                    {
                        if (MapEditor.placeholder == null)
                        {
                            MapEditor.placeholder = MapEditor.CreatePlaceholder(passageTile.placeholder);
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

                            var extendedTiles = TilemapUtils.GetRectangleNextToBorderTilePositionsIncludeCorner(tiles, 1);

                            var surroundTilesResult = new List<Vector3Int>();

                            foreach (var tile in extendedTiles)
                            {
                                if (tilemap.GetTile(tile) != passageTile.tile)
                                {
                                    surroundTilesResult.Add(tile);
                                }
                            }

                            var selectedPlaceholder = passageTile.placeholder;

                            if (MapEditor.GetIfMousePositionChanged(Gamesystem.Instance.StructuresTilemap))
                            {
                                MapEditor.DeletePlaceholders();
                                MapEditor.CreateAndUpdatePlaceholders(activeBuildingItem, selectedPlaceholder, tiles, Gamesystem.Instance.StructuresTilemap, false, null, false);

                                if (!MapEditor.isDeleteDragging)
                                {
                                    MapEditor.CreateAndUpdatePlaceholders(activeBuildingItem, (passageTile.encloseWith.entity as TiledBuildEntity).prefab, surroundTilesResult.ToArray(), Gamesystem.Instance.StructuresTilemap, false, null, false);
                                }
                            }
                        }
                        else
                        {
                            var newPos = TilemapUtils.TileCenter(tilePos, tilemap);
                            MapEditor.placeholder.transform.position = newPos;
                        }
                    }
                }
        }
    }
}