using NUnit.Framework;
using TrenOyunu.Simulation;

namespace TrenOyunu.Tests
{
    public sealed class StopCounterTests
    {
        [TestCase(Station.Merkez, Station.Merkez, 0)]
        [TestCase(Station.Merkez, Station.Orman, 1)]
        [TestCase(Station.Merkez, Station.Gol, 2)]
        [TestCase(Station.Merkez, Station.Sahil, 2)] // Over Dağ: 14 km but fewer stops than the 10 km over Orman and Göl.
        [TestCase(Station.Liman, Station.Dag, 2)]
        [TestCase(Station.Sahil, Station.Orman, 2)]
        public void Count_IsTheFewestStops(Station from, Station to, int stops)
        {
            var counter = new StopCounter(RailMap.CreateDefault());
            Assert.That(counter.Count(from, to), Is.EqualTo(stops));
            Assert.That(counter.Count(to, from), Is.EqualTo(stops));
        }

        [Test]
        public void NoWay_IsMinusOne() => Assert.That(new StopCounter(new RailMap()).Count(Station.Merkez, Station.Gol), Is.EqualTo(-1));
    }
}
