using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;

namespace TileFramework.Core.Pathfinding
{
    public sealed class AStarPathService<TNode> :
        IPathService
        where TNode : IGridNode
    {
        private readonly IGrid<TNode> _grid;
        private readonly IPathfinder<TNode> _pathfinder;
        private readonly HeuristicType _heuristic;
        private readonly IMovementRule<TNode> _movementRule;
        private readonly IOccupancyMap _occupancy;
        private readonly IFootprintValidator<TNode> _footprintValidator;


        public AStarPathService(
            IGrid<TNode> grid,
            IPathfinder<TNode> pathfinder,
            HeuristicType heuristic,
            IMovementRule<TNode> movementRule,
            IOccupancyMap occupancy)
            : this(
                grid,
                pathfinder,
                heuristic,
                movementRule,
                occupancy,
                new GridFootprintValidator<TNode>())
        {
        }


        public AStarPathService(
            IGrid<TNode> grid,
            IPathfinder<TNode> pathfinder,
            HeuristicType heuristic,
            IMovementRule<TNode> movementRule,
            IOccupancyMap occupancy,
            IFootprintValidator<TNode> footprintValidator)
        {
            _grid = grid;
            _pathfinder = pathfinder;
            _heuristic = heuristic;
            _movementRule = movementRule;
            _occupancy = occupancy;
            _footprintValidator = footprintValidator;
        }


        public Path FindPath(
            TileCoordinate start,
            TileCoordinate destination)
        {
            return FindPath(
                start,
                destination,
                GridFootprint.OneByOne);
        }


        public Path FindPath(
            TileCoordinate start,
            TileCoordinate destination,
            GridFootprint footprint)
        {
            PathRequest<TNode> request =
                new PathRequest<TNode>
                {
                    Grid = _grid,
                    Start = start,
                    Goal = destination,
                    Heuristic = _heuristic,
                    MovementRule = _movementRule,
                    Occupancy = _occupancy,
                    Footprint = footprint,
                    FootprintValidator = _footprintValidator
                };


            return _pathfinder.FindPath(
                request);
        }
    }
}