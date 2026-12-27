using System;

namespace IronCaravan.Collections
{
    /// <summary>
    /// Priority queue: the item with the smallest priority number comes out first.
    /// It is a binary tree kept in an array. Insert and ExtractMin are O(log n), Clear is O(n).
    /// Memory is O(capacity). Nothing is allocated unless Insert exceeds the capacity.
    /// </summary>
    public sealed class MinHeap<T>
    {
        private (T Item, int Priority)[] _nodes;

        public MinHeap(int capacity = 16)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            _nodes = new (T, int)[capacity];
        }

        public int Count { get; private set; }

        public void Insert(T item, int priority)
        {
            if (Count == _nodes.Length) Array.Resize(ref _nodes, _nodes.Length * 2);
            _nodes[Count] = (item, priority);
            MoveUp(Count++);
        }

        public T ExtractMin()
        {
            if (!TryExtractMin(out T item)) throw new InvalidOperationException("The heap is empty.");
            return item;
        }

        public bool TryExtractMin(out T item)
        {
            if (Count == 0)
            {
                item = default;
                return false;
            }

            item = _nodes[0].Item;
            _nodes[0] = _nodes[--Count]; // The last node takes the empty place at the top and sinks.
            _nodes[Count] = default;     // Drop the reference so the removed object can be collected.
            MoveDown(0);
            return true;
        }

        public void Clear()
        {
            Array.Clear(_nodes, 0, Count);
            Count = 0;
        }

        private void MoveUp(int child)
        {
            while (child > 0)
            {
                int parent = (child - 1) / 2;
                if (_nodes[parent].Priority <= _nodes[child].Priority) return;
                Swap(parent, child);
                child = parent;
            }
        }

        private void MoveDown(int parent)
        {
            while (true)
            {
                int left = parent * 2 + 1, right = left + 1, smallest = parent;
                if (left < Count && _nodes[left].Priority < _nodes[smallest].Priority) smallest = left;
                if (right < Count && _nodes[right].Priority < _nodes[smallest].Priority) smallest = right;
                if (smallest == parent) return;
                Swap(parent, smallest);
                parent = smallest;
            }
        }

        private void Swap(int a, int b) => (_nodes[a], _nodes[b]) = (_nodes[b], _nodes[a]);
    }
}
