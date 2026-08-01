using TileFramework.Core.Grid;

namespace TileFramework.Core.Pathfinding
{
    public interface IPathfinder<TNode>
        where TNode : IGridNode
    {
        Path FindPath(
            PathRequest<TNode> request);
    }
}