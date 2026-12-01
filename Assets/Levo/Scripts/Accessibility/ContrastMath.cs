using UnityEngine;

namespace Levo.Accessibility
{
    /// <summary>
    /// WCAG contrast maths (pure, no scene). A ratio of 4.5 is the AA minimum for normal text,
    /// 7 is the stricter AAA level, 21 is black on white.
    /// </summary>
    public static class ContrastMath
    {
        public const float MinimumAA = 4.5f;
        public const float MinimumAAA = 7f;

        static float Linear(float c) => c <= 0.03928f ? c / 12.92f : Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);

        /// <summary>0 (black) to 1 (white). Alpha is ignored; use Over() first for see-through colours.</summary>
        public static float RelativeLuminance(Color c) =>
            0.2126f * Linear(c.r) + 0.7152f * Linear(c.g) + 0.0722f * Linear(c.b);

        /// <summary>Contrast ratio between two opaque colours, from 1 to 21. Order does not matter.</summary>
        public static float Ratio(Color a, Color b)
        {
            float la = RelativeLuminance(a), lb = RelativeLuminance(b);
            float lighter = Mathf.Max(la, lb), darker = Mathf.Min(la, lb);
            return (lighter + 0.05f) / (darker + 0.05f);
        }

        /// <summary>What a see-through colour looks like when drawn on top of an opaque background.</summary>
        public static Color Over(Color foreground, Color background)
        {
            float a = Mathf.Clamp01(foreground.a);
            return new Color(
                foreground.r * a + background.r * (1f - a),
                foreground.g * a + background.g * (1f - a),
                foreground.b * a + background.b * (1f - a),
                1f);
        }

        public static bool MeetsAA(float ratio) => ratio >= MinimumAA;
        public static bool MeetsAAA(float ratio) => ratio >= MinimumAAA;
    }
}
