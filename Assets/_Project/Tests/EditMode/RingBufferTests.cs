using NUnit.Framework;
using IronCaravan.Collections;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace IronCaravan.Tests
{
    public sealed class RingBufferTests
    {
        [Test]
        public void TryPopBack_GivesTheNewestFirst()
        {
            var buffer = new RingBuffer<int>(4);
            for (int i = 1; i <= 3; i++) buffer.PushBack(i);
            Assert.That(Drain(buffer), Is.EqualTo(new[] { 3, 2, 1 }));
        }

        [Test]
        public void PushBack_WhenFull_ForgetsTheOldest()
        {
            var buffer = new RingBuffer<int>(3);
            for (int i = 1; i <= 8; i++) buffer.PushBack(i);
            Assert.That(buffer.IsFull, Is.True);
            Assert.That(Drain(buffer), Is.EqualTo(new[] { 8, 7, 6 }));
        }

        [Test]
        public void PushingAgainAfterPopping_KeepsTheOrder()
        {
            var buffer = new RingBuffer<int>(3);
            for (int i = 1; i <= 4; i++) buffer.PushBack(i); // 2, 3, 4
            buffer.TryPopBack(out _);
            buffer.TryPopBack(out _);
            buffer.PushBack(9);
            Assert.That(Drain(buffer), Is.EqualTo(new[] { 9, 2 }));
        }

        [Test]
        public void EmptyOrCleared_GivesNothing()
        {
            var buffer = new RingBuffer<int>(2);
            Assert.That(buffer.TryPopBack(out _), Is.False);
            buffer.PushBack(1);
            buffer.Clear();
            Assert.That(buffer.Count, Is.Zero);
            Assert.That(buffer.TryPopBack(out _), Is.False);
        }

        [Test]
        public void NoRoom_Throws() => Assert.That(() => new RingBuffer<int>(0), Throws.InstanceOf<System.ArgumentOutOfRangeException>());

        [Test]
        public void PushBack_DoesNotAllocate()
        {
            var buffer = new RingBuffer<int>(8);
            Assert.That(() => { for (int i = 0; i < 100; i++) buffer.PushBack(i); }, Is.Not.AllocatingGCMemory());
        }

        private static int[] Drain(RingBuffer<int> buffer)
        {
            var items = new int[buffer.Count];
            for (int i = 0; i < items.Length; i++) buffer.TryPopBack(out items[i]);
            return items;
        }
    }
}
