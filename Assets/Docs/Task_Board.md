# Dreams of Blood — Team Task Board & Implementation Checklist

## Phase 1: Core Architecture & Scene Flow
* [x] Create `Assets/Docs/` directory and populate markdown specs.
* [x] Scaffold all 6 scenes in `Assets/Scenes/` and configure Build Settings indices (0 to 5).
* [x] Implement `SceneFlowManager.cs` and `UIManager.cs` for transitions, additive `PauseScene`, and additive `LevelsScene` overlay teleportation.
* [x] Remove lights from `LevelsScene` and rename the 4 buttons to Mall, Victim's Apartment, Killer's Apartment, and Police Station.

## Phase 2: 4-Zone World Layout (`MainScene`)
* [x] Replace `Building_Floors` 4-floor blockout with 4 zones built from `Assets/Models/` (`mall`, `MichelleApartmentGTA4EeveePacked`, `apartment`, `police station`).
* [x] Check model import rotations, disable extra `mall` camera, disable intersecting `Icosphere` mesh on `character`, and place `player` and `character`.
* [x] Place zone teleport anchors (`ZoneRegistry`) and `GameManager` (`SceneFlowManager`, `CaseManager`, `MallPurchases`).

## Phase 3: Player Controller & Interaction
* [x] Implement `PlayerController.cs` (movement + camera look + cursor handling).
* [x] Implement `IInteractable.cs` and `PlayerInteractor.cs` (raycast/trigger interaction).
* [x] Implement `TeleportPoint.cs` (`IInteractable`) and zone anchor registry for the 4 zones.

## Phase 4: Apartment Clues, Mall Flags & Case Resolution
* [x] Implement `MallPurchases.cs` (`bool` flags + buy/check helpers) and `MallItemTrigger.cs` (`IInteractable`).
* [x] Implement `ClueItem.cs` (`IInteractable`) inside Victim's and Killer's apartments (no outdoor garbage-bin clues).
* [x] Implement `CaseManager.cs` (apartment clue tracking and win/loss submission at Police Station via `SceneFlowManager`).
* [ ] Playtest full loop in Editor Play Mode and tune clue/NPC/collider placements as needed.
