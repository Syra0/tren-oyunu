using System;
using NUnit.Framework;
using IronCaravan.Collections;
using TrenOyunu.Simulation;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace TrenOyunu.Tests
{
    public sealed class ShopTests
    {
        private Wallet _wallet;
        private TrainUpgrades _train;
        private Shop _shop;

        [SetUp]
        public void OpenShop()
        {
            _wallet = new Wallet();
            _train = new TrainUpgrades();
            _shop = new Shop(_wallet, _train);
            _shop.Open();
        }

        [Test]
        public void WithoutEnoughMoney_NothingIsSold()
        {
            _wallet.Earn(399);

            Assert.That(_shop.TryBuySpeed(), Is.False);
            Assert.That(_shop.TryBuyWagon(), Is.False);
            Assert.That(_wallet.Money, Is.EqualTo(399));
        }

        [Test]
        public void BuyWagon_TakesTheMoneyAndTheNextOneCostsHalfMore()
        {
            _wallet.Earn(700);

            Assert.That(_shop.TryBuyWagon(), Is.True);
            Assert.That(_wallet.Money, Is.EqualTo(100));
            Assert.That(_train.Seats, Is.EqualTo(24));
            Assert.That(_shop.WagonPrice, Is.EqualTo(900));
        }

        [Test]
        public void BuySpeed_MakesTheTrainFaster()
        {
            _wallet.Earn(400);

            Assert.That(_shop.TryBuySpeed(), Is.True);
            Assert.That(_train.SpeedFactor, Is.EqualTo(1.25f));
            Assert.That(_shop.SpeedPrice, Is.EqualTo(600));
        }

        [Test]
        public void AtTheMost_NothingMoreIsSold()
        {
            _wallet.Earn(100000);
            while (_shop.TryBuyWagon()) { }
            while (_shop.TryBuySpeed()) { }

            Assert.That(_train.Wagons, Is.EqualTo(TrainUpgrades.MostWagons));
            Assert.That(_train.SpeedLevel, Is.EqualTo(TrainUpgrades.MostSpeedLevel));
            Assert.That(_train.IsComplete, Is.True);
            _shop.TryUndo();
            Assert.That(_train.IsComplete, Is.False);
        }

        [Test]
        public void Undo_TakesBackTheLastPurchaseFirst()
        {
            _wallet.Earn(1000);
            _shop.TryBuyWagon();
            _shop.TryBuySpeed();

            Assert.That(_shop.TryUndo(), Is.True);
            Assert.That(_train.SpeedLevel, Is.Zero);
            Assert.That(_train.Wagons, Is.EqualTo(3));
            Assert.That(_wallet.Money, Is.EqualTo(400));

            Assert.That(_shop.TryUndo(), Is.True);
            Assert.That(_wallet.Money, Is.EqualTo(1000));
            Assert.That(_shop.TryUndo(), Is.False);
        }

        [Test]
        public void ClosedShop_SellsNothingAndForgetsWhatCouldBeUndone()
        {
            _wallet.Earn(5000);
            _shop.TryBuyWagon();
            _shop.Close();

            Assert.That(_shop.TryBuyWagon(), Is.False);
            Assert.That(_shop.TryUndo(), Is.False);
            _shop.Open();
            Assert.That(_shop.TryUndo(), Is.False);
        }

        [Test]
        public void Wallet_CannotPayMoreThanItHas()
        {
            _wallet.Earn(5);

            Assert.That(() => _wallet.Pay(6), Throws.InvalidOperationException);
        }
    }
}
