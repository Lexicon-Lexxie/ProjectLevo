using NUnit.Framework;
using UnityEngine;
using Levo.Accessibility;

namespace Levo.Tests
{
    public class ContrastMathTests
    {
        // ---------- normal ----------
        [Test]
        public void Normal_Black_on_white_is_21_to_1()
        {
            Assert.AreEqual(21f, ContrastMath.Ratio(Color.black, Color.white), 0.01f);
        }

        [Test]
        public void Normal_Order_of_the_two_colours_does_not_matter()
        {
            var a = new Color(0.2f, 0.4f, 0.6f);
            var b = new Color(0.9f, 0.8f, 0.1f);
            Assert.AreEqual(ContrastMath.Ratio(a, b), ContrastMath.Ratio(b, a), 0.0001f);
        }

        [Test]
        public void Normal_Over_blends_by_alpha()
        {
            Color result = ContrastMath.Over(new Color(0f, 0f, 0f, 0.5f), Color.white);
            Assert.AreEqual(0.5f, result.r, 0.001f);
            Assert.AreEqual(1f, result.a, 0.001f);
        }

        // ---------- boundary ----------
        [Test]
        public void Boundary_Same_colour_is_1_to_1_and_fails_AA()
        {
            float ratio = ContrastMath.Ratio(Color.grey, Color.grey);
            Assert.AreEqual(1f, ratio, 0.0001f);
            Assert.IsFalse(ContrastMath.MeetsAA(ratio));
        }

        [Test]
        public void Boundary_The_AA_and_AAA_limits_are_inclusive()
        {
            Assert.IsTrue(ContrastMath.MeetsAA(4.5f));
            Assert.IsFalse(ContrastMath.MeetsAA(4.49f));
            Assert.IsTrue(ContrastMath.MeetsAAA(7f));
            Assert.IsFalse(ContrastMath.MeetsAAA(6.99f));
        }

        [Test]
        public void Boundary_Fully_see_through_colour_shows_only_the_background()
        {
            Color result = ContrastMath.Over(new Color(1f, 0f, 0f, 0f), Color.blue);
            Assert.AreEqual(0f, result.r, 0.001f);
            Assert.AreEqual(1f, result.b, 0.001f);
        }

        // ---------- failure: a bad colour choice must be caught ----------
        [Test]
        public void Failure_Light_grey_text_on_white_is_detected_as_unreadable()
        {
            float ratio = ContrastMath.Ratio(new Color(0.7f, 0.7f, 0.7f), Color.white);
            Assert.IsFalse(ContrastMath.MeetsAA(ratio), "ratio was " + ratio);
        }

        // ---------- the real HUD colours ----------
        [Test]
        public void Hud_text_is_readable_on_its_panel_over_any_background_brightness()
        {
            for (int i = 0; i <= 10; i++)
            {
                float v = i / 10f;
                Color scene = new Color(v, v, v);
                Color panel = ContrastMath.Over(AccessibilityPalette.Panel, scene);
                float ratio = ContrastMath.Ratio(AccessibilityPalette.Text, panel);
                Assert.IsTrue(ContrastMath.MeetsAAA(ratio), "scene brightness " + v + " gave ratio " + ratio);
            }
        }

        [Test]
        public void Crosshair_is_visible_on_both_light_and_dark_scenes()
        {
            // Dark outline against a light scene, light core against a dark scene.
            Assert.IsTrue(ContrastMath.MeetsAA(ContrastMath.Ratio(AccessibilityPalette.CrosshairOutline, Color.white)));
            Assert.IsTrue(ContrastMath.MeetsAA(ContrastMath.Ratio(AccessibilityPalette.CrosshairCore, Color.black)));
        }
    }
}
