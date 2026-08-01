using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    
    public interface IGrid<TNode>
        where TNode : IGridNode
    {
        GridBounds Bounds { get; }

        TNode GetNode(TileCoordinate coordinate);

        bool TryGetNode(TileCoordinate coordinate, out TNode node);

        IReadOnlyList<TNode> GetNeighbors(TileCoordinate coordinate);
        
        bool Contains(TileCoordinate coordinate);
    }

}