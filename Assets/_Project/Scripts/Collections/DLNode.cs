namespace IronCaravan.Collections
{
    /// <summary>One link of a <see cref="DoublyLinkedList{T}"/>: a value and its two neighbours.</summary>
    public sealed class DLNode<T>
    {
        internal DLNode(T value) => Value = value;

        public T Value { get; set; }
        public DLNode<T> Prev { get; internal set; }
        public DLNode<T> Next { get; internal set; }
    }
}
