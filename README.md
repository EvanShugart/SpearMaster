# Spear Master

A 2D platformer made in Unity (C#). You explore cave levels, throw a spear at enemies, dodge saws and fire traps, collect rubies, and find the treasure in each level to complete the quest.

Play it on itch.io: https://evanshugart.itch.io/spear-master (plays in your browser)


## Features

- **Player controller**: responsive movement with jump buffering, variable jump height (release early for a short hop), custom gravity, and a mushroom power-up that boosts jumps
- **Spear**: a throwable spear with a cooldown. It kills enemies on hit, sticks into walls and solidifies, and clangs off metal surfaces
- **Hazards and enemies**: patrolling slimes, saws and fire burners
- **Game state**: a persistent `GameManager` singleton tracks lives, health, invincibility frames, rubies and per-level completion
- **World map**: a node-based level select (`IconMove`) that tracks which level treasures you've found and locks progress until requirements are met, and remembers the last area you chose
- **Audio**: a persistent `SoundManager` singleton that switches music per scene, with a volume slider for each song
- **Tools used**: Unity 2D (Tilemap, Sprite Animation), Cinemachine, TextMeshPro

## Project structure

| Script | Purpose |
| --- | --- |
| `Player.cs` | Movement, jumping, spear throwing, player states |
| `Feet.cs` | Ground detection |
| `GameManager.cs` | Lives, health, rubies, level completion, UI updates |
| `RoomManager.cs`, `SpawnPoint.cs`, `SceneUI.cs` | Scene loading, spawning, and in-level UI |
| `IconMove.cs` | World-map level select |
| `Spear.cs` | Spear projectile behavior |
| `Slime.cs`, `Saw.cs`, `Burner.cs` | Enemies and hazards |
| `Ruby.cs`, `TreasureChestOpen.cs`, `FinalChest.cs`, `EndFlag.cs`, `Sign.cs` | Pickups, goals, and interactables |
| `SoundManager.cs` | Sound effects |
| `ButtonTransition.cs` | Menu buttons |

## About this repo

I unfortunately lost the unity project for this game. The scripts here were recovered by decompiling my own Windows build with ILSpy, then cleaned up. Because of that:

- Code comments and some local variable names from the original source are missing.
- This repo contains only the C# scripts I wrote, so it can't be opened as a complete Unity project. Mainly because it contains third-party art and assets that I don't have the rights to redistribute. You can play the complete game on itch.io.

## Credits

All code and music are my own. Sound effects are by [Kenney](https://kenney.nl) (CC0). The world map was built in the Super Mario Bros. X (SMBX) level editor.

The sprites, animations, and other art are third-party assets from free asset packs and other sources. They are not my work and are not included in this repository. They appear only in the playable build.
