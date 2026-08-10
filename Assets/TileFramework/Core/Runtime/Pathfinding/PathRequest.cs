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

        public HeuristicType Heuristic { get; set; }

        public IMovementRule<TNode> MovementRule { get; set; }

        public IOccupancyMap Occupancy { get; set; }

        public GridFootprint Footprint { get; set; } =
            GridFootprint.OneByOne;

        public IFootprintValidator<TNode> FootprintValidator { get; set; }
    }
}