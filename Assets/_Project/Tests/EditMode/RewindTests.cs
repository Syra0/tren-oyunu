using System;
using System.Collections.Generic;
using NUnit.Framework;
using TrenOyunu.Simulation;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace TrenOyunu.Tests
{
    /// <summary>Slow like the real game: 5 seconds of boarding, then 0.15 km a second.</summary>
    public sealed class RewindTests
    {
        private TrainGame _game;
        private readonly List<Passenger> _crowd = new List<Passenger>();

        [SetUp]
        public void StartGame()
        {
            _crowd.Clear();
            _game = new TrainGame(new Random(4), 0.15f, 5f, 0f);
            _game.Passengers.Came += (passenger, station) => { if (station == Station.Merkez) _crowd.Add(passenger); };
            _game.Begin();
            _game.Wallet.Earn(100);
            _game.Advance(0.1f);
        }

        private void Answer(bool right)
        {
            for (int i = 0; i < StopQuiz.OptionCount; i++)
                if (_game.Quiz.Option(i) == _game.Journey.NextStop == right)
                {
                    _game.Choose(i);
                    return;
                }
        }

        private void Play(float seconds)
        {
            for (int i = 0; i < seconds * 60f; i++) _game.Advance(1f / 60f);
        }

        [Test]
        public void AfterAWrongAnswer_TimeGoesBackToTheQuestion()
        {
            int paid = 0;
            IReadOnlyList<Passenger> waiting = null;
            _game.RewindStarted += price => paid = price;
            _game.Passengers.WentBack += (people, _) => waiting = new List<Passenger>(people);
            Answer(false);
            Play(7f);
            Assert.That(_game.CanRewind, Is.True);
            float furthest = _game.Journey.LegProgress;
            Assert.That(furthest, Is.GreaterThan(0f));

            _game.Rewind();
            Assert.That(_game.Phase, Is.EqualTo(TripPhase.Rewinding));
            Play(0.2f);
            Assert.That(_game.Journey.LegProgress, Is.LessThan(furthest).And.GreaterThan(0f), "The train rolls back.");
            Play(3f);

            Assert.That(_game.Phase, Is.EqualTo(TripPhase.Choosing));
            Assert.That(_game.Journey.Current, Is.EqualTo(Station.Merkez));
            Assert.That(_game.Journey.LegProgress, Is.Zero);
            Assert.That(_game.Passengers.RiderCount, Is.Zero);
            Assert.That(waiting, Is.EqualTo(_crowd));
            Assert.That(paid, Is.GreaterThan(0));
            Assert.That(_game.Wallet.Money, Is.EqualTo(100 - paid));
            Assert.That(_game.Mistakes.InARow, Is.Zero);
        }

        [Test]
        public void AfterARewind_TheRightAnswerWorksAsAlways()
        {
            Answer(false);
            Play(7f);
            _game.Rewind();
            Play(3f);
            int money = _game.Wallet.Money;
            Answer(true);
            Play(40f);

            Assert.That(_game.Journey.Current, Is.EqualTo(Station.Orman));
            Assert.That(_game.Wallet.Money, Is.GreaterThan(money));
            Assert.That(_game.Mistakes.InARow, Is.Zero);
        }

        [Test]
        public void AfterTenSeconds_ItIsTooLate()
        {
            Answer(false);
            Play(9.5f);
            Assert.That(_game.CanRewind, Is.True);
            Play(1f);
            Assert.That(_game.CanRewind, Is.False);
            _game.Rewind();
            Assert.That(_game.Phase, Is.EqualTo(TripPhase.Moving));
        }

        [Test]
        public void ARightAnswerOrStandingStill_CannotBeRewound()
        {
            Answer(false);
            Play(1f);
            Assert.That(_game.CanRewind, Is.False, "It would give away that the answer is wrong.");
            StartGame();
            Answer(true);
            Play(7f);
            Assert.That(_game.CanRewind, Is.False);
        }

        [Test]
        public void TheFaresOfTheWrongRiders_CannotPayForIt()
        {
            _game.Wallet.Pay(100);
            Answer(false);
            _game.Wallet.Earn(_game.RewindPrice - 1);
            Play(7f);
            Assert.That(_game.CanRewind, Is.False);
            _game.Wallet.Earn(1);
            Assert.That(_game.CanRewind, Is.True);
        }

        [Test]
        public void EachRewind_MakesTheNextOneDearer()
        {
            int first = _game.RewindPrice;
            Answer(false);
            Play(7f);
            _game.Rewind();
            Assert.That(_game.RewindPrice, Is.GreaterThan(first));
        }

        [Test]
        public void RewindingAndRecording_DoNotAllocate()
        {
            Answer(false);
            Play(6f);
            Assert.That(() => _game.Advance(0.05f), Is.Not.AllocatingGCMemory());
            _game.Rewind();
            Assert.That(() => _game.Advance(0.05f), Is.Not.AllocatingGCMemory());
        }
    }
}
