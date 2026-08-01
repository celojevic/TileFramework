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
        private readonly List<HeapNode> _heap = new();
        private readonly Dictionary<T, int> _indices = new();

        public int Count => _heap.Count;

        public void Clear()
        {
            foreach (var node in _heap)
            {
                node.Item.QueueIndex = -1;
            }
            _heap.Clear();
            _indices.Clear();
        }

        public bool Contains(T item)
        {
            return _indices.ContainsKey(item);
        }

        public void Enqueue(T item, float priority)
        {
            if (_indices.ContainsKey(item))
                throw new InvalidOperationException("Item already exists in queue.");

            int index = _heap.Count;

            _heap.Add(new HeapNode(item, priority));
            item.QueueIndex = index;
            _indices[item] = index;

            HeapifyUp(index);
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
            if (!_indices.TryGetValue(item, out int index))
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
            if (!_indices.TryGetValue(item, out int index))
                return false;

            int last = _heap.Count - 1;
            item.QueueIndex = -1;
            _indices.Remove(item);

            if (index == last)
            {
                _heap.RemoveAt(last);
                return true;
            }

            HeapNode replacement = _heap[last];

            _heap[index] = replacement;
            _indices[replacement.Item] = index;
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

            _indices[_heap[a].Item] = a;
            _indices[_heap[b].Item] = b;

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