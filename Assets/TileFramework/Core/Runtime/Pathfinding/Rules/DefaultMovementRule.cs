using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class DefaultMovementRule<TNode> :
        IMovementRule<TNode>
        where TNode : IGridNode
    {
        private const float DiagonalMultiplier =
            1.41421356f;


        public bool CanTraverse(
            TNode from,
            TNode to,
            IOccupancyMap occupancy)
        {
            return to.Walkable;
        }


        public float GetCost(
            TNode from,
            TNode to)
        {
            int dx =
                System.Math.Abs(
                    to.Coordinate.X -
                    from.Coordinate.X);

            int dy =
                System.Math.Abs(
                    to.Coordinate.Y -
                    from.Coordinate.Y);


            if (dx == 1 &&
                dy == 1)
            {
                return to.Cost *
                       DiagonalMultiplier;
            }


            return to.Cost;
        }


        public bool CanMoveDiagonal(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TNode from,
            TNode to)
        {
            int dx =
                to.Coordinate.X -
                from.Coordinate.X;

            int dy =
                to.Coordinate.Y -
                from.Coordinate.Y;


            if (dx == 0 || dy == 0)
                return true;


            TileCoordinate horizontal =
                new TileCoordinate(
                    from.Coordinate.X + dx,
                    from.Coordinate.Y);

            TileCoordinate vertical =
                new TileCoordinate(
                    from.Coordinate.X,
                    from.Coordinate.Y + dy);


            if (!grid.TryGetNode(
                    horizontal,
                    out TNode horizontalNode))
            {
                return false;
            }


            if (!grid.TryGetNode(
                    vertical,
                    out TNode verticalNode))
            {
                return false;
            }


            return CanTraverse(
                       from,
                       horizontalNode,
                       occupancy)
                   &&
                   CanTraverse(
                       from,
                       verticalNode,
                       occupancy);
        }
    }
}