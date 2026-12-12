using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorRoomDefineEntity
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;

        public static void Handle(BuildMenuItem activeBuildingItem, RoomDefineEntity room, Vector3 mousePositionWorld)
        {
            var tilemap = Gamesystem.Instance.StructuresTilemap;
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
                        MapEditor.UnsetRoomAtTiles(tiles);

                        MasterAudio.PlaySound3DAtVector3AndForget(Gamesystem.References.removeRoomSoundEffect, mousePositionWorld);
                    }
                    else
                    {
                        var buildableTiles = new List<Vector3Int>();

                        bool notOverwritingAnotherRoom = true;

                        foreach (Vector3Int tile in tiles)
                        {
                            if (!MapEditor.CanBuildRoomAt(room, tile))
                            {
                                notOverwritingAnotherRoom = false;
                                break;
                            }

                            if (MapEditor.GetIfNoRoomAt(tile))
                            {
                                buildableTiles.Add(tile);
                            }
                        }

                        if (notOverwritingAnotherRoom && buildableTiles.Any())
                        {
                            MapEditor.SetRoomAtTiles(activeBuildingItem, tiles);

                            MasterAudio.PlaySound3DAtVector3AndForget(Gamesystem.References.drawRoomSoundEffect, mousePositionWorld);
                        }
                    }

                    MapEditor.DeletePlaceholders();

                    MapEditor.isDragging = false;
                    MapEditor.isDeleteDragging = false;
                }
            }
            else
            {
                if (room.placeholder != null && room.deletePlaceholder != null)
                {
                    if (MapEditor.placeholder == null)
                    {
                        MapEditor.placeholder = MapEditor.CreatePlaceholder(room.placeholder);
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

                        var selectedPlaceholder = MapEditor.isDeleteDragging ? room.deletePlaceholder : room.placeholder;
                        MapEditor.CreateAndUpdatePlaceholders(activeBuildingItem, selectedPlaceholder, tiles, Gamesystem.Instance.StructuresTilemap, true, room.encloseWith);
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