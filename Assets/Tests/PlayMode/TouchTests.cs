using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using Zf.TestBridge;

/// <summary>
/// Touch input, driven through a simulated touchscreen (<see cref="SimulatedTouch"/>), so the game's own touch
/// handling runs: TouchControls turning gestures into the pointer the game reads, the touch toolbar, and the UI input
/// module for HUD taps. A keyboard (<see cref="SimulatedInput"/>) only closes the level's intro window.
/// </summary>
public class TouchTests : ArenaTest
{
    SimulatedInput keys;
    SimulatedTouch touch;

    [SetUp]
    public void AddDevices()
    {
        keys = new SimulatedInput();
        touch = new SimulatedTouch();
    }

    [TearDown]
    public void RemoveDevices()
    {
        touch?.Dispose();
        keys?.Dispose();
    }

    /// <summary>Centres the view on a world point (through CameraHolder, as the minimap does) and closes the intro window.</summary>
    IEnumerator LookAt(Vector3 world)
    {
        var holder = GameObject.Find("CameraHolder").transform;
        holder.position = new Vector3(world.x, world.y, holder.position.z);
        yield return keys.PressKey(Key.Escape);
    }

    static Vector2 OnScreen(Vector3 world) => SimulatedInput.ScreenPoint(world);

    static Vector3 OnMap(Vector2 screen)
    {
        var world = Camera.main.ScreenToWorldPoint(screen);
        return new Vector3(world.x, world.y, 0);
    }

    static Camera Cam => Camera.main;

    static Vector2 ToolbarButton(string name)
    {
        var toolbar = GameObject.Find("TouchToolbar");
        Assert.That(toolbar, Is.Not.Null, "The touch toolbar must exist in a level.");
        var button = toolbar.transform.Find("Buttons/" + name);
        Assert.That(button, Is.Not.Null, $"The touch toolbar has no {name} button.");
        Assert.That(ToolbarShows(name), Is.True, $"The touch toolbar's {name} button must be shown now.");
        return SimulatedTouch.ScreenCenter((RectTransform) button);
    }

    static bool ToolbarShows(string name)
    {
        var toolbar = GameObject.Find("TouchToolbar");
        var button = toolbar != null ? toolbar.transform.Find("Buttons/" + name) : null;
        return button != null && button.gameObject.activeInHierarchy && toolbar.GetComponent<Canvas>().enabled;
    }

    /// <summary>A toolbar button's action runs once the finger is off the HUD; give it those frames.</summary>
    IEnumerator TapToolbar(string name)
    {
        yield return touch.Tap(ToolbarButton(name));
        for (var i = 0; i < 4; i++) yield return null;
    }

    [UnityTest]
    public IEnumerator Tapping_a_unit_selects_it()
    {
        var soldier = Game.Spawn("Bowman", At(0, 0));
        var other = Game.Spawn("Bowman", At(3, 0));
        yield return LookAt(At(0, 0));

        yield return touch.Tap(OnScreen(Game.Get(soldier).Position));

        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { soldier }), () => $"Tapping {Game.Get(soldier)} must select only it (the other is {other}).");
    }

    [UnityTest]
    public IEnumerator Tapping_the_ground_moves_the_selected_unit_there()
    {
        var soldier = Game.Spawn("Bowman", At(0, 0));
        var target = At(3, 1);
        yield return LookAt(At(1, 0));
        yield return touch.Tap(OnScreen(Game.Get(soldier).Position));
        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { soldier }), "The first tap must select the unit.");

        yield return touch.Tap(OnScreen(target));

        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { soldier }), "A tap on the ground with a unit selected orders it and keeps it selected.");
        yield return SimulateUntil(() => Vector2.Distance(Game.Get(soldier).Position, target) < 0.7f, 20f,
            () => $"The tap must order {Game.Get(soldier)} to {target}.");
    }

    [UnityTest]
    public IEnumerator One_finger_drag_pans_the_map_with_the_finger()
    {
        yield return LookAt(At(0, 0));
        var from = new Vector2(Screen.width * 0.6f, Screen.height * 0.5f);
        var to = new Vector2(Screen.width * 0.4f, Screen.height * 0.4f);
        var grabbed = OnMap(from);
        var cameraBefore = Cam.transform.position;

        yield return touch.Drag(from, to);

        Assert.That(Vector2.Distance(OnMap(to), grabbed), Is.LessThan(0.05f),
            () => $"The map point under the finger ({grabbed}) must stay under it, but {OnMap(to)} is there now; camera {cameraBefore} -> {Cam.transform.position}.");
        Assert.That(Game.SelectedIds, Is.Empty, "A pan must select nothing.");
    }

    [UnityTest]
    public IEnumerator Pinch_zooms_and_stops_at_the_zoom_limits()
    {
        yield return LookAt(At(0, 0));
        var center = new Vector2(Screen.width / 2f, Screen.height / 2f);
        var before = Cam.orthographicSize;

        yield return touch.Pinch(center, 100f, 150f);
        Assert.That(Cam.orthographicSize, Is.EqualTo(before * 100f / 150f).Within(0.05f), "Spreading the fingers 1.5 times must zoom in 1.5 times.");

        yield return touch.Pinch(center, 50f, 400f);
        Assert.That(Cam.orthographicSize, Is.EqualTo(2f).Within(0.001f), "Zooming in must stop at the closest zoom (CameraHolder's minZoom, 2).");

        yield return touch.Pinch(center, 400f, 20f);
        Assert.That(Cam.orthographicSize, Is.EqualTo(25f).Within(0.001f), "Zooming out must stop at the farthest zoom (CameraHolder's maxZoom, 25).");
    }

    [UnityTest]
    public IEnumerator Long_press_shows_what_is_under_the_finger_without_selecting_it()
    {
        var soldier = Game.Spawn("Bowman", At(0, 0));
        yield return LookAt(At(0, 0));

        var at = OnScreen(Game.Get(soldier).Position);
        var id = touch.Down(at);
        yield return new WaitForSecondsRealtime(0.8f);
        Assert.That(Game.HoveredEntityId, Is.EqualTo(soldier), () => $"Holding the finger on {Game.Get(soldier)} must show it as hovered.");
        touch.Up(id, at);
        yield return null;
        yield return null;

        Assert.That(Game.SelectedIds, Is.Empty, "A long press is no tap: it must not select.");
        yield return new WaitForSecondsRealtime(2f);
        Assert.That(Game.HoveredEntityId, Is.EqualTo(0), "The hover info must go away after the finger lifts.");
    }

    [UnityTest]
    public IEnumerator Long_press_then_drag_selects_the_units_in_the_box()
    {
        var left = Game.Spawn("Bowman", At(-1, 0));
        var right = Game.Spawn("Bowman", At(1, 0));
        var outside = Game.Spawn("Bowman", At(4, 0));
        yield return LookAt(At(0, 0));
        var center = Game.ArenaCenter;

        yield return touch.Drag(OnScreen(center + new Vector3(-2.5f, -1.5f)), OnScreen(center + new Vector3(2.5f, 1.5f)), holdFirstRealSeconds: 0.7f);

        Assert.That(Game.SelectedIds, Is.EquivalentTo(new[] { left, right }),
            () => $"The box must select the two units inside it: {Game.Get(left)}, {Game.Get(right)}; not {Game.Get(outside)}.");
    }

    [UnityTest]
    public IEnumerator Tapping_the_hud_does_not_reach_the_map()
    {
        var soldier = Game.Spawn("Bowman", At(0, 0));
        yield return LookAt(At(0, 0));
        yield return touch.Tap(OnScreen(Game.Get(soldier).Position));
        var start = Game.Get(soldier).Position;

        var panel = (RectTransform) GameObject.Find("TopMiddlePanel").transform;
        yield return touch.Tap(SimulatedTouch.ScreenCenter(panel));
        yield return Simulate(2f);

        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { soldier }), "A tap on the HUD must not deselect.");
        Assert.That(Vector2.Distance(Game.Get(soldier).Position, start), Is.LessThan(0.3f), "A tap on the HUD must not order the selected unit.");
    }

    [UnityTest]
    public IEnumerator Build_item_is_placed_only_when_the_player_confirms()
    {
        // Admin / Crippled Zombie: free, no build time, no build checks, so it appears at once when placed.
        var target = At(3, 0);
        yield return LookAt(At(0, 0));
        var before = Game.AliveIds(Side.Enemy).ToList();

        yield return touch.Tap(Game.BuildMenuButtonScreenPosition("Admin"));
        yield return touch.Tap(Game.BuildMenuButtonScreenPosition("Admin", "Crippled Zombie"));
        yield return touch.Tap(OnScreen(target));
        yield return null;
        Assert.That(Game.AliveIds(Side.Enemy).Except(before), Is.Empty, "A tap in build mode only moves the ghost; nothing is built yet.");

        yield return TapToolbar("Confirm");

        var placed = Game.AliveIds(Side.Enemy).Except(before).ToList();
        Assert.That(placed, Has.Count.EqualTo(1), () => $"Build must place one Crippled Zombie at {target}.\n{Game.DescribeLevel()}");
        Assert.That(Vector2.Distance(Game.Get(placed[0]).Position, target), Is.LessThan(0.5f), () => $"{Game.Get(placed[0])} must stand where the ghost was, {target}.");

        yield return TapToolbar("Cancel");
        Assert.That(ToolbarShows("Confirm"), Is.False, "Cancel must leave build mode.");
    }

    /// <summary>Four tiles in a row near the base where a wooden wall can be built (the base's building area).</summary>
    Vector3[] BuildableRow()
    {
        var center = Game.BaseCenterPosition;
        for (var dy = -2; dy >= -8; dy--)
        {
            for (var dx = -6; dx <= 6; dx++)
            {
                var row = Enumerable.Range(0, 4).Select(i => center + new Vector3(dx + i, dy, 0)).ToArray();
                if (row.All(p => Game.CanBuildMenuItemAt("Walls", "Wooden Wall", p))) return row;
            }
        }

        Assert.Fail($"No four buildable tiles in a row below the base at {center}.");
        return null;
    }

    [UnityTest]
    public IEnumerator Wall_line_is_built_when_confirmed_and_dropped_when_cancelled()
    {
        Game.RevealMap();
        Game.AddResource("Wood", 200);
        var row = BuildableRow();
        yield return LookAt(row[1]);
        var wood = Game.GetResource("Wood");

        yield return touch.Tap(Game.BuildMenuButtonScreenPosition("Walls"));
        yield return touch.Tap(Game.BuildMenuButtonScreenPosition("Walls", "Wooden Wall"));
        yield return touch.Drag(OnScreen(row[0]), OnScreen(row[3]));
        Assert.That(Game.GetResource("Wood"), Is.EqualTo(wood), "A drawn wall waits for Build; nothing is paid yet.");

        yield return TapToolbar("Cancel");
        Assert.That(Game.GetResource("Wood"), Is.EqualTo(wood), "Cancel must drop the drawn wall without paying.");
        Assert.That(ToolbarShows("Erase"), Is.True, "Cancel drops the drawing, the wall tool stays selected.");
        Assert.That(ToolbarShows("Confirm"), Is.False, "After Cancel there is no drawn wall left for Build to place.");

        yield return touch.Drag(OnScreen(row[0]), OnScreen(row[3]));
        yield return TapToolbar("Confirm");
        Assert.That(Game.GetResource("Wood"), Is.EqualTo(wood - 4 * 2), "Build must place, and pay for, the four drawn wall tiles (2 wood each).");
    }

    [UnityTest]
    public IEnumerator Drawn_wall_line_survives_a_two_finger_pan_and_is_built_on_confirm()
    {
        Game.RevealMap();
        Game.AddResource("Wood", 200);
        var row = BuildableRow();
        yield return LookAt(row[1]);
        var wood = Game.GetResource("Wood");

        yield return touch.Tap(Game.BuildMenuButtonScreenPosition("Walls"));
        yield return touch.Tap(Game.BuildMenuButtonScreenPosition("Walls", "Wooden Wall"));
        yield return touch.Drag(OnScreen(row[0]), OnScreen(row[3]));

        var holder = GameObject.Find("CameraHolder").transform;
        var before = holder.position;
        yield return touch.TwoFingerPan(new Vector2(Screen.width * 0.4f, Screen.height * 0.5f), new Vector2(0, 80));
        Assert.That(Vector2.Distance(holder.position, before), Is.GreaterThan(0.1f), "Two fingers must pan the view in build mode.");
        Assert.That(ToolbarShows("Confirm"), Is.True, "The drawn wall must still wait for Build after a two-finger pan.");

        yield return TapToolbar("Confirm");
        Assert.That(Game.GetResource("Wood"), Is.EqualTo(wood - 4 * 2), "Build after a pan must place, and pay for, the four drawn wall tiles (2 wood each).");
    }

    [UnityTest]
    public IEnumerator Aimed_skill_fires_at_the_tap_and_cancel_stops_aiming()
    {
        var vanDinci = Game.Spawn("VanDinci", At(0, 0));
        yield return LookAt(At(0, 0));
        yield return touch.Tap(OnScreen(Game.Get(vanDinci).Position));
        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { vanDinci }), "The tap must select Van Dinci.");
        var start = Game.Get(vanDinci).Position;

        Assert.That(Game.UseSkill(vanDinci, "VanDinci_LungsOfGod_Lv1"), Is.True, "The skill must start.");
        yield return null; // the touch controls see the aiming
        yield return null; // the toolbar shows its buttons
        Assert.That(Game.IsAiming(vanDinci), Is.True, "Lungs of God is aimed.");
        yield return TapToolbar("Cancel");
        Assert.That(Game.IsAiming(vanDinci), Is.False, "Cancel must stop aiming.");

        Assert.That(Game.UseSkill(vanDinci, "VanDinci_LungsOfGod_Lv1"), Is.True, "A cancelled skill can be used again.");
        yield return null;
        yield return touch.Tap(OnScreen(At(2, 0)));
        Assert.That(Game.IsAiming(vanDinci), Is.False, "A tap must fire the aimed skill.");
        yield return Simulate(1f);
        Assert.That(Vector2.Distance(Game.Get(vanDinci).Position, start), Is.LessThan(0.3f), "The tap that fires must not also order a move.");
    }

    [UnityTest]
    public IEnumerator Tapping_the_minimap_moves_the_view()
    {
        yield return LookAt(At(0, 0));
        var holder = GameObject.Find("CameraHolder").transform;
        var before = holder.position;
        var minimap = (RectTransform) GameObject.Find("MinimapContainer").transform;

        yield return touch.Tap(SimulatedTouch.ScreenCenter(minimap) + new Vector2(20, 10));

        Assert.That(Vector2.Distance(holder.position, before), Is.GreaterThan(1f), "A tap on the minimap must move the view there.");
    }

    [UnityTest]
    public IEnumerator Mouse_takes_over_again_after_touch()
    {
        var a = Game.Spawn("Bowman", At(0, 0));
        var b = Game.Spawn("Bowman", At(3, 0));
        yield return LookAt(At(1, 0));
        yield return touch.Tap(OnScreen(Game.Get(a).Position));
        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { a }));
        Assert.That(ToolbarShows("Deselect"), Is.True, "The touch toolbar shows while the player uses touch.");

        yield return keys.Click(OnScreen(Game.Get(b).Position));

        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { b }), "A mouse click after touch must work as a click.");
        Assert.That(ToolbarShows("Deselect"), Is.False, "The touch toolbar hides when the mouse is used.");
    }
}
