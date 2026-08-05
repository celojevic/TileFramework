using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public class PathRequest<TNode>
        where TNode : IGridNode
    {
        public IGrid<TNode> Grid { get; set; }

        public TileCoordinate Start { get; set; }

        public TileCoordinate Goal { get; set; }

        public IMovementRule<TNode> MovementRule { get; set; }

        public PathOptions Options { get; set; }

        public HeuristicType Heuristic { get; set; }
        
        public IOccupancyMap Occupancy { get; set; }
            = new OccupancyMap();

        public PathRequest()
        {
            MovementRule = new DefaultMovementRule<TNode>();
            Options = new PathOptions();
            Heuristic = HeuristicType.Manhattan;
        }
    }

}