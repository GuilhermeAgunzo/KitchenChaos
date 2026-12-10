# 🍳 Kitchen Chaos

> **Status:** Work in Progress — core gameplay, menus, and options are playable; final polish up next.

An Overcooked-style 3D cooking game built with **Unity 6** and **C#**. This project is a hands-on refresher on Unity game development, focusing on clean code, modular gameplay systems, and modern Unity architecture.

<!-- TODO: Add gameplay GIFs or screenshots -->

---

## 🛠️ Tech Stack

- **Engine:** Unity 6 (`6000.6.7f1`)
- **Language:** C#
- **Input:** Unity Input System (`PlayerInputActions`)
- **Visuals:** Shader Graph, World-Space & Screen-Space UI

---

## 📋 Features & Progress

### Implemented
- [x] **Player Movement & Animation** — 3D character movement, collision handling, animated state transitions, and footstep audio (`Player`, `PlayerAnimator`, `PlayerSounds`)
- [x] **Counter Interaction System** — Modular `BaseCounter` hierarchy with selection highlights (`ClearCounter`, `ContainerCounter`, `CuttingCounter`, `StoveCounter`, `PlatesCounter`, `TrashCounter`, `DeliveryCounter`)
- [x] **Ingredient Prep Mechanics** — Cutting ingredients with progress tracking (`CuttingCounter`, `ProgressBarUI`)
- [x] **Cooking & Burning State Machine** — Frying and burning logic with timed state transitions and sizzling audio (`StoveCounter`, `StoveCounterSound`)
- [x] **Plating System** — Assembling multi-ingredient dishes on plates with dynamic 3D visuals and world-space ingredient icons (`PlateKitchenObject`, `PlateCompleteVisual`, `PlateIconsUI`)
- [x] **Delivery & Order Management** — Timed recipe queue, dish validation, and live order UI (`DeliveryManager`, `DeliveryCounter`, `DeliveryManagerUI`)
- [x] **Core Game Loop** — Start countdown, gameplay timer, and game over screen with delivered recipe score (`KitchenGameManager`, `GameStartCountdownUI`, `GamePlayingClockUI`, `GameOverUI`)
- [x] **Audio System** — Event-driven sound effects and background music with persistent volume controls (`SoundManager`, `MusicManager`, `AudioClipRefsSO`)
- [x] **Main Menu & Scene Loading** — Title screen transitioning through a dedicated loading scene (`MainMenuUI`, `Loader`, `LoaderCallback`)
- [x] **Pause & Options Menus** — In-game pause menu, SFX/music volume controls, and interactive keybinding rebinds saved with `PlayerPrefs` (`GamePauseUI`, `OptionsUI`, `GameInput`)
- [x] **Data-Driven Recipes & Assets** — `ScriptableObject` definitions for kitchen objects, recipes, and audio clips

### Up Next
- [ ] Gameplay polish (burn warnings, tutorial UI & gamepad support)

---

## 🏗️ Architecture & Concepts Practiced

- **Decoupled Logic & Visuals:** Gameplay scripts communicate with `*Visual`, UI, and audio components through C# events (`EventHandler`) rather than tight references.
- **State Machines:** Clean state-driven transitions in `KitchenGameManager` (game loop phases) and `StoveCounter` (idle, frying, fried, burned).
- **Interfaces for Polymorphism:**
  - `IKitchenObjectParent` — Shared ownership contract between the player and counters for passing `KitchenObject` instances cleanly.
  - `IHasProgress` — Unified progress-reporting interface driving world-space progress bars across cutting and cooking stations.
- **ScriptableObjects:** Reusable data containers (`KitchenObjectSO`, `CuttingRecipeSO`, `FryingRecipeSO`, `BurningRecipeSO`, `RecipeSO`, `RecipeListSO`, `AudioClipRefsSO`) to define items, recipes, and sound banks without hardcoding.
- **Scene Transition & Static Cleanup:** Centralized `Loader` + `LoaderCallback` pattern routing scene changes (`MainMenuScene` → `LoadingScene` → `GameScene`), paired with `ResetStaticDataManager` to safely clear static events on reload.
- **New Input System & Persistence:** Event-driven input handling isolated in `GameInput` with interactive key rebinding (`PerformInteractiveRebinding`), proper disposal in `OnDestroy`, and `PlayerPrefs` persistence for JSON binding overrides and audio levels.

---

## 🚀 Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/GuilhermeAgunzo/KitchenChaos.git
   ```
2. Open **Unity Hub** and add the cloned folder as a project.
3. Open the project using **Unity `6000.6.7f1`** (or a compatible Unity 6 release).
4. Load `Assets/Scenes/MainMenuScene.unity` and press **Play**.

---

## 🙌 Credits

- Built while following [Code Monkey's](https://www.youtube.com/@CodeMonkeyUnity) **Kitchen Chaos** Unity course.
