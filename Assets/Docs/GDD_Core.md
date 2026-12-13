# Dreams of Blood — Core Game Design Document (GDD)

## Project Overview
* **Genre:** 4-Zone Investigation & Murder Mystery
* **Engine:** Unity 6000.3.25f1
* **Team:** 6-Person Student Development Team (Faculty of Computer and Information Sciences, Ain Shams University)

## Design Pillars
1. **Four-Zone World:** Four interconnected locations inside `MainScene` (Mall, Victim's Apartment, Killer's Apartment, Police Station) replacing the earlier 4-floor blockout.
2. **Apartment Clue Investigation:** Evidence and clues are placed exclusively inside the Victim's Apartment and the Killer's Apartment (no outdoor garbage-bin clues).
3. **Boolean Mall Progression:** No Inventory scene or item icons; mall purchases toggle plain `bool` flags (`false` -> `true`) via `MallPurchases`.
4. **In-Place Fast Travel:** Opening `LevelsScene` additively over `MainScene` lets the player teleport directly between the 4 zones without reloading `MainScene`.

## Zone Layout Specs (`MainScene`)
* **Mall (`Assets/Models/mall.fbx`):** Commercial hub where the player can purchase investigation supplies (`MallPurchases` boolean flags via `MallItemTrigger`).
* **Victim's Apartment (`Assets/Models/MichelleApartmentGTA4EeveePacked.fbx`):** Crime scene containing victim-side apartment clues (`ClueItem`).
* **Killer's Apartment (`Assets/Models/apartment.fbx`):** Suspect residence containing incriminating apartment clues (`ClueItem`).
* **Police Station (`Assets/Models/police station.fbx`):** Investigation headquarters where collected apartment clues are evaluated by `CaseManager` for case submission.
* **Characters:** `Assets/Models/player.fbx` (active player avatar) and `Assets/Models/character.fbx` (NPC/suspect, with the intersecting `Icosphere` mesh disabled).

## Win / Loss Conditions
* **Win Condition:** Collect the required clues from the Victim's and Killer's apartments and submit the case at the Police Station (`CaseManager`), loading `LevelWonScene`.
* **Loss Condition:** Submit an incomplete/incorrect case at the Police Station or fail case conditions, loading `LevelLostScene`.
