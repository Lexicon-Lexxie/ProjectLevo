# User test of an accessibility improvement

Two people other than the developer played Levo. What the first one struggled with decided the improvement, and the second one tested it. The developer did not explain the controls to either one; hints that were given are counted below.

Task given (read out, nothing else said): "Open the door."

## Round 1 (before the change): Tester 2
- Tester: Tester 2 Vinh, Gamer
- Date: 2026-12-01
- Build tested: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/86d2fc67f9945096bd86acb3935219ac599d5590
- The game showed no controls on screen.

| Measure | Result |
|---|---|
| Finished the task? | Yes |
| Time to finish | About 3:00 |
| Hints from the developer | 3 (the interact key is E, the arrow keys look around, "it's a puzzle") |
| Readability (1 hard - 5 easy) | 1 ("the room is just black, too dark") |
| Clarity of what to do next (1 - 5) | 0 |

What happened: he did not know which key interacts and tried F, G, H and U. He did not know the arrow keys look around until he was told. He said "you make a game without a user manual". Once he knew E, the on-screen "Press E to pick up" hint worked and he finished.

Most important problem: nothing on screen told the player the controls.

## The change
- What I changed: `AccessibilityHud` now shows a controls line at the top of the screen from the start ("WASD move, Arrow keys look, Space jump, E pick up / drop, Q throw, Tab settings"). It stays until the player has picked something up once. The key names follow the current key bindings. Details in `Docs/CONTROLS_HINT_CHANGE.md`.
- Also changed earlier, from a separate earlier test (Tester 1, 3/5 readability, "terrible field of view"): the camera field of view is set by `CameraFieldOfView` and HDRP's Physical Camera mode is switched off (`Docs/FOV_CHANGE.md`).
- Why: it answers the Round 1 problem directly, since the player cannot guess controls that are never shown.
- Files: `Assets/Levo/Scripts/Accessibility/HudText.cs`, `AccessibilityHud.cs`.
- Commit: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/86d2fc67f9945096bd86acb3935219ac599d5590

## Round 2 (after the change): Leah
- Tester: Leah, Gamer
- Date: 2026-12-01
- Build tested: https://github.com/Lexicon-Lexxie/ProjectLevo/commit/86d2fc67f9945096bd86acb3935219ac599d5590
- Same task, same measures.

| Measure | Tester 2 (before) | Leah (after) |
|---|---|---|
| Finished? | Yes | Yes |
| Time to finish | About 3:00 | 1:30 |
| Hints from the developer | 3 | 1 (which object was the door) |
| Readability (1-5) | 1 | 4 |
| Clarity of next step (1-5) | 0 | 3 |

What happened: Leah found the controls from the on-screen line and needed no help with keys. She was thrown off by the wide field of view ("is the wall stretching?"), could not walk onto a low platform edge, and said the door does not look like a door (it is a test room).

## Result
With the controls line, the second tester finished in half the time (3:00 to 1:30) with a third of the hints (3 to 1), and both ratings went up (readability 1 to 4, clarity 0 to 3). This compares two different people in an informal setting while the developer was talking, so it shows an improvement, not proof.

## Problems still open
- Wide field of view makes walls look stretched: add an FOV slider to Settings.
- The room is dark for some players (Tester 2's readability 1): add lighting to TestRoom.
- The goal is not stated on screen (clarity is only 3/5 for Leah): show "Goal: open the door".
- The player cannot step up onto small edges: raise Step Offset on the Character Controller.
- F5 / F9 (save / load) are not mentioned in the controls line, and there is no reset-progress button.
