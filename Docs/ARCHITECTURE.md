# Levo architecture (modular)

![Class diagram](Levo_class_diagram.png)

The diagram above was drawn at Stage 2. Save, Settings and Accessibility were added afterwards on top of the same rules without changing them (tables below).

## Modules and their one job
| Module (folder / namespace) | Class | Responsibility |
|---|---|---|
| `Core` | `IPlayerInput` | Describes the input the game needs (move, look, jump, grab, primary, throw, cancel, quick save/load, settings). No logic. |
| `Core` | `IKeyBindings` | Read and change keys without touching the Input System (Jump, Grab, QuickSave, QuickLoad). |
| `Core` | `ISaveable` | What a saveable object must provide: a `SaveId`, `CaptureState()` (its state as JSON), `IsValidState(json)` (check without changing anything) and `RestoreState(json)`. |
| `Player` | `PlayerInputReader` | The only class that reads keyboard/mouse. Implements `IPlayerInput` and `IKeyBindings`. |
| `Player` | `PlayerMovement` | Source-style walking, friction, air strafing, jump, gravity. |
| `Player` | `PlayerLook` | Mouse look and cursor lock. |
| `Player` | `MovementMath` | Pure movement maths (acceleration, friction, air control), testable without a scene. |
| `Player` | `CameraFieldOfView`, `FovMath` | Sets the camera field of view (default 80, limited to 50-110) and switches off HDRP Physical Camera mode. |
| `Interaction` | `PhysicsGrabber` | Pick up, carry, drop and throw physics props. |
| `Interaction` | `Grabbable` | Marks a prop as carryable and sets its mass limit. |
| `Puzzle` | `PuzzleTrigger` (abstract) | Holds on/off state and fires an event when it changes. |
| `Puzzle` | `PressurePlate` | A trigger that is on while enough mass rests on it. |
| `Puzzle` | `SlidingDoor` | A target that opens/closes when told to. |
| `Puzzle` | `PuzzleLight` | A target that switches a light (added later as the Stage 2 change). |
| `Save` | `SaveSystem` | Finds every `ISaveable` in the scene and saves or loads them all (F5 / F9). |
| `Save` | `SaveSerializer`, `StateJson`, `SaveFileStore` | File format, validation and checksum; state shapes and range checks; atomic file I/O. |
| `Save` | `SaveablePlayer`, `SaveableProp`, `SaveableDoor`, `SaveHotkeys` | Small adapters that make a player, prop or door saveable without adding save code to them. |
| `Settings` | `SettingsManager` | Loads, validates, applies and saves settings; falls back to defaults on a bad file. |
| `Settings` | `SettingsRules`, `SettingsSerializer`, `SettingsData` | Defaults and what is valid (pure logic); JSON in and out; the shape of the file. |
| `Settings` | `SettingsPanel` | The on-screen settings window (Tab). Never reads a device. |
| `Accessibility` | `AccessibilityHud` | Crosshair, hints, messages and the controls line. |
| `Accessibility` | `HudText`, `ContrastMath`, `AccessibilityPalette` | What the text says (pure logic); the WCAG contrast calculation; the colours the tests check. |

## Dependency rules
1. `Core` depends on nothing.
2. `Player` and `Interaction` depend only on `Core` (never on each other).
3. `Puzzle` depends on nothing in the game. Triggers and targets are connected by Inspector events, not by code references.
4. Only `PlayerInputReader` may use `UnityEngine.InputSystem` devices.
5. `Save` depends on Core, Player, Interaction and Puzzle. None of those depend on `Save`.
6. `Settings` depends on Core, Player (`PlayerLook.Sensitivity`) and Save (`SaveFileStore`, for safe writing). Nothing depends on `Settings`.
7. `Accessibility` depends on Core, Interaction and Puzzle. Nothing depends on `Accessibility`.

```
Core  <-  Player, Interaction            Puzzle (depends on nothing)
  ^           ^        ^                     ^
  |           |        |                     |
  +---- Save -+--------+--------- uses ------+
  +---- Settings (also uses Save.SaveFileStore)
  +---- Accessibility (uses Core, Interaction, Puzzle)
```

## Change made without rewriting unrelated systems
**Change:** added a new puzzle target, `PuzzleLight`, wired to the existing `PressurePlate`.
**Files changed:** 1 new file (`Assets/Levo/Scripts/Puzzle/PuzzleLight.cs`). 0 existing scripts edited.
**Evidence:** the git commit for this change shows only that file (plus its `.meta` and the scene wiring): [99451a1](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/99451a134d4ad2e1334ff1a9631f07d490fd3022). The refactor before it (extracting `IPlayerInput` so Player and Interaction no longer depend on each other) is [9efdf6d](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/9efdf6db246e46abfa734791d1a961b2d968ef09). After the refactor I walked, jumped, picked up and threw the cube and used Esc/click for the cursor: same behaviour as before, 0 console errors.

**The same rule held for later stages.** Save, Settings and Accessibility were added with small additive edits to existing scripts (a new property on an interface, a new method on a class), listed in `SAVE.md`, `SETTINGS.md` and `ACCESSIBILITY.md`. The field-of-view component (`CameraFieldOfView`) was added without editing any other class.

## How the design paid off
- Tests: a fake `IPlayerInput` lets movement and grabbing be tested without a keyboard (`FakePlayerInput`).
- Settings: keybinds and sensitivity change in `PlayerInputReader` / `PlayerLook` only.
- Accessibility: arrow-key look and the throw key were added in `PlayerInputReader`; `PlayerLook` did not change.
- Save: to make something new saveable, add one small `ISaveable` component; `SaveSystem` does not change.
