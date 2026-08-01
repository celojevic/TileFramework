using System;
using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class Path
    {
        private readonly IReadOnlyList<TileCoordinate> _nodes;

        public IReadOnlyList<TileCoordinate> Nodes => _nodes;

        public bool Success { get; }

        public float Cost { get; }

        public int Length => _nodes.Count;

        public TileCoordinate Start
        {
            get
            {
                if (_nodes.Count == 0)
                    throw new InvalidOperationException(
                        "Path contains no nodes.");

                return _nodes[0];
            }
        }

        public TileCoordinate End
        {
            get
            {
                if (_nodes.Count == 0)
                    throw new InvalidOperationException(
                        "Path contains no nodes.");

                return _nodes[^1];
            }
        }


        public Path(
            IReadOnlyList<TileCoordinate> nodes,
            bool success,
            float cost)
        {
            _nodes = nodes ?? 
                     throw new ArgumentNullException(nameof(nodes));

            Success = success;
            Cost = cost;
        }
    }
}