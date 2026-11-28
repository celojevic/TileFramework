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

        IReadOnlyList<TNode> GetNeighbors(IGridNode node);
        IReadOnlyList<GridNode> GetNeighbors(TileCoordinate coordinate);

        /// <summary>
        /// Writes the neighbors of <paramref name="node"/> into a list
        /// owned by the caller, replacing its contents. Use this in hot
        /// loops: it does not allocate.
        /// </summary>
        void GetNeighbors(IGridNode node, List<TNode> results);

        
        bool Contains(TileCoordinate coordinate);
    }

}