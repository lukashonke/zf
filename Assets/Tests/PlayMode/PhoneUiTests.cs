using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>
/// The phone UI profile at the window shapes a phone or a foldable gives the game (a phone and a foldable's cover screen
/// in landscape, its nearly square inner screen held either way, and a window that changes shape while the level runs):
/// in every state a player sees (nothing selected, a build category open, an item picked, a unit selected, a trap with
/// upgrades selected, an order held, a unit long-pressed) the HUD's controls must be inside the safe area, apart from each other and at
/// least 48 dp, its panels (minimap, info card, tooltips) must not cover a control, and the info slot right of the
/// minimap must show the tooltip of what the player inspects. And the desktop profile must leave the HUD exactly as the
/// prefab and scene build it. Each state is saved to Logs/phone-&lt;shape&gt;-&lt;state&gt;.png.
/// </summary>
public class PhoneUiTests : ArenaTest
{
    const float MinTouchDp = 48;

    /// <summary>A window shape: its size in pixels, its density and the part no camera cutout, corner or gesture bar covers.</summary>
    struct Shape
    {
        public string Name;
        public int Width, Height;
        public float Dpi;
        public Rect? SafeArea;

        public Shape(string name, int width, int height, float dpi, Rect? safeArea)
        {
            Name = name;
            Width = width;
            Height = height;
            Dpi = dpi;
            SafeArea = safeArea;
        }

        public Rect Safe => SafeArea ?? new Rect(0, 0, Width, Height);
    }

    /// <summary>A phone in landscape: a camera cutout takes 110 px at the left, rounded corners 40 px at the right, the gesture bar 40 px at the bottom.</summary>
    static readonly Shape Phone = new Shape("phone", 2400, 1080, 440, new Rect(110, 40, 2400 - 110 - 40, 1080 - 40));

    /// <summary>A foldable's cover screen in landscape (21:9), its camera cutout at the left.</summary>
    static readonly Shape Cover = new Shape("cover", 2520, 1080, 422, new Rect(100, 0, 2520 - 100, 1080));

    /// <summary>A foldable's inner screen, held in landscape: nearly square, its camera in the right half of the top edge.</summary>
    static readonly Shape InnerLandscape = new Shape("inner-landscape", 2184, 1968, 374, new Rect(0, 0, 2184, 1968 - 60));

    /// <summary>The inner screen held in portrait.</summary>
    static readonly Shape InnerPortrait = new Shape("inner-portrait", 1968, 2184, 374, new Rect(0, 0, 1968, 2184 - 60));

    SimulatedInput keys;
    SimulatedTouch touch;
    readonly List<GameViewResolution> views = new List<GameViewResolution>();

    [SetUp]
    public void AddDevices()
    {
        keys = new SimulatedInput();
        touch = new SimulatedTouch();
    }

    [TearDown]
    public void RemoveDevices()
    {
        Game.SetUiProfile(null);
        for (var i = views.Count - 1; i >= 0; i--) views[i].Dispose();
        views.Clear();
        touch?.Dispose();
        keys?.Dispose();
    }

    IEnumerator Frames(int count)
    {
        for (var i = 0; i < count; i++) yield return null;
    }

    [UnityTest]
    public IEnumerator Phone_hud_fits_a_phone_in_landscape() => AuditStates(Phone);

    [UnityTest]
    public IEnumerator Phone_hud_fits_a_foldable_cover_screen() => AuditStates(Cover);

    [UnityTest]
    public IEnumerator Phone_hud_fits_a_foldable_inner_screen_in_landscape() => AuditStates(InnerLandscape);

    [UnityTest]
    public IEnumerator Phone_hud_fits_a_foldable_inner_screen_in_portrait() => AuditStates(InnerPortrait);

    /// <summary>Every state a player sees, at one window shape.</summary>
    IEnumerator AuditStates(Shape shape)
    {
        Game.AddResource("Wood", 200); // a wall the player cannot afford cannot be picked
        var soldier = Game.Spawn("Bowman", At(0, 0));
        var trap = Game.Spawn("RotatingGunTrap", At(3, 0));
        CenterCamera();
        yield return keys.PressKey(Key.Escape);
        yield return Resize(shape);
        Game.SetUiProfile(true, shape.Dpi, shape.SafeArea);
        yield return Frames(3);

        var audit = new HudAudit(shape);
        audit.Check("idle");

        yield return touch.Tap(Game.BuildMenuButtonScreenPosition("Walls"));
        yield return Frames(3);
        audit.Check("category");

        yield return touch.Tap(Game.BuildMenuButtonScreenPosition("Walls", "Wooden Wall"));
        yield return Frames(3);
        audit.Check("picked");
        audit.ExpectInInfoSlot("Tooltip", "The picked build item's tooltip");
        yield return touch.Tap(audit.CenterOf("TouchToolbar/Buttons/Cancel"));
        yield return Frames(3);

        // A long press on a unit shows its info in the info slot while the finger stays down.
        var unitOnScreen = SimulatedInput.ScreenPoint(Game.Get(soldier).Position);
        var press = touch.Down(unitOnScreen);
        yield return new WaitForSecondsRealtime(1.5f);
        audit.Check("hover");
        audit.ExpectInInfoSlot("UnitInfoPanel", "The long-pressed unit's info");
        touch.Up(press, unitOnScreen);
        yield return Frames(3);

        yield return touch.Tap(SimulatedInput.ScreenPoint(Game.Get(soldier).Position));
        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { soldier }), "The tap must select the unit, so its card and orders show.");
        yield return Frames(3);
        audit.Check("unit");
        yield return touch.Tap(audit.CenterOf("TouchToolbar/Buttons/Deselect"));
        yield return Frames(3);

        yield return touch.Tap(SimulatedInput.ScreenPoint(Game.Get(trap).Position));
        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { trap }), "The tap must select the trap, so its card with upgrades shows.");
        yield return Frames(3);
        audit.Check("trap");

        // Holding an order shows its tooltip in the info slot, in the card's place; lifting the finger elsewhere does not run it.
        var order = audit.CenterOf("/Order0");
        var finger = touch.Down(order);
        yield return Frames(3);
        audit.Check("order-held");
        audit.ExpectInInfoSlot("Tooltip", "A held order's tooltip");
        touch.Move(finger, new Vector2(Screen.width / 2f, Screen.height * 0.7f));
        yield return Frames(2);
        touch.Up(finger, new Vector2(Screen.width / 2f, Screen.height * 0.7f));
        yield return Frames(2);

        audit.ExpectSeen("/BuildMenu_Walls", "/ItemExample(Clone)", "/Order0", "/Timecontrol/Pause", "/CodexButton",
            "TouchToolbar/Buttons/Deselect", "TouchToolbar/Buttons/Cancel", "/Action_Branch", "/ItemActionsPanel/", "/StateIcons/");
        audit.AssertClean();
    }

    /// <summary>
    /// A foldable unfolded, rotated and folded while the level runs: the HUD lays itself out again for each new window
    /// (the safe area is the screen's own here), and the camera keeps the world's size on screen.
    /// </summary>
    [UnityTest]
    public IEnumerator Phone_hud_and_camera_follow_the_window_when_it_changes_shape()
    {
        var soldier = Game.Spawn("Bowman", At(0, 0));
        Game.Spawn("RotatingGunTrap", At(3, 0));
        CenterCamera();
        yield return keys.PressKey(Key.Escape);
        yield return Resize(new Shape("start", Phone.Width, Phone.Height, Phone.Dpi, null));
        Game.SetUiProfile(true, Phone.Dpi);
        yield return Frames(3);
        yield return touch.Tap(SimulatedInput.ScreenPoint(Game.Get(soldier).Position));
        yield return Frames(3);
        var worldPerPixel = Camera.main.orthographicSize / Screen.height;

        foreach (var shape in new[] { InnerLandscape, InnerPortrait, Cover })
        {
            var window = new Shape("resized-" + shape.Name, shape.Width, shape.Height, Phone.Dpi, null);
            yield return Resize(window);
            yield return Frames(3);
            Assert.That(Camera.main.orthographicSize / Screen.height, Is.EqualTo(worldPerPixel).Within(1e-4f),
                () => $"At {shape.Name} the camera must show the world at the size it had: {Camera.main.orthographicSize} for {Screen.height} px.");
            var audit = new HudAudit(window);
            audit.Check("unit");
            audit.ExpectSeen("/Order0", "TouchToolbar/Buttons/Deselect", "/Timecontrol/Pause");
            audit.AssertClean();
        }
    }

    void CenterCamera()
    {
        var holder = GameObject.Find("CameraHolder").transform;
        var at = At(1.5f, 0);
        holder.position = new Vector3(at.x, at.y, holder.position.z);
    }

    IEnumerator Resize(Shape shape)
    {
        views.Add(new GameViewResolution(shape.Width, shape.Height));
        yield return Frames(3);
        Assert.That(new Vector2(Screen.width, Screen.height), Is.EqualTo(new Vector2(shape.Width, shape.Height)), "The Game view must render at the window's resolution.");
    }

    /// <summary>Checks what the HUD shows now and collects the problems, so one run reports every state of a shape.</summary>
    sealed class HudAudit
    {
        readonly Shape shape;
        readonly StringBuilder problems = new StringBuilder();
        readonly List<Control> seen = new List<Control>();

        public HudAudit(Shape shape) => this.shape = shape;

        /// <summary>Controls inside the safe area, at least 48 dp and apart; panels inside the safe area and over no control. Saves the frame.</summary>
        public void Check(string state)
        {
            var safe = shape.Safe;
            var label = $"{shape.Name} {state}";
            var controls = Controls();
            seen.AddRange(controls);
            foreach (var control in controls)
            {
                if (!Inside(control.Screen, safe)) problems.AppendLine($"{label}: outside the safe area {safe}: {control}");
                var dp = Mathf.Min(control.Screen.width, control.Screen.height) * 160f / shape.Dpi;
                if (dp < MinTouchDp - 0.5f) problems.AppendLine($"{label}: {dp:0} dp, under {MinTouchDp} dp: {control}");
            }

            for (var i = 0; i < controls.Count; i++)
            {
                for (var j = i + 1; j < controls.Count; j++)
                {
                    if (Overlap(controls[i], controls[j])) problems.AppendLine($"{label}: overlap: {controls[i]} and {controls[j]}");
                }
            }

            var panels = Panels();
            for (var i = 0; i < panels.Count; i++)
            {
                var panel = panels[i];
                if (!Inside(panel.Screen, safe)) problems.AppendLine($"{label}: panel outside the safe area {safe}: {panel}");
                foreach (var control in controls)
                {
                    if (Overlap(panel, control)) problems.AppendLine($"{label}: panel covers a control: {panel} over {control}");
                }

                for (var j = i + 1; j < panels.Count; j++)
                {
                    if (Overlap(panel, panels[j])) problems.AppendLine($"{label}: panels overlap: {panel} and {panels[j]}");
                }
            }

            CheckTexts(label, controls, panels);
            SaveFrame($"phone-{shape.Name}-{state}.png");
        }

        /// <summary>
        /// A control's label keeps clear of its frame; no text (labels, messages such as the build mode hint) lies
        /// under a control or panel it does not belong to, or under another part of the HUD's text.
        /// </summary>
        void CheckTexts(string label, List<Control> controls, List<Control> panels)
        {
            // 4 dp between a label and its button's edge: the frames are drawn inside the button, some with cut corners.
            var padding = 4 * shape.Dpi / 160f;
            var texts = Texts();
            foreach (var text in texts)
            {
                foreach (var control in controls)
                {
                    // A caption under an item's square is its label, not text inside its frame.
                    if (text.Transform.IsChildOf(control.Transform) && control.Screen.Contains(text.Screen.center))
                    {
                        var inner = Rect.MinMaxRect(control.Screen.xMin + padding, control.Screen.yMin + padding, control.Screen.xMax - padding, control.Screen.yMax - padding);
                        if (!Inside(text.Screen, inner)) problems.AppendLine($"{label}: text touches or leaves its control's frame: {text} in {control}");
                    }
                    // A text beside its widget's button (the danger level and the button over it) is that button's label.
                    else if (control.Visible && !text.Transform.IsChildOf(control.Transform) && text.Transform.parent != control.Transform.parent && Overlap(text, control))
                    {
                        problems.AppendLine($"{label}: text under a control: {text} and {control}");
                    }
                }

                foreach (var panel in panels)
                {
                    if (!text.Transform.IsChildOf(panel.Transform) && Overlap(text, panel)) problems.AppendLine($"{label}: text under a panel: {text} and {panel}");
                }
            }

            for (var i = 0; i < texts.Count; i++)
            {
                for (var j = i + 1; j < texts.Count; j++)
                {
                    if (HudPart(texts[i].Transform) != HudPart(texts[j].Transform) && Overlap(texts[i], texts[j])) problems.AppendLine($"{label}: texts overlap: {texts[i]} and {texts[j]}");
                }
            }
        }

        /// <summary>The HUD part a text belongs to: the canvas child it sits under.</summary>
        static Transform HudPart(Transform t)
        {
            while (t.parent != null && t.parent.parent != null) t = t.parent;
            return t;
        }

        /// <summary>
        /// A tooltip shows in the info slot: where the selected entity's card is (the tooltip takes its place),
        /// or right of the minimap on the bottom edge.
        /// </summary>
        public void ExpectInInfoSlot(string panelName, string what)
        {
            var tooltip = Panels().FirstOrDefault(p => p.Transform.name.Contains(panelName));
            if (tooltip.Transform == null)
            {
                problems.AppendLine($"{shape.Name}: {what} is not shown.");
                return;
            }

            var card = FindHud("EntityInfo", t => t.gameObject.activeInHierarchy && t.anchorMin == Vector2.zero);
            Vector2 slot;
            if (card != null)
            {
                slot = Corners(card).min;
            }
            else
            {
                var minimap = Corners(FindHud("BottomLeft", t => true));
                var gap = Mathf.Abs(minimap.yMin - shape.Safe.yMin);
                slot = new Vector2(minimap.xMax + gap, minimap.yMin);
            }

            if ((tooltip.Screen.min - slot).magnitude > 2)
            {
                problems.AppendLine($"{shape.Name}: {what} must be in the info slot at {slot}: {tooltip}");
            }
        }

        public Vector2 CenterOf(string pathPart)
        {
            var control = Controls().FirstOrDefault(c => c.Path.Contains(pathPart));
            Assert.That(control.Transform, Is.Not.Null, () => $"{shape.Name}: no control {pathPart} among:\n" + string.Join("\n", Controls()));
            return control.Screen.center;
        }

        public void ExpectSeen(params string[] parts)
        {
            var paths = seen.Select(c => c.Path).ToList();
            foreach (var expected in parts)
            {
                if (!paths.Any(p => p.Contains(expected))) problems.AppendLine($"{shape.Name}: the audit never saw {expected}.");
            }
        }

        public void AssertClean() =>
            Assert.That(problems.Length == 0, () => $"{problems}\nControls checked:\n" + string.Join("\n", seen.Select(c => c.ToString()).Distinct()));

        static bool Inside(Rect r, Rect safe) => r.xMin >= safe.xMin - 1 && r.xMax <= safe.xMax + 1 && r.yMin >= safe.yMin - 1 && r.yMax <= safe.yMax + 1;

        static bool Overlap(Control a, Control b)
        {
            if (a.Transform.IsChildOf(b.Transform) || b.Transform.IsChildOf(a.Transform)) return false;
            var overlap = Rect.MinMaxRect(Mathf.Max(a.Screen.xMin, b.Screen.xMin), Mathf.Max(a.Screen.yMin, b.Screen.yMin),
                Mathf.Min(a.Screen.xMax, b.Screen.xMax), Mathf.Min(a.Screen.yMax, b.Screen.yMax));
            return overlap.width > 1 && overlap.height > 1;
        }
    }

    /// <summary>Writes the last frame drawn to Logs/ (batch mode never reaches the end of a frame to capture the current one).</summary>
    static void SaveFrame(string name)
    {
        var frame = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes(System.IO.Path.Combine("Logs", name), frame.EncodeToPNG());
        Object.Destroy(frame);
    }

    static RectTransform FindHud(string name, System.Func<RectTransform, bool> filter)
    {
        var hud = GameObject.Find("EditorUI");
        return hud.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(t => t.name == name && filter(t));
    }

    static Rect Corners(RectTransform rect)
    {
        var corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
    }

    /// <summary>
    /// The HUD's panels that must not cover a control: the minimap, the selected entity's card, the tooltips the info
    /// slot shows (build item, order, long-press info), as drawn now.
    /// </summary>
    static List<Control> Panels()
    {
        var result = new List<Control>();
        var hud = GameObject.Find("EditorUI");
        foreach (var rect in hud.GetComponentsInChildren<RectTransform>())
        {
            var isPanel = rect.name == "BottomLeft" || rect.name == "BuildTooltip"
                || rect.name == "EntityInfo" && rect.anchorMin == Vector2.zero
                || rect.name.StartsWith("Tooltip") && rect.parent != null && (rect.parent.name == "TopView" || rect.parent.name == "OrdersPanel");
            if (isPanel) Add(result, rect);
        }

        var space = GameObject.Find("GamespaceCanvas");
        var hover = space != null ? space.transform.Find("UnitInfoPanel") as RectTransform : null;
        if (hover != null && hover.gameObject.activeInHierarchy) Add(result, hover);
        return result;
    }

    /// <summary>The text a player can see now on the HUD and the touch toolbar, as the area its letters cover.</summary>
    static List<Control> Texts()
    {
        var result = new List<Control>();
        foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
        {
            if (!canvas.isRootCanvas || !canvas.enabled || (canvas.name != "EditorUI" && canvas.name != "TouchToolbar")) continue;
            foreach (var text in canvas.GetComponentsInChildren<TMPro.TMP_Text>())
            {
                if (!text.enabled || string.IsNullOrWhiteSpace(text.text) || text.color.a < 0.05f) continue;
                if (text.GetComponentsInParent<CanvasGroup>().Any(g => g.alpha < 0.01f)) continue;
                var bounds = text.textBounds;
                if (bounds.size.x <= 0 || bounds.size.y <= 0) continue;
                var min = text.transform.TransformPoint(bounds.min);
                var max = text.transform.TransformPoint(bounds.max);
                var screen = Rect.MinMaxRect(Mathf.Min(min.x, max.x), Mathf.Min(min.y, max.y), Mathf.Max(min.x, max.x), Mathf.Max(min.y, max.y));
                if (screen.width >= 1 && screen.height >= 1) result.Add(new Control(text.transform, screen));
            }
        }

        return result;
    }

    static void Add(List<Control> list, RectTransform rect)
    {
        var screen = Corners(rect);
        if (screen.width >= 1 && screen.height >= 1) list.Add(new Control(rect, screen));
    }

    [UnityTest]
    public IEnumerator Desktop_profile_keeps_the_hud_as_the_level_builds_it()
    {
        Game.SetUiProfile(false);
        yield return Frames(2);
        var hud = GameObject.Find("EditorUI");
        var scaler = hud.GetComponent<CanvasScaler>();
        Assert.That(scaler.uiScaleMode, Is.EqualTo(CanvasScaler.ScaleMode.ScaleWithScreenSize), "The desktop HUD scales with the screen size.");
        Assert.That(scaler.referenceResolution, Is.EqualTo(new Vector2(1920, 1080)));
        var before = Snapshot(hud);

        Game.SetUiProfile(true, Phone.Dpi, new Rect(0, 0, Screen.width, Screen.height));
        yield return Frames(2);
        Assert.That(scaler.uiScaleMode, Is.EqualTo(CanvasScaler.ScaleMode.ConstantPixelSize), "The phone profile must take over the HUD's scale.");
        Assert.That(Snapshot(hud), Is.Not.EqualTo(before), "The phone profile must change the HUD's layout.");

        Game.SetUiProfile(false);
        yield return Frames(2);
        Assert.That(scaler.uiScaleMode, Is.EqualTo(CanvasScaler.ScaleMode.ScaleWithScreenSize), "Back on desktop, the HUD scales with the screen size again.");
        var after = Snapshot(hud);
        var changed = before.Keys.Where(k => !after.TryGetValue(k, out var v) || v != before[k]).Take(10).Select(k => $"{k}: {before[k]} -> {(after.TryGetValue(k, out var v) ? v : "gone")}");
        Assert.That(changed, Is.Empty, "Back on desktop, every HUD element must be where the level put it.");
    }

    /// <summary>Every HUD element's layout and visibility, by its path, at 0.1-unit precision.</summary>
    static Dictionary<string, string> Snapshot(GameObject root)
    {
        var result = new Dictionary<string, string>();
        foreach (var rect in root.GetComponentsInChildren<RectTransform>(true))
        {
            // Text and icons inside layouts move with their content; the layout itself is what the profile changes.
            if (rect.GetComponent("TextMeshProUGUI") != null) continue;
            var path = rect.name;
            for (var p = rect.parent; p != null && p != root.transform; p = p.parent) path = p.name + "/" + path;
            path += "#" + rect.GetSiblingIndex();
            result[path] = $"{rect.parent.name} a={rect.anchorMin:F1}-{rect.anchorMax:F1} p={rect.pivot:F1} pos={rect.anchoredPosition:F1} size={rect.sizeDelta:F1} s={rect.localScale:F2} on={rect.gameObject.activeSelf}";
        }

        return result;
    }

    /// <summary>A control or panel as drawn when it was seen; its path stays readable after the game destroys it.</summary>
    struct Control
    {
        public Transform Transform;
        public Rect Screen;
        public string Path;

        /// <summary>Drawn, not only a hit area over something else (the danger level's button is invisible).</summary>
        public bool Visible;

        public Control(Transform transform, Rect screen, bool visible = true)
        {
            Transform = transform;
            Screen = screen;
            Path = PathOf(transform);
            Visible = visible;
        }

        public override string ToString() => $"{Path} at {Screen.xMin:0},{Screen.yMin:0} size {Screen.width:0}x{Screen.height:0} px";

        static string PathOf(Transform t)
        {
            var path = t.name;
            for (var p = t.parent; p != null; p = p.parent) path = p.name + "/" + path;
            return path;
        }
    }

    /// <summary>The buttons, toggles, dropdowns and sliders a player can see now on the HUD and the touch toolbar.</summary>
    static List<Control> Controls()
    {
        var result = new List<Control>();
        foreach (var canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
        {
            if (!canvas.isRootCanvas || !canvas.enabled || (canvas.name != "EditorUI" && canvas.name != "TouchToolbar")) continue;
            foreach (var selectable in canvas.GetComponentsInChildren<Selectable>())
            {
                if (selectable is Scrollbar) continue;
                var graphic = selectable.targetGraphic != null ? selectable.targetGraphic : selectable.GetComponent<Graphic>();
                if (graphic != null && !graphic.enabled) continue;
                if (selectable.GetComponentsInParent<CanvasGroup>().Any(g => g.alpha < 0.01f)) continue;
                var rect = (RectTransform) selectable.transform;
                var corners = new Vector3[4];
                rect.GetWorldCorners(corners);
                var screen = Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
                if (screen.width < 1 || screen.height < 1) continue;
                result.Add(new Control(selectable.transform, screen, graphic != null && graphic.color.a >= 0.05f));
            }
        }

        return result;
    }
}
