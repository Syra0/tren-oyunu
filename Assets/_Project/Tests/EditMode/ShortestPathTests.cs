using System;
using NUnit.Framework;
using IronCaravan.Collections;
using TrenOyunu.Simulation;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace TrenOyunu.Tests
{
    public sealed class ShortestPathTests
    {
        [TestCase(Station.Merkez, Station.Orman, 3)]
        [TestCase(Station.Merkez, Station.Gol, 6)]    // Over Orman.
        [TestCase(Station.Merkez, Station.Sahil, 10)] // Over Orman and Göl, shorter than 14 over Dağ.
        [TestCase(Station.Dag, Station.Liman, 10)]    // Over Göl and Orman.
        [TestCase(Station.Sahil, Station.Sahil, 0)]
        public void Kilometres_IsTheShortestWay(Station from, Station to, int expected)
        {
            var path = new ShortestPath(RailMap.CreateDefault());

            Assert.That(path.Kilometres(from, to), Is.EqualTo(expected));
            Assert.That(path.Kilometres(to, from), Is.EqualTo(expected));
        }

        [Test]
        public void Kilometres_WithoutAWay_Throws()
        {
            var map = new RailMap();
            map.Connect(Station.Merkez, Station.Orman, 1);

            Assert.That(() => new ShortestPath(map).Kilometres(Station.Merkez, Station.Sahil), Throws.InvalidOperationException);
        }
    }
}
