using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.TouchInput;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono.UI
{
    /// <summary>
    /// The level HUD (the EditorUI canvas of the MapEditor prefab) laid out for a touch screen of any shape, at the phone
    /// profile's scale (0.8 dp per canvas unit: a phone in landscape is about 1090 x 490 units, a foldable's inner
    /// display about 1040 x 940), the way strategy games arrange it:
    /// <list type="bullet">
    /// <item>top edge: the resources (wrapped into rows when they do not fit beside the time controls), the time controls
    /// at the right, the level state under the resources, the danger level under the time controls;</item>
    /// <item>bottom edge, left to right: the minimap with Codex / Research above it; the info slot; the build categories
    /// and the open category's items; the orders of the selection; the touch toolbar (<see cref="TouchToolbar"/>), a
    /// column in the bottom right corner the layout keeps free;</item>
    /// <item>the info slot is the one place for "what is this": the selected entity's card, or, while the player inspects
    /// something, its tooltip (a build menu item held or picked for building, an order held, a map entity long-pressed),
    /// which takes the card's place. An upgrade's tooltip covers the card's description. When the card does not fit
    /// beside the orders at a readable size (a narrow window), it moves up into a row of its own above the bottom
    /// row;</item>
    /// <item>windows and popups fitted inside the safe area; developer UI hidden.</item>
    /// </list>
    /// Every control is at least 60 units (48 dp) and everything stays inside the safe area. Update runs every frame and
    /// re-places what the game shows; a change of screen size, safe area or density applies the whole layout again
    /// (<see cref="PhoneUi"/>). Changes go through <see cref="RectRecorder"/>, so <see cref="Restore"/> puts the desktop
    /// layout back exactly.
    /// </summary>
    public class PhoneHudLayout
    {
        private const float Margin = 6f;

        /// <summary>The smallest control, in canvas units: 48 dp.</summary>
        private const float Touch = 60f;

        private const float TimeButtonWidth = 64f;
        private const float MinimapScale = 0.6f;
        private const float CategoryScale = 0.75f;

        /// <summary>The card shrinks to fit beside the orders down to this scale; below it, it gets a row of its own.</summary>
        private const float MinCardScale = 0.8f;

        /// <summary>The info slot's width while nothing is selected: the widest tooltip (a build menu item's).</summary>
        private const float TooltipSlotWidth = 212f;

        private const float OrderCell = 60f;
        private const float OrderSpacing = 5f;
        private const int OrderRows = 3;
        private const int MaxOrderColumns = 4;

        /// <summary>Resource bar scales to try, largest first: the largest that fits in two rows wins.</summary>
        private static readonly float[] ResourceScales = { 1.2f, 1f };

        /// <summary>A resource box's icon hangs this far out of its left edge.</summary>
        private const float ResourceIconOverhang = 32f;
        private const float ResourceGap = ResourceIconOverhang + 6f;
        private const float ResourcePadding = 4f;
        private const float ResourceRowGap = 4f;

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
        private readonly HashSet<Object> recordedOnce = new HashSet<Object>();

        private float left, right, bottom, top;
        private float width, height;

        // Top edge.
        private RectTransform resources;
        private RectTransform resourceRow;
        private readonly List<RectTransform> resourceBoxes = new List<RectTransform>();
        private int resourceActiveCount = -1;
        private float resourcesAvailable;
        private Vector2 timeControlsSize;
        private float topBarHeight;
        private float statusBottom;
        private float stateBottom;
        private RectTransform stateBar;
        private RectTransform stateIcons;
        private HorizontalLayoutGroup stateIconRow;
        private float stateIconsX;
        private int stateIconCount = -1;

        // Bottom edge.
        private RectTransform minimap;
        private Vector2 minimapSize;
        private RectTransform codexButton;
        private RectTransform researchButton;
        private RectTransform rightPanel;
        private RectTransform orders;
        private RectTransform orderTooltips;
        private readonly List<RectTransform> orderSlots = new List<RectTransform>();
        private int orderChildCount = -1;
        private RectTransform categories;
        private HorizontalLayoutGroup categoryRow;
        private readonly List<GridLayoutGroup> itemPanels = new List<GridLayoutGroup>();
        private int rootChildCount = -1;
        private RectTransform notifications;

        // The info slot.
        private RectTransform entityInfo;
        private EntityInfoParts entityInfoParts;
        private float entityInfoWidth;
        private float entityInfoHeight;
        private RectTransform buildTooltip;
        private RectTransform orderTooltip;
        private RectTransform hoverPanel;
        private BuildMenuItem pinnedBuildItem;
        private RectTransform buildTooltipText;
        private float buildTooltipBarHeight;
        private readonly Dictionary<RectTransform, TMP_Text> orderDescriptions = new Dictionary<RectTransform, TMP_Text>();

        // Messages under the top bar.
        private RectTransform buildingModeIndicator;
        private RectTransform buildWizard;
        private float messagesBottom;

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
            LayoutInfoSlot();
            LayoutWindows();
            Update();
        }

        public void Restore()
        {
            hidden.Clear();
            var editor = Editor;
            if (pinnedBuildItem != null && editor != null && buildTooltip != null) editor.OnBuildItemHoverExit(null, null);
            pinnedBuildItem = null;
        }

        /// <summary>
        /// Follows what the game shows: panel sizes from the items and orders they hold, the info slot's content, hidden
        /// objects stay hidden. Runs every frame, so it allocates nothing: it walks children by index and keeps what it
        /// looked up by name.
        /// </summary>
        public void Update()
        {
            foreach (var go in hidden)
            {
                if (go != null && go.activeSelf) go.SetActive(false);
            }

            FlowResources();
            SizeStateIcons();
            SizeCategories();
            LayoutBottomBar();
        }

        private static MapEditor Editor => Gamesystem.Instance != null ? Gamesystem.Instance.MapEditor : null;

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

        // Top edge.

        private void LayoutTop()
        {
            var timeControls = Find("TopRightPanel");
            if (timeControls != null)
            {
                var count = 0;
                foreach (var name in new[] { "Pause", "Play", "Fast", "FastMore" })
                {
                    var button = FindIn(timeControls, name);
                    if (button == null) continue;
                    count++;
                    Resize(button, new Vector2(TimeButtonWidth, Touch));
                    var element = button.GetComponent<LayoutElement>();
                    if (element != null)
                    {
                        var (w, h, mw, mh) = (element.preferredWidth, element.preferredHeight, element.minWidth, element.minHeight);
                        recorder.OnRestore(() => (element.preferredWidth, element.preferredHeight, element.minWidth, element.minHeight) = (w, h, mw, mh));
                        element.preferredWidth = element.minWidth = TimeButtonWidth;
                        element.preferredHeight = element.minHeight = Touch;
                    }

                    var icon = FindIn(button, "Image");
                    if (icon != null) Resize(icon, new Vector2(32, 32));
                }

                timeControlsSize = new Vector2(count * TimeButtonWidth, Touch);
                var timecontrol = FindIn(timeControls, "Timecontrol");
                if (timecontrol != null) Resize(timecontrol, timeControlsSize);
                Place(timeControls, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-right - Margin, -top - 2), 1f, timeControlsSize);
                LayoutRebuilder.ForceRebuildLayoutImmediate(timeControls);
            }

            LayoutResources();
            LayoutLevelState();

            // The danger level: a label with a transparent button over it; the button grows to a finger's height.
            var status = Find("StatusBox");
            if (status != null)
            {
                var button = FindIn(status, "Button");
                var buttonHeight = 0f;
                if (button != null)
                {
                    Resize(button, new Vector2(button.sizeDelta.x, Touch / Mathf.Max(0.01f, button.localScale.y)));
                    buttonHeight = Touch;
                }

                var overhang = Mathf.Max(0, (buttonHeight - status.rect.height) / 2);
                Place(status, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-right - Margin, -top - Touch - 4 - overhang), 1f);
                statusBottom = top + Touch + 4 + 2 * overhang + status.rect.height;
            }
            else
            {
                statusBottom = top + Touch + 8;
            }

            // Notifications at the top left under the level state, clear of the bottom bar.
            notifications = Find("NotificationsPanel");
            if (notifications != null)
            {
                Place(notifications, new Vector2(0, 1), new Vector2(0, 1), new Vector2(left + Margin, -stateBottom - Margin), 0.7f, new Vector2(300, 360));
            }
        }

        /// <summary>
        /// The resources bar: its boxes in rows, as large as they fit beside the time controls in two rows (they are
        /// about 9 sp at the size that fits in one).
        /// </summary>
        private void LayoutResources()
        {
            resources = Find("TopMiddlePanel");
            if (resources == null) return;
            resourceRow = FindIn(resources, "TopResourcesPanel");
            if (resourceRow == null) return;

            Disable(resourceRow.GetComponent<HorizontalLayoutGroup>());
            resourceBoxes.Clear();
            for (var i = 0; i < resourceRow.childCount; i++)
            {
                var child = (RectTransform) resourceRow.GetChild(i);
                if (child.name.StartsWith("Spacer")) Hide(child.gameObject);
                else resourceBoxes.Add(child);
            }

            recorder.Record(resourceRow);
            resourceRow.anchorMin = Vector2.zero;
            resourceRow.anchorMax = Vector2.one;
            resourceRow.offsetMin = resourceRow.offsetMax = Vector2.zero;
            resourceRow.localScale = Vector3.one;

            resourcesAvailable = SafeWidth - 3 * Margin - timeControlsSize.x;
            resourceActiveCount = -1;
            FlowResources();
        }

        /// <summary>Lays the resource boxes out again when the game shows or hides one.</summary>
        private void FlowResources()
        {
            if (resources == null || resourceRow == null) return;
            var active = 0;
            foreach (var box in resourceBoxes)
            {
                if (box != null && box.gameObject.activeSelf) active++;
            }

            if (active == resourceActiveCount) return;
            resourceActiveCount = active;

            var scale = 1f;
            var size = Vector2.zero;
            foreach (var candidate in ResourceScales)
            {
                scale = candidate;
                size = FlowBoxes(resourcesAvailable / scale, false, out var rows);
                if (rows <= 2) break;
            }

            FlowBoxes(resourcesAvailable / scale, true, out _);
            Place(resources, new Vector2(0, 1), new Vector2(0, 1), new Vector2(left + Margin, -top - 2), scale, size);
            topBarHeight = Mathf.Max(size.y * scale, Touch) + 2;
        }

        private Vector2 FlowBoxes(float available, bool apply, out int rows)
        {
            var x = 0f;
            var y = 0f;
            var rowHeight = 0f;
            var widest = 0f;
            rows = 0;
            foreach (var box in resourceBoxes)
            {
                if (box == null || !box.gameObject.activeSelf) continue;
                var size = box.rect.size;
                if (rows == 0) rows = 1;
                if (x > 0 && x + size.x > available - 2 * ResourcePadding - ResourceIconOverhang)
                {
                    x = 0;
                    y += rowHeight + ResourceRowGap;
                    rowHeight = 0;
                    rows++;
                }

                if (apply)
                {
                    recorder.Record(box);
                    box.anchorMin = box.anchorMax = box.pivot = new Vector2(0, 1);
                    box.anchoredPosition = new Vector2(ResourcePadding + ResourceIconOverhang + x, -ResourcePadding - y);
                }

                x += size.x + ResourceGap;
                widest = Mathf.Max(widest, x - ResourceGap);
                rowHeight = Mathf.Max(rowHeight, size.y);
            }

            return new Vector2(widest + 2 * ResourcePadding + ResourceIconOverhang, y + rowHeight + 2 * ResourcePadding);
        }

        /// <summary>
        /// The level state (day, night, time to the next attack) sits in a "Background" child of one of the two
        /// TopLeftPanels, placed far from its parent: put it under the resources bar, a finger high, with its icons
        /// (tap one: the attack path of that monster) a finger wide after the text.
        /// </summary>
        private void LayoutLevelState()
        {
            foreach (var panel in Children("TopLeftPanel"))
            {
                var background = FindIn(panel, "Background");
                if (background == null) continue;
                stateBar = background;
                Place(panel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(left + Margin, -top - topBarHeight - 4), 1f, Vector2.zero);
                Place(background, new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, 1f, new Vector2(background.rect.width, Touch));

                // The texts start after the level state's own icon; the desktop leaves a gap there for its icons.
                var icon = FindIn(background, "StateIcon");
                var textStart = icon != null && icon.parent == background ? icon.anchoredPosition.x + icon.rect.width * (1 - icon.pivot.x) + Margin : Margin;
                var textMin = float.MaxValue;
                for (var i = 0; i < background.childCount; i++)
                {
                    var child = (RectTransform) background.GetChild(i);
                    if (child.name == "StateName" || child.name == "StateTime") textMin = Mathf.Min(textMin, child.anchoredPosition.x - child.rect.width * child.pivot.x);
                }

                var shift = textMin == float.MaxValue ? 0 : Mathf.Max(0, textMin - textStart);
                var textEnd = 0f;
                for (var i = 0; i < background.childCount; i++)
                {
                    var child = (RectTransform) background.GetChild(i);
                    if (child.name != "StateName" && child.name != "StateTime") continue;
                    recorder.Record(child);
                    child.anchoredPosition = new Vector2(child.anchoredPosition.x - shift, -Touch / 2);
                    textEnd = Mathf.Max(textEnd, child.anchoredPosition.x + child.rect.width * (1 - child.pivot.x));
                }

                stateIcons = FindIn(background, "StateIcons");
                if (stateIcons != null)
                {
                    stateIconsX = textEnd + Margin;
                    Place(stateIcons, new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(stateIconsX, -Touch / 2), 1f, new Vector2(stateIcons.rect.width, Touch));
                    stateIconRow = stateIcons.GetComponent<HorizontalLayoutGroup>();
                    if (stateIconRow != null)
                    {
                        var row = stateIconRow;
                        var (controlWidth, controlHeight, alignment) = (row.childControlWidth, row.childControlHeight, row.childAlignment);
                        recorder.OnRestore(() => (row.childControlWidth, row.childControlHeight, row.childAlignment) = (controlWidth, controlHeight, alignment));
                        row.childControlWidth = row.childControlHeight = false;
                        row.childAlignment = TextAnchor.MiddleLeft;
                    }
                }

                stateIconCount = -1;
                SizeStateIcons();
                stateBottom = top + topBarHeight + 4 + Touch;
            }
        }

        /// <summary>The level state's icons change with the level state; each is a finger's size.</summary>
        private void SizeStateIcons()
        {
            if (stateIcons == null || stateBar == null) return;
            var count = 0;
            for (var i = 0; i < stateIcons.childCount; i++)
            {
                if (stateIcons.GetChild(i).gameObject.activeSelf) count++;
            }

            if (count == stateIconCount) return;
            stateIconCount = count;
            var spacing = stateIconRow != null ? stateIconRow.spacing : 0;
            for (var i = 0; i < stateIcons.childCount; i++)
            {
                var icon = (RectTransform) stateIcons.GetChild(i);
                recorder.Record(icon);
                icon.sizeDelta = new Vector2(Touch, Touch);
            }

            var iconsWidth = count * Touch + Mathf.Max(0, count - 1) * spacing;
            stateIcons.sizeDelta = new Vector2(iconsWidth, Touch);
            stateBar.sizeDelta = new Vector2(stateIconsX + iconsWidth + Margin, Touch);
            LayoutRebuilder.ForceRebuildLayoutImmediate(stateIcons);
        }

        // Bottom edge.

        private void LayoutBottom()
        {
            // The bottom panel's horizontal layout would put its children back; the phone places them itself.
            var bottomPanel = Find("BottomPanel");
            if (bottomPanel != null) Disable(bottomPanel.GetComponent<HorizontalLayoutGroup>());

            // The minimap without the empty frame around it on the desktop.
            minimap = Find("BottomLeft");
            minimapSize = Vector2.zero;
            if (minimap != null)
            {
                Reparent(minimap);
                var container = FindIn(minimap, "MinimapContainer");
                var size = container != null ? container.rect.size : minimap.rect.size;
                if (container != null)
                {
                    recorder.Record(container);
                    container.anchorMin = Vector2.zero;
                    container.anchorMax = Vector2.one;
                    container.offsetMin = container.offsetMax = Vector2.zero;
                }

                Place(minimap, Vector2.zero, Vector2.zero, new Vector2(left + Margin, bottom + Margin), MinimapScale, size);
                minimapSize = size * MinimapScale;
            }

            codexButton = Find("CodexButton");
            researchButton = Find("ResearchButton");

            // Small messages above the minimap column.
            foreach (var panel in Children("NotificationsBottomPanel"))
            {
                Place(panel, Vector2.zero, Vector2.zero, new Vector2(left + Margin, bottom + Margin + minimapSize.y + Touch + 2 * Margin), 0.7f);
            }

            // The desktop's translucent backdrop behind the categories and items; on the phone the map shows instead.
            foreach (var backdrop in Children("BottomPanelBackground")) Hide(backdrop.gameObject);
            // The strip along the bottom edge would cover the bottom bar's lower part on a short screen.
            foreach (var strip in Children("BottomBackground")) Hide(strip.gameObject);

            categories = Find("MiddleBuildCategories");
            if (categories != null)
            {
                Reparent(categories);
                Place(categories, Vector2.zero, Vector2.zero, new Vector2(left, bottom), CategoryScale);
                categoryRow = categories.GetComponent<HorizontalLayoutGroup>();
                if (categoryRow != null)
                {
                    var row = categoryRow;
                    var (padding, alignment) = (row.padding, row.childAlignment);
                    recorder.OnRestore(() => (row.padding, row.childAlignment) = (padding, alignment));
                    row.padding = new RectOffset(0, 0, 0, 0);
                    row.childAlignment = TextAnchor.LowerLeft;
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
                    orderTooltips = FindIn(orders, "TopView");
                }
            }
        }

        /// <summary>
        /// Places the bottom bar for what the game shows now. Left to right from the bottom left corner of the safe area:
        /// the minimap column, the info slot, the build categories and items, the orders, and the touch toolbar's column.
        /// </summary>
        private void LayoutBottomBar()
        {
            var l = left + Margin;
            var b = bottom + Margin;
            var toolbarLeft = width - right - Margin - TouchToolbar.ButtonWidth - Margin;
            var topLimit = height - Mathf.Max(stateBottom, top + topBarHeight) - Margin;
            // The build mode hint and the room wizard sit under the top bar; the info slot stays below them.
            if (IsShown(buildingModeIndicator) || IsShown(buildWizard)) topLimit = Mathf.Min(topLimit, height - messagesBottom - Margin);

            var leftColumnTop = LayoutMinimapButtons(l, b);
            var slotX = l + minimapSize.x + Margin;

            var ordersSize = SizeOrders();
            if (rightPanel != null)
            {
                var position = new Vector2(-(width - toolbarLeft - Margin), b);
                if (rightPanel.anchoredPosition != position) rightPanel.anchoredPosition = position;
            }

            var contentRight = ordersSize.x > 0 ? toolbarLeft - ordersSize.x : toolbarLeft;

            // The info slot: the card, or the tooltip of what the player inspects in its place.
            var slot = new Vector2(slotX, b);
            var slotRight = slotX + TooltipSlotWidth;
            var middleX = slotRight + Margin;
            var tooltip = ShownTooltip(out var hover);
            if (entityInfo != null && entityInfo.gameObject.activeInHierarchy)
            {
                var shape = MeasureCard();
                var scale = FitHeight(shape, Mathf.Min(1f, (contentRight - slotX) / shape.Width), topLimit - b);
                slotRight = contentRight;
                if (scale < MinCardScale)
                {
                    // Not readable beside the orders: a row of its own above the bottom row, if it fits there larger.
                    var above = new Vector2(l, Mathf.Max(leftColumnTop, b + ordersSize.y) + Margin);
                    var aboveScale = FitHeight(shape, Mathf.Min(1f, (toolbarLeft - l) / shape.Width), topLimit - above.y);
                    if (aboveScale > scale && shape.HeightAt(aboveScale) <= topLimit - above.y)
                    {
                        slot = above;
                        slotRight = toolbarLeft;
                        scale = aboveScale;
                    }
                }

                ApplyCard(shape, scale);
                // A tooltip takes the card's place while it shows.
                PlaceAt(entityInfo, slot, tooltip != null || hover ? 0f : scale);
                if (slot.x == slotX) middleX = slotX + shape.Width * scale + Margin;
                PlaceUpgradeTooltip();
            }

            if (tooltip != null)
            {
                FitTooltipHeight(tooltip);
                PlaceAt(tooltip, slot, FitScale(tooltip, slot, slotRight, topLimit));
            }

            if (hover) PlaceHoverPanel(slot, slotRight, topLimit);

            LayoutCategories(middleX, b);
            SizeItemPanels(middleX, b, contentRight - middleX);
        }

        /// <summary>Codex and Research above the minimap, sharing its width. Returns the top of the minimap column.</summary>
        private float LayoutMinimapButtons(float x, float y)
        {
            var codex = codexButton != null && codexButton.gameObject.activeSelf;
            var research = researchButton != null && researchButton.gameObject.activeSelf;
            var count = (codex ? 1 : 0) + (research ? 1 : 0);
            var top = y + minimapSize.y;
            if (count == 0) return top;

            var buttonWidth = Mathf.Max(Touch, (minimapSize.x - (count - 1) * Margin) / count);
            var by = top + Margin;
            if (codex) PlaceButton(codexButton, new Vector2(x, by), buttonWidth);
            if (research) PlaceButton(researchButton, new Vector2(x + (codex ? buttonWidth + Margin : 0), by), buttonWidth);
            return by + Touch;
        }

        private void PlaceButton(RectTransform button, Vector2 position, float buttonWidth)
        {
            var size = new Vector2(buttonWidth, Touch);
            if (button.anchoredPosition == position && button.sizeDelta == size && button.anchorMin == Vector2.zero) return;
            Place(button, Vector2.zero, Vector2.zero, position, 1f, size);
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
        }

        /// <summary>The categories in the middle of the bottom bar, their buttons' lower edge on the bar's.</summary>
        private void LayoutCategories(float x, float y)
        {
            if (categories == null || categoryRow == null) return;

            // The buttons hang below the row on the desktop; lift the row so their lower edge is on the bar's.
            var lowest = float.MaxValue;
            for (var i = 0; i < categories.childCount; i++)
            {
                var child = (RectTransform) categories.GetChild(i);
                if (!child.gameObject.activeSelf) continue;
                var min = categories.InverseTransformPoint(child.TransformPoint(child.rect.min)).y - categories.rect.yMin;
                lowest = Mathf.Min(lowest, min);
            }

            if (lowest == float.MaxValue) return;
            var position = new Vector2(x, y - lowest * CategoryScale);
            if ((categories.anchoredPosition - position).sqrMagnitude > 0.0001f) categories.anchoredPosition = position;
        }

        /// <summary>
        /// The orders sit in fixed slots of a 4 x 3 grid on the desktop, gaps included; the phone packs the orders the
        /// selection has into as few columns of three as they need (the narrowest panel), from the bottom right, and
        /// sizes the panel to them. Returns the panel's size.
        /// </summary>
        private Vector2 SizeOrders()
        {
            if (rightPanel == null || orders == null) return Vector2.zero;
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
                if (slot != null && slot.gameObject.activeSelf) count++;
            }

            var columns = Mathf.Clamp(Mathf.CeilToInt(count / (float) OrderRows), 1, MaxOrderColumns);
            var rows = Mathf.Min(count, Mathf.CeilToInt(count / (float) columns));
            var index = 0;
            foreach (var slot in orderSlots)
            {
                if (slot == null || !slot.gameObject.activeSelf) continue;
                recorder.Record(slot);
                slot.anchorMin = slot.anchorMax = slot.pivot = new Vector2(0, 1);
                slot.anchoredPosition = new Vector2(5 + index % columns * (OrderCell + OrderSpacing), -5 - index / columns * (OrderCell + OrderSpacing));
                index++;
            }

            var size = count == 0
                ? Vector2.zero
                : new Vector2(10 + columns * (OrderCell + OrderSpacing) - OrderSpacing, 10 + rows * (OrderCell + OrderSpacing) - OrderSpacing);
            if (rightPanel.sizeDelta != size) rightPanel.sizeDelta = size;
            return size;
        }

        /// <summary>The open category's items: in the middle of the bottom bar, as wide as the room up to the orders.</summary>
        private void SizeItemPanels(float x, float y, float available)
        {
            // The game hides the categories while one is open; the items then take their place.
            var categoriesShown = categories != null && categories.gameObject.activeInHierarchy;
            if (categoriesShown) y = categories.anchoredPosition.y + categories.rect.height * CategoryScale + 2;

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
                    itemScale = item.localScale.x * ((RectTransform) item).rect.width / Touch;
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

        // The info slot.

        private void LayoutInfoSlot()
        {
            foreach (var info in Children("EntityInfo"))
            {
                // Two objects share the name; the card is the one anchored to the bottom right.
                if (info.anchorMin != new Vector2(1, 0)) continue;
                entityInfo = info;
                entityInfoParts = EntityInfoParts.Of(info);
                recorder.Record(info);
                entityInfoWidth = info.sizeDelta.x;
                entityInfoHeight = info.sizeDelta.y;
            }

            var editor = Editor;
            buildTooltip = editor != null && editor.buildTooltip != null ? (RectTransform) editor.buildTooltip.transform : null;
            orderTooltip = editor != null && editor.orderTooltip != null ? (RectTransform) editor.orderTooltip.transform : null;
            buildTooltipText = buildTooltip != null ? FindIn(buildTooltip, "ContentText") : null;
            var buildTooltipBar = buildTooltip != null ? FindIn(buildTooltip, "Bar") : null;
            buildTooltipBarHeight = buildTooltipBar != null ? buildTooltipBar.rect.height : 0;
            orderDescriptions.Clear();
            var hoverManager = Gamesystem.Instance != null ? Gamesystem.Instance.HoverSelectorManager : null;
            hoverPanel = hoverManager != null && hoverManager.unitInfoPanelTemplate != null ? (RectTransform) hoverManager.unitInfoPanelTemplate.transform : null;
            if (hoverManager != null && hoverPanel != null) StyleHoverPanel(hoverManager);
            pinnedBuildItem = null;
        }

        /// <summary>
        /// The long-press info is bare text floating by the entity on the desktop; in the info slot it gets the card's
        /// background and frame, its title and text from the top left.
        /// </summary>
        private void StyleHoverPanel(HoverSelectorManager hoverManager)
        {
            hoverTitle = hoverManager.unitInfoPanelTitle;
            hoverText = hoverManager.unitInfoPanelText;
            hoverTextShown = null;

            Image background = null, frame = null;
            if (entityInfoParts.Description != null)
            {
                var content = FindIn(entityInfoParts.Description, "Content");
                if (content != null) background = content.GetComponent<Image>();
                var border = content != null ? FindIn(content, "BackgroundBorder") : null;
                if (border != null) frame = border.GetComponent<Image>();
            }

            foreach (var source in new[] { background, frame })
            {
                if (source == null) continue;
                var go = new GameObject(source == background ? "PhoneBackground" : "PhoneFrame", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(hoverPanel, false);
                go.transform.SetSiblingIndex(source == background ? 0 : 1);
                var rect = (RectTransform) go.transform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                var image = go.GetComponent<Image>();
                image.sprite = source.sprite;
                image.type = source.type;
                image.color = source.color;
                image.raycastTarget = false;
                recorder.OnRestore(() => Object.Destroy(go));
            }

            recorder.Record(hoverPanel);
            hoverPanel.sizeDelta = new Vector2(HoverPanelWidth, hoverPanel.sizeDelta.y);
            foreach (var text in new[] { hoverTitle, hoverText })
            {
                if (text == null) continue;
                var rect = text.rectTransform;
                recorder.Record(rect);
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = new Vector2(1, 1);
                rect.pivot = new Vector2(0.5f, 1);
                rect.sizeDelta = new Vector2(-2 * HoverPadding, rect.sizeDelta.y);
            }

            var element = hoverPanel.GetComponent<LayoutElement>();
            if (element != null)
            {
                var preferred = element.preferredHeight;
                recorder.OnRestore(() => element.preferredHeight = preferred);
            }
        }

        private const float HoverPanelWidth = 200f;
        private const float HoverPadding = 8f;
        private TMPro.TMP_Text hoverTitle;
        private TMPro.TMP_Text hoverText;
        private string hoverTextShown;

        /// <summary>The long-press info's height follows its text: the title on top, the stats under it.</summary>
        private void SizeHoverPanel()
        {
            if (hoverText == null || ReferenceEquals(hoverText.text, hoverTextShown)) return;
            hoverTextShown = hoverText.text;
            var titleHeight = hoverTitle != null ? hoverTitle.rectTransform.rect.height : 0;
            if (hoverTitle != null) hoverTitle.rectTransform.anchoredPosition = new Vector2(0, -HoverPadding);
            var textHeight = hoverText.GetPreferredValues(hoverText.text, HoverPanelWidth - 2 * HoverPadding, 0).y;
            hoverText.rectTransform.sizeDelta = new Vector2(-2 * HoverPadding, textHeight);
            hoverText.rectTransform.anchoredPosition = new Vector2(0, -HoverPadding - titleHeight - 4);
            var height = 2 * HoverPadding + titleHeight + 4 + textHeight;
            hoverPanel.sizeDelta = new Vector2(HoverPanelWidth, height);
            var element = hoverPanel.GetComponent<LayoutElement>();
            if (element != null) element.preferredHeight = height;
        }

        /// <summary>
        /// The tooltip the info slot shows now, if any: a build menu item's (held, or picked for building: it stays
        /// while the player places it), an order's (held). <paramref name="hover"/>: the long-press info of a map entity.
        /// </summary>
        private RectTransform ShownTooltip(out bool hover)
        {
            hover = hoverPanel != null && hoverPanel.gameObject.activeSelf;
            PinPickedBuildItem();
            if (buildTooltip != null && buildTooltip.gameObject.activeSelf) return buildTooltip;
            if (orderTooltip != null && orderTooltip.gameObject.activeSelf) return orderTooltip;
            if (orderTooltips == null) return null;
            for (var i = 0; i < orderTooltips.childCount; i++)
            {
                var child = (RectTransform) orderTooltips.GetChild(i);
                if (child.gameObject.activeSelf) return child;
            }

            return null;
        }

        /// <summary>The item picked in the build menu keeps its tooltip in the info slot while the player places it.</summary>
        private void PinPickedBuildItem()
        {
            var editor = Editor;
            if (editor == null || buildTooltip == null) return;
            var picked = editor.activeBuildingItem;
            if (picked != pinnedBuildItem)
            {
                if (picked == null) editor.OnBuildItemHoverExit(null, null);
                pinnedBuildItem = picked;
                if (picked != null) editor.OnBuildItemHoverEnter(buildTooltip.gameObject, picked);
            }
            else if (picked != null && !buildTooltip.gameObject.activeSelf)
            {
                // Lifting the finger off the item (or another one) hid it.
                editor.OnBuildItemHoverEnter(buildTooltip.gameObject, picked);
            }
        }

        /// <summary>
        /// A tooltip is as high as its text needs (the desktop's are fixed and mostly empty), so it stays low on the
        /// bottom edge: a build item's lists its texts in a layout group under its title bar, an order's has one
        /// description under its title.
        /// </summary>
        private void FitTooltipHeight(RectTransform tooltip)
        {
            float tooltipHeight;
            if (tooltip == buildTooltip)
            {
                if (buildTooltipText == null) return;
                tooltipHeight = buildTooltipBarHeight + LayoutUtility.GetPreferredHeight(buildTooltipText) + TextGap;
            }
            else
            {
                if (!orderDescriptions.TryGetValue(tooltip, out var description))
                {
                    var rect = FindIn(tooltip, "Description");
                    description = rect != null ? rect.GetComponent<TMP_Text>() : null;
                    orderDescriptions[tooltip] = description;
                }

                if (description == null) return;
                var descriptionRect = description.rectTransform;
                // An order without a description (Sell) is its title alone.
                var textHeight = HasText(description) ? TextHeight(description) : 0;
                tooltipHeight = textHeight > 0 ? OrderTitleHeight + textHeight + TextGap : OrderTitleHeight;
                // The description is anchored to the tooltip's centre: put its top under the title.
                var position = new Vector2(descriptionRect.anchoredPosition.x,
                    tooltipHeight * (descriptionRect.anchorMin.y - 0.5f) + tooltipHeight / 2 - OrderTitleHeight - textHeight * (1 - descriptionRect.pivot.y));
                var size = new Vector2(descriptionRect.sizeDelta.x, textHeight);
                if (descriptionRect.anchoredPosition != position || descriptionRect.sizeDelta != size)
                {
                    recorder.Record(descriptionRect);
                    descriptionRect.sizeDelta = size;
                    descriptionRect.anchoredPosition = position;
                }
            }

            if (Mathf.Approximately(tooltip.sizeDelta.y, tooltipHeight)) return;
            recorder.Record(tooltip);
            tooltip.sizeDelta = new Vector2(tooltip.sizeDelta.x, tooltipHeight);
        }

        /// <summary>An order tooltip's title bar and the gap under it.</summary>
        private const float OrderTitleHeight = 36f;

        private static bool IsShown(RectTransform rect) => rect != null && rect.gameObject.activeInHierarchy;

        /// <summary>Scale at which a tooltip fits the info slot: its full size where there is room.</summary>
        private static float FitScale(RectTransform tooltip, Vector2 slot, float slotRight, float topLimit)
        {
            var size = tooltip.rect.size;
            if (size.x <= 0 || size.y <= 0) return 1f;
            return Mathf.Clamp(Mathf.Min((slotRight - slot.x) / size.x, (topLimit - slot.y) / size.y), 0.01f, 1f);
        }

        /// <summary>The long-press info lives on another canvas of the same scale: the same slot, in its coordinates.</summary>
        private void PlaceHoverPanel(Vector2 slot, float slotRight, float topLimit)
        {
            recorder.Record(hoverPanel);
            SizeHoverPanel();
            var scale = FitScale(hoverPanel, slot, slotRight, topLimit);
            hoverPanel.pivot = Vector2.zero;
            hoverPanel.localScale = new Vector3(scale, scale, 1);
            hoverPanel.position = RootPoint(slot);
        }

        /// <summary>Puts a panel's lower left corner on a point of the canvas (in units from its lower left corner).</summary>
        private void PlaceAt(RectTransform rect, Vector2 point, float scale)
        {
            recorder.Record(rect);
            if (rect.parent == root)
            {
                var position = point;
                if (rect.anchorMin != Vector2.zero || rect.anchorMax != Vector2.zero) rect.anchorMin = rect.anchorMax = Vector2.zero;
                if (rect.pivot != Vector2.zero) rect.pivot = Vector2.zero;
                if (rect.anchoredPosition != position) rect.anchoredPosition = position;
            }
            else
            {
                if (rect.pivot != Vector2.zero) rect.pivot = Vector2.zero;
                rect.position = RootPoint(point);
            }

            var localScale = new Vector3(scale, scale, 1);
            if (rect.localScale != localScale) rect.localScale = localScale;
        }

        private Vector3 RootPoint(Vector2 point) => root.TransformPoint(root.rect.min + point);

        /// <summary>The card's parts the layout changes, looked up by name once.</summary>
        private struct EntityInfoParts
        {
            public RectTransform Upgrades, Dropdowns, BuildingInfo, Description, Actions, ActionList, BuildingQueue;
            public RectTransform[] UpgradeRows, UpgradeTooltips, DropdownRows, DropdownControls;

            /// <summary>The description's title bar height and its two texts, stacked from the top of its content.</summary>
            public float DescriptionBarHeight, DescriptionTextTop;
            public TMP_Text Brief, Additional;

            public static EntityInfoParts Of(RectTransform card)
            {
                var parts = new EntityInfoParts
                {
                    Upgrades = FindIn(card, "UpgradesContainer"),
                    Dropdowns = FindIn(card, "Dropdowns"),
                    BuildingInfo = FindIn(card, "BuildingInfo"),
                    Description = FindIn(card, "EntityDescription"),
                    Actions = FindIn(card, "EntityActions"),
                };
                parts.ActionList = parts.Actions != null ? FindIn(parts.Actions, "ItemActionsPanel") : null;
                if (parts.Description != null)
                {
                    var bar = FindIn(parts.Description, "Bar");
                    parts.DescriptionBarHeight = bar != null ? bar.rect.height : 0;
                    var brief = FindIn(parts.Description, "ItemBriefDescription");
                    var additional = FindIn(parts.Description, "ItemAdditionalDescription");
                    parts.Brief = brief != null ? brief.GetComponent<TMP_Text>() : null;
                    parts.Additional = additional != null ? additional.GetComponent<TMP_Text>() : null;
                    parts.DescriptionTextTop = brief != null ? -brief.offsetMax.y : 0;
                }

                parts.BuildingQueue = parts.BuildingInfo != null ? FindIn(parts.BuildingInfo, "BuildingQueue") : null;

                var rows = new List<RectTransform>();
                var tooltips = new List<RectTransform>();
                if (parts.Upgrades != null)
                {
                    for (var i = 0; i < parts.Upgrades.childCount; i++)
                    {
                        var row = (RectTransform) parts.Upgrades.GetChild(i);
                        if (!row.name.StartsWith("Action_Branch")) continue;
                        rows.Add(row);
                        tooltips.Add(FindIn(row, "Tooltip"));
                    }
                }

                parts.UpgradeRows = rows.ToArray();
                parts.UpgradeTooltips = tooltips.ToArray();

                var dropdownRows = new List<RectTransform>();
                var controls = new List<RectTransform>();
                if (parts.Dropdowns != null)
                {
                    for (var i = 0; i < parts.Dropdowns.childCount; i++)
                    {
                        var row = (RectTransform) parts.Dropdowns.GetChild(i);
                        dropdownRows.Add(row);
                        controls.Add(FindIn(row, "Dropdown"));
                    }
                }

                parts.DropdownRows = dropdownRows.ToArray();
                parts.DropdownControls = controls.ToArray();
                return parts;
            }

            /// <summary>A part found earlier has been destroyed since (the game rebuilt the card).</summary>
            public bool AnyDestroyed => Destroyed(Upgrades) || Destroyed(Dropdowns) || Destroyed(BuildingInfo) || Destroyed(Description) || Destroyed(Actions);

            private static bool Destroyed(Object part) => !ReferenceEquals(part, null) && part == null;
        }

        /// <summary>What the card holds now, and the size it needs at a scale.</summary>
        private struct CardShape
        {
            public float BuildingHeight, DescriptionHeight, DescriptionWidth, MiddleWidth, ActionCellWidth, ActionSpacing, ActionPadding, ActionPaddingVertical;
            public int Actions, ActionColumns, ActionRows, UpgradeRows;
            public float UpgradeRowHeight;
            public bool Dropdowns;

            public float ActionsWidth => ActionColumns * ActionCellWidth + Mathf.Max(0, ActionColumns - 1) * ActionSpacing + ActionPadding;

            /// <summary>Width of the actions column: its list and the frame around it.</summary>
            public float ActionsColumnWidth => ActionsWidth + 2 * Margin;

            public float Width => DescriptionWidth + CardGap + (MiddleWidth > 0 ? MiddleWidth + CardGap : 0) + ActionsColumnWidth;

            public static float Control(float scale) => Touch / Mathf.Max(0.01f, scale);

            public float ActionCell(float scale) => Mathf.Max(27f, Control(scale));

            public float ActionListHeight(float scale) => ActionPaddingVertical + ActionRows * ActionCell(scale) + Mathf.Max(0, ActionRows - 1) * ActionSpacing;

            /// <summary>An upgrade's row: a finger high, with room around the desktop's content, which fills its 51 units.</summary>
            public float UpgradeHeight(float scale) => Mathf.Max(UpgradeRowHeight + 2 * RowInset, Control(scale));

            public float ActionsHeight(float scale) => Actions > 0 ? ActionListHeight(scale) + 2 * Margin : 0;

            /// <summary>
            /// The card's own height (sections), without the dropdowns above it, in card units: as high as its tallest
            /// content (the description's text, the actions, the upgrades, a building's queue), not the desktop's fixed 205.
            /// </summary>
            public float BodyHeight(float scale)
            {
                var height = Mathf.Max(MinCardHeight, DescriptionHeight, BuildingHeight, ActionsHeight(scale));
                if (UpgradeRows > 0) height = Mathf.Max(height, UpgradeRows * UpgradeHeight(scale) + (UpgradeRows + 1) * Margin);
                return height;
            }

            /// <summary>
            /// A framed section's height: its content's, docked to the card's bottom; the card's own when that is close,
            /// so sections of nearly the same height line up.
            /// </summary>
            public static float SectionHeight(float content, float body) => content >= body * AlignSections ? body : Mathf.Max(MinCardHeight, content);

            public float DropdownsHeight(float scale) => Dropdowns ? Control(scale) + 8 : 0;

            /// <summary>Height on the canvas at that scale, dropdowns included.</summary>
            public float HeightAt(float scale) => (BodyHeight(scale) + (Dropdowns ? DropdownsHeight(scale) + Margin : 0)) * scale;
        }

        private const float CardGap = 4f;

        /// <summary>The lowest a card's section gets: a title bar and two lines of text.</summary>
        private const float MinCardHeight = 80f;

        /// <summary>Sections at least this share of the card's height take its full height.</summary>
        private const float AlignSections = 0.8f;

        /// <summary>Space between the description's texts and under the last one.</summary>
        private const float TextGap = 8f;

        /// <summary>Most actions (Kill, Delete, Rotate, ...) in one column of the card; more go into further columns.</summary>
        private const int ActionRowsPerColumn = 3;

        private CardShape MeasureCard()
        {
            if (entityInfoParts.AnyDestroyed || entityInfoParts.UpgradeRows == null) entityInfoParts = EntityInfoParts.Of(entityInfo);
            var parts = entityInfoParts;
            var shape = new CardShape
            {
                BuildingHeight = IsActive(parts.BuildingInfo) ? entityInfoHeight : 0,
                DescriptionHeight = DescriptionHeight(parts),
                DescriptionWidth = parts.Description != null ? parts.Description.rect.width : 0,
                Dropdowns = HasActiveChild(parts.Dropdowns),
            };

            if (HasActiveChild(parts.Upgrades)) shape.MiddleWidth = Mathf.Max(shape.MiddleWidth, parts.Upgrades.rect.width);
            if (IsActive(parts.BuildingInfo)) shape.MiddleWidth = Mathf.Max(shape.MiddleWidth, parts.BuildingInfo.rect.width);
            // The dropdowns sit above the card; it is at least as wide as they are.
            if (shape.Dropdowns && parts.Dropdowns.rect.width > shape.DescriptionWidth + CardGap + shape.MiddleWidth) shape.MiddleWidth = parts.Dropdowns.rect.width - shape.DescriptionWidth - CardGap;

            var grid = parts.ActionList != null ? parts.ActionList.GetComponent<GridLayoutGroup>() : null;
            if (grid != null)
            {
                RecordGrid(grid);
                shape.Actions = ActiveChildren(parts.ActionList);
                shape.ActionColumns = Mathf.Max(1, Mathf.CeilToInt(shape.Actions / (float) ActionRowsPerColumn));
                shape.ActionRows = Mathf.CeilToInt(shape.Actions / (float) shape.ActionColumns);
                shape.ActionCellWidth = grid.cellSize.x;
                shape.ActionSpacing = grid.spacing.y;
                shape.ActionPadding = grid.padding.horizontal;
                shape.ActionPaddingVertical = grid.padding.vertical;
            }

            if (HasActiveChild(parts.Upgrades))
            {
                for (var i = 0; i < parts.UpgradeRows.Length; i++)
                {
                    var row = parts.UpgradeRows[i];
                    if (row == null || !row.gameObject.activeSelf) continue;
                    shape.UpgradeRows = Mathf.Max(shape.UpgradeRows, i % 3 + 1);
                    shape.UpgradeRowHeight = Mathf.Max(shape.UpgradeRowHeight, RecordedHeight(row));
                }
            }

            return shape;
        }

        /// <summary>Height the description needs for its title bar and texts.</summary>
        private static float DescriptionHeight(EntityInfoParts parts)
        {
            if (parts.Description == null || parts.Brief == null) return 0;
            var height = parts.DescriptionBarHeight + parts.DescriptionTextTop + TextHeight(parts.Brief);
            if (HasText(parts.Additional)) height += TextGap + TextHeight(parts.Additional);
            return height + TextGap;
        }

        private static bool HasText(TMP_Text text) => text != null && text.gameObject.activeSelf && !string.IsNullOrEmpty(text.text);

        private static float TextHeight(TMP_Text text) => Mathf.Max(18f, text.preferredHeight);

        /// <summary>Stacks the description's texts from the top, each as high as its text.</summary>
        private void StackDescription(EntityInfoParts parts)
        {
            if (parts.Brief == null) return;
            var y = parts.DescriptionTextTop;
            y = PlaceText(parts.Brief.rectTransform, y, TextHeight(parts.Brief));
            if (HasText(parts.Additional)) PlaceText(parts.Additional.rectTransform, y + TextGap, TextHeight(parts.Additional));
        }

        /// <summary>Puts a top-anchored text <paramref name="top"/> units under its parent's top, <paramref name="textHeight"/> high. Returns its bottom.</summary>
        private float PlaceText(RectTransform rect, float top, float textHeight)
        {
            var min = new Vector2(rect.offsetMin.x, -top - textHeight);
            var max = new Vector2(rect.offsetMax.x, -top);
            if (rect.offsetMin != min || rect.offsetMax != max)
            {
                recorder.Record(rect);
                rect.offsetMin = min;
                rect.offsetMax = max;
            }

            return top + textHeight;
        }

        /// <summary>The largest scale up to <paramref name="scale"/> at which the card fits under <paramref name="room"/> units.</summary>
        private static float FitHeight(CardShape shape, float scale, float room)
        {
            while (scale > MinCardFitScale && shape.HeightAt(scale) > room) scale -= 0.02f;
            return scale;
        }

        /// <summary>The card never shrinks below this to fit the height: its text would be unreadable.</summary>
        private const float MinCardFitScale = 0.6f;

        /// <summary>
        /// Lays the card out for the scale it is drawn at: each control a finger high on screen (the desktop's are 27 to 51
        /// units), the actions in columns of three, the sections left to right (description, upgrades or building
        /// queue, actions) as high as the tallest, the dropdowns above.
        /// </summary>
        private void ApplyCard(CardShape shape, float scale)
        {
            var parts = entityInfoParts;
            var body = shape.BodyHeight(scale);
            var cardSize = new Vector2(shape.Width, body);
            if (entityInfo.sizeDelta != cardSize) entityInfo.sizeDelta = cardSize;

            // Kill, Delete and the other actions: columns of rows from the top of the actions column.
            if (parts.ActionList != null && shape.Actions > 0)
            {
                var grid = parts.ActionList.GetComponent<GridLayoutGroup>();
                var cell = new Vector2(shape.ActionCellWidth, shape.ActionCell(scale));
                if (grid.cellSize != cell) grid.cellSize = cell;
                if (grid.constraint != GridLayoutGroup.Constraint.FixedColumnCount) grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                if (grid.constraintCount != shape.ActionColumns) grid.constraintCount = shape.ActionColumns;

                // The game makes the rows when the card shows; each row's button fills its cell's height.
                for (var i = 0; i < parts.ActionList.childCount; i++)
                {
                    var item = parts.ActionList.GetChild(i);
                    if (!item.gameObject.activeSelf) continue;
                    var button = item.GetComponentInChildren<Button>(true);
                    if (button == null) continue;
                    var rect = (RectTransform) button.transform;
                    PadLabel(button);
                    if (Mathf.Approximately(rect.sizeDelta.y, cell.y)) continue;
                    recorder.Record(rect);
                    rect.sizeDelta = new Vector2(rect.sizeDelta.x, cell.y);
                }

                var list = parts.ActionList;
                recorder.Record(list);
                var listSize = new Vector2(shape.ActionsWidth, shape.ActionListHeight(scale));
                if (list.sizeDelta != listSize) list.sizeDelta = listSize;
                var listPosition = new Vector2(Margin + listSize.x * list.pivot.x, -Margin - listSize.y * (1 - list.pivot.y));
                if (list.anchoredPosition != listPosition) list.anchoredPosition = listPosition;
            }

            // The upgrades: up to three rows in each of two columns, from the top.
            if (shape.UpgradeRows > 0)
            {
                var rowHeight = shape.UpgradeHeight(scale);
                for (var i = 0; i < parts.UpgradeRows.Length; i++)
                {
                    var row = parts.UpgradeRows[i];
                    if (row == null) continue;
                    recorder.Record(row);
                    var size = new Vector2(row.sizeDelta.x, rowHeight);
                    if (row.sizeDelta != size) row.sizeDelta = size;
                    var position = new Vector2(row.anchoredPosition.x, -Margin - rowHeight * (1 - row.pivot.y) - i % 3 * (rowHeight + Margin));
                    if (row.anchoredPosition != position) row.anchoredPosition = position;
                    InsetRow(row, parts.UpgradeTooltips[i], (rowHeight - RecordedHeight(row)) / 2);
                }
            }

            // A building's production queue.
            if (parts.BuildingQueue != null && IsActive(parts.BuildingInfo))
            {
                var grid = parts.BuildingQueue.GetComponent<GridLayoutGroup>();
                if (grid != null)
                {
                    RecordGrid(grid);
                    var side = Mathf.Max(RecordedCell(grid), CardShape.Control(scale));
                    var cell = new Vector2(side, side);
                    if (grid.cellSize != cell) grid.cellSize = cell;
                }
            }

            // The sections left to right on the card's bottom edge, each as high as its content.
            StackDescription(parts);
            var middleX = shape.DescriptionWidth + CardGap;
            PlaceSection(parts.Description, shape.DescriptionWidth, 0, CardShape.SectionHeight(shape.DescriptionHeight, body));
            PlaceSection(parts.Upgrades, parts.Upgrades != null ? parts.Upgrades.rect.width : 0, middleX, body);
            PlaceSection(parts.BuildingInfo, parts.BuildingInfo != null ? parts.BuildingInfo.rect.width : 0, middleX, body);
            PlaceSection(parts.Actions, shape.ActionsColumnWidth, shape.Width - shape.ActionsColumnWidth, CardShape.SectionHeight(shape.ActionsHeight(scale), body));

            // Role and policy: a finger high, above the card.
            if (shape.Dropdowns)
            {
                var control = CardShape.Control(scale);
                for (var i = 0; i < parts.DropdownRows.Length; i++)
                {
                    var row = parts.DropdownRows[i];
                    var dropdown = parts.DropdownControls[i];
                    if (row == null || dropdown == null) continue;
                    recorder.Record(row);
                    recorder.Record(dropdown);
                    var controlSize = new Vector2(dropdown.sizeDelta.x, Mathf.Max(RecordedHeight(dropdown), control));
                    if (dropdown.sizeDelta != controlSize) dropdown.sizeDelta = controlSize;
                    var rowSize = new Vector2(row.sizeDelta.x, controlSize.y + 4);
                    if (row.sizeDelta != rowSize) row.sizeDelta = rowSize;
                }

                var dropdowns = parts.Dropdowns;
                recorder.Record(dropdowns);
                var height = shape.DropdownsHeight(scale);
                var size = new Vector2(dropdowns.sizeDelta.x, height);
                if (dropdowns.sizeDelta != size) dropdowns.sizeDelta = size;
                var position = new Vector2(PivotX(dropdowns, 0, dropdowns.rect.width, shape.Width), body + Margin + height * dropdowns.pivot.y);
                if (dropdowns.anchoredPosition != position) dropdowns.anchoredPosition = position;
            }
        }

        /// <summary>
        /// Keeps an upgrade row's content (title, level, costs) clear of its frame: the content anchored to the top moves
        /// down, the one anchored to the bottom up, both in from the sides.
        /// </summary>
        private void InsetRow(RectTransform row, RectTransform tooltip, float vertical)
        {
            for (var i = 0; i < row.childCount; i++)
            {
                var child = (RectTransform) row.GetChild(i);
                if (child == tooltip || child.anchorMin == Vector2.zero && child.anchorMax == Vector2.one) continue;
                if (!originalPositions.TryGetValue(child, out var original))
                {
                    original = child.anchoredPosition;
                    originalPositions[child] = original;
                    recorder.Record(child);
                }

                var x = child.anchorMax.x <= 0.5f || child.anchorMin.x < child.anchorMax.x ? RowInset : child.anchorMin.x >= 0.5f ? -RowInset : 0;
                var y = child.anchorMin.y >= 0.5f ? -vertical : vertical;
                var position = original + new Vector2(x, y);
                if (child.anchoredPosition != position) child.anchoredPosition = position;
            }
        }

        /// <summary>Space between an upgrade row's frame and its content.</summary>
        private const float RowInset = 5f;

        private readonly Dictionary<RectTransform, Vector2> originalPositions = new Dictionary<RectTransform, Vector2>();

        /// <summary>An action's label (Change trigger, Rotate right) keeps clear of its button's frame, on one line, shrinking to fit.</summary>
        private void PadLabel(Button button)
        {
            if (!recordedOnce.Add(button)) return;
            var label = button.GetComponentInChildren<TMP_Text>(true);
            if (label == null) return;
            var (margin, autoSize, min, max, wrapping) = (label.margin, label.enableAutoSizing, label.fontSizeMin, label.fontSizeMax, label.textWrappingMode);
            recorder.OnRestore(() =>
            {
                if (label != null) (label.margin, label.enableAutoSizing, label.fontSizeMin, label.fontSizeMax, label.textWrappingMode) = (margin, autoSize, min, max, wrapping);
            });
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.margin = new Vector4(LabelPadding, 0, LabelPadding, 0);
            label.fontSizeMax = label.fontSize;
            label.fontSizeMin = Mathf.Min(label.fontSize, 10f);
            label.enableAutoSizing = true;
        }

        private const float LabelPadding = 6f;

        /// <summary>Puts a card section at <paramref name="x"/> from the card's left edge, on its bottom edge.</summary>
        private void PlaceSection(RectTransform section, float sectionWidth, float x, float sectionHeight)
        {
            if (section == null) return;
            recorder.Record(section);
            var size = new Vector2(section.anchorMin.x == section.anchorMax.x ? sectionWidth : section.sizeDelta.x, sectionHeight);
            if (section.sizeDelta != size) section.sizeDelta = size;
            var position = new Vector2(PivotX(section, x, sectionWidth, entityInfo.sizeDelta.x), sectionHeight * section.pivot.y);
            if (section.anchoredPosition != position) section.anchoredPosition = position;
        }

        /// <summary>anchoredPosition.x that puts a rect's left edge at <paramref name="x"/> from its parent's left edge.</summary>
        private static float PivotX(RectTransform rect, float x, float rectWidth, float parentWidth) =>
            x + rectWidth * rect.pivot.x - parentWidth * rect.anchorMin.x;

        /// <summary>An upgrade's tooltip (shown while its row is held) covers the card's description, in the info slot.</summary>
        private void PlaceUpgradeTooltip()
        {
            var parts = entityInfoParts;
            if (parts.UpgradeTooltips == null || parts.Description == null) return;
            foreach (var tooltip in parts.UpgradeTooltips)
            {
                if (tooltip == null || !tooltip.gameObject.activeSelf) continue;
                recorder.Record(tooltip);
                if (tooltip.pivot != Vector2.zero) tooltip.pivot = Vector2.zero;
                var size = new Vector2(parts.Description.rect.width, tooltip.sizeDelta.y);
                if (tooltip.sizeDelta != size) tooltip.sizeDelta = size;
                tooltip.position = parts.Description.TransformPoint(parts.Description.rect.min);
            }
        }

        /// <summary>A rect's height as the level built it (before the phone layout changed it).</summary>
        private float RecordedHeight(RectTransform rect)
        {
            if (!originalHeights.TryGetValue(rect, out var value))
            {
                value = rect.sizeDelta.y;
                originalHeights[rect] = value;
            }

            return value;
        }

        private readonly Dictionary<RectTransform, float> originalHeights = new Dictionary<RectTransform, float>();
        private readonly Dictionary<GridLayoutGroup, float> originalCells = new Dictionary<GridLayoutGroup, float>();

        /// <summary>A grid's cell height as the level built it.</summary>
        private float RecordedCell(GridLayoutGroup grid)
        {
            if (!originalCells.TryGetValue(grid, out var value))
            {
                value = grid.cellSize.y;
                originalCells[grid] = value;
            }

            return value;
        }

        private void RecordGrid(GridLayoutGroup grid)
        {
            if (!recordedOnce.Add(grid)) return;
            var (cell, constraint, count) = (grid.cellSize, grid.constraint, grid.constraintCount);
            recorder.OnRestore(() =>
            {
                if (grid != null) (grid.cellSize, grid.constraint, grid.constraintCount) = (cell, constraint, count);
            });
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

            messagesBottom = stateBottom + Margin;
            foreach (var name in new[] { "BuildWizard", "BuildingModeIndicator" })
            {
                foreach (var bar in Children(name))
                {
                    var room = SafeWidth - 2 * (TouchToolbar.ButtonWidth + 2 * Margin);
                    var scale = Mathf.Min(1f, room / bar.rect.width);
                    Place(bar, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2((left - right) / 2f, -stateBottom - Margin), scale);
                    messagesBottom = Mathf.Max(messagesBottom, stateBottom + Margin + bar.rect.height * scale);
                    if (name == "BuildWizard") buildWizard = bar;
                    else buildingModeIndicator = bar;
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
            var editor = Editor;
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
