using System;
using System.Collections.Generic;
using NUnit.Framework;
using TrenOyunu.Simulation;

namespace TrenOyunu.Tests
{
    public sealed class PassengerLogTests
    {
        private PassengerService _service;
        private PassengerLog _log;

        [SetUp]
        public void CarryPeopleTwice()
        {
            _service = new PassengerService(new ShortestPath(RailMap.CreateDefault()), new Random(5));
            _log = new PassengerLog(_service);
            _service.Gather(Station.Merkez, Station.Orman);
            _service.Board(Station.Merkez, Station.Orman, 16);
            _service.GetOff(Station.Orman); // Happy.
            _service.Gather(Station.Orman, Station.Gol);
            _service.Board(Station.Orman, Station.Liman, 16);
            _service.GetOff(Station.Gol); // Angry.
        }

        [Test]
        public void Start_ShowsTheNewestFirst()
        {
            Assert.That(_log.Count, Is.GreaterThan(16));
            Assert.That(Rows(p => p.Number), Is.Ordered.Descending);
        }

        [Test]
        public void SortBy_SortsAndTheSecondTimeTurnsAround()
        {
            _log.SortBy(PassengerColumn.Fare);
            Assert.That(Rows(p => p.Fare), Is.Ordered);
            _log.SortBy(PassengerColumn.Fare);
            Assert.That(Rows(p => p.Fare), Is.Ordered.Descending);
            _log.SortBy(PassengerColumn.Number);
            Assert.That(Rows(p => p.Number), Is.Ordered);
            _log.SortBy(PassengerColumn.State);
            Assert.That(Rows(p => (int)p.State), Is.Ordered);
        }

        [Test]
        public void EqualRows_KeepTheOrderOfTheColumnBefore()
        {
            _log.SortBy(PassengerColumn.Number);
            _log.SortBy(PassengerColumn.Destination);
            for (int i = 1; i < _log.Count; i++)
                if (_log[i].Destination == _log[i - 1].Destination)
                    Assert.That(_log[i].Number, Is.GreaterThan(_log[i - 1].Number));
        }

        [Test]
        public void Names_FollowTheTurkishAlphabet()
        {
            for (int trip = 0; trip < 5; trip++) // Enough people that every name comes up.
            {
                _service.Gather(Station.Gol, Station.Sahil);
                _service.Board(Station.Gol, Station.Sahil, 32);
                _service.GetOff(Station.Sahil);
            }

            _log.SortBy(PassengerColumn.Name);
            int c = -1, turkishC = -1, d = -1;
            for (int i = 0; i < _log.Count; i++)
            {
                if (_log[i].Name == "Cem") c = i;
                if (_log[i].Name == "Çağla") turkishC = i;
                if (_log[i].Name == "Defne") d = i;
            }

            Assert.That(c, Is.GreaterThanOrEqualTo(0));
            Assert.That(turkishC, Is.GreaterThan(c));
            Assert.That(d, Is.GreaterThan(turkishC));
        }

        [Test]
        public void NewPassengers_GoToTheirPlace()
        {
            _log.SortBy(PassengerColumn.Name);
            int before = _log.Count, version = _log.Version;
            _service.Gather(Station.Gol, Station.Sahil);
            _service.Board(Station.Gol, Station.Sahil, 16);

            Assert.That(_log.Count, Is.GreaterThan(before));
            Assert.That(_log.Version, Is.Not.EqualTo(version));
            for (int i = 1; i < _log.Count; i++)
                Assert.That(string.Compare(_log[i - 1].Name, _log[i].Name, new System.Globalization.CultureInfo("tr-TR"), System.Globalization.CompareOptions.None), Is.LessThanOrEqualTo(0));
        }

        [Test]
        public void AfterGoingBack_TheRidersAreNotInTheList()
        {
            int before = _log.Count;
            _service.Gather(Station.Gol, Station.Sahil);
            _service.Board(Station.Gol, Station.Dag, 16);
            Assert.That(_log.Count, Is.GreaterThan(before));
            _service.GoBack(Station.Gol);
            Assert.That(_log.Count, Is.EqualTo(before));
        }

        private List<int> Rows(Func<Passenger, int> value)
        {
            var rows = new List<int>();
            for (int i = 0; i < _log.Count; i++) rows.Add(value(_log[i]));
            return rows;
        }
    }
}
