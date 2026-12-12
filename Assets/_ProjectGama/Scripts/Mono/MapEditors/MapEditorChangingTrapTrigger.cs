using System.Linq;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorChangingTrapTrigger
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;

        public static void Handle()
        {
            // RIGHT CLICK - CLOSE MENU
            if (GameInput.Cancel.WasPressedThisFrame())
            {
                MapEditor.ConfirmTrapTrigger();
                return;
            }

            var mousePositionWorld = Utils.GetMousePosition();
            var tilemap = Gamesystem.Instance.StructuresTilemap;
            var tilePos = tilemap.WorldToCell(mousePositionWorld);

            if (MapEditor.placeholder == null)
            {
                MapEditor.placeholder = MapEditor.CreatePlaceholder(Gamesystem.References.roomPlaceholder);
            }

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
            else if (GameInput.LeftButton.WasReleasedThisFrame())
            {
                if (MapEditor.isDragging)
                {
                    var tiles = TilemapUtils.GetTilePositionsInRect(tilemap, MapEditor.mouseClickFrom, mousePositionWorld, false);

                    tiles = tiles.Where(t => Utils.CanBuildTrapTrigger(t, Gamesystem.Instance.StructuresTilemap.WorldToCell(MapEditor.changingTriggerTrap.GetPosition()), MapEditor.changingTriggerTrap.maxTriggerDistanceFromTrap)).ToArray();

                    MapEditor.changingTriggerTrap.OnTrapTriggerUpdate(tiles, true);
                }

                MapEditor.isDragging = false;
                MapEditor.isDeleteDragging = false;
                MapEditor.DeletePlaceholder();
                MapEditor.DeletePlaceholders();
            }
            else if (GameInput.RightButton.WasReleasedThisFrame())
            {
                if (MapEditor.isDragging)
                {
                    var tiles = TilemapUtils.GetTilePositionsInRect(tilemap, MapEditor.mouseClickFrom, mousePositionWorld, false);

                    MapEditor.changingTriggerTrap.OnTrapTriggerUpdate(tiles, false);
                }

                MapEditor.isDragging = false;
                MapEditor.isDeleteDragging = false;
                MapEditor.DeletePlaceholder();
                MapEditor.DeletePlaceholders();
            }
            else if (MapEditor.isDragging)
            {
                Vector3Int[] tiles = null;
                MapEditor.UnmarkAll();

                tiles = TilemapUtils.GetTilePositionsInRect(tilemap, MapEditor.mouseClickFrom, mousePositionWorld, false);

                tiles = tiles.Where(t => Utils.CanBuildTrapTrigger(t, Gamesystem.Instance.StructuresTilemap.WorldToCell(MapEditor.changingTriggerTrap.GetPosition()), MapEditor.changingTriggerTrap.maxTriggerDistanceFromTrap)).ToArray();

                var selectedPlaceholder = MapEditor.isDeleteDragging ? Gamesystem.References.roomDeletePlaceholder : Gamesystem.References.roomPlaceholder;
                MapEditor.CreateAndUpdatePlaceholders(null, selectedPlaceholder, tiles, Gamesystem.Instance.StructuresTilemap, true);
            }
            else
            {
                var newPos = TilemapUtils.TileCenter(tilePos, tilemap);
                MapEditor.placeholder.transform.position = newPos;
            }
        }
    }
}