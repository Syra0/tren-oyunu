using System;
using NUnit.Framework;
using IronCaravan.Collections;
using TrenOyunu.Simulation;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace TrenOyunu.Tests
{
    public sealed class StopQuizTests
    {
        private static int CountBits(int bits)
        {
            int count = 0;
            for (; bits != 0; bits >>= 1) count += bits & 1;
            return count;
        }

        [Test]
        public void Ask_GivesFourDifferentStationsWithTheRightOneAndWithoutThisOne()
        {
            var quiz = new StopQuiz(new Random(1));
            var rightPlaces = new bool[StopQuiz.OptionCount];
            for (int round = 0; round < 200; round++)
            {
                quiz.Ask(Station.Orman, Station.Gol);
                int seen = 0;
                for (int i = 0; i < StopQuiz.OptionCount; i++)
                {
                    seen |= 1 << (int)quiz.Option(i);
                    if (quiz.Option(i) == Station.Gol) rightPlaces[i] = true;
                }

                Assert.That(CountBits(seen), Is.EqualTo(4));
                Assert.That(seen & (1 << (int)Station.Gol), Is.Not.Zero);
                Assert.That(seen & (1 << (int)Station.Orman), Is.Zero);
            }

            Assert.That(rightPlaces, Is.All.True, "The right answer should not always stand in the same place.");
        }
    }
}
