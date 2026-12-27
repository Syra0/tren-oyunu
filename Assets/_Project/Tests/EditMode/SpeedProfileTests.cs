using NUnit.Framework;
using TrenOyunu.Simulation;

namespace TrenOyunu.Tests
{
    public sealed class SpeedProfileTests
    {
        private const float Ramp = 0.2f;

        [TestCase(0f, 0f)]
        [TestCase(0.5f, 0.5f)]
        [TestCase(1f, 1f)]
        public void Ease_KeepsStartMiddleAndEnd(float progress, float expected)
        {
            Assert.That(SpeedProfile.Ease(progress, Ramp), Is.EqualTo(expected).Within(0.0001f));
        }

        [Test]
        public void Ease_IsSlowAtBothEndsAndSteadyBetween()
        {
            float first = SpeedProfile.Ease(0.02f, Ramp);
            float last = 1f - SpeedProfile.Ease(0.98f, Ramp);
            float middle = SpeedProfile.Ease(0.52f, Ramp) - SpeedProfile.Ease(0.5f, Ramp);
            float laterMiddle = SpeedProfile.Ease(0.72f, Ramp) - SpeedProfile.Ease(0.7f, Ramp);

            Assert.That(first, Is.LessThan(middle * 0.2f));
            Assert.That(last, Is.EqualTo(first).Within(0.0001f));
            Assert.That(laterMiddle, Is.EqualTo(middle).Within(0.0001f));
        }

        [Test]
        public void Ease_NeverGoesBackOrJumps()
        {
            float before = 0f;
            for (int i = 1; i <= 1000; i++)
            {
                float now = SpeedProfile.Ease(i / 1000f, Ramp);
                Assert.That(now - before, Is.InRange(0f, 0.002f), $"step {i}");
                before = now;
            }
        }
    }
}
