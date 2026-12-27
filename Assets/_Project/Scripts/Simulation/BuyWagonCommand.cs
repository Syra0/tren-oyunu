namespace TrenOyunu.Simulation
{
    /// <summary>Pays for one more wagon. Undo gives the money back.</summary>
    public sealed class BuyWagonCommand : ICommand
    {
        private readonly Wallet _wallet;
        private readonly TrainUpgrades _train;
        private readonly int _price;

        public BuyWagonCommand(Wallet wallet, TrainUpgrades train, int price)
        {
            _wallet = wallet;
            _train = train;
            _price = price;
        }

        public void Execute()
        {
            _wallet.Pay(_price);
            _train.Wagons++;
        }

        public void Undo()
        {
            _train.Wagons--;
            _wallet.Earn(_price);
        }
    }
}
