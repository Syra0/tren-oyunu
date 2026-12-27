namespace IronCaravan.Collections
{
    /// <summary>
    /// Doubly linked list: every node knows the one before and the one after it.
    /// AddLast is O(1), Reverse is O(n). Memory is O(n), one node per item.
    /// </summary>
    public sealed class DoublyLinkedList<T>
    {
        public DLNode<T> Head { get; private set; }
        public DLNode<T> Tail { get; private set; }
        public int Count { get; private set; }

        public DLNode<T> AddLast(T value)
        {
            var node = new DLNode<T>(value) { Prev = Tail };
            if (Tail == null) Head = node;
            else Tail.Next = node;
            Tail = node;
            Count++;
            return node;
        }

        /// <summary>Turns the list around by swapping the links. Allocates nothing.</summary>
        public void Reverse()
        {
            for (var node = Head; node != null; node = node.Prev) // Prev is the old Next after the swap.
                (node.Prev, node.Next) = (node.Next, node.Prev);
            (Head, Tail) = (Tail, Head);
        }
    }
}
