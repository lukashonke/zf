# zf

Top-down 2D base-defense game in Unity. The player builds walls, doors, traps and rooms on a tilemap, hires soldiers and workers, gathers resources (wood, stone, iron, food, corpses, ammo) and survives attack waves of zombies, werewolves, skeletons, vampires and wood demons. Single developer, revived in December 2026 after a 2022 pause.

## Stack

- Unity 6000.7.0f1 (6.7 LTS, Apple silicon), migrated from 2020.3 in December 2026. Built-in Render Pipeline, uGUI + TextMesh Pro (TMP lives in `com.unity.ugui`).
- Input System package (`com.unity.inputsystem`). Every game binding is an action in `Scripts/Common/GameInput.cs` (defined in code, one action map). Game code reads the pointer (clicks, position, Escape, Ctrl) through `Common/GamePointer`, which forwards to those actions for the mouse and to `TouchControls` for touch, and keyboard-only actions from `GameInput` directly; never `UnityEngine.Input` or a device. The UI uses `InputSystemUIInputModule` with the package's default UI actions. Active Input Handling is Both because vendor scripts still read the legacy `Input` at runtime (Modern UI Pack's `TooltipManager` in the map editor UI, Quantum Console's window dragging, the FPS counter's circle gesture).
- Unity serialization only (Odin was removed in December 2026). Polymorphic fields carry `[SerializeReference]` (`Character.selectedAmmoEffect`, trap and building effects), maps are `Util/SerializableDictionary`. Fields Unity cannot serialize (`Dictionary`, `HashSet`, nullables, abstract types without `[SerializeReference]`) are runtime state: they start from their initializer on every load.
- A* Pathfinding Project 4.3.47 in `Assets/AstarPathfindingProject`. Save games use Easy Save 3 plus Newtonsoft.Json (`[JsonProperty]` on entity fields, see `Gamesaver`).
- Map generation uses InsaneScatterbrain MapGraph (`Assets/Plugins/InsaneScatterbrain`, graphs in `Assets/_ProjectGama/MapGraphs`).

## Layout

All game code is in `Assets/_ProjectGama/Scripts`; everything else under `Assets/` is vendor content.

- `Mono/`: MonoBehaviours. Managers at the top level, `Entities/` (the class hierarchy below), `Rooms/`, `Scenarios/` (per-level settings and the attack wave runner), `MapEditors/` + `Building/` (player build/upgrade tools), `Actions/` (context-menu orders), `UI/`.
- `Data/`: plain serialized classes: `Ai/` (modules, activities, worker orchestrators), `AmmoEffects/`, `Effects/` (buffs, debuffs, damage over time), `DamageModifiers/`.
- `Scriptable/`: settings ScriptableObjects; `Upgrade/` keeps the stat changes and upgrade effects purchasables use.
- `Content/`: loading of the JSON game content in `<project>/Content` (`ContentDatabase`) and its definition classes.
- `Common/`: enums and constants (`PrefabIds`, the prefab ids code names; `Pools`, `Team`, `SoldierType`, ...). `Util/`, `Extensions/`: helpers (`Utils` is the 1700-line grab bag).
- `Timeline/`: custom Timeline tracks (messages, environment state, game events). Attack waves are not on the Timeline: they are `Content/levels/<scene>/waves.json`.
- `Editor/`: the Prefab Spawner window (`Gama/Prefab Spawner...`: pick a `PrefabSpawners/` group, then click in the Scene view to place or delete prefabs), the `MapgenSceneSettings` inspector buttons and the content build step. One-off inspector actions are `[ContextMenu]` items in the component's menu.
- Data assets: `Assets/_ProjectGama/Settings/{Gameplay,System,MapGen}` (settings SOs, including `System/References.asset`), `Prefabs/` (by kind: Soldiers, Enemies, Traps, Structures, Projectiles, Purchasables, Skills, ...), `PrefabSpawners/` (editor placement groups).
- `Obsolete/` folders and `Data/Upgrades/` (71 code-defined `Upgrade` subclasses) look dead: nothing instantiates them; live upgrades are assets (see below). Do not extend them.

## Runtime architecture

- `Gamesystem` (`Mono/Gamesystem.cs`) is the hub singleton: `Gamesystem.Instance`, static `Gamesystem.References` (the assets that are not entity prefabs: icons, materials, tiles, effects, projectiles). It is `[ExecuteInEditMode]`; `OnEnable` finds managers and tilemaps by GameObject name (`GameObject.Find("Gamestatus")`, `"Structures"`, `"Level"`, ...), so renaming scene objects breaks it. It holds every settings SO, builds the prefab-by-id lookup in `OnEnable` from every entity prefab (`Content/EntityPrefabs`), and spawns entities. Code that needs a specific entity prefab asks `Gamesystem.Instance.GetPrefab(PrefabIds.X)`, which throws when no prefab has the id.
- Other singletons: `Gamestatus` (resources, storage, activity points, UI status), `GameobjectHolder` (registry of all live entities by type and id), `Gamesaver`. `TimeManager` is reached via `Gamesystem.Instance.timeManager`; it advances game time (144 game seconds per real second, from 06:00) and ticks `AttackSettings` and `ZombieHole`s once per game minute.
- Spawn entities with `Gamesystem.CreateObject(prefab, ..., register: true)`, which assigns the entity id and registers it with `Gamestatus` and `GameobjectHolder`. Projectiles and hit effects are pooled instead: `PoolManager.Pools[Pools.Projectiles|Pools.Effects].Spawn/Despawn` (PathologicalGames PoolManager).
- Level scenes carry a `Level` object with `ScenarioSettings` (named monster spawn points, victory and lose conditions), a `PlayableDirector` playing the level's Timeline, `AttackSettings`, `StartSettings` (prebuilt rooms/upgrades) and `MapgenSceneSettings`. `AttackSettings` runs the attack waves of `Content/levels/<scene>/waves.json` (`docs/content.md`): it reads the file at level start, and a scripted wave pauses the Timeline until it is killed.

## Entity hierarchy

`Entity : MonoBehaviour` (hp, armor, `prefabId`, `category`, `team`, upgrades, sounds; 2500 lines) is the base of everything that lives in the world.

`prefabId` is a string set on each prefab (`"Leshy"`); saves, `Content/` and `Gamesystem.GetPrefabById` name the prefab by it, and `PrefabIds` holds constants only for the ids code compares against. `category` (`EntityCategory`: Worker, Soldier, Trap, Wall, Building, Monster, Bait or Unknown) decides which build speed upgrade applies. Ids were a numbered enum until December 2026: saves from then hold the number, which `LegacyPrefabIds` maps to the id. That table is frozen.

- `Character : Entity`: AI (`BaseAi` + `AiModule`s), movement, skills, effects, `selectedAmmoEffect`.
  - `Player : Character` means a player-team unit, not the human: `Soldier` (combat chosen in `Awake` by `SoldierType`) and `Worker` (driven by `Data/Ai/Orchestrator`).
  - `Zombie : Character` is every enemy monster; `ZombieBait : Character`.
  - `Trap : Character` (traps are characters, with AI and attack targets) -> `ReloadingTrap` -> `ShootingTrap` -> `GunTrap`, `ArrowTrap`, `StunTrap`, ...
- `Structure : Entity`: walls, doors, storage, buildings (`Structures/Buildings`), `StationaryTrap` (mud, wall spikes).
- `NaturalObject` (trees, rocks, bushes), `Resource` (carried items), `Projectile`.

## Combat, effects, skills, upgrades

- Combat behaviour is a plain `CharacterCombat` object (`Entities/Characters/Combat`): `ShootingSoldierCombat`, `GenericMeleeCombat`, `KnightCombat`, `SpearmanCombat`, `HybridCharacterCombat` (switches between several).
- `BaseAmmoEffect` subclasses (`Data/AmmoEffects`) hook damage calculation, projectile hit and melee hit; soldiers and traps hold theirs in `Character.selectedAmmoEffect` (`[SerializeReference]`, it also names the projectile prefab); skills and upgrade effects define theirs in the JSON content.
- Skills are JSON files in `Content/skills` (see `docs/content.md`) loaded as `SkillDef` subclasses (`Scripts/Content/Skills`, data and behaviour); each unit gets its own `EntitySkill` through `SkillSystem.CreateEntitySkill(entity, skillId, ...)`.
- Upgrades, research, build orders and unlocks are JSON files in `Content/purchasables` (see `docs/content.md`) loaded as `PurchasableDef` subclasses (`Scripts/Content/Purchasables.cs`); `Content/purchasable-settings.json` lists what each prefab offers. Entities and `Gamestatus` keep owned upgrades as ids (the file name). `StatChange` modifies fields marked `[Upgradable]` by reflection and names them as `"Class.field"` in the JSON, so renaming such a field breaks loading of the content that uses it.
- Prices live in `Content/prices.json`, one entry per prefab id (price, sell value, build duration, whether research must unlock it); every build menu item and construction of that prefab uses it. How each attack type fares against each armor type, the armor strength constant and collision damage live in `Content/damage.json`. The experience each level needs and the skills and upgrades a unit gets at each level live in `Content/progress.json`. The build menu is `Content/build-menu.json` (`docs/content.md`); `BuildingSettings.LoadMenu` gives each level a fresh copy, priced from `prices.json`. What the UI calls a prefab (name, short and additional description: hover panel, context menu, build menu tooltip) lives in `Content/texts.json`, one entry per prefab id; a build menu item's own `description` shows only as the tooltip of a build order that offers the item, and in the build menu for a prefab without an entry.

## Map generation

A MapGraph `ScriptGraphRunner` paints the `MapGen` tilemap; `MapGenUtils.ProcessTilemap` replaces its tiles with prefabs per `MapGenSettings` into `World_Generated`. Both are run from buttons on `MapgenSceneSettings` or on start when its flags are set.

## Adding content (soldier, enemy, trap, structure)

1. Create the prefab under `Assets/_ProjectGama/Prefabs` (via an editor script, see Hard rules), usually as a copy of a similar one, with the matching `Entity` subclass. Give its `Entity` a new `prefabId` (a name no other prefab has, never one a removed prefab had: saves store it) and the `category` of its kind. A copy keeps the original's id until you change it, and save/load would turn it into the original. For new behaviour subclass the nearest existing class (`ShootingTrap`, `Soldier` + a `SoldierType` and `CharacterCombat`, `Zombie`).
2. Nothing to register in code: `EntityPrefabs` finds every prefab under `Prefabs/` with an `Entity` on it or a child, `Gamesystem.GetPrefabById` (save/load, waves, map gen) looks them up by id, and `ContentBuildStep` puts the list into player builds. Add a `PrefabIds` constant only if code names the id (`GetPrefab`, comparisons).
3. Register the name and descriptions in `Content/texts.json`, the price in `Content/prices.json`, the build menu entry in `Content/build-menu.json` and its purchasables in `Content/purchasable-settings.json`, all under the new id; an enemy that continuous attacks should spawn goes into its monster class in `Content/continuous-attacks.json`; add a `PrefabSpawners` entry if it should be placeable in the editor. Content that names an id no prefab and no build menu item has fails to load (`tools/test.sh ContentTests`). `tools/test.sh PrefabTests` checks the prefabs: only projectiles may leave `prefabId` empty, no two prefabs share one, the lookup returns each, each soldier, worker, trap, monster, bait, wall and door has the category of its class, and every prefab with a category has texts. Player builds fail on the same problems.

## Scenes

`Level4` (called `PoC2_current` until January 2022) is the full level and the one most development happened on; `Level1` is a cut-down first mission made from it. Both keep mountains and trees as marker tiles in the `MapGen` tilemap and turn them into objects at start (`MapgenSceneSettings.processOnStart` on `System/Level`). The build (`ProjectSettings/EditorBuildSettings.asset`) is `Menu` (index 0, the game starts there), `Level1` and `Level4`. The menu's buttons call `MenuHandler.LoadLevel` with a scene name, so reordering the build list cannot break them; a new level needs a build entry and a button. `-level <scene>` on the command line skips the menu once (players and batch runs). Nothing returns from a level to the menu. `PoC2`, `PoC2_DEF`, `PoC2_current_backup` and `GraphicsAndAnimationsShowcase` are older prototypes and showcases outside the build.

## Assemblies and vendor code

- Game code compiles into `Assembly-CSharp` (no asmdef). Vendor scripts sit in `Assets/Plugins` and `Assets/Standard Assets` (firstpass; Mad Compile Time Optimizer moved the scripts of the `Assets/<Vendor>` art packages there) or in their own asmdefs (A*, InsaneScatterbrain, Shapes, Quantum Console, CFXR, AFPSCounter).
- Tests live in `Assets/Tests/PlayMode` (asmdef `Zf.PlayModeTests`). An asmdef cannot reference `Assembly-CSharp`, so tests reach the game only through the test seam: `Zf.TestBridge` (`Assets/_ProjectGama/TestBridge`, auto-referenced, no references) declares `IGameDriver` in plain types, and `Scripts/Testing/GameDriver.cs` implements it in `Assembly-CSharp` and registers itself on play mode entry. Details: `docs/testing.md`.
- Vendor code: everything outside `Assets/_ProjectGama` and `Assets/Tests`. Change it only as far as a fix needs.

## Conventions and gotchas

- Namespaces mirror folders as `Assets._ProjectGama.Scripts.<Folder>`; some newer files use `_ProjectGama.Scripts.<Folder>`. Follow the file's neighbours. Public fields are camelCase; inspectors are Unity's default ones (`[Tooltip]`, `[HideInInspector]`, `[ContextMenu]`).
- Logging is plain `Debug.Log/LogWarning/LogError`; there is no wrapper.
- `Entity` and `Room` define their own `long GetEntityId()` (the game's entity id), declared `new` because it hides Unity 6's `Object.GetEntityId()`. On any other `UnityEngine.Object` the same call returns Unity's `EntityId`.
- Query 2D physics into a buffer with `Physics2D.OverlapCircle/Linecast/BoxCast(..., Utils.LegacyContactFilter(layerMask), buffer)`; the `*NonAlloc` variants are deprecated.
- Newtonsoft.Json comes from the `com.unity.nuget.newtonsoft-json` package, whose AOT build works under IL2CPP. Do not add a Newtonsoft DLL to `Assets/`: it overrides the package in players, and the full .NET build fails every deserialization there with "Operation is not supported on this platform", while the editor and tests still pass.
- Unity serializes a field name once per class hierarchy. A subclass field named like a base-class field (`effects` on a trap vs `Entity.effects`) logs "The same field name is serialized multiple times" and its data is undefined: give it its own name, with `[FormerlySerializedAs]` when it held data.
- `Entity.attackers` is a `List` in the editor and a `HashSet` in players (`#if UNITY_EDITOR`).
- A level must leave nothing behind when it unloads. Everything sits under the `System` root, so one `DontDestroyOnLoad(transform.root)` in a plugin keeps the whole level alive (the FPS counter's `keepAlive` did). Symptoms: "There are 2 event systems", two `AstarPath`s, exceptions every frame after a second level load.
- When code destroys a component, clear every field and flag that points at it in the same place (`Character` death does this for `gamaPath` / `hasGamaPath`). The Unity 6 editor turns a reference to a destroyed object into a real null when it serializes the owner (always on leaving play mode), so a later `flag && component.Method()` throws instead of quietly doing nothing.
- A `Library` copied from another checkout can hold stale script imports for asmdef plugins (their components then act as missing scripts and silently do nothing). If behaviour differs between checkouts, reimport the plugin folder or rebuild `Library`.

## Hard rules

- Change `.unity`, `.prefab`, `.asset`, `.meta`, `ProjectSettings/*.asset` and `Packages/manifest.json` only through Unity: editor scripts using `PrefabUtility` / `EditorSceneManager` / `AssetDatabase`, run via `-executeMethod` or the Unity CLI. Never hand-edit them.
- Never write into `Library/`, `Temp/`, `Logs/` or the generated `.csproj` / `.sln`.
- Add `[FormerlySerializedAs("old")]` when renaming a serialized field (and check `[Upgradable]` / `[JsonProperty]` users).
- Runtime code references `UnityEditor` only inside `#if UNITY_EDITOR` or an `Editor` folder.

## Verification ladder

Claim only what the highest rung you reached proves.

1. Compile: `/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath <project> -logFile <log>`, then grep the log for `error CS[0-9]+`.
2. Tests: `tools/test.sh [filter]` runs the play mode suite in batch mode (about 2 minutes; the filter is a `-testFilter` regex such as `CombatTests`) and prints total / passed / failed with each failure's message. It exits non-zero on compile errors, a missing or unparsable result XML or any failed test, and warns about tracked files the run modified. The suite: `LevelSmokeTest` (Level1 and Level4 run 60 s without an exception) and gameplay tests that assert on game state through the seam. Running Unity by hand: never combine `-quit` with `-runTests`, and take the verdict from the NUnit XML.
3. Look at the frames the smoke test writes: `Logs/smoke-<Level>.png`, exceptions in `Logs/smoke-<Level>-exceptions.txt`.
4. Player build (IL2CPP, about 15 minutes the first time): the same binary with `-batchmode -quit -buildTarget StandaloneOSX -buildOSXUniversalPlayer <out>/zf.app -logFile <log>`; the log must contain `Build Finished, Result: Success.` Run `<out>/zf.app/Contents/MacOS/ProjectGama -batchmode -logFile <log>` (it stays in the menu; add `-level Level1` or `-level Level4` to play a level) for a minute and check that log for exceptions. Needed only for changes that can behave differently outside the editor (`#if UNITY_EDITOR`, reflection, stripping).
5. Look at the running game yourself (play mode screenshot, below) for anything visual. Tests drive mouse and keyboard through `SimulatedInput` and touch through `SimulatedTouch` (virtual devices fed through the Input System, see `docs/testing.md`); snippets drive the game through `IGameDriver`. Ask the human to judge how controls feel (camera drag and zoom speed, pinch, long-press timing).

Batch mode cannot open the project while a GUI editor has it open, and `unity test` refuses for the same reason. Against a running editor use the Unity CLI from the project root:

- `unity status`: the editor must be listed as `ready`.
- `unity recompile .`: prints one row per compile error; an empty table means a clean compile.
- `unity command test run --mode playmode --async-tests true`, then poll `unity command test status` until `status: completed` and read its `summary` and `results`. A scene left modified (any earlier play mode run does that) makes the run stop at a "Scene(s) Have Been Modified" dialog that only a human can answer: reopen the scene first, or run `tools/test.sh` on an APFS clone of the project instead.
- Start and stop an editor yourself: `unity open . --until-ready`, `unity close .` (close discards unsaved scene changes; play mode alone marks the scene dirty). Close it before `tools/test.sh`.
- See the game: `unity command scene open --path _ProjectGama/Scenes/Level1`, `unity command editor.playmode start`, wait about 20 s, `unity command capture game_view --output-path <png outside the repo>`, read the PNG, `unity command editor.playmode stop`. The level starts under a mission intro window; close it by invoking the active `CloseButton`'s `onClick`.
- Read or change live state with `unity command script eval --file <.cs outside Assets/>`; `Zf.TestBridge.GameBridge.Driver` is available there in play mode. The `unity-pipeline` skill covers the rest of `unity command`.
- `unity command console status` must report `consoleErrors: 0`. One error at editor start, "Insecure connection not allowed" from the A* update checker, is expected.

## Android

- `tools/build-android.sh [--development] [--install]` builds `Builds/Android/zf.apk` (git-ignored; `ZF_APK` overrides) in batch mode and prints the APK path and a PASS / FAIL verdict; the log is `Builds/Android/build.log`. It runs `AndroidBuild.BuildFromCommandLine` (`Scripts/Editor/AndroidBuild.cs`, also `Gama/Android/...` in the editor menu), which first applies the Android player settings: package `com.projectgama.zf`, IL2CPP, ARM64 only, API 26+, a resizable activity with landscape either way up in the manifest, signed with the debug keystore. A build takes about 5 minutes once the `Library` is on Android; the first one switches the worktree's `Library` to Android and reimports. `-buildTarget StandaloneOSX` switches back.
- Android copies the desktop's compiler defines, .NET profile (.NET Framework) and stripping level from Standalone on every build, so code compiles alike on both. Under the default .NET Standard profile, `using System.Runtime.Remoting...` or `using System.Net.Configuration` (IDE auto-imports) do not compile.
- Keep shaders that no material in the build uses out of `Resources/` folders. An Android build hung on `AllIn1SpriteShaderLight` (57 `shader_feature`s, in `Resources/`, used only by a demo material): Unity enumerated every keyword combination in batches of a million variants and never finished. It and `AllIn1SpriteShaderScrollView` now live in `AllIn1SpriteShader/Shaders/`. The symptom is a build log that stops after `Compiling shader "<name>"` while Unity runs at 100% CPU.
- Install and run: `adb install -r Builds/Android/zf.apk`, `adb shell am start -n com.projectgama.zf/com.unity3d.player.UnityPlayerActivity`. The game opens in the menu; tap a level (`adb shell input tap <x> <y>`). Logs: `adb logcat -s Unity`; a frame: `adb exec-out screencap -p > <png>`.
- Emulator: the AVD `hcv-phone` (arm64, API 34) runs the build only with `-gpu swiftshader_indirect`, which offers OpenGL ES 3.1. The default host GPU mode on this Mac offers ES 3.0 and Vulkan through lavapipe; Unity then warns "Your device does not match the hardware requirements" and stops with "Unable to initialize the Unity Engine Graphics API". A screen that went to sleep shows a black frame with a paused player: `adb shell input keyevent KEYCODE_WAKEUP` first.
- `StreamingAssets` is inside the APK on Android, so `System.IO` cannot read it: content goes through `ContentFiles` (`docs/content.md`). Saves (`Application.persistentDataPath`) are ordinary files.
- `MobilePlayerSettings` sets 60 fps and keeps the screen on in mobile players (they default to 30 fps). On Android it also allows portrait on a large screen (smallest width 600 dp or more: a foldable's inner display, a tablet) and re-decides on every configuration change (fold, unfold), so the game fills a nearly square display either way it is held; a phone-sized screen stays landscape.
- The activity is resizable (`AndroidBuild.ApplyPlayerSettings`): the game fills any window (foldable cover and inner displays, split screen) and follows fold, unfold and rotation without a restart. A non-resizable, orientation-locked activity is letterboxed on large screens and keeps the size of the display it started on. Check the built manifest with `aapt2 dump xmltree --file AndroidManifest.xml Builds/Android/zf.apk` (aapt2 is under the editor's `PlaybackEngines/AndroidPlayer/SDK/build-tools/`). The app category is Game, which exempts it from Android 16 ignoring orientation on large screens; `adb emu rotate` rotates the emulator.

## Touch and phone UI

- `Mono/TouchInput/TouchControls` (added to every level's System root at load, execution order -2000) turns touches into `GamePointer` clicks the game's mouse code handles: a tap is a left click, or a right click (an order) when units are selected and the tap is not on a selectable unit; one finger pans, two fingers pan and pinch zoom (`CameraMovement.MoveByTouch`); a long press (0.45 s) shows the hover info, and a long press then drag box-selects (or lays out a formation for selected units). Touches that start on the HUD stay on the HUD (`Gamesystem.MouseOverUi` is true for them; the minimap reads `GamePointer.UiTouchHeld` itself). The pointer source switches back to the mouse when the mouse moves.
- Build mode, aiming and trap triggers use one finger for the tool (ghost, line or area drag, aim, trigger paint) and two fingers to pan. `TouchToolbar` (a canvas built in code, a column in the bottom right corner with the first button lowest, framed like the build category buttons, shown only while touch is in use) builds, cancels, rotates, erases, fires or cancels an aimed skill, and offers Deselect, Add (Ctrl) and Target (the next tap is a right click). A drawn line or area waits for Build and survives a two-finger pan or pinch; a new one-finger drag replaces it only once the finger moves past the slop or lifts. Toolbar clicks are queued until the finger is off the toolbar.
- `Mono/UI/UiProfile` decides the UI profile: phone on mobile players, or forced by `-ui-profile phone -ui-dpi <n>` on the command line or `IGameDriver.SetUiProfile` in tests. `PhoneUi` (added to every scene at load) applies it: screen-space canvases go to ConstantPixelSize at 0.8 dp per unit (2.2 at 440 dpi, so a 60-unit button is 48 dp), the EventSystem's drag threshold to 2.5 mm, and on levels `PhoneHudLayout` lays out the HUD inside `Screen.safeArea` for any window shape (a phone is about 1090 x 490 units, a foldable's inner screen about 1040 x 940) and hides developer UI (debug toggles, Attacks, Quick Menu, Admin build categories). The top edge holds the resources (wrapped into rows), the level state under them, the time controls and danger level at the right. The bottom edge holds, left to right, the minimap with Codex / Research above it, the info slot, the build categories and items, the selection's orders and the toolbar's column. The info slot is the one place for "what is this": the selected entity's card, or in its place the tooltip of a build item held or picked, an order held or a long-pressed map entity (an upgrade's tooltip covers the card's description); a card that does not fit beside the orders at 0.8 scale moves into a row above the bottom row when it is larger there. Whatever the slot shows is as high as its text needs (the desktop's card and tooltips have fixed, mostly empty heights), docked to the bottom edge, and stays under the build mode hint and the room wizard, which sit under the top bar. The card's controls are sized to 48 dp at whatever scale it is drawn, their labels kept clear of the frames. `PhoneUi` applies the whole layout again when the screen size, safe area or density changes (fold, unfold, rotation, split screen). The layout is code applied at runtime, not prefab data, because Level1 overrides about 450 HUD values on its MapEditor instance; everything it changes is recorded and put back when the profile goes back to desktop, so the desktop HUD never changes. When you move or add a HUD panel, run `PhoneUiTests` and read its screenshots `Logs/phone-<shape>-<state>.png`.
- On a phone the camera starts at `CameraMovement.phoneInitialZoom` (5) for a screen 2.45 inches high, further out on a taller one, so units are the same size on every screen; when the window changes height it keeps the world's size per pixel, so unfolding shows more of the map. IMGUI messages (`GamespaceCanvas.OnGUI`) scale with the profile.

## Adding a test for a new feature

Every new feature gets a play mode test that asserts on game state. Full guide and gotchas: `docs/testing.md`.

1. If the test must do or observe something `IGameDriver` lacks, add one member to `Assets/_ProjectGama/TestBridge/GameBridge.cs` (plain types; game enums as their value names) and implement it in `Scripts/Testing/GameDriver.cs` through the game's own code path.
2. Add a `[UnityTest]` to the fixture of that system in `Assets/Tests/PlayMode`, or a new `<System>Tests : ArenaTest`. Each test gets a fresh, quiet Level1 (no waves, spawners, units or traps) at 4x speed.
3. Spawn near `At(x, y)`, act through `Game`, wait with `SimulateUntil(condition, simulatedSeconds, message)`, assert on `Game.Get(id)` and friends. Touch `Game` before the first `yield`.
4. Break the behaviour, run `tools/test.sh <Fixture>`, check it fails with a message that names the cause, restore. Then run the whole suite.

```csharp
public class TrapTests : ArenaTest
{
    [UnityTest]
    public IEnumerator Rotating_gun_trap_damages_an_enemy()
    {
        Game.RevealMap(); // traps only shoot enemies revealed from the fog of war
        var trap = Game.Spawn("RotatingGunTrap", At(-1, 0));
        var enemy = Game.Spawn("ShootingTarget", At(2, 0));
        yield return null;
        var hp = Game.Get(enemy).Hp;

        yield return SimulateUntil(() => Game.Get(enemy).Hp < hp, 20f, () => $"No damage: {Game.Get(trap)}");
        Assert.That(Game.DamagedBy(enemy), Has.Member(trap));
    }
}
```

## Git

- Commit simple changes directly to master. For complex work, or when several agents work in parallel, use a branch in a git worktree and open a draft PR so it gets reviewed. A worktree needs its own `Library`: clone it with `cp -c -R` (APFS copy-on-write) while no editor is open.
- A play mode run creates `Assets/InitTestScene*.unity` while it runs (git-ignored). If a run leaves tracked files modified, find out why before committing them: Unity re-saves assets it upgrades, plugins rewrite their own settings. Easy Save lists assembly names in `ES3Defaults.asset` (sorted, by our patch in `ES3Postprocessor`, so a run leaves it alone): after adding, removing or renaming an asmdef, commit that file's change with it.

## Known open issues

- `PoC2`, `PoC2_DEF` and `PoC2_current_backup` no longer open cleanly: `Gamesystem.Awake` throws and gizmos then log `MissingReferenceException` for a destroyed `Tilemap` on every repaint.
