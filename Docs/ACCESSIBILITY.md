# Accessible controls and interface (R08)

Levo can be played to the end of its main activity (pick up the cube, press the plate, open the door, walk through) with the **keyboard only**, shows what it is doing on screen, and its on-screen text meets a measured contrast level.

## Keyboard access
| Action | Mouse | Keyboard |
|---|---|---|
| Move | - | W A S D |
| Look | mouse movement | **Arrow keys** (about 50 degrees per second at the default sensitivity) |
| Jump | - | Space |
| Pick up / drop | - | E |
| Throw | left click | **Q** |
| Quick save / load | - | F5 / F9 |
| Settings panel | - | Tab (the panel's sliders and arrows are mouse-driven, see Known limits) |

- Only `PlayerInputReader` reads devices. It adds the arrow keys to the mouse movement, so `PlayerLook` is unchanged.
- `PlayerInputReader.HasKeyboardBinding(name)` lets a test prove every main action (Move, Look, Jump, Grab, Throw) has a keyboard binding.
- Q and the arrow keys are fixed, so the key rebinding in Settings can never move another action onto them.

## Readable contrast
- Every piece of HUD text is white on a dark panel (85% black). `ContrastMath` calculates the WCAG contrast ratio.
- Test: for any scene brightness from black to white the text-on-panel ratio stays at 7:1 or better (AAA). The real worst case (a white scene behind the panel) is about 15:1.
- The crosshair has a dark outline and a light core, so it shows on both light and dark scenes.
- The colours live in `AccessibilityPalette`, so the tests check exactly what the player sees.
- A deliberately bad choice is detected too: light grey text on white fails the AA check (test `Failure_Light_grey_text_on_white...`).

## Clear feedback (`AccessibilityHud`)
- **Hint** at the bottom of the screen for what you can do right now: "Press E to pick up", "Press E to drop, Q to throw", "Too heavy to lift (limit 10 kg)". The key names follow the current key bindings.
- **Message** for what just happened: "Picked up", "Released", "PressurePlate pressed / released".
- Text size is adjustable with **Text Scale** (0.75 to 3, default 1.25) on the `AccessibilityHud` component.
- The wording is decided by `HudText` (pure logic, unit tested).

## Changes to existing scripts (additive)
| File | Change |
|---|---|
| `Core/IPlayerInput.cs` | + `ThrowPressed` |
| `Player/PlayerInputReader.cs` | + Throw (Q), arrow-key look, `HasKeyboardBinding` |
| `Interaction/PhysicsGrabber.cs` | throw also on `ThrowPressed`; + `Reach` |
| `Settings/SettingsRules.cs` | Q is no longer assignable |
| `Tests/PlayMode/FakePlayerInput.cs` | + `ThrowPressed` / `PressThrow()` |

Accessibility depends on Core, Interaction and Puzzle. Nothing depends on Accessibility.

## Scene setup
On **Player** add `AccessibilityHud` (next to `PhysicsGrabber`). Leave Camera Transform empty (it uses the main camera) or drag the camera in.

## Tests
- EditMode: `ContrastMathTests` (9), `HudTextTests` (15), plus 2 new cases in `SettingsRulesTests`.
- PlayMode: `KeyboardAccessTests` (9): throw key, a puzzle plate pressed with grab/drop only, keyboard bindings on the real input reader, and the HUD hints and messages.
Run: Window > General > Test Runner > Run All. All earlier tests must still pass.

## User test and improvement
See `Docs/USER_TEST.md`. The improvement comes from watching another person play, so it is recorded there with before and after results.

## Manual evidence
1. **Keyboard only:** with the mouse untouched (put it aside), play from the start: look with the arrows, pick up the cube with E, drop it on the plate, walk through the open door. Screenshot or short recording `Docs/stage6_keyboard_only.png`.
2. **HUD:** screenshot the hint and message on screen, `Docs/stage6_hud.png` (one on a bright wall, one in a dark corner if you can).
3. **Contrast tests:** `Docs/stage6_contrast_tests.png` (Test Runner, ContrastMathTests green).
4. **User test:** see USER_TEST.md.

## Known limits
- The settings panel (Tab) is driven by the mouse; keyboard-only play does not need it.
- Esc frees the mouse and only a mouse click captures it again, so a keyboard-only player should not press Esc.
