using TileFramework.Core.Grid;

namespace TileFramework.Core.Pathfinding
{
    public sealed class PathfinderFactory
    {
        public IPathfinder<TNode> Create<TNode>()
            where TNode : IGridNode
        {
            return new AStarPathfinder<TNode>();
        }
    }
}