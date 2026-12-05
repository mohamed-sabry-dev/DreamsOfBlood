# Dreams of Blood — Core Game Design Document (GDD)

## Project Overview
* **Genre:** 4-Floor Vertical Investigation & Murder Mystery
* **Engine:** Unity 6000.3.25f1
* **Team:** 6-Person Student Development Team (Faculty of Computer and Information Sciences, Ain Shams University)

## Design Pillars
1. **Vertical Architecture:** Four distinct floors stacked along the Y-axis representing a multi-tier manor.
2. **Time-Sensitive Investigation:** Clues must be gathered before the in-game timer expires.
3. **Atmospheric Horror:** Dynamic point lighting, tight corridors, and immersive audio cues.

## Floor Layout Specs (Y-Axis Coordinates)
* **Floor 1 (Entrance / Lobby):** Y = 0.0 — Reception, main entrance, and initial evidence logs.
* **Floor 2 (Living Quarters):** Y = 10.0 — Guest rooms, personal journals, and secondary clues.
* **Floor 3 (Study & Archives):** Y = 20.0 — Classified documents, locked cabinets, and primary suspect alibis.
* **Floor 4 (The Master Penthouse):** Y = 30.0 — Crime scene room, final accusation terminal, and boss logic.

## Win / Loss Conditions
* **Win Condition:** Correctly identify the killer and present all necessary evidence before the dawn timer hits zero.
* **Loss Condition:** Time expires or an incorrect accusation is submitted, leading to the `LevelLostScene`.
