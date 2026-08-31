using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class PathLinkMap :
        IPathLinkMap
    {
        private readonly Dictionary<
            TileCoordinate,
            List<IPathLink>> _links =
                new Dictionary<
                    TileCoordinate,
                    List<IPathLink>>();


        public IReadOnlyList<IPathLink> GetLinks(
            TileCoordinate coordinate)
        {
            if (_links.TryGetValue(
                    coordinate,
                    out List<IPathLink> links))
            {
                return links;
            }

            return System.Array.Empty<IPathLink>();
        }


        public void Add(
            IPathLink link)
        {
            AddLink(
                link.From,
                link);

            if (link.IsBidirectional)
            {
                AddLink(
                    link.To,
                    link);
            }
        }


        public void Remove(
            IPathLink link)
        {
            RemoveLink(
                link.From,
                link);

            if (link.IsBidirectional)
            {
                RemoveLink(
                    link.To,
                    link);
            }
        }


        private void AddLink(
            TileCoordinate coordinate,
            IPathLink link)
        {
            if (!_links.TryGetValue(
                    coordinate,
                    out List<IPathLink> links))
            {
                links =
                    new List<IPathLink>();

                _links.Add(
                    coordinate,
                    links);
            }

            links.Add(link);
        }


        private void RemoveLink(
            TileCoordinate coordinate,
            IPathLink link)
        {
            if (!_links.TryGetValue(
                    coordinate,
                    out List<IPathLink> links))
            {
                return;
            }

            links.Remove(link);

            if (links.Count == 0)
            {
                _links.Remove(coordinate);
            }
        }
    }
}