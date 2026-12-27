using System;
using NUnit.Framework;
using IronCaravan.Collections;
using TrenOyunu.Simulation;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace TrenOyunu.Tests
{
    public sealed class PassengerServiceTests
    {
        private PassengerService _service;
        private int _forGol, _vipsForGol;

        [SetUp]
        public void PeopleComeToOrman()
        {
            _service = new PassengerService(new ShortestPath(RailMap.CreateDefault()), new Random(5));
            _forGol = _vipsForGol = 0;
            _service.Came += (passenger, at) =>
            {
                Assert.That(at, Is.EqualTo(Station.Orman));
                Assert.That(passenger.Destination, Is.Not.EqualTo(Station.Orman));
                if (passenger.Destination != Station.Gol) return;
                _forGol++;
                if (passenger.IsVip) _vipsForGol++;
            };
            do // A crowd with a VIP, bigger than two wagons.
            {
                _forGol = _vipsForGol = 0;
                _service.Gather(Station.Orman, Station.Gol);
            } while (_vipsForGol == 0 || _forGol <= 16);
        }

        [Test]
        public void Board_TakesOnlyPeopleForTheAnnouncedStop()
        {
            int before = _service.WaitingCount;
            _service.Boarded += (passenger, _) => Assert.That(passenger.Destination, Is.EqualTo(Station.Gol));
            _service.Board(Station.Orman, Station.Gol, 100);

            Assert.That(_service.RiderCount, Is.EqualTo(Math.Min(_forGol, 32)));
            Assert.That(_service.WaitingCount, Is.EqualTo(before - _service.RiderCount));
        }

        [Test]
        public void Board_StopsWhenTheSeatsAreFull()
        {
            int before = _service.WaitingCount;
            _service.Board(Station.Orman, Station.Gol, 16);

            Assert.That(_service.RiderCount, Is.EqualTo(16));
            Assert.That(_service.WaitingCount, Is.EqualTo(before - 16));
        }

        [Test]
        public void Board_VipsSitFirstAndPayDouble()
        {
            int vips = 0, expectedSeat = 0;
            _service.Boarded += (passenger, seat) =>
            {
                Assert.That(seat, Is.EqualTo(expectedSeat++));
                Assert.That(passenger.Fare, Is.EqualTo(passenger.IsVip ? 6 : 3)); // Orman to Göl is 3 km.
                if (!passenger.IsVip) return;
                Assert.That(seat, Is.EqualTo(vips), "A VIP sits behind an ordinary passenger.");
                vips++;
            };
            int income = _service.Board(Station.Orman, Station.Gol, 16);

            Assert.That(vips, Is.EqualTo(_vipsForGol));
            Assert.That(income, Is.EqualTo((16 + vips) * 3));
        }

        [Test]
        public void GetOff_AtTheRightStation_NobodyWantsMoneyBack()
        {
            _service.Board(Station.Orman, Station.Gol, 16);
            TripResult result = _service.GetOff(Station.Gol);

            Assert.That(result.Happy, Is.EqualTo(16));
            Assert.That(result.Refund, Is.Zero);
            Assert.That(_service.RiderCount, Is.Zero);
        }

        [Test]
        public void GetOff_AtTheWrongStation_EverybodyTakesTheMoneyBack()
        {
            int income = _service.Board(Station.Orman, Station.Liman, 16);
            TripResult result = _service.GetOff(Station.Gol);

            Assert.That(income, Is.GreaterThan(0));
            Assert.That(result.Happy, Is.Zero);
            Assert.That(result.Angry, Is.GreaterThanOrEqualTo(3));
            Assert.That(result.Refund, Is.EqualTo(income));
        }

        [Test]
        public void Gather_ReplacesTheOldCrowd()
        {
            _service.Gather(Station.Orman, Station.Gol);

            Assert.That(_service.WaitingCount, Is.InRange(14 + 4 * 3, 36 + 4 * 5));
        }
    }
}
