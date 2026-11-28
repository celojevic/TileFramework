using System;
using NUnit.Framework;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public class PriorityQueueTests
    {
        private PriorityQueue<TestNode> _queue;

        [SetUp]
        public void Setup()
        {
            _queue = new PriorityQueue<TestNode>();
        }

        [Test]
        public void NewQueue_IsEmpty()
        {
            Assert.AreEqual(0, _queue.Count);
        }

        [Test]
        public void Enqueue_IncreasesCount()
        {
            _queue.Enqueue(new TestNode("A"), 5);

            Assert.AreEqual(1, _queue.Count);
        }

        [Test]
        public void Dequeue_DecreasesCount()
        {
            var node = new TestNode("A");

            _queue.Enqueue(node, 5);

            _queue.Dequeue();

            Assert.AreEqual(0, _queue.Count);
        }

        [Test]
        public void Peek_ReturnsLowestPriority()
        {
            var high = new TestNode("High");
            var low = new TestNode("Low");

            _queue.Enqueue(high, 10);
            _queue.Enqueue(low, 1);

            Assert.AreEqual(low, _queue.Peek());
        }

        [Test]
        public void Dequeue_ReturnsLowestPriority()
        {
            var high = new TestNode("High");
            var low = new TestNode("Low");

            _queue.Enqueue(high, 10);
            _queue.Enqueue(low, 1);

            Assert.AreEqual(low, _queue.Dequeue());
        }

        [Test]
        public void Dequeue_MultipleItems_InPriorityOrder()
        {
            var a = new TestNode("A");
            var b = new TestNode("B");
            var c = new TestNode("C");

            _queue.Enqueue(c, 3);
            _queue.Enqueue(a, 1);
            _queue.Enqueue(b, 2);

            Assert.AreEqual(a, _queue.Dequeue());
            Assert.AreEqual(b, _queue.Dequeue());
            Assert.AreEqual(c, _queue.Dequeue());
        }

        [Test]
        public void Contains_ReturnsTrue_WhenPresent()
        {
            var node = new TestNode("A");

            _queue.Enqueue(node, 1);

            Assert.IsTrue(_queue.Contains(node));
        }

        [Test]
        public void Contains_ReturnsFalse_WhenMissing()
        {
            Assert.IsFalse(_queue.Contains(new TestNode("Missing")));
        }

        [Test]
        public void Clear_RemovesEverything()
        {
            var node = new TestNode("A");

            _queue.Enqueue(node, 1);

            _queue.Clear();

            Assert.AreEqual(0, _queue.Count);
            Assert.IsFalse(_queue.Contains(node));
            Assert.AreEqual(-1, node.QueueIndex);
        }

        [Test]
        public void Remove_RemovesItem()
        {
            var node = new TestNode("A");

            _queue.Enqueue(node, 1);

            bool removed = _queue.Remove(node);

            Assert.IsTrue(removed);
            Assert.IsFalse(_queue.Contains(node));
            Assert.AreEqual(-1, node.QueueIndex);
        }

        [Test]
        public void Remove_ReturnsFalse_WhenMissing()
        {
            bool removed = _queue.Remove(new TestNode("Missing"));

            Assert.IsFalse(removed);
        }

        [Test]
        public void TryUpdatePriority_ReturnsFalse_WhenMissing()
        {
            bool updated =
                _queue.TryUpdatePriority(
                    new TestNode("Missing"),
                    1);

            Assert.IsFalse(updated);
        }

        [Test]
        public void TryUpdatePriority_MovesItemToFront()
        {
            var a = new TestNode("A");
            var b = new TestNode("B");

            _queue.Enqueue(a, 10);
            _queue.Enqueue(b, 20);

            bool updated =
                _queue.TryUpdatePriority(b, 1);

            Assert.IsTrue(updated);
            Assert.AreEqual(b, _queue.Dequeue());
        }

        [Test]
        public void TryUpdatePriority_MovesItemDown()
        {
            var a = new TestNode("A");
            var b = new TestNode("B");
            var c = new TestNode("C");

            _queue.Enqueue(a, 1);
            _queue.Enqueue(b, 2);
            _queue.Enqueue(c, 3);

            bool updated =
                _queue.TryUpdatePriority(a, 10);

            Assert.IsTrue(updated);

            Assert.AreEqual(b, _queue.Dequeue());
            Assert.AreEqual(c, _queue.Dequeue());
            Assert.AreEqual(a, _queue.Dequeue());
        }

        [Test]
        public void DuplicateEnqueue_Throws()
        {
            var node = new TestNode("A");

            _queue.Enqueue(node, 1);

            Assert.Throws<InvalidOperationException>(() =>
            {
                _queue.Enqueue(node, 2);
            });
        }

        [Test]
        public void QueueIndex_IsAssignedOnEnqueue()
        {
            var node = new TestNode("A");

            _queue.Enqueue(node, 1);

            Assert.GreaterOrEqual(node.QueueIndex, 0);
        }

        [Test]
        public void QueueIndex_ResetAfterDequeue()
        {
            var node = new TestNode("A");

            _queue.Enqueue(node, 1);

            _queue.Dequeue();

            Assert.AreEqual(-1, node.QueueIndex);
        }


        private sealed class TestNode : IPriorityQueueNode
        {
            public string Id { get; }

            public int QueueIndex { get; set; } = -1;

            public TestNode(string id)
            {
                Id = id;
            }
        }

        [Test]
        public void Contains_ItemHeldByAnotherQueue_ReturnsFalse()
        {
            var other = new PriorityQueue<TestNode>();
            var filler = new TestNode("filler");
            var foreign = new TestNode("foreign");

            _queue.Enqueue(filler, 1);
            other.Enqueue(foreign, 1);

            // Both sit at index 0 of their own queue.
            Assert.IsFalse(_queue.Contains(foreign));
            Assert.IsFalse(_queue.Remove(foreign));
            Assert.IsTrue(_queue.Contains(filler));
        }
    }
}