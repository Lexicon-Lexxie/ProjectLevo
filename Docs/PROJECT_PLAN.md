# Project plan: Levo

Solo project by Lexxie Ayala, CS110 Final Road. Plan made on 2026-11-17 and followed to 2026-12-01.

> The plan, huddle, tasks and daily reports exactly as I wrote them on the course site are in [SITE_RECORD.md](SITE_RECORD.md).

## Goal
A working scene where the player can walk in first person, pick up and throw a physics prop, press a button to open a door, and save and reload that puzzle state.

**Who it is for:** fans of Half-Life and Run Think Shoot Live style exploration and physics puzzles. Engine and language: Unity 6.6 (HDRP) and C#.

![Project whiteboard: goal, inputs, build, test, deliver](Levo_whiteboard.png)

## How I understood the pipeline
Goal (working project) → Inputs (code and assets) → Build (core interaction, then modules, tests, save, settings, accessibility) → Test (expected behavior at each stage) → Deliver (source, README, run guide and evidence).

## The contract
Six properties, 450 points in total.

| Code | Property | Points |
|---|---|---|
| R01 | Working project foundation (working source and build 60, authored logic 35, meaningful tests 20, run guide and evidence map 20, individual explanation 15) | 150 |
| R10 | Automated regression tests | 75 |
| R09 | Modular architecture | 75 |
| R08 | Accessible controls and interface | 50 |
| R02 | Save and restore progress | 50 |
| R04 | Settings that persist | 50 |

## Plan and why this order
I chose a small, testable scope for one developer and built it in dependency order:

1. **Core player and puzzle.** Nothing else can be tested until the room can be played.
2. **Modular architecture.** Tests need a design where input can be replaced by a fake.
3. **Automated tests.** Written before save and settings, so every later stage is protected.
4. **Save and restore.** JSON files, because they are easy to validate and test.
5. **Settings.** Needs the save system's safe file writing.
6. **Accessibility.** Needs the settings (rebindable keys) and a finished room to test with real people.

Each stage got its own tests before the next one started. I work alone, so every decision and task is mine.

## Tasks
Task owner for all eight: me. Dates are the due dates I set on 2026-11-17.

| Task | Due | What it had to show | Result |
|---|---|---|---|
| Build: core interaction | 2026-11-24 | First-person movement (acceleration, friction, air control, jump), pick up, carry and throw a prop, a button opens a door, solvable with 0 console errors | Done. Movement, grab/throw and the plate-door puzzle work and are tested. |
| Test: expected behavior | 2026-11-25 | Play the room start to finish, record the result, screenshot of the Console showing 0 errors, evidence in the repo | Done. Every stage was played and tested; the stage 6 set added 48 new tests, all passing. |
| Modular architecture | 2026-11-27 | Code split into modules, class diagram in the repo, change one system without rewriting the others | Done. `Docs/Levo_class_diagram.png`, `ARCHITECTURE.md`, `PuzzleLight` added without editing existing scripts. |
| Automated tests | 2026-12-01 | EditMode and PlayMode tests for normal, boundary and failure cases, a planted defect caught by the suite | Done. See [TESTING.md](TESTING.md). |
| Save and restore | 2026-12-03 | State saved to JSON, restored after close and reopen, invalid file handled without crashing | Done. See [SAVE.md](SAVE.md). |
| Persistent settings | 2026-12-05 | Sensitivity, volume and keybinds changed, validated, saved and restored | Done. See [SETTINGS.md](SETTINGS.md). |
| Accessible controls | 2026-12-08 | Keyboard-only play, rebindable keys, one issue found by testing and fixed | Done. See [ACCESSIBILITY.md](ACCESSIBILITY.md) and [USER_TEST.md](USER_TEST.md). |
| Deliver: source + evidence | 2026-12-10 | Repo on GitHub with source, README with run instructions and evidence map, test screenshots, credits, individual explanation, opens and runs from a fresh clone | Done. Windows build released as v1.0.0; README, docs and screenshots in the repo. |

## Risks I wrote down, and what happened
| Risk (2026-11-17) | What happened |
|---|---|
| 53 hours is tight for six stages; I might have to cut the puzzle to one button and one door | The puzzle stayed small on purpose: one pressure plate, one door, one light. All six stages were finished. |
| Physics props and movement can feel wrong or glitch (clipping, falling through the floor) | I playtested after every change. Two real defects were found and fixed in stage 1 (a leftover Free Camera script flying the camera, and movement freezing because tiny moves were ignored). One glitch is still open: a prop trapped under the closing door can clip into the door. |
| Unknown: which assets I can use and credit | No outside assets beyond the Unity HDRP template content. Credited in the README. |
| Unknown: how much of the "Source-style" movement to build | Acceleration, friction, air strafing, jump and gravity, with a bunny-hop when you hold jump. No other Source features. |

What I planned to test: the room is solvable with 0 console errors, saved state restores after closing and reopening, an invalid save file is handled, settings persist, and the game can be played with the keyboard only. All five were tested; the results are in [EVIDENCE.md](EVIDENCE.md).

## Plan versus what happened
- **Class names.** I planned PlayerController, PhysicsInteraction, PuzzleSystem, SaveSystem, SettingsManager and UIManager. The built game splits these into smaller classes (for example `PlayerInputReader`, `PlayerMovement`, `PlayerLook`, `PhysicsGrabber`, `PressurePlate`, `SlidingDoor`), and the on-screen text is `AccessibilityHud` and `SettingsPanel` instead of one `UIManager`. The responsibilities are the same; see [ARCHITECTURE.md](ARCHITECTURE.md).
- **Accessibility scope.** The task text mentioned menus that work with the keyboard only, subtitles and a high-contrast option. What I built is keyboard-only play of the whole puzzle, rebindable keys, an on-screen HUD with measured contrast, and an adjustable field of view. The game has no spoken dialogue, so there is nothing to subtitle, and there is no separate high-contrast mode (the HUD is already white on a dark panel at 7:1 or better). The settings panel itself is mouse-driven.
- **Settings file name.** The plan said `settings.json`; the file is `levo_settings.json`.

## Daily log
| Date | Worked on | Next | Blocker |
|---|---|---|---|
| 2026-11-17 | Planning for Levo: whiteboard (six-stage build order and module diagram), mission and shared decisions in the huddle, task plan with owners, results and deadlines. Planning finished; the Unity build had not started. | Create the Unity project in the ProjectLevo repo, add a first-person player controller, test that it moves and jumps with 0 console errors. | None. Question: how detailed the Source-style movement needs to be; I started with simple acceleration, friction and jump. |
| 2026-11-19 | Finished and tested the save and settings systems; filled in the claims for modular architecture, regression tests, save and settings; cleaned up the repo and README. Built the accessibility stage (keyboard-only play, contrast-checked hints) and ran a first user test, where the tester rated it 3/5 because of the field of view. | Apply the field-of-view fix, retest with the same task, record before and after in USER_TEST.md, fill in the accessibility claim, then make a clean-checkout build, the run guide and my own explanation. | None. Waiting on the retest results. |
| 2026-12-01 | Ran two user tests of the accessibility stage and used the first to add an on-screen controls line (the second tester finished in 1:30 instead of 3:00, with fewer hints). Added a camera field-of-view component with tests, finished the claim text for the accessibility, modular, test, save and settings properties, updated the README with a run guide and evidence map, and published a Windows build as a GitHub release (v1.0.0). | Check the build and a clean clone once more, write my individual explanation, fix the problems the testers found (dark room lighting, goal on screen, field-of-view slider). | None. |
| 2026-12-03 | Filled in the documentation from the recorded evidence: this plan, the evidence file, updated architecture, testing, save, settings and accessibility docs, and the README with the individual explanation and AI credits. | Optional improvements from the testers' feedback (see the README's known issues). | None. |

## Commits by stage
| Stage | Commit |
|---|---|
| 1: movement, grab/throw, plate and door | [88a52df](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/88a52df) |
| 2: modular (refactor, then `PuzzleLight`) | [9efdf6d](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/9efdf6db246e46abfa734791d1a961b2d968ef09), [99451a1](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/99451a134d4ad2e1334ff1a9631f07d490fd3022) |
| 3: automated tests, defect caught and fixed | [7e7988a](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/7e7988a7efe4140604a7dc29d133a456ae98bf58) |
| 4: save and restore | [2340435](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/23404354dd85eee4524245ea317762617dd2651c) |
| 5: persistent settings | [2b035ac](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/2b035ac91c0432f18d2cfa3c7c4dc2ce1ff4b1f7) |
| 6: accessible controls and the controls line | [a5d5abc](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/a5d5abc8a09988ad43953d19ba16713ef9a6ce52) |
| 6: field-of-view component | [fd8aa17](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/fd8aa17e313eb93780cf60f80b2c2ba97963ffdc) |
