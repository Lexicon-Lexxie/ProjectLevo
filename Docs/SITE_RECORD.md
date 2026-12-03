# Course-site record (as written)

Everything I entered on the course site that is evidence of my work, copied word for word from the saved data. Private items (receipt codes, recovery key, attendance and grade records) are left out on purpose. Where a statement here is older than the final state of the project, the README and the other docs are the current version (for example, the task descriptions were written on 2026-11-17 before the work started).

## Project

- **Name:** Levo
- **Engine:** Unity / C#
- **Path chosen:** explore (solo)
- **Project description (at sign-up):** I will make a unity game that allows exploration and will have physic based puzzles, kind of like Half-Life. I want it to appeal to fans of Half-Life/RunThinkShootLive
- **Selected properties:** access, tests, modular, save, settings
- **Notes:** I will be the developer of the entire project. I plan on working solo
- **Git evidence (day 1):** I added and commit a simple readme
- **AI used:** Gemini and Claude
- **How I verify AI output:** I will run the code and ensure it runs correctly
- **Repository:** https://github.com/Lexicon-Lexxie/ProjectLevo

## Plan (as written)

I chose a first-person, physics-puzzle exploration game in Unity (C#) inspired by Half-Life style play, because it is a small, testable scope for one developer. I chose to build in this order: core player and puzzle, then modular architecture, tests, save, settings and accessibility. The order follows the dependencies in my contract: tests need a modular design, and settings need the save system. I chose JSON files for saves and settings because they are easy to validate and test. Each stage gets its own test so I know it works before the next one starts. I work solo with no support team, so all decisions and tasks are mine.

## Huddle (as written)

**Goal:** A working scene where the player can walk in first person, pick up and throw a physics prop, press a button to open a door, and save and reload that puzzle state.

**My role and how I understand the work:** In my role as the only developer, I will write all the code, set up the Unity project and Git repo (ProjectLevo), make the documentation, and run the tests. I understand the pipeline as: Goal (working project) → Inputs (code and assets) → Build (core interaction, then modules, tests, save, settings, accessibility) → Test (expected behavior at each stage) → Deliver (source, README, run guide and evidence). I will use AI (Gemini and Claude) for help, but I will run and check all code myself to make sure it works, and I will explain my own contribution in my own words.

**Risks, open questions and what I will test:** Risks: 53 hours is tight for six stages, so I may cut the puzzle to one button and one door if time runs short. Physics props and movement can feel wrong or glitch (clipping, objects falling through the floor), so I will playtest often. Open questions: which assets I can use and credit, and how much of the "Source-style" movement I should build. What I will test: the room is solvable with 0 console errors, saved state restores after closing and reopening, an invalid save file is handled, settings persist, and the game can be played with the keyboard only.

## Requirements (from the contract)

| Code | Property | What has to be shown |
|---|---|---|
| R01 | Working project foundation | Working source and build (60); authored program logic (35); meaningful tests (20); run guide and evidence map (20); individual explanation (15). |
| R08 | Accessible controls and interface | Demonstrate keyboard access, readable contrast, clear feedback and one user-tested accessibility improvement. |
| R10 | Automated regression tests | Run meaningful normal, boundary and failure tests. Show a defect the suite detects. |
| R09 | Modular architecture | Show a module/class diagram, clear responsibilities and a change made without rewriting unrelated systems. |
| R02 | Save and restore progress | Save meaningful state; close and reopen the program; demonstrate correct restoration and invalid-file handling. |
| R04 | Settings that persist | Provide useful settings, validate changes, save them and demonstrate restoration. This must extend beyond the same progress data. |

## Tasks (as written, with final results)

### Build: core interaction
- **Due:** 2026-11-24
- **Done:** yes
- **Description:** In Unity, the player moves in first person (acceleration, friction, air control, jump), can pick up, carry and throw a physics prop, and a button opens a door. The room can be solved from start to finish with 0 console errors.
- **Result (2026-12-03):** No new work today. Already working and tested.

### Test: expected behavior
- **Due:** 2026-11-25
- **Done:** yes
- **Description:** I play the room start to finish and record the result. The movement, prop pickup and button-door puzzle behave as described, with a screenshot of the Console showing 0 errors. Any failure is fixed and retested, and the evidence is saved in the repo.
- **Result (2026-12-03):** No new tests today. Checked the test counts against the repo (113 EditMode, 64 PlayMode) and corrected the docs.

### Deliver: source + evidence
- **Due:** 2026-12-10
- **Done:** yes
- **Description:** The ProjectLevo repo is pushed to GitHub and contains the Unity source, a README with run instructions and an evidence map, test screenshots, credits for any outside assets, and my individual explanation. The project opens and runs from a fresh clone.
- **Result (2026-12-03):** Documentation filled in: README with run guide, evidence map, individual explanation and AI credits; plan, evidence and site-record files added.

### Modular architecture
- **Due:** 2026-11-27
- **Done:** yes
- **Description:** Code is split into PlayerController, PhysicsInteraction, PuzzleSystem, SaveSystem, SettingsManager and UIManager. Class diagram is saved in the repo. I change one system without rewriting the others.
- **Result (2026-12-03):** Architecture doc updated with the Save, Settings and Accessibility modules, the full dependency rules and both commits. No code changed.

### Automated tests
- **Due:** 2026-12-01
- **Done:** yes
- **Description:** Unity Test Framework tests (EditMode and PlayMode) cover normal, boundary and failure cases and all pass. A planted defect is caught by the suite and shown as evidence.
- **Result (2026-12-03):** Testing doc updated with per-file counts, the planted defect I observed (4 friction tests failed) and the test bug I fixed. No code changed.

### Save and restore
- **Due:** 2026-12-03
- **Done:** yes
- **Description:** Level and puzzle state saves to JSON. After closing and reopening, state is restored correctly, and an invalid or corrupt save file is handled without crashing.
- **Result (2026-12-03):** Save doc updated with what I tested and observed. No code changed.

### Persistent settings
- **Due:** 2026-12-05
- **Done:** yes
- **Description:** Sensitivity, volume and keybinds can be changed, are validated, saved to settings.json and restored after reopening.
- **Result (2026-12-03):** Settings doc updated with what I tested and observed. No code changed.

### Accessible controls
- **Due:** 2026-12-08
- **Done:** yes
- **Description:** The menus work with the keyboard only, keys can be rebound, and subtitles and a high-contrast option exist. I test with the keyboard only and fix one issue I find.
- **Result (2026-12-03):** Accessibility doc updated: scope, observed results, open problems. No code changed.

## Daily reports (as written)

### 2026-11-17
- **Worked on:** I worked on the planning for Levo, my solo Unity/C# physics-puzzle game. I made the project whiteboard (six-stage build order and a module diagram), wrote the mission and shared decisions in the huddle, and made the task plan with owners, acceptance results and deadlines for core interaction, modular architecture, tests, save, settings and accessibility. Planning is finished. The Unity build has not started yet.
- **Next:** Start the core interaction task: create the Unity project in the ProjectLevo repo, add a first-person player controller, and test that it moves and jumps with 0 console errors.
- **Blocker:** None right now. One question: how detailed does the Source-style movement need to be? I will start with simple acceleration, friction and jump, and add air control if time allows.
- **Evidence:** (none given)

| Task | Done | Result that day |
|---|---|---|
| Build: core interaction | no | - |
| Test: expected behavior | no | - |
| Deliver: source + evidence | no | - |
| Modular architecture | no | - |
| Automated tests | no | - |
| Save and restore | no | - |
| Persistent settings | no | - |
| Accessible controls | no | - |

### 2026-11-19
- **Worked on:** I finished and tested the save and settings systems, filled in the claim boxes for modular architecture, regression tests, save and settings, and cleaned up the repo and README. I built the accessibility stage (keyboard-only play, contrast-checked on-screen hints) and ran a first user test, where the tester said the field of view was too narrow.
- **Next:** Apply the field-of-view fix, retest with the same task, record before and after in USER_TEST.md, then fill in the Accessible controls claim. After that, make a clean-checkout build and write the run guide and my own explanation.
- **Blocker:** None right now. Waiting on the retest results for the accessibility claim.
- **Evidence:** github.com/Lexicon-Lexxie/ProjectLevo (Docs/ has the evidence screenshots; Docs/SAVE.md, Docs/SETTINGS.md, Docs/ACCESSIBILITY.md)

| Task | Done | Result that day |
|---|---|---|
| Build: core interaction | no | No new work yesterday. Player movement, grab/throw and plate-door puzzle were already working and tested. |
| Test: expected behavior | yes | Ran the full Test Runner after each stage; all earlier tests stayed green. Planted-defect screenshots (4 friction tests failing, then passing) are renamed and in Docs. |
| Deliver: source + evidence | yes | Pushed Stages 4 and 5 with screenshots to GitHub. Rewrote the README (run steps, controls, folder map, evidence table, correct scene path). Checked the repo has no zips. |
| Modular architecture | yes | Claim written and filled in with the diagram, ARCHITECTURE.md and the PuzzleLight commit. Added settings and save on top without rewriting existing classes. |
| Automated tests | yes | Claim filled in with the planted-defect evidence. All settings tests (EditMode and PlayMode) pass. |
| Save and restore | yes | Tested close-and-reopen, the save file and the invalid-file message by hand. Screenshots committed, claim filled in. |
| Persistent settings | yes | Built and tested sensitivity, volume and rebindable keys saved to their own file. Tested restart persistence and an invalid file. Claim filled in. |
| Accessible controls | no | Built keyboard-only play (arrow-key look, Q throw), a contrast-checked HUD with hints and messages. A tester rated it 3/5 because of the narrow field of view. FOV fix is written; applying and retesting is still to do. |

### 2026-12-01
- **Worked on:** I ran two user tests of the accessibility stage and used the first one to add an on-screen controls line (the second tester finished in 1:30 instead of 3:00, with fewer hints). I added a camera field-of-view component with tests, finished the claim text for the accessibility, modular, test, save and settings properties, updated the README with a run guide and evidence map, and published a Windows build as a GitHub release (v1.0.0).
- **Next:** Check the build and a clean clone once more, write my individual explanation, and fix the problems the testers found (dark room lighting, stating the goal on screen, a field-of-view slider).
- **Blocker:** None right now.
- **Evidence:** github.com/Lexicon-Lexxie/ProjectLevo (release v1.0.0; Docs/USER_TEST.md, Docs/ACCESSIBILITY.md)

| Task | Done | Result that day |
|---|---|---|
| Build: core interaction | yes | No new work today. Movement, grab/throw and the plate-door puzzle were already working and tested. |
| Test: expected behavior | yes | Added 10 tests for the field-of-view component, and the stage now has 48 new tests (contrast, HUD text, keyboard access, FOV, controls line). All pass in the Test Runner. |
| Deliver: source + evidence | yes | Pushed the FOV component, updated the README (run guide, evidence map), added the user-test docs and screenshots, and published a Windows build as GitHub release v1.0.0. |
| Modular architecture | yes | No new work today. The FOV component was added without editing other classes. |
| Automated tests | yes | Added 10 FOV tests and updated the regression claim. All green. |
| Save and restore | yes | No new work today. Already tested and claimed. |
| Persistent settings | yes | Small change today: Q and the arrow keys can no longer be assigned, with 2 new test cases; all settings tests pass. |
| Accessible controls | yes | Ran two user tests (3:00 with 3 hints, then 1:30 with 1 hint after adding the controls line). Added the FOV component. Claim filled in. Still open: dark room lighting, on-screen goal, FOV slider. |

### 2026-12-03
- **Worked on:** I filled in the project documentation from the evidence I recorded on the course site. I wrote a project plan (goal, build order, tasks, risks, plan versus what happened, daily log) and an evidence file with the test, expected and observed results for each property. I updated the architecture, testing, save, settings and accessibility docs with the current modules, test counts, and what I observed. I rewrote the README with a run guide, an evidence map linked to commits, an individual explanation, and credits for Gemini and Claude. I also added a copy of my site plan, huddle, tasks and daily reports to the repo. While checking the docs against the code, I found that some test counts were off by one. I corrected them in the docs and wrote down that the Test Runner's total is the one to quote.
- **Next:** Push the documentation, then re-pin the release to the new commit and create a new FINAL code. Compare the test counts in the site claims with the Test Runner and fix any differences. Read my individual explanation and make sure every line is in my own words. After that, work on the small fixes from user testing: room lighting, a "Goal" line on screen, and a field-of-view slider.
- **Blocker:** None right now. One thing to settle: the release is pinned to an earlier commit, so I need to re-release after pushing so the docs are included.
- **Evidence:** github.com/Lexicon-Lexxie/ProjectLevo: readme.md, Docs/PROJECT_PLAN.md, Docs/EVIDENCE.md, Docs/SITE_RECORD.md, Docs/ARCHITECTURE.md, Docs/TESTING.md, Docs/SAVE.md, Docs/SETTINGS.md, Docs/ACCESSIBILITY.md.

| Task | Done | Result that day |
|---|---|---|
| Build: core interaction | yes | No new work today. Already working and tested. |
| Test: expected behavior | yes | No new tests today. Checked the test counts against the repo (113 EditMode, 64 PlayMode) and corrected the docs. |
| Deliver: source + evidence | yes | Documentation filled in: README with run guide, evidence map, individual explanation and AI credits; plan, evidence and site-record files added. |
| Modular architecture | yes | Architecture doc updated with the Save, Settings and Accessibility modules, the full dependency rules and both commits. No code changed. |
| Automated tests | yes | Testing doc updated with per-file counts, the planted defect I observed (4 friction tests failed) and the test bug I fixed. No code changed. |
| Save and restore | yes | Save doc updated with what I tested and observed. No code changed. |
| Persistent settings | yes | Settings doc updated with what I tested and observed. No code changed. |
| Accessible controls | yes | Accessibility doc updated: scope, observed results, open problems. No code changed. |

## Whiteboard

![Project whiteboard](Levo_whiteboard.png)

Nodes on the board, in order: Goal: working project → Inputs: code + assets → Build: core interaction → Test: expected behavior → Deliver: source + evidence

The claim boxes for the six properties (what works, test, evidence) are in [EVIDENCE.md](EVIDENCE.md).
