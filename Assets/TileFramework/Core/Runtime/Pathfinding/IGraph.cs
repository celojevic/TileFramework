using System.Collections.Generic;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public interface IGraph<TNode>
        where TNode : IGridNode
    {
        bool TryGetNode(TileCoordinate coordinate, out TNode node);

        IReadOnlyList<TNode> GetNeighbors(TNode node);
    }

}