# Field-of-view change (the user-tested improvement)

**Problem seen in the user test:** the tester rated readability and clarity 3/5 "only because of how terrible the field of view is" (too narrow, hard to see the cube, plate and door at once).

**Change:** `Player/CameraFieldOfView` sets the player camera's vertical field of view (default 80, limited to 50-110 by `FovMath`). It also turns off HDRP's *Physical Camera* mode, which ignores the Inspector field of view and uses the focal length instead.

**Setup:** add `CameraFieldOfView` to the Main Camera (the one under Player/CameraPivot). Change *Field Of View* in the Inspector to taste; re-test with the same task.

**Tests:** `FovMathTests` (6) and `CameraFieldOfViewTests` (4).

**Follow-up:** with the field of view at 80, Leah (round 2 of [USER_TEST.md](USER_TEST.md)) said the walls looked stretched. A field-of-view slider in Settings is the next step; `FovMath` already limits the value to 50-110.

**Commit:** [fd8aa17](https://github.com/Lexicon-Lexxie/ProjectLevo/commit/fd8aa17e313eb93780cf60f80b2c2ba97963ffdc).
