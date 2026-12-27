using System;

namespace IronCaravan.Collections
{
    /// <summary>
    /// Last-in, first-out stack on a growable array.
    /// Push is O(1) amortized (O(n) when it grows), Pop, TryPop and Peek are O(1), Clear is O(n).
    /// Memory is O(capacity). Nothing is allocated unless Push exceeds the capacity.
    /// </summary>
    public sealed class ArrayStack<T>
    {
        private T[] _items;

        public ArrayStack(int capacity = 16)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = new T[capacity];
        }

        public int Count { get; private set; }

        public void Push(T item)
        {
            if (Count == _items.Length) Grow();
            _items[Count++] = item;
        }

        public T Pop()
        {
            if (!TryPop(out T item)) throw new InvalidOperationException("The stack is empty.");
            return item;
        }

        public bool TryPop(out T item)
        {
            if (Count == 0)
            {
                item = default;
                return false;
            }

            item = _items[--Count];
            _items[Count] = default; // Drop the reference so the popped object can be collected.
            return true;
        }

        public T Peek()
        {
            if (Count == 0) throw new InvalidOperationException("The stack is empty.");
            return _items[Count - 1];
        }

        public void Clear()
        {
            Array.Clear(_items, 0, Count);
            Count = 0;
        }

        private void Grow()
        {
            var larger = new T[_items.Length * 2];
            Array.Copy(_items, larger, Count);
            _items = larger;
        }
    }
}
