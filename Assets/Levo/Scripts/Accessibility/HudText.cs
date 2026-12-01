using System.Globalization;

namespace Levo.Accessibility
{
    public enum PromptKind { None, CanGrab, TooHeavy, Holding }

    /// <summary>
    /// Decides what the on-screen hint says. Pure logic (no scene), so it is unit-tested directly.
    /// Key names come from the current key bindings, so the hint stays right after a key is changed.
    /// </summary>
    public static class HudText
    {
        public const string ThrowKeyLabel = "Q";

        public static PromptKind Classify(bool holding, bool lookingAtGrabbable, float mass, float maxCarryMass)
        {
            if (holding) return PromptKind.Holding;
            if (!lookingAtGrabbable) return PromptKind.None;
            return mass > maxCarryMass ? PromptKind.TooHeavy : PromptKind.CanGrab;
        }

        public static string Prompt(PromptKind kind, string grabKey, string throwKey, float maxCarryMass)
        {
            switch (kind)
            {
                case PromptKind.CanGrab: return "Press " + grabKey + " to pick up";
                case PromptKind.TooHeavy:
                    return "Too heavy to lift (limit " + maxCarryMass.ToString("0", CultureInfo.InvariantCulture) + " kg)";
                case PromptKind.Holding: return "Press " + grabKey + " to drop, " + throwKey + " to throw";
                default: return "";
            }
        }

        /// <summary>The one-line controls reminder shown at the start. Keys follow the current key bindings.</summary>
        public static string ControlsHint(string jumpKey, string grabKey) =>
            "WASD move    Arrow keys look    " + jumpKey + " jump    " + grabKey + " pick up / drop    " +
            ThrowKeyLabel + " throw    Tab settings";

        /// <summary>"&lt;Keyboard&gt;/leftShift" becomes "LeftShift", "&lt;Keyboard&gt;/e" becomes "E". Never returns null.</summary>
        public static string KeyLabel(string path)
        {
            if (string.IsNullOrEmpty(path)) return "?";
            int slash = path.LastIndexOf('/');
            string name = slash >= 0 ? path.Substring(slash + 1) : path;
            if (name.Length == 0) return "?";
            return char.ToUpperInvariant(name[0]) + name.Substring(1);
        }
    }
}
