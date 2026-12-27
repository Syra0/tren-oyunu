using NUnit.Framework;
using TrenOyunu.Simulation;

namespace TrenOyunu.Tests
{
    public sealed class DayCycleTests
    {
        [TestCase(0, 0, 0f)]
        [TestCase(7, 59, 0f)]
        [TestCase(8, 0, 0f)]
        [TestCase(8, 30, 0.5f)]
        [TestCase(9, 0, 1f)]
        [TestCase(14, 0, 1f)]
        [TestCase(19, 0, 1f)]
        [TestCase(19, 45, 0.25f)]
        [TestCase(20, 0, 0f)]
        [TestCase(23, 59, 0f)]
        public void Daylight_FollowsTheClock(int hour, int minute, float expected)
        {
            Assert.That(DayCycle.Daylight(hour, minute), Is.EqualTo(expected).Within(0.0001f));
        }

        [TestCase(8, 0, true)]
        [TestCase(9, 0, false)]
        [TestCase(18, 0, false)]
        [TestCase(20, 0, true)]
        [TestCase(3, 0, true)]
        public void IsDark_AtNightOnly(int hour, int minute, bool expected)
        {
            Assert.That(DayCycle.IsDark(hour, minute), Is.EqualTo(expected));
        }
    }
}
