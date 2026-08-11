using TileFramework.Core.Grid;

namespace TileFramework.Core.Pathfinding
{
    public sealed class ElevationMovementRule<TNode> :
        IMovementRule<TNode>
        where TNode : IGridNode
    {
        private readonly IMovementRule<TNode> _baseRule;
        private readonly IElevationMap _elevation;
        private readonly IElevationMovementRule _elevationRule;


        public ElevationMovementRule(
            IMovementRule<TNode> baseRule,
            IElevationMap elevation,
            IElevationMovementRule elevationRule)
        {
            _baseRule = baseRule;
            _elevation = elevation;
            _elevationRule = elevationRule;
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


            return _elevationRule.CanTraverse(
                _elevation,
                from.Coordinate,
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
    }
}