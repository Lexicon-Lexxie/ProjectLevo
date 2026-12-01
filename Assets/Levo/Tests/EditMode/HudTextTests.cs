using NUnit.Framework;
using Levo.Accessibility;

namespace Levo.Tests
{
    public class HudTextTests
    {
        // ---------- Classify ----------
        [Test]
        public void Normal_Looking_at_a_light_prop_can_grab()
        {
            Assert.AreEqual(PromptKind.CanGrab, HudText.Classify(false, true, 2f, 10f));
        }

        [Test]
        public void Normal_Holding_always_wins()
        {
            Assert.AreEqual(PromptKind.Holding, HudText.Classify(true, false, 0f, 0f));
            Assert.AreEqual(PromptKind.Holding, HudText.Classify(true, true, 99f, 10f));
        }

        [Test]
        public void Normal_Looking_at_nothing_shows_nothing()
        {
            Assert.AreEqual(PromptKind.None, HudText.Classify(false, false, 0f, 0f));
        }

        [Test]
        public void Boundary_Mass_exactly_at_the_limit_can_be_grabbed_just_over_cannot()
        {
            Assert.AreEqual(PromptKind.CanGrab, HudText.Classify(false, true, 10f, 10f));
            Assert.AreEqual(PromptKind.TooHeavy, HudText.Classify(false, true, 10.01f, 10f));
        }

        // ---------- Prompt text ----------
        [Test]
        public void Normal_Prompts_name_the_keys()
        {
            Assert.AreEqual("Press E to pick up", HudText.Prompt(PromptKind.CanGrab, "E", "Q", 10f));
            Assert.AreEqual("Press E to drop, Q to throw", HudText.Prompt(PromptKind.Holding, "E", "Q", 10f));
        }

        [Test]
        public void Normal_Prompt_follows_a_changed_key()
        {
            Assert.AreEqual("Press F to pick up", HudText.Prompt(PromptKind.CanGrab, "F", "Q", 10f));
        }

        [Test]
        public void Normal_Too_heavy_prompt_states_the_limit()
        {
            Assert.AreEqual("Too heavy to lift (limit 10 kg)", HudText.Prompt(PromptKind.TooHeavy, "E", "Q", 10f));
        }

        [Test]
        public void Boundary_No_prompt_is_an_empty_string_not_null()
        {
            Assert.AreEqual("", HudText.Prompt(PromptKind.None, "E", "Q", 10f));
        }

        // ---------- ControlsHint ----------
        [Test]
        public void Normal_Controls_hint_lists_every_main_control()
        {
            string hint = HudText.ControlsHint("Space", "E");
            StringAssert.Contains("WASD move", hint);
            StringAssert.Contains("Arrow keys look", hint);
            StringAssert.Contains("Space jump", hint);
            StringAssert.Contains("E pick up / drop", hint);
            StringAssert.Contains("Q throw", hint);
        }

        [Test]
        public void Normal_Controls_hint_follows_changed_keys()
        {
            string hint = HudText.ControlsHint("LeftShift", "F");
            StringAssert.Contains("LeftShift jump", hint);
            StringAssert.Contains("F pick up / drop", hint);
        }

        // ---------- KeyLabel ----------
        [TestCase("<Keyboard>/e", "E")]
        [TestCase("<Keyboard>/space", "Space")]
        [TestCase("<Keyboard>/leftShift", "LeftShift")]
        [TestCase("<Keyboard>/f5", "F5")]
        public void Normal_KeyLabel_is_readable(string path, string expected)
        {
            Assert.AreEqual(expected, HudText.KeyLabel(path));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("<Keyboard>/")]
        public void Failure_KeyLabel_never_returns_null_or_empty(string path)
        {
            Assert.AreEqual("?", HudText.KeyLabel(path));
        }
    }
}
