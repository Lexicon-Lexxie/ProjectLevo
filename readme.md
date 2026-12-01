# Levo

A first-person, physics-puzzle exploration game in Unity (C#), inspired by Half-Life style play.
Solo project by Lexxie Ayala for CS110 Final Road.
Repo: https://github.com/Lexicon-Lexxie/ProjectLevo

## Run guide (from a clean checkout)
1. `git clone https://github.com/Lexicon-Lexxie/ProjectLevo` (or download the zip and unzip it).
2. Unity Hub -> Add project from disk -> select the project folder. Open it with the Unity 6 version shown in
   `ProjectSettings/ProjectVersion.txt` (High Definition 3D template). The first open is slow while HDRP shaders compile.
3. Open `Assets/Scenes/TestRoom.unity` and press Play.
4. The goal: open the door. Pick up the cube, put it on the pressure plate, walk through the open door.
5. Run the tests: Window > General > Test Runner > EditMode, Run All, then PlayMode, Run All. All should be green.

## Controls
| Key | Action |
|---|---|
| W A S D | move |
| Mouse or arrow keys | look |
| Space | jump (hold to bunny-hop) |
| E | pick up / drop |
| Left click or Q | throw |
| Esc | free the mouse (click to capture it again) |
| F5 / F9 | quick save / quick load |
| Tab | settings panel (sensitivity, volume, keys) |

Jump, Grab, QuickSave and QuickLoad can be changed in the settings panel. The whole puzzle can be completed with the keyboard only.

## Folder map
| Path | Contents |
|---|---|
| `Assets/Levo/Scripts/Core` | interfaces: `IPlayerInput`, `IKeyBindings`, `ISaveable` |
| `Assets/Levo/Scripts/Player` | input reader (the only class that reads devices), Source-style movement, mouse look |
| `Assets/Levo/Scripts/Interaction` | grab / carry / throw physics props |
| `Assets/Levo/Scripts/Puzzle` | triggers (pressure plate) and targets (sliding door, light) |
| `Assets/Levo/Scripts/Save` | save and restore progress (F5 / F9) |
| `Assets/Levo/Scripts/Settings` | persistent settings (Tab) |
| `Assets/Levo/Scripts/Accessibility` | on-screen hints, controls line, contrast maths |
| `Assets/Levo/Tests` | EditMode and PlayMode tests |
| `Assets/Scenes/TestRoom.unity` | the playable test room |
| `Docs/` | design docs and evidence screenshots |

## Evidence map
| Property | Code | Tests | Docs | Screenshots (in `Docs/`) |
|---|---|---|---|---|
| Working project foundation | `Scripts/Player`, `Interaction`, `Puzzle` | `Tests/` (all) | `ARCHITECTURE.md`, `TESTING.md` | `Stage1_test.png`, `Stage2_test.png`, `Levo_whiteboard.png` |
| Modular architecture | `Scripts/Core` and the dependency rules | movement and puzzle tests use `FakePlayerInput` | `ARCHITECTURE.md`, `Levo_class_diagram.png` | `Levo_class_diagram.png` |
| Automated regression tests | `Tests/EditMode`, `Tests/PlayMode` | all | `TESTING.md` | `stage3_tests_pass.png`, `stage3_defect_caught.png`, `stage3_defect_caught_playmode.png`, `stage3_all_playmode_pass.png` |
| Save and restore progress | `Scripts/Save` | `SaveSerializerTests`, `SaveFileStoreTests`, `StateJsonTests`, `SaveSystemTests` | `SAVE.md` | `stage4_restore.png`, `stage4_save_file.png`, `stage4_invalid_file.png` |
| Settings that persist | `Scripts/Settings` | `SettingsRulesTests`, `SettingsSerializerTests`, `SettingsManagerTests` | `SETTINGS.md` | `stage5_panel.png`, `stage5_restored.png`, `stage5_file.png`, `stage5_invalid_file.png` |
| Accessible controls and interface | `Scripts/Accessibility`, `Player/PlayerInputReader` | `ContrastMathTests`, `HudTextTests`, `KeyboardAccessTests` | `ACCESSIBILITY.md`, `USER_TEST.md`, `CONTROLS_HINT_CHANGE.md`, `FOV_CHANGE.md` | `stage6_keyboard_only.png`, `stage6_hud.png`, `stage6_contrast_tests.png` |

## Documentation
| File | What it covers |
|---|---|
| `Docs/ARCHITECTURE.md`, `Docs/Levo_class_diagram.png` | modules, responsibilities, dependency rules |
| `Docs/TESTING.md` | how to run the tests, test types, the planted defect |
| `Docs/SAVE.md` | save and restore, invalid-file handling |
| `Docs/SETTINGS.md` | persistent settings, invalid-file handling |
| `Docs/ACCESSIBILITY.md` | keyboard access, contrast, feedback |
| `Docs/USER_TEST.md` | the user test and the improvement it led to |
| `Docs/CONTROLS_HINT_CHANGE.md`, `Docs/FOV_CHANGE.md` | the two changes made after user testing |

## Status
- Stage 1 (Core): Done
- Stage 2 (Modular): Done
- Stage 3 (Tests): Done
- Stage 4 (Save): Done
- Stage 5 (Settings): Done
- Stage 6 (Accessibility): Done
- Build: Done, published as GitHub release v1.0.0 (Windows)

## Known issues
- A prop trapped under the closing door can clip into the door.
- The settings panel is mouse-driven (keyboard-only play does not need it).
- The test room is a framework room, not a finished level (the door is a plain slab, lighting is basic).

## Credits
Unity High Definition 3D template content is by Unity Technologies. No Valve assets are used.
