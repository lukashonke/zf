using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorDeleteStructure
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;
        
        public static void Handle(BuildMenuItem activeBuildingItem, Vector3 mousePositionWorld, Vector3 mouseClickFrom)
        {
            var tilemap = Gamesystem.Instance.StructuresTilemap;
            var tilePos = tilemap.WorldToCell(mousePositionWorld);

            if (MapEditor.isDragging)
            {
                Vector3Int[] tiles = null;
                MapEditor.UnmarkAll();

                if (activeBuildingItem.tool == BuildTool.Line)
                {
                    tiles = TilemapUtils.GetTilePositionsInLine(tilemap, mouseClickFrom, mousePositionWorld);
                }
                else if (activeBuildingItem.tool == BuildTool.RectWalls)
                {
                    tiles = TilemapUtils.GetTilePositionsInRect(tilemap, mouseClickFrom, mousePositionWorld, true);
                }
                else if (activeBuildingItem.tool == BuildTool.Rect)
                {
                    tiles = TilemapUtils.GetTilePositionsInRect(tilemap, mouseClickFrom, mousePositionWorld, false);
                }

                foreach (var vector3Int in tiles)
                {
                    MapEditor.Mark(vector3Int);
                }
            }
            else
            {
                MapEditor.UnmarkAll();
                MapEditor.Mark(tilePos);
            }

            if (GameInput.LeftButton.WasPressedThisFrame())
            {
                if (activeBuildingItem.tool == BuildTool.Single)
                {
                    var xpos = tilemap.CellToWorld(tilePos);
                    if (MapEditor.CanBuildAtPosition(activeBuildingItem, xpos, true, true))
                    {
                        MapEditor.RemoveTile(tilePos, false);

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
                else if (activeBuildingItem.tool == BuildTool.Line || activeBuildingItem.tool == BuildTool.RectWalls || activeBuildingItem.tool == BuildTool.Rect)
                {
                    MapEditor.mouseClickFrom = mousePositionWorld;
                    MapEditor.isDragging = true;
                    MapEditor.isDeleteDragging = false;
                }
            }
            else if (GameInput.LeftButton.WasReleasedThisFrame())
            {
                if (MapEditor.isDragging)
                {
                    Vector3Int[] tiles = null;
                    if (activeBuildingItem.tool == BuildTool.Line)
                    {
                        tiles = TilemapUtils.GetTilePositionsInLine(tilemap, mouseClickFrom, mousePositionWorld);
                    }
                    else if (activeBuildingItem.tool == BuildTool.RectWalls)
                    {
                        tiles = TilemapUtils.GetTilePositionsInRect(tilemap, mouseClickFrom, mousePositionWorld, true);
                    }
                    else if (activeBuildingItem.tool == BuildTool.Rect)
                    {
                        tiles = TilemapUtils.GetTilePositionsInRect(tilemap, mouseClickFrom, mousePositionWorld, false);
                    }

                    List<Bounds> boundsList = new List<Bounds>();

                    // filter only empty tiles
                    foreach (Vector3Int tile in tiles)
                    {
                        var xpos = tilemap.CellToWorld(tile);

                        if (MapEditor.CanBuildAtPosition(activeBuildingItem, xpos, true, true))
                        {
                            MapEditor.RemoveTile(tile, false);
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
                        if (hoverSelected is PlayerObject po)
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
                    MapEditor.DeletePlaceholders();
                }

                MapEditor.isDragging = false;
            }
        }
    }
}