using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class OccupancyMovementRule<TNode> :
        IMovementRule<TNode>
        where TNode : IGridNode
    {
        private readonly IMovementRule<TNode> _baseRule;
        private readonly IOccupancyMap _occupancy;


        public OccupancyMovementRule(
            IMovementRule<TNode> baseRule,
            IOccupancyMap occupancy)
        {
            _baseRule = baseRule;
            _occupancy = occupancy;
        }

        public bool CanTraverse(
            TNode from,
            TNode to,
            IOccupancyMap occupancy)
        {
            return _baseRule.CanTraverse(
                       from,
                       to,
                       occupancy)
                   &&
                   !_occupancy.IsOccupied(
                       to.Coordinate);
        }


        public float GetCost(
            TNode from,
            TNode to)
        {
            return _baseRule.GetCost(
                from,
                to);
        }


        public bool CanMoveDiagonal(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TNode from,
            TNode to)
        {
            if (!_baseRule.CanMoveDiagonal(
                    grid,
                    occupancy,
                    from,
                    to))
            {
                return false;
            }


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


            return !_occupancy.IsOccupied(horizontal)
                   && !_occupancy.IsOccupied(vertical);
        }
    }
}