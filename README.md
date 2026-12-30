# Orbital Slinger — Physics-Based 3D Tether Game

[![Orbital Slinger Gameplay](https://lewishamiltonmills.github.io/assets/tethergame.png)](https://youtu.be/rXV46qGJ5b8)

**[Watch Gameplay Demo on YouTube](https://youtu.be/rXV46qGJ5b8)**

A physics-driven 3D orbital tether game built in **Unity 6 (C# / URP)** for a university game development project. Players launch through vertical space stages, latching onto static and moving orbital anchors to build tangential velocity, navigate hazards, outrun a rising pressure wave, and reach the goal portal for timed 1–3 star ratings.

## Key Systems Implemented

- **Physics-Driven Orbital Tether (`OrbitalSlinger.cs`):**
  - Zero-gravity `Rigidbody` flight with radius-based `Physics.OverlapSphere` detection for nearby `"Anchor"` targets.
  - Visual target highlighting (default, focused, and tethered materials) and real-time `LineRenderer` tether rendering.
  - Tangential orbital velocity with radial orbit-radius error correction, acceleration while tethered, and smooth free-flight deceleration upon release.
  - Unified touch/pointer input using the Unity Input System (`Pointer.current`) with UI raycast filtering.
- **Dynamic Anchors & Hazards (`MovingAnchor.cs`, `OrbitObstacle.cs`, `PatrolObstacle.cs`, `PressureWave.cs`, `Obstacle.cs`, `LevelBoundary.cs`):**
  - Ping-pong moving anchors, orbiting obstacles, patrolling obstacles, out-of-bounds triggers, and a delayed rising pressure wave that forces continuous upward momentum.
- **Scoring, Progression & UI (`LevelScoreManager.cs`, `GoalPortal.cs`, `TimerBarUI.cs`, `LevelStarDisplay.cs`, `PauseManager.cs`, `MainMenuController.cs`):**
  - Timed 1–3 star rating thresholds persisted per level via `PlayerPrefs`.
  - Dynamic color-coded timer bar HUD (`TimerBarUI`), pause/game-over state management, level completion screen, and scene loading.
- **Camera, Trails & Audio (`CameraFollow.cs`, `TrailController.cs`, `AudioManager.cs`, `MusicManager.cs`):**
  - Smooth vertical-tracking camera (`CameraFollow`), velocity-scaled `TrailRenderer` thruster trails (`TrailController`), speed-modulated thruster audio loop, and intro/loop/outro music playback (`MusicManager`).

## Tech Stack

- **Engine:** Unity `6000.0.55f1` (Unity 6)
- **Language:** C#
- **Rendering:** Universal Render Pipeline (`URP 17.0.4`)
- **Packages:** Unity Input System (`1.14.1`), uGUI (`2.0.0`), Timeline

## Project Structure

```text
MobileGame/
├── Assets/
│   ├── Scripts/             # Core gameplay, physics, obstacles, UI, and audio C# scripts
│   └── ...                  # Scenes, prefabs, materials, audio, and art assets
├── Packages/                # Unity package manifest and lockfile
└── ProjectSettings/         # Unity project, input, graphics, and build settings
```

> **Note:** `Assets/Sci-Fi UI/_SciFi_GUISkin_/atlas.png` (64 MB) is excluded via `.gitignore` to keep the repository under GitHub's file size limits.

## Opening the Project

1. Open **Unity Hub** and install Unity **6000.0.55f1** (or compatible Unity 6 release).
2. Add the project folder via **Add project from disk** and open it in the Unity Editor.
