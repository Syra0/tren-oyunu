using System;
using NUnit.Framework;
using IronCaravan.Collections;
using TrenOyunu.Simulation;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace TrenOyunu.Tests
{
    public sealed class MinHeapTests
    {
        [Test]
        public void ExtractMin_ReturnsSmallestPriorityFirst()
        {
            var heap = new MinHeap<string>();
            heap.Insert("c", 3);
            heap.Insert("a", 1);
            heap.Insert("d", 4);
            heap.Insert("b", 2);

            Assert.That(heap.ExtractMin() + heap.ExtractMin() + heap.ExtractMin() + heap.ExtractMin(), Is.EqualTo("abcd"));
        }

        [Test]
        public void ManyItems_BeyondCapacity_ComeOutInOrder()
        {
            var random = new Random(3);
            var heap = new MinHeap<int>(1);
            for (int i = 0; i < 500; i++)
            {
                int number = random.Next(100);
                heap.Insert(number, number);
            }

            int last = -1;
            for (int i = 0; i < 500; i++)
            {
                int number = heap.ExtractMin();
                Assert.That(number, Is.GreaterThanOrEqualTo(last));
                last = number;
            }

            Assert.That(heap.Count, Is.Zero);
        }

        [Test]
        public void WhenEmpty_TryExtractReturnsFalseAndExtractThrows()
        {
            var heap = new MinHeap<int>();

            Assert.That(heap.TryExtractMin(out _), Is.False);
            Assert.That(() => heap.ExtractMin(), Throws.InvalidOperationException);
        }

        [Test]
        public void Clear_EmptiesTheHeap()
        {
            var heap = new MinHeap<int>();
            heap.Insert(5, 5);
            heap.Clear();
            heap.Insert(7, 7);

            Assert.That(heap.Count, Is.EqualTo(1));
            Assert.That(heap.ExtractMin(), Is.EqualTo(7));
        }

        [Test]
        public void WithinCapacity_DoesNotAllocate()
        {
            var heap = new MinHeap<int>(8);
            heap.Insert(1, 1);
            heap.ExtractMin();

            Assert.That(() => { for (int i = 8; i > 0; i--) heap.Insert(i, i); while (heap.TryExtractMin(out _)) { } },
                Is.Not.AllocatingGCMemory());
        }
    }
}
