using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Tests.Pathfinding
{
    public sealed class DefaultMovementRuleTests
    {
        [Test]
        public void OrthogonalMove_CostEqualsNodeCost()
        {
            GridNode from =
                new GridNode(
                    new TileCoordinate(0, 0));

            GridNode to =
                new GridNode(
                    new TileCoordinate(1, 0));

            DefaultMovementRule<GridNode> rule =
                new();

            float cost =
                rule.GetCost(
                    from,
                    to);

            Assert.AreEqual(
                1f,
                cost,
                0.0001f);
        }


        [Test]
        public void DiagonalMove_CostUsesSqrt2()
        {
            GridNode from =
                new GridNode(
                    new TileCoordinate(0, 0));

            GridNode to =
                new GridNode(
                    new TileCoordinate(1, 1));

            DefaultMovementRule<GridNode> rule =
                new();

            float cost =
                rule.GetCost(
                    from,
                    to);

            Assert.AreEqual(
                1.41421356f,
                cost,
                0.0001f);
        }


        [Test]
        public void DiagonalMove_ScalesTerrainCost()
        {
            GridNode from =
                new GridNode(
                    new TileCoordinate(0, 0));

            GridNode to =
                new GridNode(
                    new TileCoordinate(1, 1));

            to.Cost = 5f;

            DefaultMovementRule<GridNode> rule =
                new();

            float cost =
                rule.GetCost(
                    from,
                    to);

            Assert.AreEqual(
                5f * 1.41421356f,
                cost,
                0.0001f);
        }
    }
}