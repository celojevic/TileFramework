using NUnit.Framework;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding.Tests
{
    public class PathServiceTests
    {
        [Test]
        public void UsesUnderlyingPathfinder()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5));

            PathRequest<GridNode> request =
                new PathRequest<GridNode>
                {
                    Grid = grid,
                    Start = new TileCoordinate(0, 0),
                    Goal = new TileCoordinate(4, 0)
                };

            IPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();

            IPathService<GridNode> service =
                new PathService<GridNode>(pathfinder);

            Path path =
                service.FindPath(request);

            Assert.IsTrue(path.Success);
            Assert.AreEqual(5, path.Length);
        }
    }
}