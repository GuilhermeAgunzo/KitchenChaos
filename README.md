# 🍳 Kitchen Chaos

> **Status:** Work in Progress — actively being built while relearning modern Unity game development.

An Overcooked-style 3D cooking game built with **Unity 6** and **C#**. This project is a hands-on refresher on Unity game development, focusing on clean code, modular gameplay systems, and modern Unity architecture.

<!-- TODO: Add gameplay GIFs or screenshots once core loop is complete -->

---

## 🛠️ Tech Stack

- **Engine:** Unity 6 (`6000.6.7f1`)
- **Language:** C#
- **Input:** Unity Input System (`PlayerInputActions`)

---

## 📋 Features & Progress

### Implemented
- [x] **Player Movement & Animation** — 3D character movement, collision handling, and animated state transitions
- [x] **Counter Interaction System** — Modular `BaseCounter` hierarchy with selection highlights (`ClearCounter`, `ContainerCounter`, `CuttingCounter`, `StoveCounter`, `PlatesCounter`, `TrashCounter`)
- [x] **Ingredient Prep Mechanics** — Cutting ingredients with progress tracking (`CuttingCounter`, `ProgressBarUI`)
- [x] **Cooking & Burning State Machine** — Frying and burning logic with timed state transitions (`StoveCounter`)
- [x] **Plating System** — Assembling multi-ingredient dishes on plates with dynamic visual updates (`PlateKitchenObject`, `PlateCompleteVisual`)
- [x] **Data-Driven Recipes** — `ScriptableObject` definitions for kitchen objects, cutting, frying, and burning recipes

### Up Next
- [ ] Delivery counter & order management system
- [ ] Game loop (countdown, timer, game over & score)
- [ ] Sound effects & background music
- [ ] Main menu, pause menu & keybinding options

---

## 🏗️ Architecture & Concepts Practiced

- **Decoupled Logic & Visuals:** Gameplay scripts communicate with `*Visual` and UI components through C# events (`EventHandler`) rather than tight references.
- **Interfaces for Polymorphism:**
  - `IKitchenObjectParent` — Shared ownership contract between the player and counters for passing `KitchenObject` instances cleanly.
  - `IHasProgress` — Unified progress-reporting interface driving world-space progress bars across cutting and cooking stations.
- **ScriptableObjects:** Reusable data containers (`KitchenObjectSO`, `CuttingRecipeSO`, `FryingRecipeSO`, `BurningRecipeSO`) to define items and recipes without hardcoding.
- **New Input System:** Event-driven input handling separated into `GameInput`.

---

## 🚀 Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/GuilhermeAgunzo/KitchenChaos.git
   ```
2. Open **Unity Hub** and add the cloned folder as a project.
3. Open the project using **Unity `6000.6.7f1`** (or a compatible Unity 6 release).
4. Load the main scene from `Assets/` and press **Play**.

---

## 🙌 Credits

- Built while following [Code Monkey's](https://www.youtube.com/@CodeMonkeyUnity) **Kitchen Chaos** Unity course.

