using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>The build menu: Content/build-menu.json, a list of categories with their items.</summary>
    public static partial class ContentDatabase
    {
        public const string BuildMenuFile = "build-menu.json";

        // The checked file text: every level parses its own copy, because the build UI keeps per-level state on the items.
        private static string buildMenuText;

        /// <summary>A new copy of the build menu with the references between its items resolved.</summary>
        public static BuildMenuCategory[] CreateBuildMenu()
        {
            if (buildMenuText == null) Load();
            var errors = new List<string>();
            var menu = ParseBuildMenu(buildMenuText, errors);
            if (errors.Count > 0) throw new ContentException(string.Join("\n", errors));
            return menu;
        }

        /// <summary>The file text when it parses and checks out, otherwise null with the problems added to errors.</summary>
        private static string LoadBuildMenu(List<string> errors)
        {
            string text;
            try
            {
                text = File.ReadAllText(Path.Combine(Root, BuildMenuFile));
            }
            catch (Exception e)
            {
                errors.Add($"{BuildMenuFile}: {e.Message}");
                return null;
            }
            var before = errors.Count;
            ParseBuildMenu(text, errors);
            return errors.Count == before ? text : null;
        }

        private static BuildMenuCategory[] ParseBuildMenu(string text, List<string> errors)
        {
            BuildMenuCategory[] menu;
            try
            {
                menu = ContentJson.Deserialize<BuildMenuCategory[]>(text) ?? throw new ContentException("the file is empty.");
            }
            catch (Exception e)
            {
                errors.Add($"{BuildMenuFile}: {e.Message}");
                return null;
            }

            // The map editor finds a category's button and the room limits by label.
            foreach (var category in menu.Where(c => string.IsNullOrEmpty(c.label)))
                errors.Add($"{BuildMenuFile}: category {Array.IndexOf(menu, category)} has no label.");
            foreach (var group in menu.Where(c => !string.IsNullOrEmpty(c.label)).GroupBy(c => c.label).Where(g => g.Count() > 1))
                errors.Add($"{BuildMenuFile}: category \"{group.Key}\" is listed {group.Count()} times.");

            var items = menu.SelectMany(c => c.items).ToList();
            foreach (var category in menu)
            foreach (var item in category.items)
            {
                var where = $"{BuildMenuFile}: {category.label} / {item.label}";
                item.placeWallBelowItem = ResolveBuildMenuItem(item.placeWallBelowItem, items, $"{where}: placeWallBelowItem", errors);
                switch (item.entity)
                {
                    case RoomDefineEntity room:
                        room.encloseWith = ResolveBuildMenuItem(room.encloseWith, items, $"{where}: encloseWith", errors);
                        break;
                    case PassageBuildEntity passage:
                        passage.encloseWith = ResolveBuildMenuItem(passage.encloseWith, items, $"{where}: encloseWith", errors);
                        break;
                    case TiledBuildEntity tiled when tiled.prefab == null && item.action == BuildAction.Buy:
                        errors.Add($"{where}: the item buys a structure but its entity has no prefab.");
                        break;
                    case SpawnBuildEntity spawn when spawn.prefab == null && item.action == BuildAction.Buy:
                        errors.Add($"{where}: the item buys an entity but its entity has no prefab.");
                        break;
                }
                if (item.placeWallBelowItem != null && !(item.placeWallBelowItem.entity is TiledBuildEntity))
                    errors.Add($"{where}: placeWallBelowItem {item.placeWallBelowItem.id} does not build a structure.");
                foreach (var type in item.requiredStructures.Where(t => !typeof(Entity).IsAssignableFrom(t)))
                    errors.Add($"{where}: requiredStructures lists {type.Name}, which is not an entity class.");
            }
            return menu;
        }

        private static BuildMenuItem ResolveBuildMenuItem(BuildMenuItem stub, List<BuildMenuItem> items, string where, List<string> errors)
        {
            if (stub == null) return null;
            var target = items.FirstOrDefault(i => i.id == stub.id);
            if (target == null) errors.Add($"{where} refers to item {stub.id}, which is not in the menu.");
            return target;
        }
    }
}
