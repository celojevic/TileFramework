using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public interface IPathLinkMap
    {
        IReadOnlyList<IPathLink> GetLinks(
            TileCoordinate coordinate);

        /// <summary>
        /// Every link in the map, each listed once.
        /// </summary>
        IReadOnlyList<IPathLink> AllLinks { get; }

        void Add(
            IPathLink link);

        void Remove(
            IPathLink link);
    }
}