using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TrenOyunu.Tests
{
    /// <summary>The game has to use its own collections and its own ways of sorting. This finds the built-in ones in the code.</summary>
    public sealed class BannedApiTests
    {
        private static readonly Regex Banned = new Regex(
            @"\b(Stack|Queue|LinkedList|PriorityQueue|SortedList|SortedSet|SortedDictionary)<|\bArray\.Sort\(|\.(Sort|OrderBy|OrderByDescending)\(|System\.Linq");

        [Test]
        public void GameCode_UsesNoBuiltInCollectionsOrSorting()
        {
            int files = 0;
            foreach (string path in Directory.GetFiles("Assets/_Project/Scripts", "*.cs", SearchOption.AllDirectories))
            {
                if (path.Replace('\\', '/').Contains("/Editor/")) continue; // Only builds the scene, it is not part of the game.
                files++;
                string[] lines = File.ReadAllLines(path);
                for (int i = 0; i < lines.Length; i++) Assert.That(Banned.IsMatch(lines[i]), Is.False, $"{path}:{i + 1} {lines[i].Trim()}");
            }

            Assert.That(files, Is.GreaterThan(30));
        }

        [TestCase("var q = new Queue<int>();", true)]
        [TestCase("items.Sort();", true)]
        [TestCase("Array.Sort(items);", true)]
        [TestCase("new RingQueue<int>(4)", false)]
        [TestCase("new ArrayStack<int>()", false)]
        [TestCase("Sorting.MergeSort(items, order);", false)]
        public void TheSearch_FindsWhatItShould(string line, bool isBanned) => Assert.That(Banned.IsMatch(line), Is.EqualTo(isBanned));
    }
}
