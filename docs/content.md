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
```

`prices.json` holds the only price of a prefab: every build menu item that builds it and every construction of it uses that entry, so items of the same prefab share it (the Vampire and Wood Demon attack baits build a `SkeletonBait` and cost what it costs). A prefab without an entry is free, builds at once from the menu and is never locked.

`damage.json` gives a multiplier for each pair of the target's armor type and the attack type, as `"multipliers": { "<ArmorType>": { "<AttackType>": 0.25 } }`; a pair that is not listed is 1.

Assets keep pages by id: a codex entry in Pages Settings has a `pageId`, a popup page message in a scene or timeline a `popupPageId`.

`Content/` is outside `Assets/`, so Unity does not import it and creates no `.meta` files. The editor and the play mode tests read it from the project root. A player build gets a copy in `StreamingAssets/Content` from a build step.

## Format

- One JSON value per file: an object, or a list for `purchasable-settings.json`, `build-menu.json` and `prices.json`. Comments (`//`, `/* */`) are allowed.
- Enums are written by name (`"Gunman"`, `"Multiply"`), never by number.
- An object whose class differs from the field's declared type (an upgrade effect, an ammo effect) names its class in `"$type"`: `{ "$type": "HealEffect", "hpToAdd": 20 }`. The class name alone, no namespace. Only subclasses of the field's declared type are accepted. A purchasable file starts with its `"$type"`: `UpgradeDef`, `EntityUpgradeDef`, `BuildOrderDef` or `UnlockDef`. A skill file starts with its skill class: `AreaEffectSkillDef`, `SelfEffectSkillDef`, `ConstantBuffTargetSkillDef`, `ProjectileSkillDef`, `GenerateResourcesActiveSkillDef` or `SwitchCombatSkillDef` (in `Scripts/Content/Skills`, which also holds each skill's behaviour).
- Fields follow Unity's rules: public fields and `[SerializeField]` fields of the class.
- A missing field means the class's default: the value its field initializer gives (`public int baseSize = 24;`), or 0, false, empty for a field without one. Look at the class for it. Files are written with every field that equals that default left out, so a file shows only what differs. Missing strings and lists read back as empty, never null.
- A reference to another content item is its id (file name without `.json`): `requiresPurchased` in a purchasable, `additionalSkillCalled` in a skill, `skill` in an `AddSkillUpgradeEffect`, `skillId` and `upgradeId` in `progress.json`. A soldier prefab's `skills` list, a Unity asset, holds a skill's id in `skillId`.
- A reference to an entity prefab is its `PrefabIds` name. The build menu is the exception: an item places one exact prefab (several zombie variants share a `PrefabIds` value), so it names the prefab by asset path.
- A reference from one build menu item to another (a trap's `placeWallBelowItem`) is that item's `PrefabIds` name and means the first item with that id in the menu.
- A class of the game (`requiredStructures`) is its bare name: `"Wall"`.
- A reference to any other Unity asset (an icon, an effect prefab) is its path under `Assets/`: `"_ProjectGama/Prefabs/Effects/Ray.prefab"`. A sprite adds `#<sprite name>`, also when the texture holds one sprite: `"_ProjectGama/Sprites/grafika1/trap_18_preview.png#trap_18_preview"`.
- A cost (a price, a sell value, the cost of a purchasable offer) is an object of resource names and whole amounts, paid in the order written: `"buyCosts": { "Money": 300, "Wood": 50 }`. An unknown resource fails to load.
- A key may appear only once in an object; a repeated key fails to load.
- A stat change names the field as `<Type>.<field>`, for example `"Soldier.attackRange"`; the field must carry `[Upgradable]`.

## Loading and checking

Loading is strict: an unknown field, an unknown enum name, an unknown `"$type"`, a missing asset path, a dangling id or an unknown stat field fails with the file name and the JSON path of the bad value. `ContentTests` loads every file and fails on the first such error, so `tools/test.sh ContentTests` is the check after any content edit.

## Migration status

Content comes out of Odin-serialized ScriptableObjects one kind at a time. For each kind a one-time editor script writes the JSON from the assets, loads it back the way the game does and compares every field with the assets; then the game switches to the JSON and the assets are deleted.

| Content | Status |
|---|---|
| Purchasables (upgrades, research, build orders, unlocks) and what each prefab offers | done; 11 unused purchasables from `Obsolete` folders were dropped |
| Build menu | done; the source was the code generator `BuildingSettings.InitDefault`, which overwrote the Build Settings asset every level start; its spawn lambdas became the `soldierType` and `horde*` fields of `SpawnBuildEntity` |
| Encyclopedia and popup pages | done; all 10 Page assets, including the 2 unused mission notices |
| Skills | done; all 14 skill assets exported, including the unused `TestProjectile` and `VanDinciSupervise_Lv1` |
| Progression | done; Progress Settings' 17 level thresholds and its one unit (Van Dinci: 7 skills, 7 upgrades) became `progress.json`; loading checks every `skillId` against `skills/` and every `upgradeId` against the `EntityUpgradeDef`s in `purchasables/` |
| Damage | done; the 180 listed armor type and attack type pairs of Damage Settings became `damage.json`, which lists only the 84 that are not 1; all 240 pairs and both constants read back equal, in the exporter and in a before/after dump in Level1 and Level4 |
| Prices | done; Price Settings overrode the build menu's own prices for the 63 items whose prefab it listed (39 of them differed) and won at runtime, so its 62 entries became `prices.json` and the menu's prices were dropped; a before/after dump of every menu item, every prefab's lock and build duration and every build order in Level1 and Level4 is identical |
| Scenario settings (`ScenarioSettings` on each level's `Level` object) | done, but kept in Unity, not JSON: its monster spawn points are references to scene objects, which only the scene can hold. It is now a plain `MonoBehaviour`; spawn points are a list of named transforms, and victory conditions are Unity-serialized. |
| Settings dictionaries | not started |
