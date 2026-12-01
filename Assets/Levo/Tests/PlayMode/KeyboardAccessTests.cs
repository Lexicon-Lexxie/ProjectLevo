using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Levo.Accessibility;
using Levo.Interaction;
using Levo.Player;
using Levo.Puzzle;

namespace Levo.Tests
{
    /// <summary>Checks that the main activity (pick up, throw, drop, press a plate) needs only the keyboard, and that the HUD gives feedback.</summary>
    public class KeyboardAccessTests : PlayModeTestBase
    {
        FakePlayerInput input;
        PhysicsGrabber grabber;
        AccessibilityHud hud;
        Transform cameraTransform;

        void BuildPlayer(bool withHud = false)
        {
            var player = Create("Player");
            player.SetActive(false);   // so Awake runs only after the camera is assigned
            var controller = player.AddComponent<CharacterController>();
            controller.center = new Vector3(0f, 0.9f, 0f);
            input = player.AddComponent<FakePlayerInput>();

            var cam = Create("Camera");
            cam.transform.SetParent(player.transform, false);
            cam.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            cameraTransform = cam.transform;

            grabber = player.AddComponent<PhysicsGrabber>();
            SetField(grabber, "cameraTransform", cam.transform);
            if (withHud)
            {
                hud = player.AddComponent<AccessibilityHud>();
                SetField(hud, "cameraTransform", cam.transform);
            }
            player.SetActive(true);
        }

        Rigidbody MakeProp(float mass, bool gravity = false)
        {
            var go = CreateCube("Prop", new Vector3(0f, 1.6f, 2f), Vector3.one * 0.5f);
            var body = go.AddComponent<Rigidbody>();
            body.mass = mass;
            body.useGravity = gravity;
            go.AddComponent<Grabbable>();
            return body;
        }

        IEnumerator Settle()
        {
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
        }

        IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        // ---------- keyboard-only actions ----------
        [UnityTest]
        public IEnumerator Normal_Throw_key_throws_the_held_prop_without_the_mouse()
        {
            BuildPlayer();
            var body = MakeProp(2f);
            yield return Settle();

            input.PressGrab();
            yield return Frames(2);
            Assert.IsTrue(grabber.IsHolding);

            input.PressThrow();
            yield return Frames(2);
            yield return new WaitForFixedUpdate();

            Assert.IsFalse(grabber.IsHolding);
            Assert.Greater(body.linearVelocity.z, 1f);
        }

        [UnityTest]
        public IEnumerator Failure_Throw_key_with_nothing_held_does_nothing()
        {
            BuildPlayer();
            var body = MakeProp(2f);
            yield return Settle();

            input.PressThrow();
            yield return Frames(2);

            Assert.IsFalse(grabber.IsHolding);
            Assert.AreEqual(0f, body.linearVelocity.z, 0.01f);
        }

        [UnityTest]
        public IEnumerator Normal_Puzzle_plate_can_be_pressed_using_only_keyboard_actions()
        {
            CreateCube("Floor", new Vector3(0f, -0.5f, 0f), new Vector3(20f, 1f, 20f));
            var plateGo = Create("Plate");
            plateGo.transform.position = new Vector3(0f, 0.1f, 2f);
            var box = plateGo.AddComponent<BoxCollider>();
            box.size = new Vector3(1f, 0.2f, 1f);
            box.isTrigger = true;
            var plate = plateGo.AddComponent<PressurePlate>();

            BuildPlayer();
            MakeProp(2f, gravity: true);
            yield return Settle();

            input.PressGrab();                     // E: pick up
            yield return Frames(2);
            Assert.IsTrue(grabber.IsHolding, "picked up with the grab key");

            input.PressGrab();                     // E again: drop it onto the plate
            yield return Frames(2);
            yield return new WaitForSeconds(1.2f);

            Assert.IsTrue(plate.IsActive, "the dropped prop should press the plate");
        }

        [UnityTest]
        public IEnumerator Normal_Real_input_reader_has_a_keyboard_binding_for_every_main_action()
        {
            var go = Create("RealInput");
            var reader = go.AddComponent<PlayerInputReader>();
            yield return null;

            foreach (string action in new[] { "Move", "Look", "Jump", "Grab", "Throw" })
                Assert.IsTrue(reader.HasKeyboardBinding(action), action + " has no keyboard binding");
            Assert.IsFalse(reader.HasKeyboardBinding("Fly"));
        }

        // ---------- clear feedback ----------
        [UnityTest]
        public IEnumerator Normal_Hud_hints_pick_up_when_looking_at_a_light_prop()
        {
            BuildPlayer(withHud: true);
            MakeProp(2f);
            yield return Settle();
            yield return Frames(2);

            Assert.AreEqual("Press E to pick up", hud.CurrentPrompt);
        }

        [UnityTest]
        public IEnumerator Normal_Hud_shows_drop_and_throw_hint_and_a_message_after_picking_up()
        {
            BuildPlayer(withHud: true);
            MakeProp(2f);
            yield return Settle();

            input.PressGrab();
            yield return Frames(3);

            Assert.AreEqual("Press E to drop, Q to throw", hud.CurrentPrompt);
            Assert.AreEqual("Picked up", hud.CurrentToast);
        }

        [UnityTest]
        public IEnumerator Failure_Hud_says_when_a_prop_is_too_heavy()
        {
            BuildPlayer(withHud: true);
            MakeProp(50f);
            yield return Settle();
            yield return Frames(2);

            StringAssert.StartsWith("Too heavy", hud.CurrentPrompt);
            input.PressGrab();
            yield return Frames(2);
            Assert.IsFalse(grabber.IsHolding);
        }

        [UnityTest]
        public IEnumerator Normal_Controls_hint_is_shown_at_the_start_and_hidden_after_the_first_pick_up()
        {
            BuildPlayer(withHud: true);
            MakeProp(2f);
            yield return Settle();
            yield return Frames(2);

            Assert.IsTrue(hud.ControlsHintVisible, "new players should see the controls");
            StringAssert.Contains("E pick up / drop", hud.ControlsHint);

            input.PressGrab();
            yield return Frames(3);
            Assert.IsFalse(hud.ControlsHintVisible, "once they have picked something up they know the controls");
        }

        [UnityTest]
        public IEnumerator Boundary_Hud_is_empty_when_looking_at_nothing()
        {
            BuildPlayer(withHud: true);
            yield return Settle();
            yield return Frames(2);

            Assert.AreEqual("", hud.CurrentPrompt);
            Assert.AreEqual("", hud.CurrentToast);
        }

        [UnityTest]
        public IEnumerator Boundary_Text_scale_is_kept_within_limits()
        {
            BuildPlayer(withHud: true);
            yield return null;

            hud.TextScale = 100f;
            Assert.AreEqual(3f, hud.TextScale, 0.0001f);
            hud.TextScale = -5f;
            Assert.AreEqual(0.75f, hud.TextScale, 0.0001f);
        }
    }
}
