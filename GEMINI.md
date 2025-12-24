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

# Phase 4: Systems & Roguelike Core - [COMPLETED]

*   **Enemy Death Juice:** Added a 0.1s freeze frame and explosion particles when an enemy is destroyed.
*   **Game Timer:** Implemented a persistent timer in the UI (MM:SS) with hooks for future time-based difficulty scaling.
*   **Pause Menu:** Added a functional pause menu (Escape key) with "New Game" and "Exit" capabilities.
*   **Roguelike Stats System:**
    *   **Movement:** Transitioned to acceleration-based movement for smoother control.
    *   **Combat:** Added stats for Damage, Bullet Speed, Bullet Quantity (Multishot), Bullet Size, Fire Rate, and Range.
    *   **Auto-Fire:** Implemented continuous firing when holding the mouse button.
    *   **Dynamic Bullets:** Projectiles now inherit and apply player stats (size, speed, damage).

# Phase 5: Progression & XP - [COMPLETED]

*   **Level System:** Added `LevelManager` to handle XP, levels, and scaling XP requirements per level.
*   **Automated Collection:** Implemented a "Laser Orb" XP system where enemies drop orbs that automatically fly towards and are collected by the player (Anti-Frustration design).
*   **Visual Juice:** Added Trail Renderers to XP orbs for a dynamic "homing laser" effect.

# Future Ideas (Backlog)

*   **Audio:** Add sound effects (Shoot, Explosion, Hit) and background music.
*   **Difficulty:** Increase enemy spawn rate over time using the new Timer system.
*   **Powerups:** Create collectible items that modify the new Player stats (e.g., +1 Bullet, +50% Size).
*   **Bosses:** Implement special enemy types that spawn at specific time intervals.

# Advanced Systems Design (Infinite Stacking)

Plan for the future Roguelike expansion to ensure infinite stacking of power-ups (Isaac-style) without system degradation:

*   **Modular Stats System:** Replace raw floats/ints with a `ModifiableStat` class.
    *   **Logic:** `TotalValue = (BaseValue + FlatModifiers) * Multiplier`.
    *   **Benefit:** Allows stacking 100+ items (e.g., +10% Damage) with mathematical consistency.
*   **Behavioral Injection (ScriptableObjects):**
    *   **Logic:** Power-ups are ScriptableObject assets that "inject" logic or components into the Player/Bullets.
    *   **Examples:** A "Bouncing" power-up adds a `BouncingBehavior` script to instantiated bullets.
*   **Event Hooks (Hooks/Strategy):**
    *   **Logic:** Use events like `OnShoot`, `OnHit`, or `OnSpawn` to trigger modifiers (visual changes, hats, procedural colors).
    *   **Architecture:** The Player is a "host" that doesn't need to know the specifics of the items it carries; it just triggers the hooks.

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