# Dreams of Blood — Scene Flow & Architecture Specification

## Scene Index & Build Settings Mapping

The project utilizes 6 scenes registered in Build Settings in this exact index order:

* **Index 0:** `StartScene` — Main menu, start game, location menu, and quit.
* **Index 1:** `LevelsScene` — Location selector (Mall, Victim's Apartment, Killer's Apartment, Police Station). Supports standalone launch from `StartScene` and additive overlay over `MainScene`.
* **Index 2:** `MainScene` — Core 4-zone gameplay environment (Mall, Victim's Apartment, Killer's Apartment, Police Station).
* **Index 3:** `PauseScene` — Overlay pause menu loaded additively over `MainScene`.
* **Index 4:** `LevelWonScene` — Victory screen displayed upon solving the case.
* **Index 5:** `LevelLostScene` — Game over screen displayed upon failure.

## Additive Loading Rules (`PauseScene` & `LevelsScene`)

* **PauseScene:** Loaded additively using `SceneManager.LoadSceneAsync("PauseScene", LoadSceneMode.Additive)` via `SceneFlowManager.PauseGame()` / `TogglePause()`. Must contain **no lights**.
* **LevelsScene:** Contains **no lights** so it can be overlaid cleanly over `MainScene` via `SceneFlowManager.OpenLevelsOverlay()` / `CloseLevelsOverlay()` / `ToggleLevelsOverlay()`.
  * **From `MainScene` (additive overlay):** Picking any of the 4 locations teleports the active player in place via the zone anchor registry (`ZoneRegistry`) and unloads `LevelsScene` without reloading `MainScene`.
  * **From `StartScene` (standalone):** Picking a location records the target zone, loads `MainScene` once, and spawns the player at that zone's anchor.
* **Component Suppression:** `UIManager` suppresses duplicate `Camera`, `AudioListener`, and `EventSystem` objects inside additive `PauseScene` and `LevelsScene` instances whenever multiple scenes are loaded.
* **No Inventory Scene:** There is no Inventory scene or icon UI; mall purchases are plain `bool` flags in `MallPurchases`.
