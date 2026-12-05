# Dreams of Blood — Team Task Board & Implementation Checklist

## Phase 1: Core Architecture & Scene Flow
* [x] Create `Assets/Docs/` directory and populate markdown specs.
* [x] Scaffold all 6 scenes in `Assets/Scenes/` and configure Build Settings indices (0 to 5).
* [x] Implement `SceneFlowManager.cs` to handle additive pause menu loading and scene transitions.

## Phase 2: Vertical World Blockout (MainScene)
* [x] Build root `Building_Floors` hierarchy with 4 child floors (`Floor_1` to `Floor_4`) at Y = 0, 10, 20, 30.
* [x] Attach scaled floor planes (3x1x3) and point lights (Range 25, Intensity 2) to each floor.
* [x] Position `GameManager` empty GameObject at origin (0, 0, 0).

## Phase 3: Player Controller & Vertical Traversal
* [ ] Implement first-person or third-person movement controller supporting stairs/elevators.
* [ ] Create floor transition triggers to update active UI floor indicators.

## Phase 4: Clue Interaction & UI Integration
* [ ] Implement raycast-based clue inspection system.
* [ ] Build interactive pause menu and win/loss trigger handlers.
