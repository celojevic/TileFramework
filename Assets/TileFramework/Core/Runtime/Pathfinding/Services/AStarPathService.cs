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


        public AStarPathService(
            IGrid<TNode> grid,
            IPathfinder<TNode> pathfinder,
            HeuristicType heuristic,
            IMovementRule<TNode> movementRule)
        {
            _grid = grid;
            _pathfinder = pathfinder;
            _heuristic = heuristic;
            _movementRule = movementRule;
        }


        public Path FindPath(
            TileCoordinate start,
            TileCoordinate destination)
        {
            PathRequest<TNode> request =
                new PathRequest<TNode>
                {
                    Grid = _grid,
                    Start = start,
                    Goal = destination,
                    Heuristic = _heuristic,
                    MovementRule = _movementRule
                };


            return _pathfinder.FindPath(
                request);
        }
    }
}