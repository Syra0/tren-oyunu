using System;

namespace TrenOyunu.Simulation
{
    /// <summary>The player's money in lira. It can never go below zero.</summary>
    public sealed class Wallet
    {
        public int Money { get; private set; }

        public void Earn(int lira)
        {
            if (lira < 0) throw new ArgumentOutOfRangeException(nameof(lira));
            Money += lira;
        }

        public void Pay(int lira)
        {
            if (lira < 0) throw new ArgumentOutOfRangeException(nameof(lira));
            if (lira > Money) throw new InvalidOperationException("Not enough money.");
            Money -= lira;
        }
    }
}
