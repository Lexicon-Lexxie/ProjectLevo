namespace Levo.Player
{
    /// <summary>Keeps the field of view in a range that is comfortable and never breaks the camera. Pure logic.</summary>
    public static class FovMath
    {
        public const float Min = 50f, Max = 110f, Default = 80f;

        /// <summary>NaN or infinity becomes the default; anything else is clamped to Min..Max.</summary>
        public static float Clamp(float degrees)
        {
            if (float.IsNaN(degrees) || float.IsInfinity(degrees)) return Default;
            return degrees < Min ? Min : (degrees > Max ? Max : degrees);
        }
    }
}
