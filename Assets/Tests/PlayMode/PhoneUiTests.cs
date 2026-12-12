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
/// The phone UI profile at a phone's resolution and density (2400 x 1080 at 440 dpi, with a camera cutout and a
/// gesture bar taken out of the safe area): the HUD's controls must be on screen, inside the safe area, apart from each
/// other and big enough for a finger. And the desktop profile must leave the HUD exactly as the prefab and scene build it.
/// </summary>
public class PhoneUiTests : ArenaTest
{
    const int Width = 2400;
    const int Height = 1080;
    const float Dpi = 440;
    const float MinTouchDp = 48;

    /// <summary>A camera cutout takes 110 px at the left, rounded corners 40 px at the right, the gesture bar 40 px at the bottom.</summary>
    static readonly Rect SafeArea = new Rect(110, 40, Width - 110 - 40, Height - 40);

    /// <summary>
    /// Controls that stay under 48 dp on the phone for now, by a part of their path: the level state's icons (hover
    /// tooltips; tapping them does nothing a player needs) and the action rows of the selected entity's card (27 units
    /// high in a card shrunk to fit). Listed so that any other small control fails the test.
    /// </summary>
    static readonly string[] KnownSmall = { "/StateIcons/", "/ItemActionsPanel/" };

    SimulatedInput keys;
    SimulatedTouch touch;
    GameViewResolution view;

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
        view?.Dispose();
        touch?.Dispose();
        keys?.Dispose();
    }

    IEnumerator Frames(int count)
    {
        for (var i = 0; i < count; i++) yield return null;
    }

    [UnityTest]
    public IEnumerator Phone_hud_keeps_its_controls_in_the_safe_area_apart_and_finger_sized()
    {
        var soldier = Game.Spawn("Bowman", At(0, 0));
        var holder = GameObject.Find("CameraHolder").transform;
        var at = At(0, 0);
        holder.position = new Vector3(at.x, at.y, holder.position.z);
        yield return keys.PressKey(Key.Escape);

        view = new GameViewResolution(Width, Height);
        yield return Frames(3);
        Assert.That(new Vector2(Screen.width, Screen.height), Is.EqualTo(new Vector2(Width, Height)), "The Game view must render at the phone's resolution.");
        Game.SetUiProfile(true, Dpi, SafeArea);
        yield return Frames(3);

        // What a player sees in play: an open build category, then a selected unit (its card, its orders, the touch
        // toolbar; the game hides the build categories while units are selected).
        var problems = new StringBuilder();
        var seen = new List<Control>();
        Audit("nothing selected", problems, seen);

        yield return touch.Tap(Game.BuildMenuButtonScreenPosition("Walls"));
        yield return Frames(3);
        Audit("Walls open", problems, seen);
        SaveFrame("phone-hud-build.png");

        yield return touch.Tap(SimulatedInput.ScreenPoint(Game.Get(soldier).Position));
        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { soldier }), "The tap must select the unit, so its card and orders show.");
        yield return Frames(3);
        Audit("unit selected", problems, seen);

        SaveFrame("phone-hud-selected.png");

        var paths = seen.Select(c => c.Path).ToList();
        foreach (var expected in new[] { "/BuildMenu_Walls", "/ItemExample(Clone)", "/Order0", "/Timecontrol/Pause", "/CodexButton", "TouchToolbar/Buttons/Deselect" })
        {
            Assert.That(paths, Has.Some.Contains(expected), () => $"The audit must see {expected} among:\n" + string.Join("\n", paths));
        }

        Assert.That(problems.Length == 0, () => $"{problems}\nControls checked:\n" + string.Join("\n", seen));
    }

    /// <summary>Writes the last frame drawn to Logs/ (batch mode never reaches the end of a frame to capture the current one).</summary>
    static void SaveFrame(string name)
    {
        var frame = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes(System.IO.Path.Combine("Logs", name), frame.EncodeToPNG());
        Object.Destroy(frame);
    }

    /// <summary>Checks the controls on screen now: inside the safe area, at least 48 dp (or known small), not overlapping.</summary>
    static void Audit(string state, StringBuilder problems, List<Control> seen)
    {
        var controls = Controls();
        seen.AddRange(controls);
        foreach (var control in controls)
        {
            var r = control.Screen;
            if (r.xMin < SafeArea.xMin - 1 || r.xMax > SafeArea.xMax + 1 || r.yMin < SafeArea.yMin - 1 || r.yMax > SafeArea.yMax + 1)
            {
                problems.AppendLine($"{state}: outside the safe area {SafeArea}: {control}");
            }

            var dp = Mathf.Min(r.width, r.height) * 160f / Dpi;
            if (dp < MinTouchDp - 0.5f && !KnownSmall.Any(part => control.Path.Contains(part)))
            {
                problems.AppendLine($"{state}: {dp:0} dp, under {MinTouchDp} dp: {control}");
            }
        }

        for (var i = 0; i < controls.Count; i++)
        {
            for (var j = i + 1; j < controls.Count; j++)
            {
                var a = controls[i];
                var b = controls[j];
                if (a.Transform.IsChildOf(b.Transform) || b.Transform.IsChildOf(a.Transform)) continue;
                var overlap = Rect.MinMaxRect(Mathf.Max(a.Screen.xMin, b.Screen.xMin), Mathf.Max(a.Screen.yMin, b.Screen.yMin),
                    Mathf.Min(a.Screen.xMax, b.Screen.xMax), Mathf.Min(a.Screen.yMax, b.Screen.yMax));
                if (overlap.width > 1 && overlap.height > 1) problems.AppendLine($"{state}: overlap: {a} and {b}");
            }
        }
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

        Game.SetUiProfile(true, Dpi, new Rect(0, 0, Screen.width, Screen.height));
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

    struct Control
    {
        public string Name;
        public Transform Transform;
        public Rect Screen;

        public string Path => PathOf(Transform);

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
                result.Add(new Control { Name = selectable.name, Transform = selectable.transform, Screen = screen });
            }
        }

        return result;
    }
}
