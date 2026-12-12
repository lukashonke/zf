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
    /// Target while something is selected. A column at the right edge of the safe area, shown only while the player
    /// uses touch. Built in code on its own canvas, so no scene or HUD prefab carries it.
    /// </summary>
    public class TouchToolbar : MonoBehaviour
    {
        /// <summary>Button size in canvas units (UiProfile scale: 0.8 dp per unit, so about 58 x 48 dp).</summary>
        private static readonly Vector2 ButtonSize = new Vector2(72, 60);

        private static readonly Color Normal = new Color(0.13f, 0.13f, 0.15f, 0.92f);
        private static readonly Color Active = new Color(0.72f, 0.45f, 0.12f, 0.95f);

        private Canvas canvas;
        private CanvasScaler scaler;
        private RectTransform column;
        private readonly Dictionary<string, Button> buttons = new Dictionary<string, Button>();
        private readonly Dictionary<string, TextMeshProUGUI> labels = new Dictionary<string, TextMeshProUGUI>();
        private readonly List<Character> selected = new List<Character>();
        private Sprite sprite;
        private Image.Type spriteType;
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
            column.anchorMin = column.anchorMax = new Vector2(1, 0.5f);
            column.pivot = new Vector2(1, 0.5f);
            var layout = column.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleRight;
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

        /// <summary>Use the HUD's button sprite and font, so the toolbar looks like the rest of the HUD.</summary>
        private void TakeHudStyle()
        {
            var editor = Gamesystem.Instance != null ? Gamesystem.Instance.MapEditor : null;
            if (editor != null)
            {
                foreach (var button in editor.GetComponentsInChildren<Button>(true))
                {
                    if (button.name != "CodexButton" || !(button.targetGraphic is Image image) || image.sprite == null) continue;
                    sprite = image.sprite;
                    spriteType = image.type;
                    break;
                }

                var text = editor.GetComponentInChildren<TextMeshProUGUI>(true);
                if (text != null) font = text.font;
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
            image.color = Normal;
            var element = go.GetComponent<LayoutElement>();
            element.preferredWidth = element.minWidth = ButtonSize.x;
            element.preferredHeight = element.minHeight = ButtonSize.y;
            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);

            var text = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            text.transform.SetParent(go.transform, false);
            var rect = text.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(4, 2);
            rect.offsetMax = new Vector2(-4, -2);
            text.font = font;
            text.text = label;
            text.fontSize = 18;
            text.enableAutoSizing = true;
            text.fontSizeMin = 12;
            text.fontSizeMax = 18;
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
            column.anchoredPosition = new Vector2(-(Screen.width - safe.xMax) / scale - 12, 0);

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
            ((Image) button.targetGraphic).color = active ? Active : Normal;
            if (label != null)
            {
                var text = labels[name];
                if (text.text != label) text.text = label;
            }
        }
    }
}
