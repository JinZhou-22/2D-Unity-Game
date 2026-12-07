# Forsaken Depths: Last Survivor

A 2D top-down survival shooter built with Unity for **CPT306 — 2D Game Development** coursework.

| | |
|---|---|
| **Author** | Jin Zhou (2251739) |
| **Engine** | Unity 2022.3.62f3 |
| **Platform** | PC (Standalone) |
| **Language** | C# |

## Overview

*Forsaken Depths: Last Survivor* is a single-player arena shooter. The player is dropped into a procedurally generated dungeon, hunted by melee and ranged enemies, and must survive long enough to eliminate the required number of targets before the timer expires.

The game contains a main menu, a tutorial panel, two playable levels, a win/lose flow, pickup items, and a persistent local leaderboard.

## Features

- **Procedural maps** — a 23 × 23 tile arena regenerated on every playthrough, with breakable and unbreakable walls.
- **Two enemy types** — melee chasers and ranged enemies that keep their distance and fire projectiles.
- **Twin-stick style combat** — move with WASD and aim/shoot toward the mouse cursor.
- **Sprint system** — a short speed burst with a cooldown, adding risk/reward to positioning.
- **Pickups** — health packs restore HP; firepower pickups temporarily increase bullet damage.
- **Health and lives** — the player has 5 HP per life and 3 lives.
- **Destructible cover** — some walls can be shot away to open new paths.
- **Local leaderboard** — results are saved with `PlayerPrefs` and ranked by score, then time.
- **Complete UI flow** — main menu, tutorial, HUD, pause, victory, defeat, and leaderboard panels.
- **Audio and volume control** — background music, shooting/hit sounds, and a persistent master-volume slider.

## Controls

| Action | Input |
|---|---|
| Move | `W` `A` `S` `D` |
| Aim / shoot | Mouse cursor + left mouse button |
| Sprint | Hold `Left Shift` while moving |
| Pause / resume | `Space` |
| Debug: print map bounds | `B` |
| Debug: print `Time.timeScale` | `Y` |
| Debug: reset `Time.timeScale` to 1 | `T` |

Sprint lasts up to **1.5 seconds** and then enters a **2.5-second cooldown**.

## How to Run

1. Install **Unity 2022.3.62f3** (or a compatible Unity 2022.3 LTS version) through Unity Hub.
2. Open the project folder in Unity Hub.
3. In the Project window, open `Assets/Scenes/MainMenu.unity`.
4. Press **Play**.

The three scenes are already registered in **Build Settings** in the correct order:

1. `Assets/Scenes/MainMenu.unity`
2. `Assets/Scenes/Level1.unity`
3. `Assets/Scenes/Level2.unity`

To build the game, use **File → Build Settings**, select the target platform, and click **Build**.

## Game Rules

- **Win condition:** defeat **10 enemies** within **60 seconds**.
- **Lose condition:** the timer reaches zero, or the player runs out of lives.
- **Lives:** the player starts with **3 lives** and **5 HP** per life. When HP reaches zero, one life is consumed and HP is refilled; losing the last life ends the run.
- **Scoring:** each defeated enemy awards **10 points**.
- **Level flow:** `MainMenu → Level1 → Level2`. The leaderboard is displayed on the victory screen in **Level2**.
- **Leaderboard:** entries are sorted by score (descending), then by completion time (ascending). The top 5 entries are shown. Data is stored locally in `PlayerPrefs` under the key `LEADERBOARD_DATA`.

## Items

| Item | Effect |
|---|---|
| Health Pack | Restores **2 HP** (not consumed at full health). |
| Firepower | Adds **+1 bullet damage** for **8 seconds**. |

Items spawn periodically, with a maximum of **3** on the map at once, and are placed away from the player and from obstacles.

## Enemies

| Enemy | Behaviour | Health | Score |
|---|---|---|---|
| Melee enemy | Chases the player, stops at close range, and attacks on a cooldown. | 3 | 10 |
| Ranged enemy | Detects the player within range, keeps a preferred distance, and fires projectiles. It can also destroy breakable walls with its shots. | 3 | 10 |

Level 2 combines both enemy types; Level 1 focuses on the melee enemy.

## Project Structure

```text
Assets/
├── Scenes/
│   ├── MainMenu.unity      # Title screen + tutorial
│   ├── Level1.unity        # First playable level
│   └── Level2.unity        # Second level with mixed enemies + leaderboard
├── Scripts/                # All C# gameplay, UI, and audio scripts
├── Prefabs/                # Player bullets, enemies, walls, pickups, hit effect
├── Sprites/                # Player, enemy, and wall sprites
├── Resources/
│   ├── Audio/              # BGM and sound effects
│   └── Background.png      # Menu/background art
├── Fonts/                  # HATTEN font + TextMesh Pro font asset
├── Sci-fi Buttons and Panels/  # Third-party sci-fi UI art
└── TextMesh Pro/           # TextMesh Pro package resources
```

## Core Systems

| System | Main scripts | Responsibility |
|---|---|---|
| Game state | `GameManager.cs`, `LevelManager.cs` | Score, win/lose conditions, timer, scene transitions. |
| Player | `PlayerMovement.cs`, `PlayerShooting.cs` | Movement, sprint, health/lives, knockback, invulnerability, pause, aiming, bullets, firepower. |
| Map | `MapGenerator.cs` | Procedural tile map, walls, safe spawn area, initial item placement. |
| Enemies | `EnemyMovement.cs`, `EnemyStrongRanged.cs`, `EnemyHealth.cs`, `EnemySpawner.cs` | Melee AI, ranged AI, health/damage, spawning and respawning. |
| Projectiles | `BulletMovement.cs`, `EnemyProjectile.cs` | Player and enemy projectile movement, collision, hit effects. |
| Items | `ItemSpawner.cs`, `PickupItem.cs`, `ItemType.cs` | Item spawning and pickup effects. |
| UI | `GameUI.cs`, `PlayerHealthBar.cs`, `EnemyHealthBar.cs`, `MainMenuUI.cs`, `LeaderboardUI.cs` | HUD, health bars, menus, end-of-level panels, leaderboard display. |
| Leaderboard | `LeaderboardManager.cs`, `ScoreEntry.cs` | Save/load, sorting, and display data for local scores. |
| Audio | `BGMPlayer.cs`, `VolumeManager.cs`, `UIVolumeSlider.cs` | Background music, global volume, and the volume slider. |
| Effects | `HitEffectAutoDestroy.cs` | Expands and fades hit-effect sprites, then destroys them. |

## Third-Party Assets

- **Sci-fi Buttons and Panels** UI asset pack (included under `Assets/Sci-fi Buttons and Panels/`).
- **HATTEN** font (included under `Assets/Fonts/`).
- **TextMesh Pro** resources and its bundled fonts, distributed with Unity.
- Background music and sound effects under `Assets/Resources/Audio/`.

Third-party assets remain subject to their original licences and terms of use.

## Academic Use

This project was created for **CPT306 — 2D Game Development** at **Xi'an Jiaotong-Liverpool University** as individual coursework. It is not intended for commercial distribution.

## Author

**Jin Zhou** — 2251739  
GitHub: [@JinZhou-22](https://github.com/JinZhou-22)
