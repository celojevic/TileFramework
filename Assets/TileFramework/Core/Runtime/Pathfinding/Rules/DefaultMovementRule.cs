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
            if (!to.Walkable)
                return false;

            if (occupancy != null &&
                occupancy.IsOccupied(
                    to.Coordinate))
            {
                return false;
            }

            return true;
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
    }
}