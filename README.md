# Sweet Swap (Candy Crush Match-3 in Unity)

Sweet Swap is an original single-level match-three game for the Universal 2D project created in Unity.

The board has eight columns, eight rows, and six candies with distinct colors and shapes. The default goal is **650 points in 15 moves**.

---

## Quick Start (Play it in Unity)

1. Open the project in Unity Hub with **Unity 6 (6000.3.21f1)** or compatible version.
2. Open `Assets > Scenes > SampleScene`.
3. Select or create the **Sweet Swap** GameObject in the hierarchy and ensure `SweetSwapGame.cs` is attached.
4. Press **Play** in Unity and enjoy!

For full setup notes, mechanics, and architecture details, refer to [Sweet Swap Setup.md](Sweet%20Swap%20Setup.md).

---

## Gameplay Mechanics

- **Swap & Match**: Click or tap an adjacent candy or swipe in a direction to swap. A swap must create a line of at least 3 matching candies.
- **Cascades**: Cleared candies drop, and new ones spawn from the top, triggering cascade chains.
- **Scoring**: Every cleared candy awards 10 points.
- **Customizable**: Tweak target score, move counts, and point parameters directly in the Unity Inspector.

---

## Project Structure

- `Assets/SweetSwap`: Game logic (`SweetSwapBoard.cs`, `SweetSwapGame.cs`, `SweetSwapPointer.cs`, `SweetSwapView.cs`) and sprite resources.
- `Assets/Scenes`: Main game scenes.
- `Assets/Settings`: Universal Render Pipeline (URP) 2D settings and templates.
- `Packages/`: Unity Package Manager manifests and locked dependencies.
- `ProjectSettings/`: Unity engine and project configuration.
