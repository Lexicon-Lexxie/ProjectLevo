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
- **Controls line** at the top of the screen from the start ("WASD move / Arrow keys look / Space jump / E pick up / drop / Q throw / Tab settings"), kept until the player has picked something up once. The key names follow the current key bindings. Added after the first user test.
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
- EditMode: `ContrastMathTests` (9), `HudTextTests` (17), `FovMathTests` (6), plus 2 new cases in `SettingsRulesTests`.
- PlayMode: `KeyboardAccessTests` (10): throw key, a puzzle plate pressed with grab/drop only, keyboard bindings on the real input reader, the HUD hints and messages and the controls line; `CameraFieldOfViewTests` (4).
- **48 new tests for this stage** (contrast 9, HUD text 17, keyboard access 10, field of view 10, settings cases 2). All pass. Run: Window > General > Test Runner > Run All. All earlier tests must still pass.

## What I tested and what I observed
| Test (input → expected) | Observed |
|---|---|
| **Keyboard only:** complete the puzzle with no mouse → door opens, player walks through | Yes. Screenshot `stage6_keyboard_only.png` |
| **Automated:** the real input reader has a keyboard binding for Move, Look, Jump, Grab and Throw, and a plate is pressed using only grab/drop actions | Pass |
| **Contrast:** HUD text on its panel over every scene brightness from black to white → 7:1 or better; a bad colour (light grey on white) must fail the check | Pass (`ContrastMathTests`). Screenshot `stage6_contrast_tests.png` |
| **Feedback:** look at a light prop, pick it up, look at a 50 kg prop → "Press E to pick up", "Press E to drop, Q to throw", "Too heavy to lift (limit 10 kg)" | Pass (`KeyboardAccessTests`). Screenshot `stage6_hud.png` |
| **User test, round 1** (Tester 2, before the controls line): task "open the door", no controls shown | Finished in about 3:00 with 3 hints. He guessed F, G, H and U for interact and did not find arrow-key look. Readability 1/5 (room too dark), clarity 0/5 |
| **Improvement:** a controls line on screen from the start, kept until the first pick-up, key names follow the settings | See [CONTROLS_HINT_CHANGE.md](CONTROLS_HINT_CHANGE.md) |
| **User test, round 2** (Leah, a different person, after the change): same task | Finished in 1:30 with 1 hint (which object was the door). She found the controls from the on-screen line. Readability 4/5, clarity 3/5 |

Different people in an informal setting, so this shows an improvement, not proof. Full write-up: [USER_TEST.md](USER_TEST.md).

## Field of view
An earlier tester gave 3/5 for readability because of the field of view. `CameraFieldOfView` now sets it (default 80, limited to 50-110, and it turns off HDRP's Physical Camera mode, which ignores the Inspector value). See [FOV_CHANGE.md](FOV_CHANGE.md). After that, Leah found the wide view looked stretched, so a field-of-view slider in Settings is the next step.

## Scope: what this property does and does not include
Included: keyboard-only play of the whole puzzle, arrow-key look, a throw key, an on-screen crosshair, hints, messages and a controls line, text size you can adjust, contrast measured with tests, rebindable keys (Settings) and a user-tested improvement.
Not included: subtitles (the game has no spoken dialogue) and a separate high-contrast mode (the HUD is already white on a dark panel at 7:1 or better). The settings panel (Tab) is driven by the mouse; keyboard-only play does not need it.

## Problems still open (from the user test)
Dark room lighting, the goal is not stated on screen, a field-of-view slider, stepping up onto small edges, and F5 / F9 missing from the controls line. They are listed in [USER_TEST.md](USER_TEST.md) and the README.

## Known limits
- Esc frees the mouse and only a mouse click captures it again, so a keyboard-only player should not press Esc.
