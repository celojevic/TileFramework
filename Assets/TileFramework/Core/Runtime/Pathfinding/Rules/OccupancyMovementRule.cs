using TileFramework.Core.Grid;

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
            if (!_baseRule.CanTraverse(
                    from,
                    to,
                    occupancy))
            {
                return false;
            }


            return !_occupancy.IsOccupied(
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
            return _baseRule.CanMoveDiagonal(
                grid,
                occupancy,
                from,
                to);
        }
    }
}