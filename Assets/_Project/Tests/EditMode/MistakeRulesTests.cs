using NUnit.Framework;
using TrenOyunu.Simulation;

namespace TrenOyunu.Tests
{
    public sealed class MistakeRulesTests
    {
        [Test]
        public void MistakesInARow_CostMoreAndMoreUntilTheGameIsLost()
        {
            var rules = new MistakeRules();

            Assert.That(rules.AddMistake(), Is.Zero, "The first mistake has no fine.");
            int second = rules.AddMistake();
            Assert.That(second, Is.GreaterThan(0));
            Assert.That(rules.AddMistake(), Is.GreaterThan(second));
            Assert.That(rules.IsLost, Is.False);

            rules.AddMistake();
            Assert.That(rules.InARow, Is.EqualTo(4));
            Assert.That(rules.IsLost, Is.True);
        }

        [Test]
        public void ARightAnswer_StartsTheCountAgain()
        {
            var rules = new MistakeRules();
            rules.AddMistake();
            rules.AddMistake();
            rules.Forgive();

            Assert.That(rules.InARow, Is.Zero);
            Assert.That(rules.AddMistake(), Is.Zero);
        }
    }
}
