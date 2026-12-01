using UnityEngine;

namespace Levo.Accessibility
{
    /// <summary>The HUD colours in one place, so the contrast tests check exactly what the player sees.</summary>
    public static class AccessibilityPalette
    {
        public static readonly Color Text = Color.white;
        public static readonly Color Panel = new Color(0f, 0f, 0f, 0.85f);   // dark panel behind every piece of text
        public static readonly Color CrosshairCore = Color.white;
        public static readonly Color CrosshairOutline = Color.black;
    }
}
