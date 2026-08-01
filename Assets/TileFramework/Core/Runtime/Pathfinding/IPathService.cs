using TileFramework.Core.Grid;

namespace TileFramework.Core.Pathfinding
{
    public interface IPathService<TNode>
        where TNode : IGridNode
    {
        Path FindPath(PathRequest<TNode> request);
    }
}