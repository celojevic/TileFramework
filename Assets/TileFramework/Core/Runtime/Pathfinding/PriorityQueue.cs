using System;
using System.Collections.Generic;

namespace TileFramework.Core.Pathfinding
{
    /// <summary>
    /// A binary min-heap priority queue supporting efficient priority updates.
    /// </summary>
    public sealed class PriorityQueue<T>
        where T : IPriorityQueueNode
    {
        // Each item carries its own heap position in QueueIndex, so no
        // separate lookup table has to be kept in sync on every swap.
        private static readonly EqualityComparer<T> Comparer =
            EqualityComparer<T>.Default;

        private readonly List<HeapNode> _heap = new();

        public int Count => _heap.Count;

        public void Clear()
        {
            foreach (var node in _heap)
            {
                node.Item.QueueIndex = -1;
            }
            _heap.Clear();
        }

        public bool Contains(T item)
        {
            return TryGetIndex(item, out _);
        }

        public void Enqueue(T item, float priority)
        {
            if (Contains(item))
                throw new InvalidOperationException("Item already exists in queue.");

            int index = _heap.Count;

            _heap.Add(new HeapNode(item, priority));
            item.QueueIndex = index;

            HeapifyUp(index);
        }

        /// <summary>
        /// Reads the item's heap position from its QueueIndex. The slot
        /// is checked against the item, so an index left over from
        /// another queue, or never assigned, is not mistaken for a hit.
        /// </summary>
        private bool TryGetIndex(T item, out int index)
        {
            index = item.QueueIndex;

            return index >= 0 &&
                   index < _heap.Count &&
                   Comparer.Equals(_heap[index].Item, item);
        }

        public T Peek()
        {
            if (_heap.Count == 0)
                throw new InvalidOperationException("PriorityQueue is empty.");

            return _heap[0].Item;
        }

        public T Dequeue()
        {
            if (_heap.Count == 0)
                throw new InvalidOperationException("PriorityQueue is empty.");

            T item = _heap[0].Item;

            Remove(item);

            return item;
        }

        public bool TryUpdatePriority(T item, float priority)
        {
            if (!TryGetIndex(item, out int index))
                return false;

            float old = _heap[index].Priority;

            _heap[index] = new HeapNode(item, priority);

            if (priority < old)
                HeapifyUp(index);
            else
                HeapifyDown(index);

            return true;
        }

        public bool Remove(T item)
        {
            if (!TryGetIndex(item, out int index))
                return false;

            int last = _heap.Count - 1;
            item.QueueIndex = -1;

            if (index == last)
            {
                _heap.RemoveAt(last);
                return true;
            }

            HeapNode replacement = _heap[last];

            _heap[index] = replacement;
            replacement.Item.QueueIndex = index;
            
            _heap.RemoveAt(last);

            int parent = (index - 1) / 2;

            if (index > 0 &&
                _heap[index].Priority < _heap[parent].Priority)
            {
                HeapifyUp(index);
            }
            else
            {
                HeapifyDown(index);
            }

            return true;
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;

                if (_heap[parent].Priority <= _heap[index].Priority)
                    return;

                Swap(index, parent);

                index = parent;
            }
        }

        private void HeapifyDown(int index)
        {
            while (true)
            {
                int left = index * 2 + 1;
                int right = left + 1;

                int smallest = index;

                if (left < _heap.Count &&
                    _heap[left].Priority < _heap[smallest].Priority)
                {
                    smallest = left;
                }

                if (right < _heap.Count &&
                    _heap[right].Priority < _heap[smallest].Priority)
                {
                    smallest = right;
                }

                if (smallest == index)
                    return;

                Swap(index, smallest);

                index = smallest;
            }
        }
        
        private void Swap(int a, int b)
        {
            (_heap[a], _heap[b]) = (_heap[b], _heap[a]);

            _heap[a].Item.QueueIndex = a;
            _heap[b].Item.QueueIndex = b;
        }

        private readonly struct HeapNode
        {
            public readonly T Item;
            public readonly float Priority;

            public HeapNode(T item, float priority)
            {
                Item = item;
                Priority = priority;
            }
        }
    }
}