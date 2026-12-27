using System;
using System.Collections.Generic;
using NUnit.Framework;
using IronCaravan.Collections;

namespace IronCaravan.Tests
{
    public sealed class SortingTests
    {
        public enum Way { Insertion, Merge, Quick }

        private static void Sort<T>(Way way, List<T> items, Comparison<T> compare)
        {
            if (way == Way.Insertion) Sorting.InsertionSort(items, compare);
            else if (way == Way.Merge) Sorting.MergeSort(items, compare);
            else Sorting.QuickSort(items, compare);
        }

        [Test]
        public void Sorts([Values] Way way, [Values(0, 1, 2, 3, 16, 17, 100, 1000)] int count, [Values(3, 100000)] int differentValues)
        {
            var random = new Random(count);
            var items = new List<int>();
            for (int i = 0; i < count; i++) items.Add(random.Next(differentValues));
            var expected = items.ToArray();
            Array.Sort(expected); // Allowed here: only the game itself has to do without it.

            Sort(way, items, (a, b) => a.CompareTo(b));
            Assert.That(items, Is.EqualTo(expected));
        }

        [Test]
        public void SortedAndReversedLists_AreNoProblem([Values] Way way, [Values] bool reversed)
        {
            var items = new List<int>();
            for (int i = 0; i < 500; i++) items.Add(reversed ? 499 - i : i);
            Sort(way, items, (a, b) => a.CompareTo(b));
            Assert.That(items, Is.Ordered);
        }

        [Test]
        public void EqualItems_KeepTheirOrder([Values(Way.Insertion, Way.Merge)] Way way)
        {
            var random = new Random(1);
            var items = new List<(int Key, int Place)>();
            for (int i = 0; i < 300; i++) items.Add((random.Next(5), i));
            Sort(way, items, (a, b) => a.Key.CompareTo(b.Key));
            for (int i = 1; i < items.Count; i++)
                if (items[i].Key == items[i - 1].Key) Assert.That(items[i].Place, Is.GreaterThan(items[i - 1].Place));
        }

        [Test]
        public void OnNearlySortedLists_InsertionSortComparesLeast()
        {
            int Comparisons(Way way)
            {
                var items = new List<int>();
                for (int i = 0; i < 1000; i++) items.Add(i);
                items.Add(990); // One new item, near its place.
                int count = 0;
                Sort(way, items, (a, b) => { count++; return a.CompareTo(b); });
                return count;
            }

            Assert.That(Comparisons(Way.Insertion), Is.LessThan(1100));
            Assert.That(Comparisons(Way.Merge), Is.GreaterThan(4000));
        }
    }
}
