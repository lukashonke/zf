using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono.UI
{
    /// <summary>
    /// The level HUD (the EditorUI canvas of the MapEditor prefab) laid out for a phone held in landscape, at the phone
    /// profile's scale, where the canvas is about 1090 x 490 units instead of 1920 x 1080:
    /// <list type="bullet">
    /// <item>top: the resources bar at the left, scaled to fit beside the time controls, which grow to 64 x 60 units
    /// (51 x 48 dp); the level state under the resources; the danger level under the time controls;</item>
    /// <item>bottom: the minimap at half size in the left corner with Codex / Research above it, the build categories
    /// beside it and the open category's items above them, the orders of the selected units in the right corner, sized
    /// to the orders they have;</item>
    /// <item>the selected entity's info card at the top left under the level state, away from the middle of the map;
    /// notifications at the right under the danger level, clear of the touch toolbar;</item>
    /// <item>windows and popups fitted inside the safe area;</item>
    /// <item>developer UI hidden: the debug toggles, Attacks, the Quick Menu and the Admin build categories.</item>
    /// </list>
    /// Everything stays inside the safe area. Changes go through <see cref="RectRecorder"/>, so <see cref="Restore"/>
    /// puts the desktop layout back exactly.
    /// </summary>
    public class PhoneHudLayout
    {
        private const float Margin = 6f;
        private const float TimeButtonWidth = 64f;
        private const float TimeButtonHeight = 60f;
        private const float MinimapScale = 0.5f;
        private const float CategoryScale = 0.75f;
        private const float EntityInfoScale = 0.8f;
        private const float OrderCell = 60f;
        private const float OrderSpacing = 5f;
        private const int OrderColumns = 4;
        private const float ToolbarReserve = 96f;

        /// <summary>HUD objects only a developer needs; hidden on the phone.</summary>
        private static readonly string[] DeveloperUi =
        {
            "NoCostModeToggle", "InstantBuildToggle", "PathVisualisersToggle", "AttacksButton", "AttacksSettingsWindow",
            "SelectZombieToggle", "GameActions",
        };

        /// <summary>Build categories only a developer needs; hidden on the phone.</summary>
        private static readonly string[] DeveloperCategories = { "Admin", "AdminHordes" };

        /// <summary>Windows that are centred and shrunk, if needed, to fit the safe area.</summary>
        private static readonly string[] Windows = { "ZombieStorage", "Movable Window", "SelectedUnits" };

        private readonly RectTransform root;
        private readonly RectRecorder recorder;
        private readonly List<GameObject> hidden = new List<GameObject>();

        private float left, right, bottom, top;
        private float width, height;

        private RectTransform rightPanel;
        private RectTransform orders;
        private RectTransform categories;
        private RectTransform minimap;
        private RectTransform entityInfo;
        private EntityInfoParts entityInfoParts;
        private readonly List<RectTransform> orderSlots = new List<RectTransform>();
        private int orderChildCount = -1;
        private readonly List<GridLayoutGroup> itemPanels = new List<GridLayoutGroup>();
        private int rootChildCount = -1;
        private HorizontalLayoutGroup categoryRow;
        private Vector2 timeControlsSize;
        private float topBarHeight;
        private float statusBottom;
        private float stateBottom;
        private float entityInfoWidth;

        public PhoneHudLayout(RectTransform root, RectRecorder recorder)
        {
            this.root = root;
            this.recorder = recorder;
        }

        public void Apply()
        {
            MeasureSafeArea();

            foreach (var name in DeveloperUi)
            {
                foreach (var t in Children(name)) Hide(t.gameObject);
            }

            HideDeveloperCategories();
            LayoutTop();
            LayoutBottom();
            LayoutEntityInfo();
            LayoutWindows();
            Update();
        }

        public void Restore()
        {
            hidden.Clear();
        }

        /// <summary>
        /// Follows what the game shows: panel sizes from the items and orders they hold, hidden objects stay hidden.
        /// Runs every frame, so it allocates nothing: it walks children by index and keeps what it looked up by name.
        /// </summary>
        public void Update()
        {
            foreach (var go in hidden)
            {
                if (go != null && go.activeSelf) go.SetActive(false);
            }

            SizeCategories();
            SizeOrders();
            SizeItemPanels();
            PlaceEntityInfo();
        }

        private void MeasureSafeArea()
        {
            var scale = UiProfile.Scale;
            var safe = UiProfile.SafeArea;
            left = safe.xMin / scale;
            right = (Screen.width - safe.xMax) / scale;
            bottom = safe.yMin / scale;
            top = (Screen.height - safe.yMax) / scale;
            width = root.rect.width;
            height = root.rect.height;
        }

        private float SafeWidth => width - left - right;
        private float SafeHeight => height - top - bottom;

        private void LayoutTop()
        {
            var timeControls = Find("TopRightPanel");
            if (timeControls != null)
            {
                var buttons = new List<RectTransform>();
                foreach (var name in new[] { "Pause", "Play", "Fast", "FastMore" })
                {
                    var button = FindIn(timeControls, name);
                    if (button == null) continue;
                    buttons.Add(button);
                    Resize(button, new Vector2(TimeButtonWidth, TimeButtonHeight));
                    var element = button.GetComponent<LayoutElement>();
                    if (element != null)
                    {
                        var (w, h, mw, mh) = (element.preferredWidth, element.preferredHeight, element.minWidth, element.minHeight);
                        recorder.OnRestore(() => (element.preferredWidth, element.preferredHeight, element.minWidth, element.minHeight) = (w, h, mw, mh));
                        element.preferredWidth = element.minWidth = TimeButtonWidth;
                        element.preferredHeight = element.minHeight = TimeButtonHeight;
                    }

                    var icon = FindIn(button, "Image");
                    if (icon != null) Resize(icon, new Vector2(32, 32));
                }

                timeControlsSize = new Vector2(buttons.Count * TimeButtonWidth, TimeButtonHeight);
                var timecontrol = FindIn(timeControls, "Timecontrol");
                if (timecontrol != null) Resize(timecontrol, timeControlsSize);
                Place(timeControls, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-right - Margin, -top - 2), 1f, timeControlsSize);
                LayoutRebuilder.ForceRebuildLayoutImmediate(timeControls);
            }

            var resources = Find("TopMiddlePanel");
            if (resources != null)
            {
                var available = SafeWidth - 3 * Margin - timeControlsSize.x;
                var scale = Mathf.Min(1f, available / resources.rect.width);
                Place(resources, new Vector2(0, 1), new Vector2(0, 1), new Vector2(left + Margin, -top - 2), scale);
                topBarHeight = Mathf.Max(resources.rect.height * scale, TimeButtonHeight) + 2;
            }

            // The level state (day, night, time to the next attack) sits in a "Background" child of one of the two
            // TopLeftPanels, placed far from its parent; put it under the resources bar.
            foreach (var panel in Children("TopLeftPanel"))
            {
                var background = FindIn(panel, "Background");
                if (background == null) continue;
                Place(panel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(left + Margin, -top - topBarHeight - 4), 0.8f, background.rect.size);
                Place(background, new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, 1f);
                stateBottom = top + topBarHeight + 4 + background.rect.height * 0.8f;
            }

            // The danger level: a label with a transparent button over it; the button grows to a finger's height.
            var status = Find("StatusBox");
            if (status != null)
            {
                var button = FindIn(status, "Button");
                var buttonHeight = 0f;
                if (button != null)
                {
                    Resize(button, new Vector2(button.sizeDelta.x, 60f / Mathf.Max(0.01f, button.localScale.y)));
                    buttonHeight = 60f;
                }

                var overhang = Mathf.Max(0, (buttonHeight - status.rect.height) / 2);
                Place(status, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-right - Margin, -top - TimeButtonHeight - 4 - overhang), 1f);
                statusBottom = top + TimeButtonHeight + 4 + 2 * overhang + status.rect.height;
            }
            else
            {
                statusBottom = top + TimeButtonHeight + 8;
            }
        }

        private void LayoutBottom()
        {
            // The bottom panel's horizontal layout would put its children back; the phone places them itself.
            var bottomPanel = Find("BottomPanel");
            if (bottomPanel != null) Disable(bottomPanel.GetComponent<HorizontalLayoutGroup>());

            minimap = Find("BottomLeft");
            if (minimap != null)
            {
                Reparent(minimap);
                Place(minimap, Vector2.zero, Vector2.zero, new Vector2(left, bottom), MinimapScale);
            }

            var minimapSize = minimap != null ? minimap.rect.size * MinimapScale : Vector2.zero;

            // Codex and Research above the minimap, 48 dp high.
            var x = left;
            foreach (var name in new[] { "CodexButton", "ResearchButton" })
            {
                var button = Find(name);
                if (button == null) continue;
                Place(button, Vector2.zero, Vector2.zero, new Vector2(x, bottom + minimapSize.y + Margin), 1f, new Vector2(Mathf.Max(button.rect.width, 110), 60));
                x += Mathf.Max(button.rect.width, 110) + Margin;
            }

            foreach (var notifications in Children("NotificationsBottomPanel"))
            {
                Place(notifications, Vector2.zero, Vector2.zero, new Vector2(left + Margin, bottom + minimapSize.y + 60 + 2 * Margin), 0.7f);
            }

            // Notifications at the right under the danger level, left of the touch toolbar; the left holds the entity card.
            foreach (var notifications in Children("NotificationsPanel"))
            {
                Place(notifications, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-right - ToolbarReserve, -statusBottom - Margin), 0.7f, new Vector2(300, 360));
            }

            // The desktop's translucent backdrop behind the categories and items; on the phone the map shows instead.
            foreach (var backdrop in Children("BottomPanelBackground")) Hide(backdrop.gameObject);

            categories = Find("MiddleBuildCategories");
            if (categories != null)
            {
                Reparent(categories);
                Place(categories, Vector2.zero, Vector2.zero, new Vector2(left + minimapSize.x + Margin, bottom), CategoryScale);
                categoryRow = categories.GetComponent<HorizontalLayoutGroup>();
                if (categoryRow != null)
                {
                    var (padding, alignment) = (categoryRow.padding, categoryRow.childAlignment);
                    recorder.OnRestore(() => (categoryRow.padding, categoryRow.childAlignment) = (padding, alignment));
                    categoryRow.padding = new RectOffset(0, 0, 0, 0);
                    categoryRow.childAlignment = TextAnchor.LowerLeft;
                }
            }

            rightPanel = Find("Right");
            if (rightPanel != null)
            {
                Reparent(rightPanel);
                Place(rightPanel, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-right, bottom), 1f);
                orders = FindIn(rightPanel, "OrdersPanelContainer");
                if (orders != null)
                {
                    Place(orders, new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, 1f);
                    orders.anchorMin = Vector2.zero;
                    orders.anchorMax = Vector2.one;
                    orders.sizeDelta = Vector2.zero;
                }
            }

            // The strip along the bottom edge would cover the bottom bar's lower part on a short screen.
            foreach (var strip in Children("BottomBackground")) Hide(strip.gameObject);
        }

        private void SizeCategories()
        {
            if (categories == null || categoryRow == null) return;
            var rowWidth = 0f;
            var rowHeight = 0f;
            var count = 0;
            for (var i = 0; i < categories.childCount; i++)
            {
                var child = (RectTransform) categories.GetChild(i);
                if (!child.gameObject.activeSelf) continue;
                rowWidth += child.rect.width;
                rowHeight = Mathf.Max(rowHeight, child.rect.height);
                count++;
            }

            var size = new Vector2(rowWidth + Mathf.Max(0, count - 1) * categoryRow.spacing, rowHeight);
            if (categories.sizeDelta != size)
            {
                categories.sizeDelta = size;
                LayoutRebuilder.ForceRebuildLayoutImmediate(categories);
            }

            // The buttons hang below the row on the desktop; lift the row so their lower edge is on the safe area's.
            var lowest = float.MaxValue;
            for (var i = 0; i < categories.childCount; i++)
            {
                var child = (RectTransform) categories.GetChild(i);
                if (!child.gameObject.activeSelf) continue;
                var min = categories.InverseTransformPoint(child.TransformPoint(child.rect.min)).y - categories.rect.yMin;
                lowest = Mathf.Min(lowest, min);
            }

            if (lowest == float.MaxValue) return;
            var y = bottom - lowest * CategoryScale;
            if (Mathf.Abs(categories.anchoredPosition.y - y) > 0.01f) categories.anchoredPosition = new Vector2(categories.anchoredPosition.x, y);
        }

        /// <summary>
        /// The orders sit in fixed slots of a 4 x 3 grid on the desktop, gaps included; the phone packs the orders the
        /// selection has from the top left and sizes the panel to them.
        /// </summary>
        private void SizeOrders()
        {
            if (rightPanel == null || orders == null) return;
            if (orders.childCount != orderChildCount)
            {
                // Object.name allocates a string; read the slot names only when the container's children change.
                orderChildCount = orders.childCount;
                orderSlots.Clear();
                for (var i = 0; i < orders.childCount; i++)
                {
                    var child = (RectTransform) orders.GetChild(i);
                    if (child.name.StartsWith("Order")) orderSlots.Add(child);
                }
            }

            var count = 0;
            foreach (var slot in orderSlots)
            {
                if (slot == null || !slot.gameObject.activeSelf) continue;
                recorder.Record(slot);
                slot.anchorMin = slot.anchorMax = slot.pivot = new Vector2(0, 1);
                slot.anchoredPosition = new Vector2(5 + count % OrderColumns * (OrderCell + OrderSpacing), -5 - count / OrderColumns * (OrderCell + OrderSpacing));
                count++;
            }

            var columns = Mathf.Min(OrderColumns, count);
            var rows = Mathf.CeilToInt(count / (float) OrderColumns);
            var size = count == 0
                ? Vector2.zero
                : new Vector2(10 + columns * (OrderCell + OrderSpacing) - OrderSpacing, 10 + rows * (OrderCell + OrderSpacing) - OrderSpacing);
            if (rightPanel.sizeDelta != size) rightPanel.sizeDelta = size;
        }

        /// <summary>The open category's items: a strip above the categories, as wide as the room between the minimap and the orders.</summary>
        private void SizeItemPanels()
        {
            var minimapWidth = minimap != null ? minimap.rect.width * MinimapScale : 0;
            var x = left + minimapWidth + Margin;
            // The game hides the categories while one is open; the items then take their place.
            var categoriesShown = categories != null && categories.gameObject.activeInHierarchy;
            var y = categoriesShown ? categories.anchoredPosition.y + categories.rect.height * CategoryScale + 2 : bottom;
            // Room for the orders only while they show (the game shows build categories and orders at different times).
            var ordersWidth = rightPanel != null && rightPanel.sizeDelta.x > 0 ? rightPanel.sizeDelta.x : 0;
            var available = width - x - right - ordersWidth - Margin;

            if (root.childCount != rootChildCount)
            {
                // The game adds and removes item panels at the canvas root; find them again only when the root changes.
                rootChildCount = root.childCount;
                itemPanels.Clear();
                for (var i = 0; i < root.childCount; i++)
                {
                    var child = root.GetChild(i);
                    if (!child.name.StartsWith("ItemSelectorPanel")) continue;
                    var found = child.GetComponent<GridLayoutGroup>();
                    if (found != null) itemPanels.Add(found);
                }
            }

            foreach (var grid in itemPanels)
            {
                if (grid == null || !grid.gameObject.activeSelf) continue;
                var panel = (RectTransform) grid.transform;
                recorder.Record(panel);

                // The items are drawn at a smaller scale than their cells; grow the panel until an item is 60 units.
                var itemScale = 1f;
                for (var i = 0; i < panel.childCount; i++)
                {
                    var item = panel.GetChild(i);
                    if (!item.gameObject.activeSelf) continue;
                    itemScale = item.localScale.x * ((RectTransform) item).rect.width / 60f;
                    break;
                }

                var scale = 1f / Mathf.Clamp(itemScale, 0.5f, 1f);
                var count = ActiveChildren(panel);
                var step = grid.cellSize.x + grid.spacing.x;
                var columns = Mathf.Max(1, Mathf.FloorToInt((available / scale - grid.padding.horizontal + grid.spacing.x) / step));
                var rows = Mathf.Max(1, Mathf.CeilToInt(count / (float) columns));
                // The item names hang below each icon, so the last row needs room under it.
                var size = new Vector2(
                    grid.padding.horizontal + Mathf.Min(columns, Mathf.Max(count, 1)) * step - grid.spacing.x,
                    grid.padding.vertical + rows * grid.cellSize.y + (rows - 1) * grid.spacing.y + 26);

                panel.anchorMin = panel.anchorMax = Vector2.zero;
                panel.pivot = Vector2.zero;
                panel.anchoredPosition = new Vector2(x, y);
                panel.localScale = new Vector3(scale, scale, 1);
                if (panel.sizeDelta != size) panel.sizeDelta = size;
            }
        }

        // The selected entity's card.

        private void LayoutEntityInfo()
        {
            foreach (var info in Children("EntityInfo"))
            {
                // Two objects share the name; the card is the one anchored to the bottom right.
                if (info.anchorMin != new Vector2(1, 0)) continue;
                entityInfo = info;
                entityInfoParts = EntityInfoParts.Of(info);
                recorder.Record(info);
                entityInfoWidth = info.sizeDelta.x;
            }
        }

        /// <summary>The card's parts the layout reads every frame, looked up by name once.</summary>
        private struct EntityInfoParts
        {
            public RectTransform Upgrades, Dropdowns, BuildingInfo, Description, Actions;

            public static EntityInfoParts Of(RectTransform card) => new EntityInfoParts
            {
                Upgrades = FindIn(card, "UpgradesContainer"),
                Dropdowns = FindIn(card, "Dropdowns"),
                BuildingInfo = FindIn(card, "BuildingInfo"),
                Description = FindIn(card, "EntityDescription"),
                Actions = FindIn(card, "EntityActions"),
            };

            /// <summary>A part found earlier has been destroyed since (the game rebuilt the card).</summary>
            public bool AnyDestroyed => Destroyed(Upgrades) || Destroyed(Dropdowns) || Destroyed(BuildingInfo) || Destroyed(Description) || Destroyed(Actions);

            private static bool Destroyed(Object part) => !ReferenceEquals(part, null) && part == null;
        }

        private void PlaceEntityInfo()
        {
            if (entityInfo == null)
            {
                // Destroyed with its canvas: drop the references so nothing keeps the dead card or its parts.
                entityInfo = null;
                entityInfoParts = default;
                return;
            }

            if (entityInfoParts.AnyDestroyed) entityInfoParts = EntityInfoParts.Of(entityInfo);

            // Without upgrades, dropdowns or building details the card's middle is empty: close the gap between the
            // description and the actions.
            var parts = entityInfoParts;
            var compact = !HasActiveChild(parts.Upgrades) && !HasActiveChild(parts.Dropdowns) && !IsActive(parts.BuildingInfo);
            var description = parts.Description;
            var actions = parts.Actions;
            var cardWidth = compact && description != null && actions != null ? description.rect.width + actions.rect.width + 4 : entityInfoWidth;
            if (!Mathf.Approximately(entityInfo.sizeDelta.x, cardWidth)) entityInfo.sizeDelta = new Vector2(cardWidth, entityInfo.sizeDelta.y);

            var scale = Mathf.Min(EntityInfoScale, (SafeWidth - ToolbarReserve - Margin) / entityInfo.rect.width);
            entityInfo.anchorMin = entityInfo.anchorMax = new Vector2(0, 1);
            entityInfo.pivot = new Vector2(0, 1);
            entityInfo.anchoredPosition = new Vector2(left + Margin, -stateBottom - Margin);
            entityInfo.localScale = new Vector3(scale, scale, 1);
        }

        // Windows and popups.

        private void LayoutWindows()
        {
            foreach (var name in Windows)
            {
                foreach (var window in Children(name)) Fit(window);
            }

            // Full-screen pages: the safe area with a margin, so their close buttons stay reachable.
            foreach (var name in new[] { "PopupPage", "CodexPage", "Research" })
            {
                foreach (var page in Children(name))
                {
                    recorder.Record(page);
                    page.anchorMin = Vector2.zero;
                    page.anchorMax = Vector2.one;
                    page.pivot = new Vector2(0.5f, 0.5f);
                    page.offsetMin = new Vector2(left + Margin, bottom + Margin);
                    page.offsetMax = new Vector2(-right - Margin, -top - Margin);
                    page.localScale = Vector3.one;
                }
            }

            foreach (var name in new[] { "BuildWizard", "BuildingModeIndicator" })
            {
                foreach (var bar in Children(name))
                {
                    var scale = Mathf.Min(1f, (SafeWidth - 2 * ToolbarReserve) / bar.rect.width);
                    Place(bar, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -top - topBarHeight - 32), scale);
                }
            }

            // The build mode hint names the Esc key; a phone finishes with the touch toolbar's Cancel (or Back).
            foreach (var indicator in Children("BuildingModeIndicator"))
            {
                foreach (var label in indicator.GetComponentsInChildren<TMPro.TMP_Text>(true))
                {
                    if (!label.text.Contains("Esc")) continue;
                    var text = label.text;
                    label.text = text.Replace("press Esc", "tap Cancel");
                    recorder.OnRestore(() => label.text = text);
                }
            }
        }

        /// <summary>Centres a window in the safe area, shrunk if it is larger.</summary>
        private void Fit(RectTransform window)
        {
            var size = window.rect.size;
            var scale = Mathf.Min(1f, (SafeWidth - 2 * Margin) / size.x, (SafeHeight - 2 * Margin) / size.y);
            var center = new Vector2((left - right) / 2f, (bottom - top) / 2f);
            Place(window, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), center, scale);
        }

        private void HideDeveloperCategories()
        {
            var editor = Gamesystem.Instance != null ? Gamesystem.Instance.MapEditor : null;
            if (editor == null || editor.buildMenus == null) return;
            foreach (var menu in editor.buildMenus)
            {
                if (menu?.mainButton == null) continue;
                if (System.Array.IndexOf(DeveloperCategories, menu.label) >= 0) Hide(menu.mainButton);
            }
        }

        private void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, float scale, Vector2? size = null)
        {
            recorder.Record(rect);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            if (size.HasValue) rect.sizeDelta = size.Value;
            rect.anchoredPosition = position;
            rect.localScale = new Vector3(scale, scale, 1);
        }

        private void Resize(RectTransform rect, Vector2 size)
        {
            recorder.Record(rect);
            rect.sizeDelta = size;
        }

        private void Hide(GameObject go)
        {
            recorder.RecordActive(go);
            hidden.Add(go);
            go.SetActive(false);
        }

        private void Disable(Behaviour behaviour)
        {
            if (behaviour == null || !behaviour.enabled) return;
            recorder.OnRestore(() => behaviour.enabled = true);
            behaviour.enabled = false;
        }

        /// <summary>Moves a panel to the canvas root, so it is placed against the screen rather than its old parent.</summary>
        private void Reparent(RectTransform rect)
        {
            var parent = rect.parent;
            if (parent == root) return;
            var index = rect.GetSiblingIndex();
            recorder.Record(rect);
            recorder.OnRestore(() =>
            {
                if (rect == null || parent == null) return;
                rect.SetParent(parent, false);
                rect.SetSiblingIndex(index);
            });
            // Keep it drawn where its old parent was drawn among the root's children.
            var top = parent;
            while (top.parent != root && top.parent != null) top = top.parent;
            rect.SetParent(root, false);
            rect.SetSiblingIndex(top.GetSiblingIndex() + 1);
        }

        private RectTransform Find(string name)
        {
            foreach (var t in Children(name)) return t;
            return null;
        }

        /// <summary>Every RectTransform under the canvas with that name, inactive ones included.</summary>
        private IEnumerable<RectTransform> Children(string name)
        {
            foreach (var t in root.GetComponentsInChildren<RectTransform>(true))
            {
                if (t.name == name) yield return t;
            }
        }

        private static RectTransform FindIn(Transform parent, string name)
        {
            foreach (var t in parent.GetComponentsInChildren<RectTransform>(true))
            {
                if (t.name == name) return t;
            }

            return null;
        }

        private static bool IsActive(Transform t) => t != null && t.gameObject.activeSelf;

        private static bool HasActiveChild(Transform t)
        {
            if (t == null) return false;
            for (var i = 0; i < t.childCount; i++)
            {
                if (t.GetChild(i).gameObject.activeSelf) return true;
            }

            return false;
        }

        private static int ActiveChildren(Transform parent)
        {
            var count = 0;
            for (var i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (!child.gameObject.activeSelf) continue;
                var element = child.GetComponent<LayoutElement>();
                if (element != null && element.ignoreLayout) continue;
                count++;
            }

            return count;
        }
    }
}
