using IronCaravan.Collections;
using NUnit.Framework;

namespace IronCaravan.Tests
{
    public sealed class DoublyLinkedListTests
    {
        [Test]
        public void NewList_IsEmpty()
        {
            var list = new DoublyLinkedList<int>();

            Assert.That(list.Count, Is.Zero);
            Assert.That(list.Head, Is.Null);
            Assert.That(list.Tail, Is.Null);
        }

        [Test]
        public void AddLast_LinksItemsInBothDirections()
        {
            var list = ListOf(1, 2, 3);

            Assert.That(Forward(list), Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(Backward(list), Is.EqualTo(new[] { 3, 2, 1 }));
        }

        [Test]
        public void Reverse_TurnsBothDirectionsAround()
        {
            var list = ListOf(1, 2, 3, 4);
            list.Reverse();

            Assert.That(Forward(list), Is.EqualTo(new[] { 4, 3, 2, 1 }));
            Assert.That(Backward(list), Is.EqualTo(new[] { 1, 2, 3, 4 }));
        }

        [Test]
        public void Reverse_OnEmptyList_LeavesItEmpty()
        {
            var list = new DoublyLinkedList<int>();
            list.Reverse();

            Assert.That(list.Head, Is.Null);
            Assert.That(list.Count, Is.Zero);
        }

        private static DoublyLinkedList<int> ListOf(params int[] values)
        {
            var list = new DoublyLinkedList<int>();
            foreach (int value in values) list.AddLast(value);
            return list;
        }

        private static int[] Forward(DoublyLinkedList<int> list)
        {
            var items = new int[list.Count];
            int i = 0;
            for (var node = list.Head; node != null; node = node.Next) items[i++] = node.Value;
            return items;
        }

        private static int[] Backward(DoublyLinkedList<int> list)
        {
            var items = new int[list.Count];
            int i = 0;
            for (var node = list.Tail; node != null; node = node.Prev) items[i++] = node.Value;
            return items;
        }
    }
}
