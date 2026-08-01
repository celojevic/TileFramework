using TileFramework.Core.Grid;

namespace TileFramework.Core.Pathfinding
{
    public sealed class PathService<TNode> : IPathService<TNode>
        where TNode : IGridNode
    {
        private readonly IPathfinder<TNode> _pathfinder;

        public PathService(IPathfinder<TNode> pathfinder)
        {
            _pathfinder = pathfinder;
        }

        public Path FindPath(PathRequest<TNode> request)
        {
            return _pathfinder.FindPath(request);
        }
    }
}