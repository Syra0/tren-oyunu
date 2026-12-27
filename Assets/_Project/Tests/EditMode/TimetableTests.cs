using NUnit.Framework;
using TrenOyunu.Simulation;

namespace TrenOyunu.Tests
{
    public sealed class TimetableTests
    {
        [TestCase(8, "Merkez Orman Gol Sahil")]
        [TestCase(9, "Merkez Dag Sahil")]
        [TestCase(10, "Merkez Orman Liman Sahil")]
        [TestCase(11, "Merkez Dag Gol Sahil")]
        [TestCase(12, "Merkez Orman Gol Sahil")]
        [TestCase(0, "Merkez Orman Gol Sahil")]
        [TestCase(23, "Merkez Dag Gol Sahil")]
        public void RouteAt_ChangesEveryHourAndRepeats(int hour, string expected)
        {
            Assert.That(Describe(new Timetable(), hour), Is.EqualTo(expected));
        }

        [Test]
        public void EveryRoute_RunsOnExistingTracks()
        {
            var map = RailMap.CreateDefault();
            var timetable = new Timetable();

            for (int hour = 8; hour < 12; hour++)
                for (var stop = timetable.RouteAt(hour).Head; stop.Next != null; stop = stop.Next)
                    Assert.That(map.DistanceBetween(stop.Value, stop.Next.Value), Is.Positive);
        }

        private static string Describe(Timetable timetable, int hour)
        {
            string text = "";
            for (var stop = timetable.RouteAt(hour).Head; stop != null; stop = stop.Next)
                text += (text == "" ? "" : " ") + stop.Value;
            return text;
        }
    }
}
