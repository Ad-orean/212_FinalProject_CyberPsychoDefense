# Cyberpunk Tower Defense - Unity Scripts (Edgerunners + Bloons Style)

## Files Included
- `TowerPlacementManager.cs` — Select tower → click to place (with validity checks)
- `GameManager.cs` — Credits / Neural / Wave tracking
- `Tower.cs` — Basic tower component
- `TowerShopUI.cs` — Builds the shop buttons
- `Path.cs` — Waypoint path for enemies
- `WaveManager.cs` — Spawns waves of enemies
- `EnemyMover.cs` — Makes enemies follow the path

## Quick Setup
1. Drop the entire `Scripts` folder into your project's `Assets/` folder.
2. Create an empty GameObject → add `GameManager` + `TowerPlacementManager`.
3. Assign layers, tower prefabs (David / Lucy placeholders), and UI texts.
4. Create a Path object with child waypoints in order, then assign it to `WaveManager`.
5. Call `WaveManager.StartWave()` from a UI button to begin a wave.

Everything is kept cyberpunk-themed (CREDITS, NEURAL, neon feedback) while playing like classic Bloons TD.
