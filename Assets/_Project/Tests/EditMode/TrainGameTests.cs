using System;
using NUnit.Framework;
using IronCaravan.Collections;
using TrenOyunu.Simulation;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace TrenOyunu.Tests
{
    /// <summary>1 km per second, 2 seconds of boarding and a route that is shown for 3 seconds.</summary>
    public sealed class TrainGameTests
    {
        private TrainGame _game;

        [SetUp]
        public void StartGame()
        {
            _game = new TrainGame(new Random(4), 1f, 2f, 3f);
            _game.Begin();
        }

        private void Answer(bool right)
        {
            while (_game.Phase != TripPhase.Choosing) _game.Advance(0.1f);
            for (int i = 0; i < StopQuiz.OptionCount; i++)
            {
                if (_game.Quiz.Option(i) == _game.Journey.NextStop != right) continue;
                _game.Choose(i);
                return;
            }
        }

        private void RideToNextStop()
        {
            while (_game.Phase == TripPhase.Boarding || _game.Phase == TripPhase.Moving) _game.Advance(0.1f);
        }

        [Test]
        public void Start_ShowsTheRouteAndThenWaitsForAnAnswer()
        {
            Assert.That(_game.Phase, Is.EqualTo(TripPhase.ShowingRoute));
            _game.Advance(3.1f);
            Assert.That(_game.Phase, Is.EqualTo(TripPhase.Choosing));
            _game.Advance(1000f);
            Assert.That(_game.Journey.Current, Is.EqualTo(Station.Merkez), "The train should wait for the player.");
            Assert.That(_game.Wallet.Money, Is.Zero);
        }

        [Test]
        public void RightAnswer_KeepsTheMoney()
        {
            TripResult? result = null;
            _game.Arrived += r => result = r;
            Answer(true);
            int paid = _game.Wallet.Money;
            RideToNextStop();

            Assert.That(paid, Is.GreaterThanOrEqualTo(14 * 3));
            Assert.That(_game.Wallet.Money, Is.EqualTo(paid));
            Assert.That(_game.Journey.Current, Is.EqualTo(Station.Orman));
            Assert.That(result.Value.Angry, Is.Zero);
        }

        [Test]
        public void WrongAnswer_TheTrainStillFollowsTheRouteAndTheMoneyGoesBack()
        {
            Answer(false);
            Assert.That(_game.Wallet.Money, Is.GreaterThan(0));
            RideToNextStop();

            Assert.That(_game.Journey.Current, Is.EqualTo(Station.Orman));
            Assert.That(_game.Wallet.Money, Is.Zero);
        }

        [Test]
        public void SecondMistakeInARow_AlsoCostsAFine()
        {
            var fines = new System.Collections.Generic.List<int>();
            _game.Arrived += result => fines.Add(result.Fine);
            _game.Wallet.Earn(1000);
            for (int i = 0; i < 3; i++)
            {
                Answer(false);
                RideToNextStop();
            }

            Assert.That(fines, Is.EqualTo(new[] { 0, 50, 150 }));
            Assert.That(_game.Wallet.Money, Is.EqualTo(800));
        }

        [Test]
        public void Fine_TakesOnlyTheMoneyThatIsThere()
        {
            _game.Wallet.Earn(20);
            for (int i = 0; i < 2; i++)
            {
                Answer(false);
                RideToNextStop();
            }

            Assert.That(_game.Wallet.Money, Is.Zero);
        }

        [Test]
        public void FourthMistakeInARow_LosesTheGame()
        {
            for (int i = 0; i < 4; i++)
            {
                Answer(false);
                RideToNextStop();
            }

            Station here = _game.Journey.Current;
            _game.Skip();
            _game.Choose(0);
            _game.Advance(1000f);
            Assert.That(_game.Phase, Is.EqualTo(TripPhase.Lost));
            Assert.That(_game.Shop.IsOpen, Is.False);
            Assert.That(_game.Journey.Current, Is.EqualTo(here));
        }

        [Test]
        public void ARightAnswerBetweenMistakes_StartsTheCountAgain()
        {
            _game.Wallet.Earn(1000);
            foreach (bool right in new[] { false, false, false, true, false })
            {
                Answer(right);
                RideToNextStop();
            }

            Assert.That(_game.Mistakes.InARow, Is.EqualTo(1));
            Assert.That(_game.Phase, Is.Not.EqualTo(TripPhase.Lost));
        }

        [Test]
        public void At21_TheDayIsOver()
        {
            _game = new TrainGame(new Random(4), 1f, 2f, 3f, 20);
            _game.Begin();
            while (_game.Journey.Hour == 20)
            {
                Assert.That(_game.Phase, Is.Not.EqualTo(TripPhase.DayOver));
                Answer(true);
                RideToNextStop();
            }

            Assert.That(_game.Phase, Is.EqualTo(TripPhase.DayOver));
            Assert.That(_game.Shop.IsOpen, Is.False);
            _game.Skip();
            _game.Advance(1000f);
            Assert.That(_game.Journey.Current, Is.EqualTo(Station.Merkez));
        }

        /// <summary>Plays whole days and always buys what can be paid. Every so many answers one is wrong.</summary>
        [TestCase(1000, 100, 100)] // Without mistakes everybody reaches the goal.
        [TestCase(2, 0, 10)]       // Half of the answers wrong: hardly anybody does.
        public void TheGoal_CanBeReachedButNotWithManyMistakes(int wrongEvery, int fewestWins, int mostWins)
        {
            int wins = 0, answers = 0;
            float hours = 0f;
            for (int day = 0; day < 100; day++)
            {
                _game = new TrainGame(new Random(day), 1f, 0f, 0f);
                _game.Begin();
                int doneAt = 0;
                while (_game.Phase != TripPhase.DayOver && _game.Phase != TripPhase.Lost)
                {
                    while (_game.Shop.TryBuyWagon() || _game.Shop.TryBuySpeed()) { }
                    if (doneAt == 0 && _game.Upgrades.IsComplete) doneAt = _game.Journey.Hour;
                    Answer(++answers % wrongEvery != 0);
                    RideToNextStop();
                    if (_game.Journey.Hour > TrainGame.LastHour) break;
                }

                if (!_game.Upgrades.IsComplete) continue;
                wins++;
                hours += doneAt;
            }

            TestContext.WriteLine($"GOAL wrong every {wrongEvery}: {wins} of 100 days, at about {(wins > 0 ? hours / wins : 0f):0.0}");
            Assert.That(wins, Is.InRange(fewestWins, mostWins));
        }

        [Test]
        public void SkippingAStop_IsNeitherRightNorWrong()
        {
            Answer(false);
            RideToNextStop();
            _game.Skip();
            RideToNextStop();

            Assert.That(_game.Mistakes.InARow, Is.EqualTo(1));
        }

        [Test]
        public void Shop_IsOpenOnlyBeforeTheAnswer()
        {
            Assert.That(_game.Shop.IsOpen, Is.True);
            Answer(true);
            Assert.That(_game.Shop.IsOpen, Is.False);
            RideToNextStop();
            Assert.That(_game.Shop.IsOpen, Is.True);
        }

        [Test]
        public void ShownStop_GivesNothingAwayBeforeTheAnswerAndThenShowsWhatWasAnnounced()
        {
            Assert.That(_game.ShownStop, Is.Null);
            Answer(false);
            Assert.That(_game.ShownStop, Is.EqualTo(_game.Announced));
            Assert.That(_game.ShownStop, Is.Not.EqualTo(Station.Orman));
            _game.Advance(2.5f);
            Assert.That(_game.ShownStop, Is.EqualTo(Station.Orman));
        }

        [Test]
        public void Skip_SendsTheTrainOffEmpty()
        {
            _game.Skip();
            RideToNextStop();

            Assert.That(_game.Journey.Current, Is.EqualTo(Station.Orman));
            Assert.That(_game.Wallet.Money, Is.Zero);
            Assert.That(_game.Announced, Is.Null);
        }

        [Test]
        public void OnDeparture_PeopleAreWaitingAtTheNextStop()
        {
            Station? crowdAt = null;
            _game.Passengers.Came += (_, at) => crowdAt = at;
            Answer(true);
            Assert.That(crowdAt, Is.Null);
            _game.Advance(2.5f);

            Assert.That(_game.Phase, Is.EqualTo(TripPhase.Moving));
            Assert.That(crowdAt, Is.EqualTo(Station.Orman));
        }

        [Test]
        public void OneVeryLongStep_StopsAtTheNextStation()
        {
            Answer(true);
            _game.Advance(1000f);

            Assert.That(_game.Phase, Is.EqualTo(TripPhase.Choosing));
            Assert.That(_game.Journey.Current, Is.EqualTo(Station.Orman));
        }

        [Test]
        public void Upgrade_ShortensTheTrip()
        {
            _game.Wallet.Earn(400);
            _game.Shop.TryBuySpeed();
            Answer(true);
            _game.Advance(2f + 3f / 1.25f + 0.01f); // Boarding and 3 km.

            Assert.That(_game.Journey.Current, Is.EqualTo(Station.Orman));
        }

        [Test]
        public void ManyHoursOfRightAnswers_FillTheTrainAndNeverMakeAnyoneAngry()
        {
            _game.Arrived += result => Assert.That(result.Angry, Is.Zero);
            while (_game.Journey.Hour != 12)
            {
                Answer(true);
                RideToNextStop();
            }

            // Four round trips of 104 km with at most 16 people, some of them VIPs.
            Assert.That(_game.Wallet.Money, Is.InRange(104 * 14, 104 * 32));
        }

        [Test]
        public void Advance_OnTheWay_DoesNotAllocate()
        {
            Answer(true);
            _game.Advance(2.5f);

            Assert.That(() => { for (int i = 0; i < 100; i++) _game.Advance(0.01f); }, Is.Not.AllocatingGCMemory());
        }
    }
}
