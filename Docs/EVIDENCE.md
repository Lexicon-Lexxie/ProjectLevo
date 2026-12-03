# Evidence: test, expected and observed results

These are the claims I recorded on the course site for each property, copied as written. Each test line is *input → expected → observed*. Test counts are as recorded when each stage was finished; the current totals are in [TESTING.md](TESTING.md) and the README. The professor can check every statement here against the code, the tests and the screenshots listed under each property.

## R01 Working project foundation

**What actually works**

In Unity 6.6 (HDRP), TestRoom runs with a first-person player (WASD, mouse look, jump, Source-style acceleration and friction). I can pick up a physics cube with E, throw it with left click, and drop it. A pressure plate opens a sliding door while the cube rests on it and closes it when removed. The scripts are in Assets/Levo/Scripts (Player, Interaction, Puzzle).
A Windows build is published as a GitHub release (v1.0.0). The repo also has save/restore, persistent settings, accessibility and a modular, tested codebase; the README has a run guide from a clean checkout and an evidence map.

**Test: input → expected → observed**

- WASD + mouse -> walk and look at head height -> observed: walks and looks correctly after I fixed two defects (a leftover Free Camera script was flying the camera, and movement froze because tiny moves were ignored).
- E on cube within 3.5 m, then left click -> pick up, then throw -> observed: works.
- Cube on plate, then removed -> door opens, then closes -> observed: works.
- Cube trapped under the closing door -> no crash -> observed: 0 console errors; the door clips into the cube (known issue).
- Clean checkout: clone the repo into a new folder, open it in Unity, press Play in TestRoom, run all tests -> opens, plays, tests green -> observed: Game runs at steady fps, and runs correctly.
- Build: unzip the release, run the .exe -> opens in TestRoom and plays -> observed: Game runs in fullscreen and runs exactly like the test build.

**Evidence (files, commits, location)**

Docs/Stage1_test.png, Assets/Levo/Scripts/, repo github.com/Lexicon-Lexxie/ProjectLevo, commit: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/7f5a74f0cb7606470155924da454e871d3b7c7b0 release: https://github.com/Lexicon-Lexxie/ProjectLevo/releases/tag/v1.0.0

## R09 Modular architecture

**What actually works**

The code is split into Core (IPlayerInput), Player (PlayerInputReader, PlayerMovement, PlayerLook), Interaction (PhysicsGrabber, Grabbable) and Puzzle (PuzzleTrigger, PressurePlate, SlidingDoor, PuzzleLight). Only PlayerInputReader reads the keyboard/mouse; the other Player and Interaction scripts use the IPlayerInput interface, so they don't depend on each other. Puzzle triggers and targets are linked by Inspector events, not code references. The class diagram and responsibilities are in Docs/Levo_class_diagram.png and Docs/ARCHITECTURE.md.

**Test: input → expected → observed**

- After the refactor, walk, jump, pick up and throw the cube, and use Esc/click for the cursor -> same behavior as before -> observed: all worked, 0 console errors.
- Added a new target, PuzzleLight, and wired it to the existing PressurePlate -> the light turns on with the door -> observed: works, and no existing script was edited (git show --stat on that commit lists only the new file and the scene).

**Evidence (files, commits, location)**

Docs/Levo_class_diagram.png, Docs/ARCHITECTURE.md. Refactor commit: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/9efdf6db246e46abfa734791d1a961b2d968ef09 New-feature commit: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/99451a134d4ad2e1334ff1a9631f07d490fd3022 Repo: github.com/Lexicon-Lexxie/ProjectLevo

## R10 Automated regression tests

**What actually works**

43 automated tests in Assets/Levo/Tests using Unity's Test Framework: 14 EditMode tests for the movement math (MovementMath) and 29 PlayMode tests for PressurePlate, SlidingDoor, the plate-to-door chain, PlayerMovement and PhysicsGrabber. PlayMode tests use a FakePlayerInput (possible because of the IPlayerInput interface) instead of a keyboard. Tests are named Normal_, Boundary_ and Failure_. All pass. How to run: Window > General > Test Runner > Run All. Details are in Docs/TESTING.md.

**Test: input → expected → observed**

- Normal: prop on plate opens the door -> door opens, closes when removed -> observed: passes.
- Boundary: prop mass exactly at the plate's requirement activates it, just below does not; prop at 10 kg can be picked up, over 10 kg cannot -> observed: passes.
- Failure: destroyed prop on the plate, missing Rigidbody, missing Grabbable, missing input component, huge frame time in friction -> observed: handled, passes.
- Defect the suite detects: I changed friction in MovementMath.ApplyFriction so it added speed instead of removing it -> expected: tests fail -> observed: 4 friction tests failed; I reverted it and all tests passed again.
- Test bug found along the way: 4 grabber tests first failed because my fake input missed one-frame button presses; I fixed the fake input so presses can't be lost, and all tests passed.

**Evidence (files, commits, location)**

Docs/stage3_tests_pass.png, Docs/stage3_defect_caught.png, Docs/stage3_defect_caught_playmode.png, Docs/stage3_all_playmode_pass.png, Docs/TESTING.md, Assets/Levo/Tests/. Commit: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/7e7988a7efe4140604a7dc29d133a456ae98bf58 Repo: github.com/Lexicon-Lexxie/ProjectLevo

## R02 Save and restore progress

**What actually works**

Press F5 to save and F9 to load. The game saves the player's position and facing, each physics prop's position and rotation, each door's open/closed state and the scene name to one JSON file (levo_save.json in Unity's per-user data folder). A SaveSystem finds every object that implements ISaveable, so adding a new saveable thing needs no change to the SaveSystem. Loading is all-or-nothing: the whole file and every entry are validated before anything in the scene changes. Invalid files (empty, not JSON, truncated, hand-edited, wrong version or scene, duplicate ids, or impossible values such as NaN or a prop 1e30 meters away) are refused with an on-screen message and the game is left unchanged. Writing is atomic (temp file then replace). Details are in Docs/SAVE.md.

**Test: input → expected → observed**

- Normal: save, move everything, load -> player, prop and door return to the saved state -> observed: passes (automated and by hand).
- Close and reopen: put the cube on the plate, walk to a corner, F5, stop Play, Play again, F9 -> same corner, cube position and open door restored -> observed: My position was reset to where I last saved as well as the cube, door and light. A PlayMode test also destroys every object and the SaveSystem, rebuilds them and loads from the file.
- Boundary: no save file -> "No save file yet" and nothing changes; saving twice keeps only the latest; entries for objects that no longer exist are ignored -> observed: passes.
- Failure: garbage file, truncated file, one bad entry (prop at 1e30 m), file from another scene, duplicate Save Ids -> refused with a message, nothing restored (not even the valid player entry) -> observed: passes. By hand: I edited a number in the file, pressed F9 -> "Nothing was changed" -> observed: Notifier at the top of the screen explained what went wrong and said "Nothing was changed".
- Automated: 25 EditMode and 9 PlayMode tests for saving; all pass: Yes.

**Evidence (files, commits, location)**

Docs/stage4_restore.png, Docs/stage4_save_file.png, Docs/stage4_invalid_file.png, Docs/SAVE.md, Assets/Levo/Scripts/Save/, Assets/Levo/Tests/. Commit: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/23404354dd85eee4524245ea317762617dd2651c Repo: github.com/Lexicon-Lexxie/ProjectLevo

## R04 Settings that persist

**What actually works**

Press Tab to open a settings panel with mouse sensitivity (0.01 to 1), volume (0 to 100%) and four rebindable keys (Jump, Grab, QuickSave, QuickLoad). Changes apply immediately. Save writes them to levo_settings.json, a separate file from the progress save (levo_save.json). On start the game loads the file and re-applies every setting. Everything is validated before anything is applied: version, ranges, NaN, unknown or missing actions, reserved keys (W A S D, Esc, Tab) and two actions on one key. A missing or invalid file never crashes the game: defaults are used, a message says why, and the bad file is left untouched. Keys are changed in one place only (PlayerInputReader). Details: Docs/SETTINGS.md.

**Test: input → expected → observed**

- Normal: set sensitivity 0.40, volume 65%, Jump = Left Shift, press Save, stop Play, press Play again -> same values and Left Shift jumps -> observed: the panel showed the same sensitivity, volume and Jump key after reopening, and Left Shift made the player jump. A PlayMode test also destroys and rebuilds everything and loads from the file.
- Independent of progress: settings persist without touching levo_save.json -> observed: settings came back from levo_settings.json, a separate file from the progress save.
- Boundary: sensitivity 0.01 and 1, volume 0 and 1 accepted; 0.009, 1.01 and -0.01 refused -> observed: all pass in the automated tests.
- Failure: set "sensitivity" to 50 in the file, press Play -> defaults, Console warning, no crash, file not overwritten -> observed: the game started with default settings, the Console showed a warning that the settings file was invalid, and the file was left as I edited it. Also garbage text, truncated file, unknown action, W as a key and two actions on one key are all refused and the defaults are used (automated tests).
- Automated: 39 EditMode and 11 PlayMode tests for settings, all pass: yes.

**Evidence (files, commits, location)**

Docs/stage5_panel.png, Docs/stage5_restored.png, Docs/stage5_file.png, Docs/stage5_invalid_file.png, Docs/SETTINGS.md, Assets/Levo/Scripts/Settings/, Assets/Levo/Tests/. Commit: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/2b035ac91c0432f18d2cfa3c7c4dc2ce1ff4b1f7 Repo: github.com/Lexicon-Lexxie/ProjectLevo

## R08 Accessible controls and interface

**What actually works**

The main activity (pick up the cube, put it on the plate, walk through the open door) can be done with the keyboard only: WASD move, arrow keys look, Space jump, E pick up/drop, Q throw. The mouse still works. An on-screen HUD shows a crosshair, hints for what you can do right now ("Press E to pick up", "Press E to drop, Q to throw", "Too heavy to lift") and short messages ("Picked up", "PressurePlate pressed"). All HUD text sits on a dark panel; automated tests measure the contrast at 7:1 or better (AAA) over any background, about 15:1 in the worst case. A controls line is shown from the start until the player picks something up, and its key names follow the settings. The field of view is set by a component (default 80, limited to 50 to 110) that also switches off HDRP's Physical Camera mode. Details: Docs/ACCESSIBILITY.md.

**Test: input → expected → observed**

- Keyboard only: complete the puzzle with no mouse -> door opens, player walks through -> observed: yes, Docs/stage6_keyboard_only.png. Automated: the real input reader has a keyboard binding for Move, Look, Jump, Grab and Throw, and a plate is pressed using only grab/drop actions -> observed: Pass
- Contrast: HUD text on its panel over every scene brightness from black to white -> 7:1 or better; a bad colour (light grey on white) must fail the check -> observed: Pass (ContrastMathTests).
- Feedback: look at a light prop, pick it up, look at a 50 kg prop -> "Press E to pick up", "Press E to drop, Q to throw", "Too heavy to lift (limit 10 kg)" -> observed: Pass (KeyboardAccessTests).
- User test, round 1 (Tester 2, before the controls line): task "open the door", no controls shown -> finished in about 3:00 with 3 hints; guessed F/G/H/U for interact, did not find arrow-key look; readability 1/5 (room too dark), clarity 0/5.
- Improvement made: controls line on screen from the start, kept until the first pick-up, key names follow the settings.
- User test, round 2 (Leah, a different person, after the change): same task -> finished in 1:30 with 1 hint (which object was the door); found the controls from the on-screen line; readability 4/5, clarity 3/5. Different people in an informal setting, so this shows an improvement, not proof. Problems still open (in Docs/USER_TEST.md): wide field of view looked stretched, room is dark, goal not stated on screen.
- Automated: 48 new tests for this stage (contrast, HUD text, keyboard access, field of view, controls line), all pass: Yes.

**Evidence (files, commits, location)**

Docs/ACCESSIBILITY.md, Docs/USER_TEST.md, Docs/CONTROLS_HINT_CHANGE.md, Docs/FOV_CHANGE.md, Docs/stage6_keyboard_only.png, Docs/stage6_hud.png, Docs/stage6_contrast_tests.png, Assets/Levo/Scripts/Accessibility/, Assets/Levo/Tests/. Commit: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/a5d5abc8a09988ad43953d19ba16713ef9a6ce52. Repo: github.com/Lexicon-Lexxie/ProjectLevo

---

Course-site claim boxes are saved with the course server; this file is the copy that lives with the code.
