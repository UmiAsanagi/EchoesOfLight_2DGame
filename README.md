# Echoes of Light — 2D Side-Scrolling Adventure

A 2D side-scrolling adventure built in Unity, with melee and ranged combat, NPC dialogue, checkpoints and enemies that hunt you down.

![Echoes of Light gameplay](https://umiasanagi.github.io/hasif-portfolio/images/echoes-1.png)

## ▶ Play it

- **Download (Windows):** [latest release](../../releases/latest). Unzip the file, then run `Echoes of Light.exe`.
- **itch.io:** [shibo-momotaro.itch.io/echoes-of-light](https://shibo-momotaro.itch.io/echoes-of-light)

## What I built

- **Player controller:** responsive custom movement with double jump and animator state transitions (Idle, Run, Jump, Attack).
- **Combat:** melee sword attacks, ranged projectiles and colour-coded health bars.
- **Enemy AI:** patrols with line-of-sight tracking that follow the player.
- **Progression:** checkpoint respawns, item collection and persistent unlocks.
- **Story:** NPC dialogue system with a dialogue manager.
- **Hazards:** environmental traps such as falling physics spikes.

## Screenshots

| | |
|---|---|
| ![Level](https://umiasanagi.github.io/hasif-portfolio/images/echoes-2.png) | ![Gameplay](https://umiasanagi.github.io/hasif-portfolio/images/echoes-3.png) |

## Code

The C# gameplay scripts are in [`Script/`](Script). Sprites and audio came from third-party asset packs, so they aren't included here because of their licences.

## Tech

- Unity 2022.3.61f1
- C#
- 2D Physics, Animator

## Author

**Muhammad Hasif Fikri**: [Portfolio](https://umiasanagi.github.io/hasif-portfolio/) · Solo developer
