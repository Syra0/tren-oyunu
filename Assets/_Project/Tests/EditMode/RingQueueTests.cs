using System;
using IronCaravan.Collections;
using NUnit.Framework;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace IronCaravan.Tests
{
    public sealed class RingQueueTests
    {
        [Test]
        public void Dequeue_ReturnsItemsInArrivalOrder()
        {
            var queue = new RingQueue<int>(4);
            queue.Enqueue(1); queue.Enqueue(2); queue.Enqueue(3);

            Assert.That(Drain(queue), Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [Test]
        public void Enqueue_AfterWrap_GrowKeepsOrder()
        {
            var queue = new RingQueue<int>(capacity: 4);
            queue.Enqueue(1); queue.Enqueue(2); queue.Enqueue(3);
            queue.Dequeue(); queue.Dequeue();
            for (int i = 4; i <= 7; i++) queue.Enqueue(i);

            Assert.That(Drain(queue), Is.EqualTo(new[] { 3, 4, 5, 6, 7 }));
        }

        [Test]
        public void Peek_ReturnsFirstWithoutRemovingIt()
        {
            var queue = new RingQueue<int>();
            queue.Enqueue(1); queue.Enqueue(2);

            Assert.That(queue.Peek(), Is.EqualTo(1));
            Assert.That(queue.Count, Is.EqualTo(2));
        }

        [Test]
        public void TryDequeue_WhenNotEmpty_RemovesFirst()
        {
            var queue = new RingQueue<int>();
            queue.Enqueue(7);

            Assert.That(queue.TryDequeue(out int item), Is.True);
            Assert.That(item, Is.EqualTo(7));
            Assert.That(queue.Count, Is.Zero);
        }

        [Test]
        public void TryDequeue_WhenEmpty_ReturnsFalse()
        {
            Assert.That(new RingQueue<int>().TryDequeue(out _), Is.False);
        }

        [Test]
        public void DequeueAndPeek_WhenEmpty_Throw()
        {
            var queue = new RingQueue<int>();
            Assert.Throws<InvalidOperationException>(() => queue.Dequeue());
            Assert.Throws<InvalidOperationException>(() => queue.Peek());
        }

        [Test]
        public void Constructor_WithCapacityBelowOne_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RingQueue<int>(0));
        }

        [Test]
        public void Clear_AfterWrap_EmptiesQueueAndAllowsReuse()
        {
            var queue = new RingQueue<int>(2);
            queue.Enqueue(1); queue.Enqueue(2); queue.Dequeue(); queue.Enqueue(3);
            queue.Clear();

            Assert.That(queue.Count, Is.Zero);
            queue.Enqueue(8); queue.Enqueue(9);
            Assert.That(Drain(queue), Is.EqualTo(new[] { 8, 9 }));
        }

        [Test]
        public void EnqueueAndDequeue_WithinCapacity_DoNotAllocate()
        {
            var queue = new RingQueue<int>(8);
            queue.Enqueue(0); queue.Dequeue();

            Assert.That(() =>
            {
                for (int i = 0; i < 8; i++) queue.Enqueue(i);
                for (int i = 0; i < 8; i++) queue.Dequeue();
            }, Is.Not.AllocatingGCMemory());
        }

        private static int[] Drain(RingQueue<int> queue)
        {
            var items = new int[queue.Count];
            for (int i = 0; i < items.Length; i++) items[i] = queue.Dequeue();
            return items;
        }
    }
}
