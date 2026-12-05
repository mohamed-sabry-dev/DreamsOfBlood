# Dreams of Blood — Scene Flow & Architecture Specification

## Scene Index & Build Settings Mapping

The project utilizes 6 scenes which must be registered in Build Settings in this exact index order:

* **Index 0:** `StartScene` — Main menu, start game, and settings toggle.
* **Index 1:** `LevelsScene` — Chapter select and difficulty/floor tier selection.
* **Index 2:** `MainScene` — The core 4-floor vertical gameplay environment.
* **Index 3:** `PauseScene` — Overlay pause menu loaded additively over `MainScene`.
* **Index 4:** `LevelWonScene` — Victory screen displayed upon solving the mystery.
* **Index 5:** `LevelLostScene` — Game over screen displayed upon failure or timeout.

## Additive Loading Rules for PauseScene

* To prevent lighting resets and maintain game state, `PauseScene` must **never** be loaded via a full scene swap.
* It must be loaded additively using `SceneManager.LoadSceneAsync("PauseScene", LoadSceneMode.Additive)`.
* **Lighting Rule:** `PauseScene` must contain **no Directional Light** to prevent lighting doubling when overlaid on `MainScene`.
