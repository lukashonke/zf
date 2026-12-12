# Game content as JSON

Gameplay definitions (upgrades, research, later skills, waves, prices and unit stats) live as JSON files in `Content/` at the project root. Unity keeps what only Unity can edit well: sprites, animations, sounds, colliders, prefabs and map layout.

Why JSON and not ScriptableObjects or C#: a content change needs no recompile and no Unity editor script, the game can reload it while it runs, and a diff of a balance change is one readable line.

## Layout

```
Content/
  purchasables/<Id>.json      one upgrade, research item, build order or unlock per file; the file name is its id
  purchasable-settings.json   what each prefab offers to buy: purchasable id, action grid slot, cost, duration
  skills/<Id>.json            one skill per file; the file name is its id
  build-menu.json             the build menu: categories in bar order, each with its items (what they build, placement rules)
  prices.json                 what building each prefab costs: price, sell value, build duration, whether research must unlock it
  damage.json                 damage multiplier by armor type, then attack type; armor strength constant; collision damage
  progress.json               experience needed per level; per unit prefab, the skills and entity upgrades it gets at which level
  pages/<Id>.json             one encyclopedia or popup page per file (header and sections); the file name is its id
  texts.json                  what the UI calls each prefab: name, short description, additional description
  levels/<Scene>/waves.json   what attacks the level when, where and with what; the folder name is the scene name
  continuous-attacks.json     the enemies continuous attacks spawn, per monster class
```

`prices.json` holds the only price of a prefab: every build menu item that builds it and every construction of it uses that entry, so items of the same prefab share it (the Vampire and Wood Demon attack baits build a `SkeletonBait` and cost what it costs). A prefab without an entry is free, builds at once from the menu and is never locked.

`texts.json` holds the only name and descriptions of a prefab. Hover panels, the context menu and level-up notices show the name; the context menu shows both descriptions; the build menu tooltip shows the item's `label` as its title and the prefab's short description, and only for a prefab without an entry the item's own `description`. A prefab without an entry has no title, so hovering and clicking it show nothing. A build menu item's `description` is otherwise shown only where the item is offered outside the menu: as the tooltip of a build order's action button (the Barracks soldiers) and in the room wizard.

`damage.json` gives a multiplier for each pair of the target's armor type and the attack type, as `"multipliers": { "<ArmorType>": { "<AttackType>": 0.25 } }`; a pair that is not listed is 1.

## Attack waves

`levels/<Scene>/waves.json` holds four lists. Times are seconds, on one of two clocks:

- The **scenario clock** is the time of the level's Timeline (the `PlayableDirector` on the `Level` object, which still plays the messages, environment states such as the ATTACK banner, the game events that pause continuous attacks, and the win). It starts with the level and stands while a scripted wave is alive: a wave pauses the Timeline when it spawns and resumes it when `percentKilledToMarkAsKilled` of every group is dead (or after `autoCompleteAfterSeconds`). A level without a Timeline gets a clock of its own with the same rule. Timeline clips that belong with a wave (its ATTACK banner, the pause of continuous attacks before it) must sit at the same scenario time: moving a wave in JSON does not move them.
- The **game clock** is `TimeManager`'s seconds since the level started (or its activity points), ticked once per game minute.

| List | Clock | Class | What it is |
|---|---|---|---|
| `waves` | scenario | `ScenarioAttackWave` | A scripted wave: at `at` it spawns its `spawnedGroups` and stops the clock until they are dead. `notifyAboutAttackInAdvance` shows `messageInAdvance` `preAttackNotifySeconds` before. |
| `continuousAttacks` | scenario | `ScenarioContinuousAttacks` | A window from `start` for `duration` seconds in which each setting spawns one monster of its `monsterClass` (the enemies per class are in `continuous-attacks.json`) every 60 / `countPerMinute` seconds, at a random one of its `spawns` or the window's `defaultSpawns`. `useFromToCount` moves the rate from `countPerMinuteFrom` to `countPerMinuteTo` over the window. |
| `backgroundAttacks` | `Time.time` | `ContinousAttackSettings` | Level-long continuous attacks at its `spawns`; a setting with `hasUpdateCurve` takes its rate from `curve` at `Time.time`. The in-game attacks panel changes these rates. No `spawns` turns them off. |
| `timedWaves` | game | `AttackWave` | Waves by `durationSinceStart` seconds (or activity points), once or repeated; `isWaweTemplate` ones only appear as buttons in the attacks panel. Empty in both levels. |

- Every entry of `waves` and `continuousAttacks` has an `id`, unique in the file.
- `continuous-attacks.json` lists each `monsterClass` once with the prefab ids of its `enemies`; each spawn picks one of them at random. Every class must be listed, and every enemy must be a prefab whose entity is a `Zombie` (the spawn hands it the setting's `ai`). The game reads the file once, when the first level of the session starts its continuous attacks.
- A spawn point is the `name` of an entry in the scene's `ScenarioSettings.monsterSpawnPoints` (`"zombie1"`). The points themselves stay in the scene.
- A group names each enemy by its prefab id in `"enemy"`, resolved through `Gamesystem.GetPrefabById`. `minCount` and `maxCount` are passed to `Random.Range(int, int)`, which never returns the maximum unless both are equal: write the same number twice for an exact count.
- A curve is `{ "keys": [{ "time": 0, "value": 8, "inTangent": 0.0119, "outTangent": 0.0119 }] }`, plus `inWeight`, `outWeight` and `weightedMode` for weighted keys and `preWrapMode` / `postWrapMode` when they are not `ClampForever`.
- `AttackWaveGroupBehaviourStep` fields that point at scene objects (`moveToPoint`, `wanderToPoint`, `guardTarget`, `targetToAttack`) cannot be written: a `MoveToPoint` or `WanderToPoint` step without one stays where it is, and `Guard` and `AttackTarget` need code to set them.

The level reads its file when it starts (`AttackSettings.Awake`), so an edit shows at the next start; `content.reload` only checks it. A bad file logs a `ContentException` naming the file and the JSON path of each problem and the level runs without waves. `ContentTests` checks every file without its scene (ids, times, enemy names, counts, curves); the spawn point names are checked against the scene when the level starts, which `LevelSmokeTest` does for Level1 and Level4.

Assets keep pages by id: a codex entry in Pages Settings has a `pageId`, a popup page message in a scene or timeline a `popupPageId`.

`Content/` is outside `Assets/`, so Unity does not import it and creates no `.meta` files. The editor and the play mode tests read it from the project root. A player build gets a copy in `StreamingAssets/Content` from a build step. `ContentDatabase` reads the files only through `ContentFiles` (paths relative to the content root), never with `System.IO` directly: on Android `StreamingAssets` is not a folder but part of the APK.

## Player builds

`ContentBuildStep` (editor) runs before every player build:

- It loads all content and fails the build on any content error.
- It adds `Content/` to the player's `StreamingAssets/Content`. The files go straight into the build output; nothing is copied into `Assets/`.
- A player has no AssetDatabase, so it writes the assets the content names by path into a `ContentAssetRegistry` in `Assets/ContentBuild/Resources`. A string value shaped like `dir/file.ext` or `dir/file.ext#sub` counts as an asset path; one that names no asset fails the build. The folder is deleted after the build, after a failed build too, and is git-ignored.
- The same registry lists every entity prefab under `Assets/_ProjectGama/Prefabs` (`EntityPrefabs`), from which `Gamesystem` builds its prefab lookup; the editor scans the folder instead. The player logs both counts when it first reads the registry. Any problem `PrefabTests` reports (see `CLAUDE.md`, Adding content) fails the build.

## Format

- One JSON value per file: an object, or a list for `purchasable-settings.json`, `build-menu.json`, `prices.json` and `texts.json`. Comments (`//`, `/* */`) are allowed.
- Enums are written by name (`"Gunman"`, `"Multiply"`), never by number.
- An object whose class differs from the field's declared type (an upgrade effect, an ammo effect) names its class in `"$type"`: `{ "$type": "HealEffect", "hpToAdd": 20 }`. The class name alone, no namespace. Only subclasses of the field's declared type are accepted. A purchasable file starts with its `"$type"`: `UpgradeDef`, `EntityUpgradeDef`, `BuildOrderDef` or `UnlockDef`. A skill file starts with its skill class: `AreaEffectSkillDef`, `SelfEffectSkillDef`, `ConstantBuffTargetSkillDef`, `ProjectileSkillDef`, `GenerateResourcesActiveSkillDef` or `SwitchCombatSkillDef` (in `Scripts/Content/Skills`, which also holds each skill's behaviour).
- Fields follow Unity's rules: public fields and `[SerializeField]` fields of the class.
- A missing field means the class's default: the value its field initializer gives (`public int baseSize = 24;`), or 0, false, empty for a field without one. Look at the class for it. Files are written with every field that equals that default left out, so a file shows only what differs. Missing strings and lists read back as empty, never null.
- A reference to another content item is its id (file name without `.json`): `requiresPurchased` in a purchasable, `additionalSkillCalled` in a skill, `skill` in an `AddSkillUpgradeEffect`, `skillId` and `upgradeId` in `progress.json`. A soldier prefab's `skills` list, a Unity asset, holds a skill's id in `skillId`.
- A reference to an entity prefab is its prefab id, the `prefabId` on the prefab's `Entity`. An id that no entity in a prefab (nested ones included) and no build menu item has fails to load, with the file and JSON path. The build menu is the exception: an item names the prefab it places by asset path, and its own `id` (the key of its price and texts) need not be that prefab's: the admin items called `Zombie` place zombie variants.
- A reference from one build menu item to another (a trap's `placeWallBelowItem`) is that item's `id` and means the first item with that id in the menu.
- A class of the game (`requiredStructures`) is its bare name: `"Wall"`.
- A reference to any other Unity asset (an icon, an effect prefab) is its path under `Assets/`: `"_ProjectGama/Prefabs/Effects/Ray.prefab"`. A sprite adds `#<sprite name>`, also when the texture holds one sprite: `"_ProjectGama/Sprites/grafika1/trap_18_preview.png#trap_18_preview"`.
- A cost (a price, a sell value, the cost of a purchasable offer) is an object of resource names and whole amounts, paid in the order written: `"buyCosts": { "Money": 300, "Wood": 50 }`. An unknown resource fails to load.
- A key may appear only once in an object; a repeated key fails to load.
- A stat change names the field as `<Type>.<field>`, for example `"Soldier.attackRange"`; the field must carry `[Upgradable]`.

## Loading and checking

Loading is strict: an unknown field, an unknown enum name, an unknown `"$type"`, a missing asset path, a dangling id or an unknown stat field fails with the file name and the JSON path of the bad value. `ContentTests` loads every file and fails with the list of all such errors, so `tools/test.sh ContentTests` is the check after any content edit.

## Reloading while the game runs

Edit a file in `Content/`, open the in-game console (Quantum Console) and run `content.reload`. It prints how many purchasables, skills and pages it loaded, or the same error text the tests show. If the files have an error, the content loaded before stays in use.

Reload replaces the definitions in `ContentDatabase`, so every lookup after it sees the new files. It does not touch what was already applied: an upgrade bought before keeps the stats it gave, and an entity keeps the definitions it already holds. To see a changed upgrade effect, buy it again or restart the level. Code that caches definitions can listen to `ContentDatabase.Reloaded`.

In a player build, `content.reload` reads `StreamingAssets/Content` inside the build, and asset paths resolve only to assets that were in the content at build time.

On Android `StreamingAssets` sits inside the APK (`Application.streamingAssetsPath` is a `jar:file://<apk>!/assets` URL), which `System.IO` cannot open. There `ContentFiles` reads every file under `assets/Content/` out of the APK as a zip archive at the first load and keeps them for the run, so `content.reload` there loads the same files again.

## Migration status

Content came out of the former Odin-serialized ScriptableObjects one kind at a time. For each kind a one-time editor script writes the JSON from the assets, loads it back the way the game does and compares every field with the assets; then the game switches to the JSON and the assets are deleted.

| Content | Status |
|---|---|
| Purchasables (upgrades, research, build orders, unlocks) and what each prefab offers | done; 11 unused purchasables from `Obsolete` folders were dropped |
| Build menu | done; the source was the code generator `BuildingSettings.InitDefault`, which overwrote the Build Settings asset every level start; its spawn lambdas became the `soldierType` and `horde*` fields of `SpawnBuildEntity` |
| Encyclopedia and popup pages | done; all 10 Page assets, including the 2 unused mission notices |
| Skills | done; all 14 skill assets exported, including the unused `TestProjectile` and `VanDinciSupervise_Lv1` |
| Progression | done; Progress Settings' 17 level thresholds and its one unit (Van Dinci: 7 skills, 7 upgrades) became `progress.json`; loading checks every `skillId` against `skills/` and every `upgradeId` against the `EntityUpgradeDef`s in `purchasables/` |
| Damage | done; the 180 listed armor type and attack type pairs of Damage Settings became `damage.json`, which lists only the 84 that are not 1; all 240 pairs and both constants read back equal, in the exporter and in a before/after dump in Level1 and Level4 |
| Prices | done; Price Settings overrode the build menu's own prices for the 63 items whose prefab it listed (39 of them differed) and won at runtime, so its 62 entries became `prices.json` and the menu's prices were dropped; a before/after dump of every menu item, every prefab's lock and build duration and every build order in Level1 and Level4 is identical |
| Prefab names and descriptions | done; Name Settings' 157 entries became `texts.json`, with the "TODO" texts of 59 kept; their unused preview sprites were dropped. The build menu tooltip showed an item's own `description` only for a prefab without a Name Settings entry, so 57 of its 63 descriptions were never displayed and were removed; the 6 Barracks soldiers keep theirs, which their build orders show. A dump of every prefab's title and description and every build menu and order tooltip in Level1 is identical before and after |
| Scenario settings (`ScenarioSettings` on each level's `Level` object) | done, but kept in Unity, not JSON: its monster spawn points are references to scene objects, which only the scene can hold. It is now a plain `MonoBehaviour`; spawn points are a list of named transforms, and victory conditions are Unity-serialized. |
| Attack waves | done; each level's `Level` object and its Timeline held them: the Timeline's Attack Waves track (2 clips) became `waves`, its Continuous Attacks track (3 clips) `continuousAttacks`, `AttackSettings.continousAttacks` `backgroundAttacks`, and the empty `AttackSettings.attackWaves` `timedWaves`. Clip start and duration became `at`, `start` and `duration`, rounded to the millisecond. Level1 and Level4 play the same Timeline asset, so their files start out equal. A dump of every value that decides what spawns when and where (times, enemies and their resolved prefabs, counts, radii, behaviours, rates, curves sampled at 60 points, messages, spawn point names and positions), taken from the old data and from the JSON, is identical for both levels. The two tracks were deleted from all three Timeline assets and their scripts removed. Monster houses (`MonsterHouse`, spawning defenders when damaged) and the unused `SpawnerSettings` of four spawner prefabs stay in their prefabs. |
| Prefab ids | done; the numbered `PrefabIds` enum became a string id on each prefab, with the enum value's name, so the JSON did not change. A one-time editor script recorded every number Unity had serialized (2318 values: `prefabId` in 178 prefabs and in Level1's generated trees and Spearman and Level4's treasure chests, Level1's `lockedBuilds`, Visual Settings' icon keys, the Corpse's `zombieId`, LycanSpreader's `transformToType`) and wrote the names back through Unity; no number is left in any asset. Each entity got the `category` the former id switch gave it; VodyanoyMiniBoss, which the switch missed, became a Monster, which changes no build time. A dump of every prefab's id, category, lookup, price, build time under distinct build speed multipliers, lock, texts, offers and progress, every build menu item, every purchasable, the waves with resolved prefabs and the Unity data above, taken in Level1 and Level4, is identical before and after. |
| Continuous attack enemies and entity `References` | done; the hard-coded prefab lists per monster class in `ContinousAttacksPrefabSettings` became `continuous-attacks.json`, and the 136 `References` fields that held entity prefabs were removed (code asks `Gamesystem.GetPrefab` by id; each field's prefab was the one its id returns). A dump of the prefabs each class spawns and of the prefab each game resource drops, in Level1 and Level4, is identical before and after. |
| Settings dictionaries | not started |
