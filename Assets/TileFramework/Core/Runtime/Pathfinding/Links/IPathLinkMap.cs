using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public interface IPathLinkMap
    {
        IReadOnlyList<IPathLink> GetLinks(
            TileCoordinate coordinate);

        void Add(
            IPathLink link);

        void Remove(
            IPathLink link);
    }
}