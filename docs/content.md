# Game content as JSON

Gameplay definitions (upgrades, research, later skills, waves, prices and unit stats) live as JSON files in `Content/` at the project root. Unity keeps what only Unity can edit well: sprites, animations, sounds, colliders, prefabs and map layout.

Why JSON and not ScriptableObjects or C#: a content change needs no recompile and no Unity editor script, the game can reload it while it runs, and a diff of a balance change is one readable line.

## Layout

```
Content/
  purchasables/<Id>.json      one upgrade, research item, build order or unlock per file; the file name is its id
  purchasable-settings.json   what each prefab offers to buy: purchasable id, action grid slot, cost, duration
```

`Content/` is outside `Assets/`, so Unity does not import it and creates no `.meta` files. The editor and the play mode tests read it from the project root. A player build gets a copy in `StreamingAssets/Content` from a build step.

## Format

- One JSON object per file. Comments (`//`, `/* */`) are allowed.
- Enums are written by name (`"Gunman"`, `"Multiply"`), never by number.
- An object whose class differs from the field's declared type (an upgrade effect, an ammo effect) names its class in `"$type"`: `{ "$type": "HealEffect", "hpToAdd": 20 }`. The class name alone, no namespace. Only subclasses of the field's declared type are accepted. A purchasable file starts with its `"$type"`: `UpgradeDef`, `EntityUpgradeDef`, `BuildOrderDef` or `UnlockDef`.
- Fields follow Unity's rules: public fields and `[SerializeField]` fields of the class. Empty strings and lists are left out of the files and read back as empty.
- A reference to another content item is its id (file name without `.json`).
- A reference to an entity prefab is its `PrefabIds` name.
- A reference to any other Unity asset (an icon, an effect prefab, a skill asset) is its path under `Assets/`: `"_ProjectGama/Prefabs/Effects/Ray.prefab"`. A sprite adds `#<sprite name>`, also when the texture holds one sprite: `"_ProjectGama/Sprites/grafika1/trap_18_preview.png#trap_18_preview"`.
- A stat change names the field as `<Type>.<field>`, for example `"Soldier.attackRange"`; the field must carry `[Upgradable]`.

## Loading and checking

Loading is strict: an unknown field, an unknown enum name, an unknown `"$type"`, a missing asset path, a dangling id or an unknown stat field fails with the file name and the JSON path of the bad value. `ContentTests` loads every file and fails on the first such error, so `tools/test.sh ContentTests` is the check after any content edit.

## Migration status

Content comes out of Odin-serialized ScriptableObjects one kind at a time. For each kind a one-time editor script writes the JSON from the assets, loads it back the way the game does and compares every field with the assets; then the game switches to the JSON and the assets are deleted.

| Content | Status |
|---|---|
| Purchasables (upgrades, research, build orders, unlocks) and what each prefab offers | done; 11 unused purchasables from `Obsolete` folders were dropped |
| Skills | not started |
| Scenario settings, encyclopedia pages, settings dictionaries | not started |
