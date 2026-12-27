using NUnit.Framework;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;
using TrenOyunu.Simulation;

namespace TrenOyunu.Tests
{
    /// <summary>Speed is 1 km per second and each stop takes 2 seconds, so times are easy to follow.</summary>
    public sealed class TrainJourneyTests
    {
        private static TrainJourney NewJourney(int startHour = 8) =>
            new TrainJourney(new Timetable(), RailMap.CreateDefault(), 1f, 2f, startHour);

        [Test]
        public void Start_WaitsAtMerkezForTheFirstStop()
        {
            var journey = NewJourney();

            Assert.That(journey.IsStopped, Is.True);
            Assert.That(journey.Current, Is.EqualTo(Station.Merkez));
            Assert.That(journey.NextStop, Is.EqualTo(Station.Orman));
            Assert.That(journey.Hour, Is.EqualTo(8));
            Assert.That(journey.Minute, Is.Zero);
        }

        [Test]
        public void Advance_AfterTheStop_MovesAlongTheLeg()
        {
            var journey = NewJourney();
            journey.Advance(3.5f); // 2 s stop, then 1.5 of the 3 km

            Assert.That(journey.IsStopped, Is.False);
            Assert.That(journey.LegProgress, Is.EqualTo(0.5f).Within(0.001f));
        }

        [Test]
        public void Advance_ToTheEndOfTheLeg_StopsAtTheNextStation()
        {
            var journey = NewJourney();
            journey.Advance(5.5f);

            Assert.That(journey.IsStopped, Is.True);
            Assert.That(journey.Current, Is.EqualTo(Station.Orman));
            Assert.That(journey.NextStop, Is.EqualTo(Station.Gol));
            Assert.That(journey.LegProgress, Is.Zero);
        }

        [Test]
        public void AtSahil_TurnsBackOnTheSameRoute()
        {
            var journey = NewJourney();
            journey.Advance(16.5f); // 3 stops and 10 km

            Assert.That(journey.Current, Is.EqualTo(Station.Sahil));
            Assert.That(journey.IsReturning, Is.True);
            Assert.That(journey.NextStop, Is.EqualTo(Station.Gol));
            Assert.That(journey.Minute, Is.EqualTo(30));
        }

        [Test]
        public void BackAtMerkez_TheNextHourAndRouteBegin()
        {
            var journey = NewJourney();
            journey.Advance(32.5f); // 6 stops and 20 km

            Assert.That(journey.Current, Is.EqualTo(Station.Merkez));
            Assert.That(journey.IsReturning, Is.False);
            Assert.That(journey.Hour, Is.EqualTo(9));
            Assert.That(journey.Minute, Is.Zero);
            Assert.That(journey.NextStop, Is.EqualTo(Station.Dag));
        }

        [Test]
        public void ARouteUsedAgain_StillStartsAtMerkez()
        {
            var journey = NewJourney();
            while (journey.Hour != 12) journey.Advance(0.25f);

            Assert.That(journey.Current, Is.EqualTo(Station.Merkez));
            Assert.That(journey.NextStop, Is.EqualTo(Station.Orman));
        }

        [Test]
        public void AfterTheLastHourOfTheDay_TheClockStartsAtZero()
        {
            var journey = NewJourney(23);
            while (journey.Hour == 23) journey.Advance(0.25f);

            Assert.That(journey.Hour, Is.Zero);
        }

        [Test]
        public void ManySmallSteps_MatchOneBigStep()
        {
            var small = NewJourney();
            var big = NewJourney();
            for (int i = 0; i < 80; i++) small.Advance(0.125f);
            big.Advance(10f);

            Assert.That(small.Current, Is.EqualTo(big.Current));
            Assert.That(small.LegProgress, Is.EqualTo(big.LegProgress).Within(0.001f));
        }

        [Test]
        public void WhenHeld_WaitsUntilReleased()
        {
            var journey = new TrainJourney(new Timetable(), RailMap.CreateDefault(), 1f, 2f, 8, true);
            journey.Advance(100f);
            Assert.That(journey.IsHeld && journey.IsStopped, Is.True);

            journey.Release();
            journey.Advance(100f); // Runs one leg and is held again.
            Assert.That(journey.IsHeld, Is.True);
            Assert.That(journey.Current, Is.EqualTo(Station.Orman));
        }

        [Test]
        public void StopAfterNext_IsAlwaysTheFollowingNextStop()
        {
            var journey = new TrainJourney(new Timetable(), RailMap.CreateDefault(), 1f, 0f, 8, true);
            for (int i = 0; i < 40; i++) // More than four hours, with every turn at Sahil and Merkez.
            {
                Station expected = journey.StopAfterNext;
                journey.Release();
                journey.Advance(1000f);
                Assert.That(journey.NextStop, Is.EqualTo(expected));
            }
        }

        [Test]
        public void Advance_DoesNotAllocate()
        {
            var journey = NewJourney();
            journey.Advance(0.1f);

            Assert.That(() => { for (int i = 0; i < 2000; i++) journey.Advance(0.1f); },
                Is.Not.AllocatingGCMemory());
        }
    }
}
