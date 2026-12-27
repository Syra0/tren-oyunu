using System;

namespace IronCaravan.Collections
{
    /// <summary>
    /// Remembers the last few items. Its size never changes: when it is full, a new item takes the place of the oldest.
    /// Items are taken back from the newest to the oldest. PushBack and TryPopBack are O(1), Clear is O(capacity).
    /// Nothing is allocated after it was created.
    /// </summary>
    public sealed class RingBuffer<T>
    {
        private readonly T[] _items;
        private int _start;

        public RingBuffer(int capacity)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = new T[capacity];
        }

        public int Count { get; private set; }
        public int Capacity => _items.Length;
        public bool IsFull => Count == _items.Length;

        public void PushBack(in T item)
        {
            _items[(_start + Count) % _items.Length] = item; // When it is full, this is the place of the oldest.
            if (IsFull) _start = (_start + 1) % _items.Length;
            else Count++;
        }

        public bool TryPopBack(out T item)
        {
            if (Count == 0)
            {
                item = default;
                return false;
            }

            Count--;
            int last = (_start + Count) % _items.Length;
            item = _items[last];
            _items[last] = default;
            return true;
        }

        public void Clear()
        {
            Array.Clear(_items, 0, _items.Length);
            _start = 0;
            Count = 0;
        }
    }
}
