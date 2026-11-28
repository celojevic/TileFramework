using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class PathRequest<TNode>
        where TNode : IGridNode
    {
        public IGrid<TNode> Grid { get; set; }

        public TileCoordinate Start { get; set; }

        public TileCoordinate Goal { get; set; }

        public HeuristicType Heuristic { get; set; } = HeuristicType.Manhattan;

        /// <summary>
        /// Multiplier applied to the heuristic. Set it to the cheapest
        /// cost of entering a tile; the heuristics assume a cost of 1
        /// and overestimate (giving non-shortest paths) when tiles are
        /// cheaper than that.
        /// </summary>
        public float HeuristicScale { get; set; } = 1f;

        // The default rule and validator hold no state, so every request
        // shares one instance instead of allocating its own.
        private static readonly IMovementRule<TNode> DefaultRule =
            new DefaultMovementRule<TNode>();

        private static readonly IFootprintValidator<TNode> DefaultValidator =
            new GridFootprintValidator<TNode>();

        public IMovementRule<TNode> MovementRule { get; set; } = DefaultRule;

        /// <summary>
        /// Occupied tiles to avoid. Null means nothing is occupied.
        /// </summary>
        public IOccupancyMap Occupancy { get; set; }

        public GridFootprint Footprint { get; set; } = GridFootprint.OneByOne;

        public IFootprintValidator<TNode> FootprintValidator { get; set; } = DefaultValidator;
        
        /// <summary>
        /// Blocked tile edges. Null means no edge is blocked.
        /// </summary>
        public ITraversalMap TraversalMap { get; set; }
        
        public IPathLinkMap PathLinks { get; set; }

        /// <summary>
        /// Search limits. Null means an unlimited search with no partial
        /// path.
        /// </summary>
        public PathOptions Options { get; set; }
    }
}