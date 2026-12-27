using System;

namespace IronCaravan.Collections
{
    /// <summary>
    /// First-in, first-out queue on a growable circular array.
    /// Enqueue is O(1) amortized (O(n) when it grows), Dequeue, TryDequeue and Peek are O(1), Clear is O(capacity).
    /// Memory is O(capacity). Nothing is allocated unless Enqueue exceeds the capacity.
    /// </summary>
    public sealed class RingQueue<T>
    {
        private T[] _items;
        private int _head;

        public RingQueue(int capacity = 16)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = new T[capacity];
        }

        public int Count { get; private set; }

        public void Enqueue(T item)
        {
            if (Count == _items.Length) Grow();
            _items[(_head + Count) % _items.Length] = item;
            Count++;
        }

        public T Dequeue()
        {
            if (!TryDequeue(out T item)) throw new InvalidOperationException("The queue is empty.");
            return item;
        }

        public bool TryDequeue(out T item)
        {
            if (Count == 0)
            {
                item = default;
                return false;
            }

            item = _items[_head];
            _items[_head] = default; // Drop the reference so the removed object can be collected.
            _head = (_head + 1) % _items.Length;
            Count--;
            return true;
        }

        public T Peek()
        {
            if (Count == 0) throw new InvalidOperationException("The queue is empty.");
            return _items[_head];
        }

        public void Clear()
        {
            Array.Clear(_items, 0, _items.Length);
            _head = 0;
            Count = 0;
        }

        private void Grow()
        {
            var larger = new T[_items.Length * 2];
            int untilEnd = _items.Length - _head;
            Array.Copy(_items, _head, larger, 0, untilEnd);
            Array.Copy(_items, 0, larger, untilEnd, _head);
            _items = larger;
            _head = 0;
        }
    }
}
