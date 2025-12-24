# Project Overview

This is a **Unity** game development project named **"001- First Game"**. The project follows the **"Geometry Defender"** concept, a minimalist 2D Twin Stick Shooter.

## Game Concept: "Geometry Defender" 🛡️🔺

*   **Type:** Minimalist Twin Stick Shooter (inspired by Geometry Wars or simplified Vampire Survivors).
*   **Goal:** Survive as long as possible as a square at the center of the screen, shooting incoming triangle enemies.
*   **Key Learning Objectives:**
    *   Coordinate systems & Vectors (TargetPos - MyPos).
    *   Prefabs & Instantiation (Dynamic object creation).
    *   2D Rotation (Look at mouse).
    *   2D Physics (Rigidbody2D, Colliders).
    *   Coroutines (Timed tasks like spawning).

## Technical Stack

*   **Engine:** Unity
*   **Render Pipeline:** Universal Render Pipeline (URP)
*   **Input System:** Unity Input System (New)
*   **Key Dependencies:**
    *   **2D Tooling:** Extensive 2D support (Animation, Aseprite, PSD Importer, etc.).
    *   **Visual Scripting:** Installed.
    *   **Multiplayer:** Multiplayer Center installed.

# Roadmap: "Vibe Coding" 2D

1.  **Step 1: The Player (Rotation & Input) - [COMPLETED]**
    *   Implement `PlayerController2D`.
    *   WASD/ZQSD movement with `Rigidbody2D`.
    *   Rotate to face mouse position (Screen to World conversion).
2.  **Step 2: Shooting (Prefabs & Force) - [COMPLETED]**
    *   Create a Bullet Prefab.
    *   Instantiate bullets on click and apply force in the looking direction.
3.  **Step 3: The Enemy (Basic AI & Vectors) - [COMPLETED]**
    *   Create an Enemy Prefab (Triangle).
    *   Implement `EnemyAI` that pursues the player using vector math.
4.  **Step 4: The Manager (Spawning & Coroutines) - [COMPLETED]**
    *   Implement a `Spawner` using Coroutines to spawn enemies at intervals.

# Phase 2: Survival & Arcade Loop

1.  **Step 5: Health System (Game Over) - [COMPLETED]**
    *   Add Player Health (HP).
    *   Enemy damages Player on collision.
    *   **UI:** Heart display (Full/Empty sprites).
    *   **Feedback:** Damage Flash (Red screen effect).
    *   Restart scene on Death.
2.  **Step 6: Score System (UI) - [COMPLETED]**
    *   Add UI Text Element (TextMeshPro).
    *   Update score when Enemy dies (+10 pts).

# Phase 3: Juice & Polish (Visuals & Feel) - [COMPLETED]

*   **Camera Shake:** Added screen shake effect when enemies explode.
*   **Smooth Camera:** Camera now follows the player with a slight delay (Lerp) and is detached from the Player object.
*   **Background:** Added a tiled grid background for movement reference.
*   **Physics:** Enabled Interpolation on Player Rigidbody to fix movement jitter.

# Future Ideas (Backlog)

*   **Audio:** Add sound effects (Shoot, Explosion, Hit) and background music.
*   **Difficulty:** Increase enemy spawn rate over time.
*   **Menu:** Add a Main Menu and a Game Over screen with a "Restart" button.
*   **Visuals:** Particle effects for explosions.

# Directory Structure

*   `Assets/`: The main workspace for game content.
    *   `Scenes/`: Contains game scenes (currently `SampleScene.unity`).
    *   `Settings/`: Render pipeline and scene template settings.
    *   `InputSystem_Actions.inputactions`: Configuration for the new Input System.
*   `Packages/`: Contains `manifest.json` defining project dependencies.
*   `ProjectSettings/`: Unity editor and project-level configuration files (Audio, Physics, Quality, etc.).

# Building and Running

Since this is a Unity project, standard editor workflows apply:

1.  **Open the Project:**
    *   Launch Unity Hub.
    *   Add/Open the project directory: `/mnt/c/Users/flori/001- First Game`.
2.  **Run in Editor:**
    *   Open `Assets/Scenes/SampleScene.unity`.
    *   Press the **Play** button in the Unity Editor toolbar.
3.  **Build:**
    *   Go to **File > Build Settings**.
    *   Select the target platform.
    *   Click **Build** or **Build and Run**.

# Development Conventions

*   **Input:** Use the `InputSystem` package. Refer to `Assets/InputSystem_Actions.inputactions` for action mappings.
*   **Rendering:** Ensure assets and materials are compatible with **URP**.
*   **2D Focus:** The project has numerous 2D packages installed, suggesting a 2D game architecture.
