# Controls hint (the user-tested improvement)

**Problem seen in the user test (Round 1):** the tester took about 3 minutes and needed three verbal hints. He could not find the interact key (tried F, G, H, U), did not know the arrow keys look around, and said "you make a game without a user manual". The "Press E" hint only appears once you are already looking at the cube.

**Change:** `AccessibilityHud` now shows a controls line at the top of the screen from the start ("WASD move / Arrow keys look / Space jump / E pick up / drop / Q throw / Tab settings"). The key names follow the current key bindings. It stays until the player has picked something up once, because that is the moment they have learned the interact key.

**Where:** `Scripts/Accessibility/HudText.cs` (`ControlsHint`), `AccessibilityHud.cs` (`ControlsHintVisible`).
**Commit:** [a5d5abc](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/a5d5abc8a09988ad43953d19ba16713ef9a6ce52).
**Result:** Tester 2 took about 3:00 with 3 hints before the change; Leah took 1:30 with 1 hint after it ([USER_TEST.md](USER_TEST.md)).
**Tests:** 2 new EditMode tests in `HudTextTests`, 1 new PlayMode test in `KeyboardAccessTests`.
