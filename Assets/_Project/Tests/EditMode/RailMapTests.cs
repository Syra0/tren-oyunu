using System;
using NUnit.Framework;
using TrenOyunu.Simulation;

namespace TrenOyunu.Tests
{
    public sealed class RailMapTests
    {
        [Test]
        public void DistanceBetween_IsTheSameInBothDirections()
        {
            var map = new RailMap();
            map.Connect(Station.Merkez, Station.Orman, 3);

            Assert.That(map.DistanceBetween(Station.Merkez, Station.Orman), Is.EqualTo(3));
            Assert.That(map.DistanceBetween(Station.Orman, Station.Merkez), Is.EqualTo(3));
        }

        [Test]
        public void DistanceBetween_WithoutTrack_Throws()
        {
            Assert.Throws<InvalidOperationException>(
                () => new RailMap().DistanceBetween(Station.Merkez, Station.Sahil));
        }

        [Test]
        public void Connect_WithDistanceBelowOne_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new RailMap().Connect(Station.Merkez, Station.Orman, 0));
        }

        [TestCase(Station.Gol, "Göl")]
        [TestCase(Station.Dag, "Dağ")]
        [TestCase(Station.Orman, "Orman")]
        public void StationNames_UseTurkishLetters(Station station, string expected)
        {
            Assert.That(StationNames.Of(station), Is.EqualTo(expected));
        }
    }
}
