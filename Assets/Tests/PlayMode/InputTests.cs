using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using Zf.TestBridge;

/// <summary>
/// Mouse and keyboard input, driven through a simulated mouse and keyboard (<see cref="SimulatedInput"/>), so the
/// game's own input handling runs: GameInput actions in the game code and the UI input module for the HUD.
/// </summary>
public class InputTests : ArenaTest
{
    SimulatedInput input;

    [SetUp]
    public void AddDevices() => input = new SimulatedInput();

    [TearDown]
    public void RemoveDevices() => input?.Dispose();

    /// <summary>
    /// Centres the view on a world point the way the minimap does (moving the CameraHolder the camera hangs on) and
    /// closes the level's intro window with Escape, so clicks around the point land on the map, not on the HUD.
    /// </summary>
    IEnumerator LookAt(Vector3 world)
    {
        var holder = GameObject.Find("CameraHolder").transform;
        holder.position = new Vector3(world.x, world.y, holder.position.z);
        yield return input.PressKey(Key.Escape);
    }

    static Vector3 CameraPosition => Camera.main.transform.position;


    static Vector2 OnScreen(Vector3 world) => SimulatedInput.ScreenPoint(world);

    [UnityTest]
    public IEnumerator Clicking_a_unit_selects_it()
    {
        var soldier = Game.Spawn("Bowman", At(0, 0));
        var other = Game.Spawn("Bowman", At(3, 0));
        yield return LookAt(At(0, 0));

        yield return input.Click(OnScreen(Game.Get(soldier).Position));

        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { soldier }), () => $"Clicking {Game.Get(soldier)} must select only it (the other is {other}).");
    }

    [UnityTest]
    public IEnumerator Dragging_a_box_selects_the_units_inside_it()
    {
        var left = Game.Spawn("Bowman", At(-1, 0));
        var right = Game.Spawn("Bowman", At(1, 0));
        var outside = Game.Spawn("Bowman", At(4, 0));
        yield return LookAt(At(0, 0));

        var center = Game.ArenaCenter;
        yield return input.Drag(OnScreen(center + new Vector3(-2.5f, -1.5f)), OnScreen(center + new Vector3(2.5f, 1.5f)));

        Assert.That(Game.SelectedIds, Is.EquivalentTo(new[] { left, right }),
            () => $"The box from {center + new Vector3(-2.5f, -1.5f)} to {center + new Vector3(2.5f, 1.5f)} must select the two units inside it: " +
                  $"{Game.Get(left)}, {Game.Get(right)}; not {Game.Get(outside)}.");
    }

    [UnityTest]
    public IEnumerator Arrow_keys_move_the_camera()
    {
        yield return LookAt(At(0, 0));
        yield return input.MoveMouse(new Vector2(Screen.width / 2f, Screen.height / 2f)); // the camera ignores keys while the mouse is over the HUD
        var start = CameraPosition;

        yield return input.HoldKey(Key.RightArrow, 0.25f);
        var afterRight = CameraPosition;
        Assert.That(afterRight.x, Is.GreaterThan(start.x + 1f), "Holding the right arrow must move the camera right.");
        Assert.That(afterRight.y, Is.EqualTo(start.y).Within(0.01f), "The right arrow must not move the camera vertically.");

        yield return input.HoldKey(Key.UpArrow, 0.25f);
        var afterUp = CameraPosition;
        Assert.That(afterUp.y, Is.GreaterThan(afterRight.y + 1f), "Holding the up arrow must move the camera up.");
        Assert.That(afterUp.x, Is.EqualTo(afterRight.x).Within(0.01f), "Releasing the right arrow must stop the camera moving right.");
    }

    [UnityTest]
    public IEnumerator Clicking_a_trap_opens_its_context_menu()
    {
        var trap = Game.Spawn("RotatingGunTrap", At(0, 0));
        yield return LookAt(At(0, 0));
        Assert.That(Game.ContextMenuEntityId, Is.EqualTo(0), "No context menu may be open before the click.");

        yield return input.Click(OnScreen(Game.Get(trap).Position));

        Assert.That(Game.ContextMenuEntityId, Is.EqualTo(trap), () => $"Clicking {Game.Get(trap)} must open its context menu.");
        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { trap }), "Clicking a trap must select it.");
    }

    [UnityTest]
    public IEnumerator Selected_trap_is_destroyed_after_its_trigger_tiles_without_an_exception()
    {
        // A level unload destroys objects in no set order; here the trap's trigger tiles go first, then the selected trap.
        var trap = Game.Spawn("RotatingGunTrap", At(0, 0));
        yield return LookAt(At(0, 0));
        yield return Simulate(1f); // the trap draws its default trigger tiles half a second after it starts
        yield return input.Click(OnScreen(Game.Get(trap).Position));
        Assert.That(Game.SelectedIds, Is.EqualTo(new[] { trap }), "The click must select the trap.");

        var triggerTiles = GameObject.Find("TrapTriggers").transform;
        Assert.That(triggerTiles.childCount, Is.GreaterThan(0), "The trap must have drawn its trigger tiles.");
        foreach (Transform tile in triggerTiles)
        {
            Object.Destroy(tile.gameObject);
        }

        yield return null;
        Game.Remove(trap);
        yield return null;
        yield return null;

        Assert.That(Game.Get(trap).Exists, Is.False, "The trap must be destroyed.");
        // The tear-down fails the test if destroying the selected trap logged an exception.
    }

    [UnityTest]
    public IEnumerator Build_menu_item_is_placed_where_the_player_clicks()
    {
        // Admin / Crippled Zombie: free, no build time, no build checks, so it appears at once where the player clicks.
        var target = At(3, 0);
        yield return LookAt(At(0, 0));
        var before = Game.AliveIds(Side.Enemy).ToList();

        yield return input.Click(Game.BuildMenuButtonScreenPosition("Admin"));
        yield return input.Click(Game.BuildMenuButtonScreenPosition("Admin", "Crippled Zombie"));
        yield return input.Click(OnScreen(target));
        yield return null;

        var placed = Game.AliveIds(Side.Enemy).Except(before).ToList();
        Assert.That(placed, Has.Count.EqualTo(1), () => $"One click on the map must place one Crippled Zombie at {target}.\n{Game.DescribeLevel()}");
        var zombie = Game.Get(placed[0]);
        Assert.That(zombie.PrefabId, Is.EqualTo("ZombieCrippled"));
        Assert.That(Vector2.Distance(zombie.Position, target), Is.LessThan(0.5f), () => $"{zombie} must stand where the player clicked, {target}.");
    }

    [UnityTest]
    public IEnumerator Hovering_a_trap_after_its_trigger_tiles_are_destroyed_logs_no_exception()
    {
        // A level unload destroys objects in no set order; hovering a trap shows its trigger tiles, which may be gone.
        var trap = Game.Spawn("RotatingGunTrap", At(0, 0));
        yield return LookAt(At(0, 0));
        yield return Simulate(1f); // the trap draws its default trigger tiles half a second after it starts
        var away = OnScreen(At(-3, 0));
        yield return input.MoveMouse(away);
        yield return SimulateUntil(() => Game.HoveredEntityId == 0, 5f, () => $"Nothing may be hovered at {away}: #{Game.HoveredEntityId}.");

        var triggerTiles = GameObject.Find("TrapTriggers").transform;
        Assert.That(triggerTiles.childCount, Is.GreaterThan(0), "The trap must have drawn its trigger tiles.");
        foreach (Transform tile in triggerTiles)
        {
            Object.Destroy(tile.gameObject);
        }
        yield return null;

        yield return input.MoveMouse(OnScreen(Game.Get(trap).Position));
        yield return SimulateUntil(() => Game.HoveredEntityId == trap, 5f, () => $"The trap must be hovered: #{Game.HoveredEntityId}.");
        yield return input.MoveMouse(away);
        yield return SimulateUntil(() => Game.HoveredEntityId == 0, 5f, () => $"The trap must no longer be hovered: #{Game.HoveredEntityId}.");
        // The tear-down fails the test if showing or hiding the destroyed tiles logged an exception.
    }
}
