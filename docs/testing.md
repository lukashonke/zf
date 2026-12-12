# Testing

Play mode tests in `Assets/Tests/PlayMode` (asmdef `Zf.PlayModeTests`). Run them with `tools/test.sh [filter]`.

## The seam

Game code compiles into `Assembly-CSharp`, which no asmdef can reference, so a test assembly cannot call game code directly. The tests reach the game through two pieces:

- `Assets/_ProjectGama/TestBridge` (asmdef `Zf.TestBridge`, auto-referenced, no references): `IGameDriver`, what a test may do and observe, in plain types (`long` entity ids, `string` prefab ids and `GameResource` value names, `Vector3`, `EntityState` snapshots), and the static `GameBridge.Driver` registry.
- `Assets/_ProjectGama/Scripts/Testing/GameDriver.cs` (in `Assembly-CSharp`): implements `IGameDriver` on top of `Gamesystem`, `Gamestatus`, `GameobjectHolder`, `TimeManager` and registers itself with `[RuntimeInitializeOnLoadMethod]` on every play mode entry. The game itself never calls it.

Names cross the seam as strings so the bridge needs no copy of the game's enums; the driver throws on an unknown name and lists the valid ones, so a renamed prefab id or enum value fails the test loudly.

Alternatives rejected:

- *Play mode tests for all assemblies* (`playModeTestRunnerEnabled`): puts NUnit references and test code into `Assembly-CSharp`, which ships in builds.
- *Tests in `Assembly-CSharp-Editor`*: edit mode only; the game needs play mode (Start, Update, physics, pathfinding).
- *Reflection from the test assembly*: untyped; a renamed member only fails at run time with a poor message, and every test repeats the lookups.

## The arena

`ArenaTest` is the base class of every gameplay test. Before each test it loads Level1, waits until the level is ready, lets it run one second (Gamesystem applies level settings after one second) and calls `PrepareArena`, which:

- freezes the scenario timeline (messages, environment states, game events) and pauses continuous attacks,
- replaces the level's `waves.json` schedule with an empty one on a clock of its own (`LoadLevelWaves` loads a test schedule),
- unregisters the `ZombieHole` spawners (their transforms stay: they are the monster spawn points),
- deletes every soldier, worker, zombie and trap, and despawns pooled projectiles.

It then runs the game at `Time.timeScale = 4`. `ArenaCenter` is the walkable point halfway between the player's `BaseCenter` and the first monster spawn point; `At(x, y)` gives a walkable point offset from it in tiles. After each test the level is unloaded, the time scale reset, and the test fails if the game logged an exception (the game catches exceptions in its update loop and logs them as errors; the base class reports the first game stack frame).

Waiting: `Simulate(seconds)` and `SimulateUntil(condition, maxSimulatedSeconds, message)` count simulated time and give up after 60 real seconds. On timeout `SimulateUntil` adds `DescribeLevel()` to the failure: every unit with hp, position, attack target, enemies seen and fog of war visibility.

## Things that bite

- **Unity resets `LogAssert.ignoreFailingMessages` between set-up and the test body.** Reading `Game` sets it again, so touch `Game` before your first `yield`. Game exceptions are still reported by the tear-down.
- **Fog of war.** Player units and traps only shoot enemies that are revealed. Soldiers reveal around themselves, traps do not. Call `Game.RevealMap()` when the test is not about fog.
- **Ranges.** Soldiers hold their position and only fire within `maxShootDistance` (5 tiles for Bowman, Gunman and VanDinci); zombies see 5 tiles. Spawn closer than that or order the attack (`OrderAttack` adds aggression, which the AI keeps re-picking).
- **Fixed traps** (`GunTrap`, `ArrowTrap`, `MachinegunTrap`) fire only when an enemy steps on trap triggers the player paints in front of them; the driver cannot place triggers yet, so tests use the rotating variants.
- **Dead bodies stay.** A killed character remains in the world (registered, `IsAlive == false`) until a worker carries it away or it disappears; `AliveIds` filters them out.
- **Workers come back.** Buildings recruit workers again after `PrepareArena`; follow the ids your test spawned instead of counting a whole side.
- **Easy Save tracks assembly names** in `Assets/Plugins/Easy Save 3/Resources/ES3/ES3Defaults.asset`. The list is kept sorted and written only when it changes (a local patch in `ES3Postprocessor`), so only adding, removing or renaming an asmdef makes the next run rewrite that file; commit it with the asmdef change. Any other tracked file a run modifies is a side effect: `tools/test.sh` warns, restore it with `git checkout`.
- **Stale script imports in a fresh worktree.** If `The referenced script on this Behaviour (Game Object 'Quantum Console') is missing!` appears and every frame throws in `MapEditor.Update` / `MoveSelectedToMouse.Update`, the worktree's `Library` has stale script imports. Force a reimport of `Assets/Plugins/QFSW` once (`AssetDatabase.ImportAsset(path, ImportRecursive | ForceUpdate)` from a throwaway `-executeMethod` editor script).

## Mouse and keyboard

`SimulatedInput` (in the test assembly) adds a virtual mouse and keyboard and queues their state through the Input System, so the game's own input code handles them: the `GameInput` actions in game code and `InputSystemUIInputModule` for clicks on the HUD. `InputTests` creates one per test. While it exists it disables the real pointers and keyboards and sets the Input System to take input without window focus (batch mode has no focused game view); `Dispose` restores both. Each step (`MoveMouse`, `Press`, `Release`, `Click`, `Drag`, `PressKey`, `HoldKey`) queues the new state and waits a frame, in which `WasPressedThisFrame` and friends see it.

- **Aim at the map, not the HUD.** Level1 opens under its intro window, which covers the centre of the screen and makes the game ignore map clicks (`Gamesystem.MouseOverUi`). `InputTests.LookAt` closes it with Escape and centres the view by moving `CameraHolder` (the game positions the camera through it; moving `Camera.main` itself is undone). Convert world points with `SimulatedInput.ScreenPoint`; HUD buttons come from the driver (`BuildMenuButtonScreenPosition`).
- **Batch mode renders at 640x480**, so a HUD element covers more of the screen than in the editor.
- **Hold keys for simulated time, not frames.** Frame time varies; `HoldKey(key, seconds)` makes movement assertions stable.

## Touch

`SimulatedTouch` adds a virtual touchscreen (and disables the other touchscreens) and queues `TouchState`s on it, so `TouchControls` and the UI input module handle them as a finger: `Down` / `Move` / `Up` by touch id, and `Tap`, `LongPress`, `Drag` (optionally holding first, which turns a drag into a box select) and `Pinch` built on them. `TouchTests` uses one per test, plus a `SimulatedInput` keyboard to close the intro window.

- **Touch time is real time.** The long press (0.45 s) and the hover info's linger (1.5 s) count unscaled seconds, while the arena runs at 4x: wait with `WaitForSecondsRealtime`, not `Simulate`.
- **A tap is two frames.** The game sees a click as a press in one frame and a release in the next (selection reacts to the release, building to the press); `Tap` waits two frames after lifting, so the click has landed when it returns.
- **Toolbar actions wait for the finger to leave the HUD.** `TouchTests.TapToolbar` gives them four frames. Find toolbar buttons by name under `TouchToolbar/Buttons`; the canvas is disabled while the mouse is the pointer.
- **Build lines need buildable ground.** Walls are only built in the base's building area; `Game.CanBuildMenuItemAt` finds tiles where the map editor would build.

## Phone UI

`PhoneUiTests` forces the phone profile through `Game.SetUiProfile(true, dpi, safeArea)`. To lay the HUD out at a window's resolution it sets the editor's Game view to that size (`GameViewResolution`, internal editor API through reflection; batch mode renders at 640 x 480 otherwise); a new `GameViewResolution` mid-test resizes the window while the level runs. Its `HudAudit` collects every visible Selectable on the HUD and the touch toolbar and the HUD's panels (minimap, card, tooltips, long-press info) and reports, for every state of a shape at once, any control outside the safe area, under 48 dp or overlapping another, any panel outside the safe area or over a control, any visible text (labels, the build mode hint) under a control or panel it does not belong to or over another HUD part's text, a button label closer than 4 dp to its button's edge, and a tooltip that is not in the info slot. Each state is saved to `Logs/phone-<shape>-<state>.png`; read them after changing the HUD. Batch mode never reaches the end of a frame, so `WaitForEndOfFrame` throws there and the screenshot is the last frame drawn.

## Adding a test

See the recipe in `CLAUDE.md`. Put the test in the fixture of the system it covers (`EntityLifecycleTests`, `CombatTests`, `EconomyTests`, `TimeAndWaveTests`) or in a new `<System>Tests : ArenaTest` class. Extend `IGameDriver` when the test needs to do or see something new: one member per game action or observation, plain types only, documented in one line, implemented in `GameDriver` with the game's own code path (for example `Gamesystem.CreateObject`, `Entity.ReceiveDamage`, `Gamestatus.Pay`), never a re-implementation of the rule under test.

Prove each new test fails for the right reason: break the behaviour it guards (comment out the line, invert the condition), run `tools/test.sh <Fixture>`, read the failure message, restore the code.

## Current tests

| Test | Proves |
|---|---|
| `LevelSmokeTest.Level1/Level4_runs_without_exceptions` | Each level runs 60 simulated seconds without an exception; writes `Logs/smoke-<Level>.png`. |
| `EntityLifecycleTests.Spawned_entities_get_unique_ids_and_are_registered` | `CreateObject` assigns distinct ids and registers entities with the right side and full hp. |
| `EntityLifecycleTests.Damage_reduces_hp_and_a_lethal_hit_kills` | Damage lowers hp by its amount; a lethal hit kills; the body stays. |
| `EntityLifecycleTests.Removed_entity_is_destroyed_and_unregistered` | `DeleteMe` destroys and unregisters. |
| `CombatTests.Shooting_soldier_damages_an_enemy(Bowman/Gunman/VanDinci)` | The soldier acquires a target, fires and its projectile damages it (guards the lost projectile reference). |
| `CombatTests.Shooting_trap_damages_an_enemy(RotatingGunTrap/RotatingArrowTrap)` | A rotating trap loads, aims and damages an enemy. |
| `CombatTests.Fired_projectiles_return_to_the_pool` | Projectiles in flight are despawned to the pool. |
| `CombatTests.Enemy_walks_to_its_target_and_attacks_it` | A zombie pathfinds 10 tiles to its target and hurts it in melee. |
| `EconomyTests.Money_is_added_and_spent_only_when_affordable` | `AddResource` and `Pay`, including a refused payment. |
| `EconomyTests.Resources_are_capped_by_storage_capacity` | Wood never exceeds storage capacity. |
| `TimeAndWaveTests.Game_clock_advances_with_simulated_time` | 144 game seconds per simulated second. |
| `SkillTests.Area_skill_from_content_frightens_enemies_and_its_additional_skill_buffs_soldiers` | A skill loaded from `Content/skills` casts through the game's skill path: its effects reach enemies, its `additionalSkillCalled` buffs allies, its reuse delay blocks a second cast. |
| `SaveTests.Entity_with_upgrades_survives_a_save_and_load` | An entity's upgrades survive Gamesaver's JSON round trip, and sets keep the `{"$type", "$values"}` form existing save files have. |
| `SaveTests.Soldier_survives_a_save_and_load` | A soldier saves (its `Vector3 guardTarget` as `{"x","y","z"}`) and a saved vector loads back. |
| `SaveTests.Variant_prefab_loads_back_as_itself(DemonicLeshy/StoneDoor/ZombieCorpse)` | A prefab that used to share its `prefabId` with another (Leshy, BearTrap, Zombie) is saved and loaded back through Gamesaver's prefab lookup as the same prefab. |
| `PrefabTests.Every_entity_prefab_has_its_own_id_and_the_lookup_and_content_agree` | `EntityPrefabs.Validate`: only projectiles leave `prefabId` empty, no two prefabs share one, `GetPrefabById` returns each, each soldier, worker, trap, monster, bait, wall and door has the category of its class, and every prefab with a category has texts. |
| `PrefabIdTests.Prefab_named_only_in_data_spawns_and_saves_its_string_id` | A prefab whose id no code names (VodyanoyMiniBoss) spawns by its id, its saved JSON holds the id as a string, and it loads back as the same prefab. |
| `PrefabIdTests.Entity_from_a_save_with_the_old_prefab_number_loads_back_as_its_prefab` | An entity saved with the old `PrefabIds` number (in the Easy Save key and in its JSON) loads back through Gamesaver as the prefab that number meant. |
| `ContentTests.All_content_loads` | Every file in `Content/` loads through `ContentDatabase` without an error. |
| `ContentTests.Broken_content_is_rejected(...)` | A file with an unknown field, `$type`, enum name, asset path or id, or a syntax error, fails to load with a message naming the file and the bad value. |
| `ContentTests.Broken_texts_are_rejected(...)` | A `texts.json` entry with an unknown prefab id, or a prefab listed twice, fails to load with a message naming the file and the JSON path. |
| `BuildMenuTests.Soldier_from_the_menu_gets_the_type_its_item_names` | A soldier placed from the build menu gets the `soldierType` its item in `Content/build-menu.json` names. |
| `BuildMenuTests.Horde_item_spawns_its_horde_around_the_first_enemy` | An admin horde item spawns its first enemy and `hordeSize` more. |
| `DamageTests.Attack_type_multiplier_scales_damage_against_the_armor_type` | Damage of an attack type is scaled by the multiplier `Content/damage.json` gives it against the target's armor type, and an unlisted pair is 1. |
| `ProgressTests.Experience_levels_a_unit_up_and_unlocks_its_skills_and_upgrades` | Experience levels Van Dinci up at the thresholds in `Content/progress.json`, and each level hands out the skill and the upgrade listed for it. |
| `PriceTests.Menu_item_charges_the_price_of_its_prefab` | Paying for a build menu item spends the price `Content/prices.json` gives its prefab. |
| `PriceTests.Items_of_the_same_prefab_share_its_price` | A menu item that builds another item's prefab (Attack Bait (Vampire) builds a `SkeletonBait`) costs that prefab's price. |
| `TextTests.Context_menu_shows_the_name_and_descriptions_of_the_prefab` | A unit's context menu shows the name, short and additional description `Content/texts.json` gives its prefab. |
| `PageTests.Popup_page_renders_its_header_and_sections` | A page from `Content/pages` opens as a popup with its header and every section's text. |
| `TimeAndWaveTests.Json_wave_spawns_its_enemies_at_its_named_spawn_point_when_its_time_comes` | A wave loaded as `waves.json` text spawns on time on the scenario clock, not before, the exact enemies, at the spawn point it names; Level1 keeps its three named spawn points. |
| `TimeAndWaveTests.Scenario_clock_stands_while_a_wave_is_alive` | A later wave waits until the alive one is killed, as the Timeline's pause did. |
| `TimeAndWaveTests.Json_wave_with_an_unknown_spawn_point_is_rejected` | A wave naming a spawn point the level lacks fails to load with the file and JSON path, and nothing spawns. |
| `ContentTests.Broken_continuous_attacks_are_rejected(...)` | A `continuous-attacks.json` whose enemy is not an enemy prefab or names no prefab, or that leaves out a monster class, fails to load with a message naming the file and the entry. |
| `ContentTests.Broken_waves_are_rejected(...)` | A `levels/<scene>/waves.json` with a duplicate id, a negative time or an unknown enemy fails to load with the file and the JSON path. |
| `MenuTests.Menu_button_starts_its_level(Level1/Level4)` | The build starts at `Menu`; its level button loads the level by name, the level becomes ready and leaves one EventSystem, without an exception. |
| `InputTests.Clicking_a_unit_selects_it` | A left click on a soldier selects it and only it (GameobjectSelector). |
| `InputTests.Dragging_a_box_selects_the_units_inside_it` | Dragging with the left button selects the soldiers inside the box and not one outside. |
| `InputTests.Arrow_keys_move_the_camera` | Holding an arrow key moves the camera that way, and releasing it stops it. |
| `InputTests.Clicking_a_trap_opens_its_context_menu` | A left click on a trap opens its context menu and selects it. |
| `InputTests.Selected_trap_is_destroyed_after_its_trigger_tiles_without_an_exception` | A selected trap destroyed after its trigger tiles (a level unload destroys objects in no set order) does not run its deselect visuals on the destroyed tiles. |
| `InputTests.Build_menu_item_is_placed_where_the_player_clicks` | Clicking a build menu category, then an item (HUD buttons, through the UI input module), then the map places the item at the clicked point. |
| `InputTests.Hovering_a_trap_after_its_trigger_tiles_are_destroyed_logs_no_exception` | Hovering a trap, and leaving it, after its trigger tiles were destroyed (a level unload destroys objects in no set order) does not show or hide the destroyed tiles. |
| `TouchTests.Tapping_a_unit_selects_it` | A tap on a soldier selects it and only it. |
| `TouchTests.Tapping_the_ground_moves_the_selected_unit_there` | With a unit selected, a tap on the ground orders it there and keeps it selected. |
| `TouchTests.One_finger_drag_pans_the_map_with_the_finger` | The map point under the finger stays under it while one finger drags, and nothing is selected. |
| `TouchTests.Pinch_zooms_and_stops_at_the_zoom_limits` | Spreading two fingers 1.5 times zooms in 1.5 times; zoom stops at CameraHolder's minZoom and maxZoom. |
| `TouchTests.Long_press_shows_what_is_under_the_finger_without_selecting_it` | Holding a finger on a unit hovers it, lifting selects nothing, and the hover goes away after its linger. |
| `TouchTests.Long_press_then_drag_selects_the_units_in_the_box` | A long press then drag selects the units inside the box and not one outside. |
| `TouchTests.Tapping_the_hud_does_not_reach_the_map` | A tap on a HUD panel neither deselects nor orders the selected unit. |
| `TouchTests.Build_item_is_placed_only_when_the_player_confirms` | In build mode a tap only moves the ghost; the toolbar's Build places the item there, Cancel leaves build mode. |
| `TouchTests.Wall_line_is_built_when_confirmed_and_dropped_when_cancelled` | A drawn wall line costs nothing until Build; Cancel drops it (Build hides, nothing paid) and keeps the tool; Build pays for every tile. |
| `TouchTests.Drawn_wall_line_survives_a_two_finger_pan_and_is_built_on_confirm` | A drawn wall line still waits for Build after a two-finger pan, and Build then pays for every tile. |
| `TouchTests.Aimed_skill_fires_at_the_tap_and_cancel_stops_aiming` | The toolbar's Cancel stops aiming a skill; a tap fires it without also ordering a move. |
| `TouchTests.Tapping_the_minimap_moves_the_view` | A tap on the minimap moves the camera. |
| `TouchTests.Mouse_takes_over_again_after_touch` | After touch, a mouse click selects again and the touch toolbar hides. |
| `PhoneUiTests.Phone_hud_fits_a_phone_in_landscape`, `..._a_foldable_cover_screen`, `..._a_foldable_inner_screen_in_landscape`, `..._in_portrait` | At 2400 x 1080 (440 dpi, cutout and gesture bar), 2520 x 1080, 2184 x 1968 and 1968 x 2184, in every state (nothing selected, a build category open, an item picked, a unit long-pressed, a unit selected, a trap with upgrades selected, an order held) the HUD's controls are inside the safe area, at least 48 dp and apart, its panels cover no control, no text is covered or touches its button's frame, and the picked item's, the held order's and the long-pressed unit's info show in the info slot. |
| `PhoneUiTests.Phone_hud_and_camera_follow_the_window_when_it_changes_shape` | With a unit selected, the window goes from a phone to a foldable's inner screen held both ways and to its cover screen: each time the HUD passes the same audit and the camera keeps the world's size per pixel. |
| `PhoneUiTests.Desktop_profile_keeps_the_hud_as_the_level_builds_it` | The desktop HUD keeps its scaler; switching to the phone profile and back leaves every HUD element where the level put it. |

Not covered yet: a full save and load to a file (`Gamesaver` writes the real `SaveFile.es3` in the user's persistent data path and ignores its `name` argument, so a test would overwrite the developer's save), paying for build menu items placed through the map editor's tools (the input test places a free item), the middle-button camera drag and wheel zoom, worker jobs, fixed traps with trap triggers, touch painting of trap triggers, and the menu scene on the phone profile.
