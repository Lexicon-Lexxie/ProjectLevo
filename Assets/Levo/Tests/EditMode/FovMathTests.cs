using NUnit.Framework;
using Levo.Player;

namespace Levo.Tests
{
    public class FovMathTests
    {
        [Test] public void Normal_A_comfortable_value_is_kept() => Assert.AreEqual(90f, FovMath.Clamp(90f));
        [Test] public void Normal_Default_is_inside_the_range() => Assert.AreEqual(FovMath.Default, FovMath.Clamp(FovMath.Default));

        [Test]
        public void Boundary_The_limits_themselves_are_kept()
        {
            Assert.AreEqual(FovMath.Min, FovMath.Clamp(FovMath.Min));
            Assert.AreEqual(FovMath.Max, FovMath.Clamp(FovMath.Max));
        }

        [Test]
        public void Boundary_Just_outside_the_limits_is_pulled_in()
        {
            Assert.AreEqual(FovMath.Min, FovMath.Clamp(FovMath.Min - 0.1f));
            Assert.AreEqual(FovMath.Max, FovMath.Clamp(FovMath.Max + 0.1f));
        }

        [Test]
        public void Failure_Extreme_values_are_clamped()
        {
            Assert.AreEqual(FovMath.Max, FovMath.Clamp(1000f));
            Assert.AreEqual(FovMath.Min, FovMath.Clamp(-20f));
            Assert.AreEqual(FovMath.Min, FovMath.Clamp(0f));
        }

        [Test]
        public void Failure_NaN_and_infinity_fall_back_to_the_default()
        {
            Assert.AreEqual(FovMath.Default, FovMath.Clamp(float.NaN));
            Assert.AreEqual(FovMath.Default, FovMath.Clamp(float.PositiveInfinity));
            Assert.AreEqual(FovMath.Default, FovMath.Clamp(float.NegativeInfinity));
        }
    }
}
