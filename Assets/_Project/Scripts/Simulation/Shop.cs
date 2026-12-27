using IronCaravan.Collections;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// Sells wagons and speed while the train waits at a station. Each purchase makes the next one of its kind
    /// half as expensive again. Purchases can be undone until the train is sent off. Everything here is O(1).
    /// </summary>
    public sealed class Shop
    {
        private const int FirstWagonPrice = 600, FirstSpeedPrice = 400;

        private readonly Wallet _wallet;
        private readonly TrainUpgrades _train;
        private readonly ArrayStack<ICommand> _done = new ArrayStack<ICommand>();

        public Shop(Wallet wallet, TrainUpgrades train)
        {
            _wallet = wallet;
            _train = train;
        }

        public bool IsOpen { get; private set; }

        public int WagonPrice => Price(FirstWagonPrice, _train.Wagons - TrainUpgrades.FirstWagons);
        public int SpeedPrice => Price(FirstSpeedPrice, _train.SpeedLevel);
        public bool HasWagons => _train.Wagons < TrainUpgrades.MostWagons;
        public bool HasSpeed => _train.SpeedLevel < TrainUpgrades.MostSpeedLevel;
        public bool CanBuyWagon => IsOpen && HasWagons && _wallet.Money >= WagonPrice;
        public bool CanBuySpeed => IsOpen && HasSpeed && _wallet.Money >= SpeedPrice;
        public bool CanUndo => IsOpen && _done.Count > 0;

        public void Open() => IsOpen = true;

        public void Close()
        {
            IsOpen = false;
            _done.Clear();
        }

        public bool TryBuyWagon()
        {
            if (!CanBuyWagon) return false;
            Do(new BuyWagonCommand(_wallet, _train, WagonPrice));
            return true;
        }

        public bool TryBuySpeed()
        {
            if (!CanBuySpeed) return false;
            Do(new BuySpeedCommand(_wallet, _train, SpeedPrice));
            return true;
        }

        public bool TryUndo()
        {
            if (!CanUndo) return false;
            _done.Pop().Undo();
            return true;
        }

        private void Do(ICommand command)
        {
            command.Execute();
            _done.Push(command);
        }

        private static int Price(int first, int bought)
        {
            int price = first;
            for (int i = 0; i < bought; i++) price = price * 3 / 2;
            return price;
        }
    }
}
