namespace TrenOyunu.Simulation
{
    /// <summary>Pays for a faster train. Undo gives the money back.</summary>
    public sealed class BuySpeedCommand : ICommand
    {
        private readonly Wallet _wallet;
        private readonly TrainUpgrades _train;
        private readonly int _price;

        public BuySpeedCommand(Wallet wallet, TrainUpgrades train, int price)
        {
            _wallet = wallet;
            _train = train;
            _price = price;
        }

        public void Execute()
        {
            _wallet.Pay(_price);
            _train.SpeedLevel++;
        }

        public void Undo()
        {
            _train.SpeedLevel--;
            _wallet.Earn(_price);
        }
    }
}
