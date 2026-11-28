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

        public IMovementRule<TNode> MovementRule { get; set; } = new DefaultMovementRule<TNode>();

        public IOccupancyMap Occupancy { get; set; } = new OccupancyMap();

        public GridFootprint Footprint { get; set; } = GridFootprint.OneByOne;

        public IFootprintValidator<TNode> FootprintValidator { get; set; } = new GridFootprintValidator<TNode>();
        
        public ITraversalMap TraversalMap { get; set; } = new TraversalMap();
        
        public IPathLinkMap PathLinks { get; set; }
    }
}