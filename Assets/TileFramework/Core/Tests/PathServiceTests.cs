using System.Collections.Generic;
using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding.Tests
{
    public class PathServiceTests
    {
        private sealed class FakePathfinder :
            IPathfinder<GridNode>
        {
            public PathRequest<GridNode> ReceivedRequest;

            public Path PathToReturn;


            public Path FindPath(
                PathRequest<GridNode> request)
            {
                ReceivedRequest = request;

                return PathToReturn;
            }
        }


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


            FakePathfinder pathfinder =
                new FakePathfinder
                {
                    PathToReturn =
                        new Path(
                            new List<TileCoordinate>
                            {
                                new TileCoordinate(0, 0),
                                new TileCoordinate(1, 0),
                                new TileCoordinate(2, 0),
                                new TileCoordinate(3, 0),
                                new TileCoordinate(4, 0)
                            },
                            true,
                            4f)
                };


            IPathService<GridNode> service =
                new PathService<GridNode>(
                    pathfinder);


            Path path =
                service.FindPath(
                    request);


            Assert.AreSame(
                pathfinder.PathToReturn,
                path);


            Assert.AreSame(
                request,
                pathfinder.ReceivedRequest);
        }
    }
}