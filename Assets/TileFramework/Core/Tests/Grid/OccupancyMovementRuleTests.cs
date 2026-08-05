using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Tests.Core.Pathfinding
{
    public sealed class OccupancyMovementRuleTests
    {
        private sealed class TestNode :
            IGridNode
        {
            public TileCoordinate Coordinate { get; set; }

            public bool Walkable { get; set; }

            public float Cost { get; set; }
        }


        [Test]
        public void CanTraverse_UnoccupiedWalkableTile_ReturnsTrue()
        {
            OccupancyMap occupancy =
                new OccupancyMap();

            IMovementRule<TestNode> rule =
                new OccupancyMovementRule<TestNode>(
                    new DefaultMovementRule<TestNode>(),
                    occupancy);

            TestNode from =
                new TestNode
                {
                    Coordinate = new TileCoordinate(0, 0),
                    Walkable = true,
                    Cost = 1f
                };

            TestNode to =
                new TestNode
                {
                    Coordinate = new TileCoordinate(1, 0),
                    Walkable = true,
                    Cost = 1f
                };

            Assert.IsTrue(
                rule.CanTraverse(from, to, occupancy));
        }


        [Test]
        public void CanTraverse_OccupiedTile_ReturnsFalse()
        {
            OccupancyMap occupancy =
                new OccupancyMap();

            TileCoordinate tile =
                new TileCoordinate(1, 0);

            occupancy.TryOccupy(tile);

            IMovementRule<TestNode> rule =
                new OccupancyMovementRule<TestNode>(
                    new DefaultMovementRule<TestNode>(),
                    occupancy);

            TestNode from =
                new TestNode
                {
                    Coordinate = new TileCoordinate(0, 0),
                    Walkable = true,
                    Cost = 1f
                };

            TestNode to =
                new TestNode
                {
                    Coordinate = tile,
                    Walkable = true,
                    Cost = 1f
                };

            Assert.IsFalse(
                rule.CanTraverse(from, to, occupancy));
        }


        [Test]
        public void GetCost_DelegatesToWrappedRule()
        {
            OccupancyMap occupancy =
                new OccupancyMap();

            IMovementRule<TestNode> rule =
                new OccupancyMovementRule<TestNode>(
                    new DefaultMovementRule<TestNode>(),
                    occupancy);

            TestNode from =
                new TestNode
                {
                    Cost = 1f
                };

            TestNode to =
                new TestNode
                {
                    Cost = 7f
                };

            Assert.AreEqual(
                7f,
                rule.GetCost(from, to));
        }
    }
}