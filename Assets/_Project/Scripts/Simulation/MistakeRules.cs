using System;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// Counts wrong answers in a row. The first one only costs the refund, the second and the third
    /// also cost a fine, and the fourth loses the game. A right answer starts the count again.
    /// </summary>
    public sealed class MistakeRules
    {
        public const int MistakesToLose = 4;

        private static readonly int[] Fines = { 0, 50, 150, 0 }; // In lira. After the fourth the game is over anyway.

        public int InARow { get; private set; }
        public bool IsLost => InARow >= MistakesToLose;

        /// <summary>Counts a wrong answer and returns the fine for it.</summary>
        public int AddMistake()
        {
            InARow = Math.Min(InARow + 1, MistakesToLose);
            return Fines[InARow - 1];
        }

        public void Forgive() => InARow = 0;
    }
}
