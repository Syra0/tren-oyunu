using NUnit.Framework;
using TrenOyunu.Runtime;
using UnityEngine;

namespace TrenOyunu.Tests
{
    public sealed class RailTrackTests
    {
        private static readonly Vector3 West = new Vector3(0f, 0f, 0f);
        private static readonly Vector3 East = new Vector3(40f, 0f, 20f);
        private const float Straight = 9f;

        private static RailTrack NewTrack() => new RailTrack(West, East, Straight);

        [Test]
        public void Evaluate_AtBothEnds_IsAtTheStations()
        {
            var track = NewTrack();

            AssertAt(track, 0f, West);
            AssertAt(track, track.Length, East);
        }

        [Test]
        public void Evaluate_BesideAStation_RunsStraightEast()
        {
            var track = NewTrack();

            AssertAt(track, 6f, West + Vector3.right * 6f);
            AssertAt(track, track.Length - 6f, East - Vector3.right * 6f);
        }

        [Test]
        public void Evaluate_OutsideTheTrack_ContinuesStraight()
        {
            var track = NewTrack();

            AssertAt(track, -5f, West - Vector3.right * 5f);
            AssertAt(track, track.Length + 5f, East + Vector3.right * 5f);
        }

        [Test]
        public void Evaluate_InEqualSteps_MovesEvenlyWithoutSharpTurns()
        {
            var track = NewTrack();
            track.Evaluate(0f, out Vector3 last, out Vector3 lastDirection);

            for (float d = 0.5f; d <= track.Length; d += 0.5f)
            {
                track.Evaluate(d, out Vector3 position, out Vector3 direction);
                Assert.That(Vector3.Distance(last, position), Is.EqualTo(0.5f).Within(0.02f), $"step at {d}");
                Assert.That(Vector3.Angle(lastDirection, direction), Is.LessThan(8f), $"turn at {d}");
                last = position;
                lastDirection = direction;
            }
        }

        [Test]
        public void Evaluate_BetweenStationsAtDifferentHeights_ClimbsWithoutDipping()
        {
            var track = new RailTrack(West, new Vector3(200f, 20f, 60f), Straight);
            float height = 0f;

            for (float d = 1f; d <= track.Length; d += 1f)
            {
                track.Evaluate(d, out Vector3 position, out Vector3 direction);
                Assert.That(position.y, Is.GreaterThanOrEqualTo(height - 0.0001f), $"height at {d}");
                Assert.That(direction.y, Is.InRange(-0.0001f, 0.2f), $"slope at {d}");
                height = position.y;
            }

            Assert.That(height, Is.EqualTo(20f).Within(0.1f));
        }

        private static void AssertAt(RailTrack track, float distance, Vector3 expected)
        {
            track.Evaluate(distance, out Vector3 position, out Vector3 direction);
            Assert.That(Vector3.Distance(position, expected), Is.LessThan(0.01f), $"got {position}");
            Assert.That(Vector3.Angle(direction, Vector3.right), Is.LessThan(0.5f));
        }
    }
}
