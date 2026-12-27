using System;

namespace TrenOyunu.Simulation
{
    /// <summary>Four choices for the next stop: the right one and three wrong ones, in a random order.</summary>
    public sealed class StopQuiz
    {
        public const int OptionCount = 4;

        private readonly Random _random;
        private readonly Station[] _options = new Station[RailMap.StationCount];

        public StopQuiz(Random random) => _random = random;

        public Station Option(int index)
        {
            if (index < 0 || index >= OptionCount) throw new ArgumentOutOfRangeException(nameof(index));
            return _options[index];
        }

        public void Ask(Station here, Station right)
        {
            // The right answer goes first and the other stations follow it, without the one we are in.
            _options[0] = right;
            int count = 1;
            for (int i = 0; i < RailMap.StationCount; i++)
                if ((Station)i != here && (Station)i != right) _options[count++] = (Station)i;

            Shuffle(1, count);       // Which three wrong ones are used.
            Shuffle(0, OptionCount); // Where the right one stands.
        }

        /// <summary>Fisher-Yates: every order is equally likely. O(n).</summary>
        private void Shuffle(int start, int end)
        {
            for (int i = end - 1; i > start; i--)
            {
                int other = _random.Next(start, i + 1);
                (_options[i], _options[other]) = (_options[other], _options[i]);
            }
        }
    }
}
