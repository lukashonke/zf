using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorTileBuild
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;

        public static void Handle(BuildMenuItem activeBuildingItem, TileBuildEntity simpleTile, Vector3 mousePositionWorld)
        {
            Tilemap tilemap;
            switch (simpleTile.tileType)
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
                        }

                        MasterAudio.PlaySound3DAtVector3AndForget(Gamesystem.References.removeTileSoundEffect, mousePositionWorld);
                    }
                    else
                    {
                        var tileId = Gamesystem.Instance.GetTileId(simpleTile.tile);

                        foreach (Vector3Int tile in tiles)
                        {
                            tilemap.SetTile(tile, simpleTile.tile);
                            Gamesystem.Instance.GameobjectHolder.customFloors[tile] = tileId;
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
                if (simpleTile.placeholder != null)
                {
                    if (MapEditor.placeholder == null)
                    {
                        MapEditor.placeholder = MapEditor.CreatePlaceholder(simpleTile.placeholder);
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

                        var selectedPlaceholder = simpleTile.placeholder;
                        MapEditor.CreateAndUpdatePlaceholders(activeBuildingItem, selectedPlaceholder, tiles, Gamesystem.Instance.StructuresTilemap, true);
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