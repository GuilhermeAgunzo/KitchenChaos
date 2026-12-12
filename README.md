# 🍳 Kitchen Chaos

An Overcooked-style 3D cooking game built with **Unity 6** and **C#**. Created as a hands-on project to relearn modern Unity game development, focusing on clean code, modular gameplay systems, and decoupled architecture.

<!-- TODO: Add gameplay screenshots or GIFs here -->

---

## 🛠️ Tech Stack

- **Engine:** Unity 6 (`6000.6.7f1`)
- **Language:** C#
- **Input:** Unity Input System (`PlayerInputActions` — Keyboard & Gamepad)
- **Visuals & UI:** Shader Graph, Animator UI transitions, World-Space & Screen-Space UI

---

## ✨ Features

- **Player Movement & Animation** — Smooth 3D character movement, collision handling, animated state transitions, and footstep audio (`Player`, `PlayerAnimator`, `PlayerSounds`).
- **Modular Counter System** — Extensible `BaseCounter` hierarchy with selection highlights (`ClearCounter`, `ContainerCounter`, `CuttingCounter`, `StoveCounter`, `PlatesCounter`, `TrashCounter`, `DeliveryCounter`).
- **Cutting & Cooking Mechanics** — Ingredient prep with progress bars, frying/burning state machine, sizzling audio, flashing burn warning bar, and alert SFX (`CuttingCounter`, `StoveCounter`, `StoveBurningWarningUI`, `StoveBurnFlashingBarUI`, `StoveCounterSound`).
- **Plating System** — Multi-ingredient dish assembly with dynamic 3D visuals and world-space ingredient icons (`PlateKitchenObject`, `PlateCompleteVisual`, `PlateIconsUI`).
- **Delivery & Order Management** — Timed recipe queue, dish validation, live order UI, and animated success/failure delivery popups (`DeliveryManager`, `DeliveryCounter`, `DeliveryManagerUI`, `DeliveryResultUI`).
- **Complete Game Loop & Tutorial** — Interactive tutorial overlay showing live keybindings, animated 3-2-1 countdown with SFX, gameplay timer, and game over score screen (`KitchenGameManager`, `TutorialUI`, `GameStartCountdownUI`, `GamePlayingClockUI`, `GameOverUI`).
- **Full Menu & Options Flow** — Main menu with loading screen transition, pause menu, persistent SFX/music volume controls, and interactive key/gamepad rebinding saved via `PlayerPrefs` (`MainMenuUI`, `GamePauseUI`, `OptionsUI`, `Loader`, `LoaderCallback`).
- **Keyboard & Gamepad Support** — Full gameplay and menu navigation support for both keyboard and controller (`GameInput`).
- **Data-Driven Recipes & Audio** — `ScriptableObject` definitions for kitchen objects, recipes, and sound banks (`KitchenObjectSO`, `CuttingRecipeSO`, `FryingRecipeSO`, `BurningRecipeSO`, `RecipeSO`, `RecipeListSO`, `AudioClipRefsSO`).

---

## 🎮 Controls

All controls can be rebound in-game via the **Options** menu (saved automatically).

| Action | Keyboard (Default) | Gamepad (Default) |
| :--- | :--- | :--- |
| **Move** | `W` `A` `S` `D` | Left Stick / D-Pad |
| **Interact** | `E` | South Button (`A` / `Cross`) |
| **Interact Alternate** (Cut) | `F` | West Button (`X` / `Square`) |
| **Pause** | `Esc` | Start / Options |

---

## 🏗️ Architecture & Concepts Practiced

- **Decoupled Logic & Visuals:** Gameplay scripts communicate with `*Visual`, UI, and audio components through C# events (`EventHandler`) rather than tight references.
- **State Machines:** Clean state-driven transitions in `KitchenGameManager` (waiting to start, countdown, playing, game over) and `StoveCounter` (idle, frying, fried, burned).
- **Interfaces for Polymorphism:**
  - `IKitchenObjectParent` — Shared ownership contract between the player and counters for passing `KitchenObject` instances cleanly.
  - `IHasProgress` — Unified progress-reporting interface driving world-space progress bars and burn warnings across cutting and cooking stations.
- **ScriptableObjects:** Reusable data containers for items, cutting/frying/burning recipes, order lists, and audio clip banks without hardcoding.
- **Scene Transition & Static Cleanup:** Centralized `Loader` + `LoaderCallback` pattern (`MainMenuScene` → `LoadingScene` → `GameScene`), paired with `ResetStaticDataManager` to safely clear static events on scene reload.
- **New Input System & Persistence:** Event-driven keyboard and gamepad input isolated in `GameInput`, supporting interactive rebinding (`PerformInteractiveRebinding`), proper disposal in `OnDestroy`, and `PlayerPrefs` persistence for JSON binding overrides and audio levels.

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
