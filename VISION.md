# Vision

Where the game is going. `CLAUDE.md` describes how the code works today; this file describes what the game should become. Written down on 2026-12-11 from the author's brief; no design work has been done on it yet.

## The pitch

A base-defense game built on real-time strategy economy mechanics. The player plays it like Age of Empires: workers gather resources, the player builds buildings, trains soldiers and researches upgrades. But the main goal is defense, not conquest: the base has to survive the attacks of monster waves.

The defense uses the mechanics the game already has: walls, doors, traps, rooms, soldiers with different combat styles, and upgrades.

The map is large. The player can lead soldiers out of the base to take over places on the map, or rather to raid them for resources, and at the same time has to keep the base defended. Every soldier who is out on a raid is a soldier who is not on the walls. That tension is the core of the game.

## Pillars

1. **Defense first.** Building and holding defenses is the main activity and the main source of fun. Every other system feeds it.
2. **RTS economy.** Workers, resource gathering, buildings, soldier training, upgrades and research, in the spirit of Age of Empires.
3. **A large map to go out into.** Expeditions leave the base to raid resources and capture places. They are a risk the player chooses to take, not a separate game mode.

## Where the game is today (December 2026)

- Started in 2020, mostly built in 2021, paused in 2022, revived in December 2026.
- The mechanics exist: building on the tilemap, traps (about 20 kinds), soldiers (Bowman, Gunman, Machinegun, Spearman, Knight, Scientist, VanDinci the hero), workers, resources (wood, stone, iron, food, corpses, ammo), research and upgrades, attack waves of zombies, skeletons, werewolves, vampires, wood demons and water demons, and a procedural map generator.
- Content is thin: two playable levels (`Level1`, `Level4`), the rest are prototypes.
- The main menu flow is broken (see `CLAUDE.md`, Known open issues).

## What is missing

- **Refinement.** The UI looks rough. The game lacks the details that make it feel finished: feedback, polish, readability, sound and visual effects where they matter.
- **Content.** More levels, more enemy variety and wave design, a progression across levels.
- **The direction above.** The large map and the expeditions out of the base do not exist yet. Today the game is defense in place.

## Open questions

Not decided yet; to be designed when the work starts.

- What the player gains by going out: resources only, or also captured places (outposts, mines) that then have to be defended too?
- Is the map one long session (a campaign map) or a set of separate levels?
- How the attack waves react to the player's expeditions (for example, attacks while the army is away).
