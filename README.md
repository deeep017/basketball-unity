# Basketball | Aim, arc, score

A 2D basketball prototype built around aiming and launching a ball toward the hoop.

**Unity 2022.3.11f1** · **C#** · **Game development prototype**

![Gameplay preview](media/gameplay.png)

## Gameplay

**Gameplay preview** (30-second excerpt; full recording linked below)

https://github.com/user-attachments/assets/be6c4828-287a-4ac9-80bd-6d20972393a6

- [Watch gameplay recording 1](media/gameplay-1.mp4)

The recordings were captured in the Unity Editor.

## Code highlights

- **[Drag-to-shoot physics](Assets/Scripts/DragController.cs)** — Converts mouse position to world space, clamps the drag distance and applies an impulse to a Rigidbody2D when released.
- **[Trajectory preview](Assets/Scripts/Trajectory.cs)** — Places a sequence of dots using the applied force and gravity to preview the projectile arc.
- **[Game flow and scoring](Assets/Scripts/GameManager.cs)** — Coordinates game state alongside the hoop, scoring and UI scripts.

These links point to the actual implementation, making it easy to explore the mechanics in context.

## Open in Unity

1. Install Unity Hub, Unity **2022.3.11f1**, and [Git LFS](https://git-lfs.com/).
2. Run `git lfs install`, then clone this repository.
3. Add the cloned directory in Unity Hub and allow Unity to import its assets.
4. Open `Assets/Scenes/SampleScene.unity` and press Play.

## Repository layout

- `Assets/` — C# scripts, scenes, prefabs and game assets
- `Packages/` — Unity package configuration
- `ProjectSettings/` — Unity project and build settings
- `media/` — gameplay recording(s) and preview image

## Status and credits

The project is shared as a learning and portfolio prototype; behaviour and full rule coverage have not been independently verified in Unity.
> **Project note:** This is a development prototype. Review third-party asset licenses and verify individual contributions before reuse or attribution.

