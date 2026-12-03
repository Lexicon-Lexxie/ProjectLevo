# Levo

A first-person, physics-puzzle exploration game in Unity 6 (HDRP, C#), inspired by Half-Life style play.
Solo project by **Lexxie Ayala** for CS110 Final Road.

- Repository: https://github.com/Lexicon-Lexxie/ProjectLevo
- Playable Windows build: https://github.com/Lexicon-Lexxie/ProjectLevo/releases/tag/v1.0.0
- Built with help from **Gemini** and **Claude** (see [AI assistance and credits](#ai-assistance-and-credits)).

## Contents
1. [What the game is](#what-the-game-is)
2. [Run it](#run-it)
3. [Controls](#controls)
4. [What I built](#what-i-built)
5. [Architecture at a glance](#architecture-at-a-glance)
6. [Tests](#tests)
7. [User test](#user-test)
8. [Evidence map](#evidence-map)
9. [Documentation](#documentation)
10. [Project plan and timeline](#project-plan-and-timeline)
11. [My individual explanation](#my-individual-explanation)
12. [AI assistance and credits](#ai-assistance-and-credits)
13. [Known issues and next steps](#known-issues-and-next-steps)

## What the game is
You are in a test room. Pick up the cube, put it on the pressure plate, and the sliding door opens (and a light turns on). Walk through the open door. The room is small on purpose: the point of the project is the engineering around it (modular code, automated tests, save and restore, validated settings and accessible controls), not the level.

**Goal for the player:** open the door.

![The HUD in the test room](Docs/stage6_hud.png)

## Run it

### Option A: play the build (no Unity needed)
1. Open the release page: https://github.com/Lexicon-Lexxie/ProjectLevo/releases/tag/v1.0.0
2. Download the Windows zip, unzip it, run the `.exe`. It opens in the test room.

### Option B: run from source (clean checkout)
1. `git clone https://github.com/Lexicon-Lexxie/ProjectLevo` (or download the repo zip and unzip it).
2. Unity Hub > Add project from disk > select the project folder. Open it with the Unity 6 version in `ProjectSettings/ProjectVersion.txt` (High Definition 3D template). The first open is slow while HDRP shaders compile.
3. Open `Assets/Scenes/TestRoom.unity` and press Play.
4. Pick up the cube, put it on the pressure plate, walk through the open door.

### Run the tests
Window > General > **Test Runner** > **EditMode** > Run All, then **PlayMode** > Run All. Everything should be green. Details in [Docs/TESTING.md](Docs/TESTING.md).

## Controls
| Key | Action |
|---|---|
| W A S D | move |
| Mouse **or arrow keys** | look |
| Space | jump (hold to bunny-hop) |
| E | pick up / drop |
| Left click **or Q** | throw |
| Esc | free the mouse (click to capture it again) |
| F5 / F9 | quick save / quick load |
| Tab | settings panel (sensitivity, volume, keys) |

Jump, Grab, QuickSave and QuickLoad can be changed in the settings panel. The whole puzzle can be completed with the keyboard only. A controls line is shown at the top of the screen until you pick something up for the first time.

## What I built
The contract had six properties (450 points). Each one has its own document and its own tests.

| Property | What it does | Details |
|---|---|---|
| **Working project foundation** (R01) | First-person player with Source-style movement, a physics cube you can pick up, carry, drop and throw, a pressure plate and a sliding door. Published as a Windows build (release v1.0.0). | [ARCHITECTURE](Docs/ARCHITECTURE.md), [PROJECT_PLAN](Docs/PROJECT_PLAN.md) |
| **Modular architecture** (R09) | Small classes with one job each, linked by interfaces and Inspector events. Only `PlayerInputReader` reads devices. A new puzzle target (`PuzzleLight`) was added without editing any existing script. | [ARCHITECTURE](Docs/ARCHITECTURE.md) |
| **Automated regression tests** (R10) | Unity Test Framework suites (EditMode and PlayMode) with Normal, Boundary and Failure cases. A deliberately planted defect is caught by the suite. | [TESTING](Docs/TESTING.md) |
| **Save and restore progress** (R02) | F5 saves, F9 loads: player position and facing, props, door state, scene. One JSON file with a checksum, written atomically, validated completely before anything changes. | [SAVE](Docs/SAVE.md) |
| **Settings that persist** (R04) | Tab opens a panel: mouse sensitivity, volume and four rebindable keys. Saved to their own file (`levo_settings.json`), validated, restored on start; a bad file falls back to defaults without being overwritten. | [SETTINGS](Docs/SETTINGS.md) |
| **Accessible controls and interface** (R08) | Keyboard-only play, an on-screen crosshair, hints and messages, a controls line, contrast measured at 7:1 or better, an adjustable field of view, and a user test that led to a measured improvement. | [ACCESSIBILITY](Docs/ACCESSIBILITY.md), [USER_TEST](Docs/USER_TEST.md) |

## Architecture at a glance
![Class diagram](Docs/Levo_class_diagram.png)

| Folder (`Assets/Levo/Scripts/`) | Job | Depends on |
|---|---|---|
| `Core` | interfaces: `IPlayerInput`, `IKeyBindings`, `ISaveable` | nothing |
| `Player` | input reader (the only class that reads devices), Source-style movement, look, field of view | Core |
| `Interaction` | grab / carry / throw physics props | Core |
| `Puzzle` | triggers (pressure plate) and targets (sliding door, light), linked by Inspector events | nothing |
| `Save` | save and restore progress (F5 / F9) | Core, Player, Interaction, Puzzle |
| `Settings` | persistent settings (Tab) | Core, Player, Save (`SaveFileStore`) |
| `Accessibility` | on-screen hints, controls line, contrast maths | Core, Interaction, Puzzle |

Nothing depends on `Save`, `Settings` or `Accessibility`, so each can be changed or removed without touching the game. Full table in [Docs/ARCHITECTURE.md](Docs/ARCHITECTURE.md).

## Tests
**177 automated tests** (113 EditMode, 64 PlayMode), counted as each `[Test]`, `[UnityTest]` and `[TestCase]` row in `Assets/Levo/Tests`. The number the Test Runner shows is the authority.

| Area | EditMode | PlayMode |
|---|---|---|
| Movement | 14 | 7 |
| Pressure plate, door, plate-to-door chain, grabber | - | 22 |
| Save and restore | 26 | 10 |
| Settings | 41 | 11 |
| Accessibility (contrast, HUD text, keyboard access) | 26 | 10 |
| Field of view | 6 | 4 |

Tests are named `Normal_`, `Boundary_` and `Failure_`. **A planted defect is caught:** I changed friction so it added speed instead of removing it, and 4 friction tests failed; I reverted it and everything passed again ([evidence](Docs/TESTING.md#defect-the-suite-detects-evidence)).

## User test
Two other people played the game without any explanation. Tester 2 took **about 3:00** and needed **3 hints** (no controls were shown on screen). I added a controls line. Leah then took **1:30** with **1 hint**, and readability went from 1/5 to 4/5 and clarity from 0/5 to 3/5. They are different people in an informal setting, so this shows an improvement, not proof. A separate earlier test (Tester 1) led to the field-of-view component. Full write-up: [Docs/USER_TEST.md](Docs/USER_TEST.md).

## Evidence map
| Property | Code | Tests | Docs | Screenshots (in `Docs/`) | Commit |
|---|---|---|---|---|---|
| Working project foundation | `Scripts/Player`, `Interaction`, `Puzzle` | `Tests/` (all) | `ARCHITECTURE.md`, `TESTING.md`, `PROJECT_PLAN.md` | `Stage1_test.png`, `Stage2_test.png`, `Levo_whiteboard.png` | [88a52df](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/88a52df) |
| Modular architecture | `Scripts/Core` and the dependency rules | movement and puzzle tests use `FakePlayerInput` | `ARCHITECTURE.md` | `Levo_class_diagram.png` | refactor [9efdf6d](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/9efdf6db246e46abfa734791d1a961b2d968ef09), new feature [99451a1](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/99451a134d4ad2e1334ff1a9631f07d490fd3022) |
| Automated regression tests | `Tests/EditMode`, `Tests/PlayMode` | all | `TESTING.md` | `stage3_tests_pass.png`, `stage3_defect_caught.png`, `stage3_defect_caught_playmode.png`, `stage3_all_playmode_pass.png` | [7e7988a](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/7e7988a7efe4140604a7dc29d133a456ae98bf58) |
| Save and restore progress | `Scripts/Save` | `SaveSerializerTests`, `SaveFileStoreTests`, `StateJsonTests`, `SaveSystemTests` | `SAVE.md` | `stage4_restore.png`, `stage4_save_file.png`, `stage4_invalid_file.png` | [2340435](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/23404354dd85eee4524245ea317762617dd2651c) |
| Settings that persist | `Scripts/Settings` | `SettingsRulesTests`, `SettingsSerializerTests`, `SettingsManagerTests` | `SETTINGS.md` | `stage5_panel.png`, `stage5_restored.png`, `stage5_file.png`, `stage5_invalid_file.png` | [2b035ac](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/2b035ac91c0432f18d2cfa3c7c4dc2ce1ff4b1f7) |
| Accessible controls and interface | `Scripts/Accessibility`, `Player/PlayerInputReader`, `Player/CameraFieldOfView` | `ContrastMathTests`, `HudTextTests`, `KeyboardAccessTests`, `FovMathTests`, `CameraFieldOfViewTests` | `ACCESSIBILITY.md`, `USER_TEST.md`, `CONTROLS_HINT_CHANGE.md`, `FOV_CHANGE.md` | `stage6_keyboard_only.png`, `stage6_hud.png`, `stage6_contrast_tests.png` | [a5d5abc](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/a5d5abc8a09988ad43953d19ba16713ef9a6ce52), [fd8aa17](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/fd8aa17e313eb93780cf60f80b2c2ba97963ffdc) |

The test, expected and observed results for every property, as I recorded them on the course site, are in [Docs/EVIDENCE.md](Docs/EVIDENCE.md).

## Documentation
| File | What it covers |
|---|---|
| [Docs/PROJECT_PLAN.md](Docs/PROJECT_PLAN.md) | goal, build order and why, tasks, risks, daily log, plan versus what happened |
| [Docs/ARCHITECTURE.md](Docs/ARCHITECTURE.md), `Docs/Levo_class_diagram.png` | every module, dependency rules, the change made without rewriting other code |
| [Docs/TESTING.md](Docs/TESTING.md) | how to run the tests, test types, counts, the planted defect |
| [Docs/SAVE.md](Docs/SAVE.md) | save and restore, invalid-file handling, observed results |
| [Docs/SETTINGS.md](Docs/SETTINGS.md) | persistent settings, invalid-file handling, observed results |
| [Docs/ACCESSIBILITY.md](Docs/ACCESSIBILITY.md) | keyboard access, contrast, feedback, field of view, scope |
| [Docs/USER_TEST.md](Docs/USER_TEST.md) | the two-round user test and the improvement it led to |
| [Docs/CONTROLS_HINT_CHANGE.md](Docs/CONTROLS_HINT_CHANGE.md), [Docs/FOV_CHANGE.md](Docs/FOV_CHANGE.md) | the two changes made after user testing |
| [Docs/EVIDENCE.md](Docs/EVIDENCE.md) | test, expected and observed results for each property |
| [Docs/SITE_RECORD.md](Docs/SITE_RECORD.md) | my plan, huddle, tasks and daily reports exactly as I wrote them on the course site |

## Project plan and timeline
I planned the work as six stages in dependency order: core player and puzzle, modular architecture, tests, save, settings, accessibility. Tests need a modular design, and settings need the save system. Each stage got its own tests before the next one started. Full plan, task list and daily log: [Docs/PROJECT_PLAN.md](Docs/PROJECT_PLAN.md).

| Date | What happened |
|---|---|
| 2026-11-17 | Planning: whiteboard, huddle, task plan, repo set up |
| 2026-11-19 | Stages 1 to 5 built and tested (core, modular, tests, save, settings); first user test |
| 2026-12-01 | Stage 6: accessible controls, HUD, second user test, controls line, field-of-view component; README; Windows build released as v1.0.0 |
| 2026-12-03 | Documentation filled in from the recorded evidence |

## My individual explanation
*This is my own account of what I did and how the project works.*

**What I did myself.** I chose the project and the build order, set up the Unity project and the GitHub repo, and ran every stage in Unity myself. I played the room after each change and fixed what broke: the camera was being flown by a leftover Free Camera script, and movement froze because tiny movements were ignored. I proved the tests work by planting a defect myself (making friction add speed) and watching four tests fail, then reverting it. I tested save and settings by hand, including editing the files to make them invalid. I ran two user tests with other people, used the first to decide on the controls line, and measured the result with the second. I took the screenshots, wrote the claims and published the build. Gemini and Claude helped me write and explain code, and I checked it by running it and the tests; see [AI assistance and credits](#ai-assistance-and-credits).

**How it works, in my words.**
- *One class reads the keyboard.* The game never asks "is E pressed?" directly. Movement and grabbing ask an interface, `IPlayerInput`, and only `PlayerInputReader` implements it with the real devices. That is why the tests can use a `FakePlayerInput` and why the rebinding and arrow-key look only needed changes in one place.
- *Puzzle pieces don't know each other.* A pressure plate fires an event when it turns on or off. The door and the light listen to it through the Inspector. That is how I added `PuzzleLight` without editing any existing script.
- *Save checks everything before it changes anything.* Loading reads the whole file, checks the version, scene, checksum, duplicate ids and every value (no NaN, nothing absurdly far away), and only then moves the player, props and door. If anything is wrong the game stays exactly as it was and says why. Saving writes a temporary file and then replaces the old one, so a crash cannot ruin an existing save.
- *Settings are separate from progress.* Sensitivity, volume and keys live in `levo_settings.json`, so loading a save never changes them. A bad settings file makes the game use defaults, show a message and leave the file alone so I can fix it by hand.
- *Contrast is measured, not guessed.* `ContrastMath` calculates the WCAG contrast ratio. All HUD text is white on an 85% black panel, and a test checks it stays at 7:1 or better over any background, from black to white. A test also checks that light grey on white fails.
- *Tests describe behaviour, including bad cases.* Every test is a Normal, Boundary or Failure case, so the suite covers the exact limits (a prop at exactly 10 kg can be picked up, over 10 kg cannot) and broken inputs (a missing component, a corrupt file).
- *What I learned from the user test.* I could not see the problem myself, because I know the controls. Watching Tester 2 try F, G, H and U showed me that a game without a visible controls line fails its first player; one line on screen cut the time from 3:00 to 1:30.

## AI assistance and credits
**Helpers: Gemini (Google) and Claude (Anthropic).** I used both as AI helpers during this project: they helped me plan the stages, write and explain the C# code, the tests and the documentation, and talk through errors. I did not trust the output on its own: I ran the code in Unity, ran the tests, fixed what failed, tested by hand, and decided what went into the project. The claims on the course site only state what I built and tested myself.

**Other credits**
- Unity High Definition 3D template content is by Unity Technologies. No Valve assets are used.
- User testing: Tester 1, Tester 2 (Vinh) and Leah, who played the game and gave honest feedback.
- Course: CS110 Final Road, instructor-verified.

## Known issues and next steps
Known issues (all written down in the docs, none hidden):
- The room is dark for some players (Tester 2 rated readability 1/5).
- A wide field of view can look stretched (Leah); the field of view is set on `CameraFieldOfView`, and there is no slider yet.
- The goal is not stated on screen (clarity was 3/5 for Leah).
- The player cannot step up onto small edges (Character Controller Step Offset is not raised).
- F5 / F9 are not shown in the controls line, and there is no reset-progress button.
- A prop trapped under the closing door can clip into the door.
- The settings panel is mouse-driven (keyboard-only play does not need it), and left-clicking a panel button while holding a prop also throws the prop.
- The test room is a framework room, not a finished level: the door is a plain slab and the lighting is basic.
- Not built: subtitles and a high-contrast mode (the game has no speech; see [Docs/ACCESSIBILITY.md](Docs/ACCESSIBILITY.md)).

Next steps, in order: lighting for the room, an on-screen "Goal: open the door", a field-of-view slider in Settings, raising the Step Offset, adding F5 / F9 to the controls line.
