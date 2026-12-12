using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono.TouchInput
{
    /// <summary>
    /// The buttons a touch player needs where the mouse and keyboard need none: Build / Cancel / Rotate / Erase in
    /// build mode, Fire / Cancel while aiming a skill, Done / Erase while painting trap triggers, and Deselect / Add /
    /// Target while something is selected. A column in the bottom right corner of the safe area, under the right thumb,
    /// the first button lowest; the phone HUD layout keeps that column free (<see cref="PhoneHudLayout"/>). Shown only
    /// while the player uses touch. Built in code on its own canvas, so no scene or HUD prefab carries it; its buttons
    /// take the frame, colours and font of the HUD's build category buttons.
    /// </summary>
    public class TouchToolbar : MonoBehaviour
    {
        /// <summary>Button width in canvas units (UiProfile scale: 0.8 dp per unit, so 58 dp).</summary>
        public const float ButtonWidth = 80f;

        /// <summary>Space between a label and its button's frame, on each side.</summary>
        private const float LabelPadding = 10f;

        /// <summary>Gap between the buttons and from the safe area's edges, in canvas units.</summary>
        public const float Margin = 6f;

        /// <summary>Button size in canvas units: 58 x 48 dp.</summary>
        private static readonly Vector2 ButtonSize = new Vector2(ButtonWidth, 60);

        /// <summary>The background of an active toggle (Erase, Add, Target while on): the HUD's highlight amber.</summary>
        private static readonly Color Active = new Color(0.72f, 0.45f, 0.12f, 1f);

        private Canvas canvas;
        private CanvasScaler scaler;
        private RectTransform column;
        private readonly Dictionary<string, Button> buttons = new Dictionary<string, Button>();
        private readonly Dictionary<string, TextMeshProUGUI> labels = new Dictionary<string, TextMeshProUGUI>();
        private readonly List<Character> selected = new List<Character>();
        private Sprite sprite;
        private Image.Type spriteType;
        private Color normal = new Color(0.094f, 0.094f, 0.094f, 1f);
        private Sprite borderSprite;
        private Image.Type borderType;
        private Color borderColor = new Color(1f, 1f, 1f, 0.475f);
        private TMP_FontAsset font;

        private TouchControls Controls => TouchControls.Instance;

        private void Start()
        {
            TakeHudStyle();

            var go = new GameObject("TouchToolbar", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            go.AddComponent<GraphicRaycaster>();

            column = new GameObject("Buttons", typeof(RectTransform)).GetComponent<RectTransform>();
            column.SetParent(go.transform, false);
            column.anchorMin = column.anchorMax = new Vector2(1, 0);
            column.pivot = new Vector2(1, 0);
            var layout = column.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = Margin;
            layout.reverseArrangement = true;
            layout.childAlignment = TextAnchor.LowerRight;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            var fitter = column.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            Add("Confirm", "Build", () => Controls.Confirm());
            Add("Cancel", "Cancel", () => Controls.Cancel());
            Add("Rotate", "Rotate", () => Controls.Rotate());
            Add("Erase", "Erase", () => Controls.EraseMode = !Controls.EraseMode);
            Add("Deselect", "Deselect", () => Controls.Deselect());
            Add("Add", "Add", () => GamePointer.TouchModifier = !GamePointer.TouchModifier);
            Add("Target", "Target", () => Controls.CommandArmed = !Controls.CommandArmed);

            Refresh();
        }

        /// <summary>Use a build category button's frame, colours and font, so the toolbar looks like the rest of the HUD.</summary>
        private void TakeHudStyle()
        {
            var editor = Gamesystem.Instance != null ? Gamesystem.Instance.MapEditor : null;
            if (editor != null)
            {
                foreach (var button in editor.GetComponentsInChildren<Button>(true))
                {
                    if (!button.name.StartsWith("BuildMenu_") || !(button.targetGraphic is Image image) || image.sprite == null) continue;
                    sprite = image.sprite;
                    spriteType = image.type;
                    normal = image.color;
                    var border = button.transform.Find("Border");
                    if (border != null && border.TryGetComponent<Image>(out var frame) && frame.sprite != null)
                    {
                        borderSprite = frame.sprite;
                        borderType = frame.type;
                        borderColor = frame.color;
                    }

                    var text = button.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (text != null) font = text.font;
                    break;
                }
            }

            if (font == null) font = TMP_Settings.defaultFontAsset;
        }

        private void Add(string name, string label, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(column, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.type = sprite != null ? spriteType : Image.Type.Simple;
            image.color = normal;
            var element = go.GetComponent<LayoutElement>();
            element.preferredWidth = element.minWidth = ButtonSize.x;
            element.preferredHeight = element.minHeight = ButtonSize.y;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);

            if (borderSprite != null)
            {
                var border = new GameObject("Border", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                border.transform.SetParent(go.transform, false);
                border.rectTransform.anchorMin = Vector2.zero;
                border.rectTransform.anchorMax = Vector2.one;
                border.rectTransform.offsetMin = border.rectTransform.offsetMax = Vector2.zero;
                border.sprite = borderSprite;
                border.type = borderType;
                border.color = borderColor;
                border.raycastTarget = false;
            }

            var text = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            text.transform.SetParent(go.transform, false);
            var rect = text.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            // The frame's corners are cut: the label keeps clear of them.
            rect.offsetMin = new Vector2(LabelPadding, 4);
            rect.offsetMax = new Vector2(-LabelPadding, -4);
            text.font = font;
            text.text = label;
            text.fontSize = 17;
            text.enableAutoSizing = true;
            text.fontSizeMin = 12;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.fontSizeMax = 17;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Color.white;
            text.raycastTarget = false;

            buttons[name] = button;
            labels[name] = text;
        }

        private void LateUpdate() => Refresh();

        private void Refresh()
        {
            if (canvas == null || Controls == null) return;

            var touch = GamePointer.Source == PointerSource.Touch && Gamesystem.Instance != null;
            canvas.enabled = touch;
            if (!touch) return;

            var scale = UiProfile.Scale;
            scaler.scaleFactor = scale;
            var safe = UiProfile.SafeArea;
            column.anchoredPosition = new Vector2(-(Screen.width - safe.xMax) / scale - Margin, safe.yMin / scale + Margin);

            var editor = Gamesystem.Instance.MapEditor;
            var selector = Gamesystem.Instance.GameobjectSelector;
            var mode = Controls.CurrentMode;
            var building = mode == TouchControls.Mode.BuildGhost || mode == TouchControls.Mode.BuildDrag;
            selector.CollectSelectedCharacters(selected);
            var anySelected = selected.Count > 0 || selector.GetSingleSelectedEntity() != null;

            Show("Confirm", building && (mode == TouchControls.Mode.BuildGhost || Controls.BuildDragPending)
                            || mode == TouchControls.Mode.Aim || mode == TouchControls.Mode.TrapTrigger,
                mode == TouchControls.Mode.Aim ? "Fire" : mode == TouchControls.Mode.TrapTrigger ? "Done" : "Build");
            Show("Cancel", building || mode == TouchControls.Mode.Aim);
            Show("Rotate", mode == TouchControls.Mode.BuildGhost && editor.placeholder != null);
            Show("Erase", building || mode == TouchControls.Mode.TrapTrigger, active: Controls.EraseMode);
            Show("Deselect", mode == TouchControls.Mode.Default && anySelected);
            Show("Add", mode == TouchControls.Mode.Default && selected.Count > 0, active: GamePointer.TouchModifier);
            Show("Target", mode == TouchControls.Mode.Default && selector.GetSingleSelectedEntity() != null, active: Controls.CommandArmed);
        }

        private void Show(string name, bool visible, string label = null, bool active = false)
        {
            var button = buttons[name];
            if (button.gameObject.activeSelf != visible) button.gameObject.SetActive(visible);
            if (!visible) return;
            var color = active ? Active : normal;
            var image = (Image) button.targetGraphic;
            if (image.color != color) image.color = color;
            if (label != null)
            {
                var text = labels[name];
                if (text.text != label) text.text = label;
            }
        }
    }
}
