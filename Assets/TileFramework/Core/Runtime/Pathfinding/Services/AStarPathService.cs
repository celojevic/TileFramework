using System.Collections.Generic;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;

namespace TileFramework.Core.Pathfinding
{
    /// <summary>
    /// Provides A* pathfinding over a configured grid and set of traversal rules.
    /// </summary>
    /// <remarks>
    /// Requested destinations are interpreted as desired occupied tiles.
    /// For footprints larger than one tile, the service may resolve the
    /// requested destination to a nearby valid footprint anchor.
    /// </remarks>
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
        private readonly GridFootprintGoalResolver<TNode> _goalResolver;
        private readonly ITraversalMap _traversalMap;
        private readonly IPathLinkMap _pathLinks;

        /// <summary>
        /// Search limits applied to every request. Null means unlimited.
        /// </summary>
        public PathOptions Options { get; set; }
        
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
                new GridFootprintValidator<TNode>(),
                null)
        {
        }
        
        public AStarPathService(
            IGrid<TNode> grid,
            IPathfinder<TNode> pathfinder,
            HeuristicType heuristic,
            IMovementRule<TNode> movementRule,
            IOccupancyMap occupancy,
            ITraversalMap traversalMap)
            : this(
                grid,
                pathfinder,
                heuristic,
                movementRule,
                occupancy,
                new GridFootprintValidator<TNode>(),
                traversalMap)
        {
        }

        public AStarPathService(
            IGrid<TNode> grid,
            IPathfinder<TNode> pathfinder,
            HeuristicType heuristic,
            IMovementRule<TNode> movementRule,
            IOccupancyMap occupancy,
            IFootprintValidator<TNode> footprintValidator,
            ITraversalMap traversalMap)
        {
            _grid = grid;
            _pathfinder = pathfinder;
            _heuristic = heuristic;
            _movementRule = movementRule;
            _occupancy = occupancy;
            _footprintValidator = footprintValidator;
            _goalResolver = new GridFootprintGoalResolver<TNode>();
            _traversalMap = traversalMap;
        }
        
        public AStarPathService(
            IGrid<TNode> grid,
            IPathfinder<TNode> pathfinder,
            HeuristicType heuristic,
            IMovementRule<TNode> movementRule,
            IOccupancyMap occupancy,
            IFootprintValidator<TNode> footprintValidator,
            ITraversalMap traversalMap,
            IPathLinkMap pathLinks)
        {
            _grid = grid;
            _pathfinder = pathfinder;
            _heuristic = heuristic;
            _movementRule = movementRule;
            _occupancy = occupancy;
            _footprintValidator = footprintValidator;
            _goalResolver = new GridFootprintGoalResolver<TNode>();
            _traversalMap = traversalMap;
            _pathLinks = pathLinks;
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
        
        /// <summary>
        /// Finds a path using the specified entity footprint.
        /// </summary>
        /// <param name="start">
        /// Starting footprint anchor.
        /// </param>
        /// <param name="destination">
        /// Desired destination tile. The destination does not necessarily need
        /// to be the resulting footprint anchor when using a footprint larger
        /// than one tile.
        /// </param>
        /// <param name="footprint">
        /// Footprint occupied by the moving entity.
        /// </param>
        public Path FindPath(
            TileCoordinate start,
            TileCoordinate destination,
            GridFootprint footprint)
        {
            if (!_footprintValidator.CanOccupy(
                    _grid,
                    _occupancy,
                    start,
                    footprint,_traversalMap))
            {
                return FailedPath();
            }

            if (!_goalResolver.TryResolve(
                    _grid,
                    _occupancy,
                    _traversalMap,
                    destination,
                    footprint,
                    _footprintValidator,
                    out TileCoordinate goal))
            {
                return FailedPath();
            }

            PathRequest<TNode> request =
                new PathRequest<TNode>
                {
                    Grid = _grid,
                    Start = start,
                    Goal = goal,
                    Heuristic = _heuristic,
                    HeuristicScale =
                        _grid is ICostBounds bounds
                            ? bounds.MinimumCost
                            : 1f,
                    MovementRule = _movementRule,
                    Occupancy = _occupancy,
                    Footprint = footprint,
                    FootprintValidator = _footprintValidator,
                    TraversalMap = _traversalMap,
                    PathLinks = _pathLinks,
                    Options = Options
                };

            return _pathfinder.FindPath(
                request);
        }
        
        private static Path FailedPath()
        {
            return new Path(
                new List<TileCoordinate>(),
                false,
                0f);
        }
        
    }
}