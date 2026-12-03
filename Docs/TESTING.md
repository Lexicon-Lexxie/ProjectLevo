# Levo automated tests

Tests use the Unity Test Framework and live in `Assets/Levo/Tests/`.

| Folder | Assembly | What it tests | Runs |
|---|---|---|---|
| `EditMode/` | `Levo.Tests.EditMode` | pure logic with no scene: `MovementMath`, save (`SaveSerializer`, `SaveFileStore`, `StateJson`), settings (`SettingsRules`, `SettingsSerializer`), accessibility (`ContrastMath`, `HudText`), `FovMath` | instantly, no Play mode |
| `PlayMode/` | `Levo.Tests.PlayMode` | behaviour in a temporary scene: `PressurePlate`, `SlidingDoor`, the plate-to-door chain, `PlayerMovement`, `PhysicsGrabber`, `SaveSystem`, `SettingsManager`, keyboard access and the HUD, `CameraFieldOfView` | about a minute |

## Counts (current)
Counted as each `[Test]`, `[UnityTest]` and `[TestCase]` row in the source. The Test Runner is the authority: it lists the same rows, and its total is the number to quote.

| Test file | Tests | Covers |
|---|---|---|
| `MovementMathTests` | 14 | acceleration, friction, air control (pure maths) |
| `SaveSerializerTests` | 13 | save file format, checksum, validation |
| `SaveFileStoreTests` | 7 | atomic write, missing and unreadable files |
| `StateJsonTests` | 6 | state shapes and range checks |
| `SettingsRulesTests` | 30 | defaults, ranges, reserved/malformed/duplicate keys |
| `SettingsSerializerTests` | 11 | settings JSON in and out |
| `ContrastMathTests` | 9 | WCAG contrast ratio, AAA over every brightness, a bad colour fails |
| `HudTextTests` | 17 | hint, message and controls-line wording |
| `FovMathTests` | 6 | field-of-view limits, NaN and infinity |
| **EditMode total** | **113** | |
| `PressurePlateTests` | 8 | plate on/off, exact mass boundary, destroyed prop |
| `SlidingDoorTests` | 5 | opening and closing |
| `PuzzleIntegrationTests` | 1 | prop on plate opens the door |
| `PlayerMovementTests` | 7 | walking, jumping, friction, bad input |
| `PhysicsGrabberTests` | 8 | pick up, drop, throw, 10 kg limit |
| `SaveSystemTests` | 10 | save, load, close-and-reopen, bad files |
| `SettingsManagerTests` | 11 | load, apply, save, close-and-reopen, garbage file |
| `KeyboardAccessTests` | 10 | throw key, plate pressed with grab/drop only, keyboard bindings, HUD |
| `CameraFieldOfViewTests` | 4 | applies the field of view, turns off Physical Camera mode |
| **PlayMode total** | **64** | |
| **All** | **177** | |

History: 43 tests when this suite was first written (Stage 3: 14 EditMode and 29 PlayMode, the numbers in the Stage 3 claim), growing stage by stage. Stage 6 added 48 (contrast 9, HUD text 17, keyboard access 10, field of view 10, plus 2 new settings cases).

## How to run
Window > General > **Test Runner**. Pick **EditMode** or **PlayMode**, then **Run All**. All tests should be green.

## Test types (every file uses the same naming)
- `Normal_...` expected everyday behavior
- `Boundary_...` exact limits (mass exactly 10, speed exactly at max, zero input)
- `Failure_...` bad or missing things (destroyed prop, missing input component, huge frame time)

## Why these tests are possible
- `MovementMath` is a plain static class, so it needs no scene.
- `IPlayerInput` lets `FakePlayerInput` stand in for a keyboard, so movement and grabbing can be driven by code.
- Puzzle triggers and targets only talk through events, so a test can connect them with one line.

## Defect the suite detects (evidence)
1. Run all tests: they pass (screenshot `Docs/stage3_tests_pass.png`).
2. In `Assets/Levo/Scripts/Player/MovementMath.cs`, in `ApplyFriction`, change
   `float scale = Mathf.Max(speed - drop, 0f) / speed;`
   to
   `float scale = (speed + drop) / speed;` (friction now speeds you up).
3. Run EditMode again: the friction tests fail (screenshot `Docs/stage3_defect_caught.png`).
4. Put the line back and run again: all green.

Optional second defect (plate): in `PressurePlate.cs` change `mass >= requiredMass` to `mass > requiredMass`. The test `Boundary_Mass_exactly_at_the_requirement_activates` fails.

## Defect the suite detects: what I observed
Changing friction in `MovementMath.ApplyFriction` so it added speed made **4 friction tests fail**. I reverted the line and all tests passed again. Screenshots: `stage3_defect_caught.png` (EditMode) and `stage3_defect_caught_playmode.png`, with the green runs in `stage3_tests_pass.png` and `stage3_all_playmode_pass.png`.

## A bug in the tests themselves
Four grabber tests failed at first because my `FakePlayerInput` missed one-frame button presses. I fixed the fake so a press cannot be lost (it is held until it has been read once), and all tests passed.

## Known issue found by hand (not tested)
If a prop is stuck under a closing door, the door moves through it instead of stopping. `SlidingDoor` moves by changing its position and does not check for obstacles.
