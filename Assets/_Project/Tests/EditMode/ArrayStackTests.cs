using System;
using IronCaravan.Collections;
using NUnit.Framework;
using Is = UnityEngine.TestTools.Constraints.Is;
using UnityEngine.TestTools.Constraints;

namespace IronCaravan.Tests
{
    public sealed class ArrayStackTests
    {
        [Test]
        public void Pop_ReturnsItemsInReverseOrder()
        {
            var stack = new ArrayStack<int>(4);
            stack.Push(1); stack.Push(2); stack.Push(3);

            Assert.That(new[] { stack.Pop(), stack.Pop(), stack.Pop() }, Is.EqualTo(new[] { 3, 2, 1 }));
        }

        [Test]
        public void Push_BeyondCapacity_GrowsAndKeepsOrder()
        {
            var stack = new ArrayStack<int>(1);
            for (int i = 0; i < 100; i++) stack.Push(i);

            Assert.That(stack.Count, Is.EqualTo(100));
            for (int i = 99; i >= 0; i--) Assert.That(stack.Pop(), Is.EqualTo(i));
        }

        [Test]
        public void Peek_ReturnsTopWithoutRemovingIt()
        {
            var stack = new ArrayStack<int>();
            stack.Push(1); stack.Push(2);

            Assert.That(stack.Peek(), Is.EqualTo(2));
            Assert.That(stack.Count, Is.EqualTo(2));
        }

        [Test]
        public void TryPop_WhenNotEmpty_RemovesTop()
        {
            var stack = new ArrayStack<int>();
            stack.Push(7);

            Assert.That(stack.TryPop(out int item), Is.True);
            Assert.That(item, Is.EqualTo(7));
            Assert.That(stack.Count, Is.Zero);
        }

        [Test]
        public void TryPop_WhenEmpty_ReturnsFalse()
        {
            Assert.That(new ArrayStack<int>().TryPop(out _), Is.False);
        }

        [Test]
        public void PopAndPeek_WhenEmpty_Throw()
        {
            var stack = new ArrayStack<int>();
            Assert.Throws<InvalidOperationException>(() => stack.Pop());
            Assert.Throws<InvalidOperationException>(() => stack.Peek());
        }

        [Test]
        public void Constructor_WithCapacityBelowOne_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ArrayStack<int>(0));
        }

        [Test]
        public void Clear_EmptiesStackAndAllowsReuse()
        {
            var stack = new ArrayStack<int>();
            stack.Push(1); stack.Push(2);
            stack.Clear();

            Assert.That(stack.Count, Is.Zero);
            stack.Push(9);
            Assert.That(stack.Pop(), Is.EqualTo(9));
        }

        [Test]
        public void PushAndPop_WithinCapacity_DoNotAllocate()
        {
            var stack = new ArrayStack<int>(8);
            stack.Push(0); stack.Pop();

            Assert.That(() =>
            {
                for (int i = 0; i < 8; i++) stack.Push(i);
                for (int i = 0; i < 8; i++) stack.Pop();
            }, Is.Not.AllocatingGCMemory());
        }
    }
}
