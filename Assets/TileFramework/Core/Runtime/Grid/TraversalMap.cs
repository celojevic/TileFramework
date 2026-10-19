using System;
using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public sealed class TraversalMap :
        ITraversalMap
    {
        
        // Each edge stores how many times it has been blocked, so
        // overlapping blockers (e.g. two walls on one edge) only
        // reopen the edge once all of them are removed.
        private readonly Dictionary<Edge, int> _blockedEdges =
            new Dictionary<Edge, int>();


        public bool CanTraverse(
            TileCoordinate from,
            TileCoordinate to)
        {
            if (from == to)
                return true;

            return !_blockedEdges.ContainsKey(
                new Edge(from, to));
        }


        public void Block(
            TileCoordinate from,
            TileCoordinate to)
        {
            ValidateAdjacent(
                from,
                to);

            Edge edge =
                new Edge(from, to);

            _blockedEdges.TryGetValue(
                edge,
                out int count);

            _blockedEdges[edge] =
                count + 1;
        }


        public void Unblock(
            TileCoordinate from,
            TileCoordinate to)
        {
            ValidateAdjacent(
                from,
                to);

            Edge edge =
                new Edge(from, to);

            if (!_blockedEdges.TryGetValue(
                    edge,
                    out int count))
            {
                return;
            }

            if (count <= 1)
                _blockedEdges.Remove(edge);
            else
                _blockedEdges[edge] = count - 1;
        }


        private static void ValidateAdjacent(
            TileCoordinate from,
            TileCoordinate to)
        {
            int dx =
                System.Math.Abs(
                    to.X - from.X);

            int dy =
                System.Math.Abs(
                    to.Y - from.Y);

            if (dx > 1 || dy > 1 ||
                (dx == 0 && dy == 0))
            {
                throw new ArgumentException(
                    "Traversal edges must connect adjacent tiles.");
            }
        }
        
        private readonly struct Edge :
            IEquatable<Edge>
        {
            private readonly int _x1;
            private readonly int _y1;
            private readonly int _x2;
            private readonly int _y2;


            public Edge(
                TileCoordinate from,
                TileCoordinate to)
            {
                if (from.X < to.X ||
                    (from.X == to.X &&
                     from.Y <= to.Y))
                {
                    _x1 = from.X;
                    _y1 = from.Y;
                    _x2 = to.X;
                    _y2 = to.Y;
                }
                else
                {
                    _x1 = to.X;
                    _y1 = to.Y;
                    _x2 = from.X;
                    _y2 = from.Y;
                }
            }


            public bool Equals(
                Edge other)
            {
                return _x1 == other._x1 &&
                       _y1 == other._y1 &&
                       _x2 == other._x2 &&
                       _y2 == other._y2;
            }


            public override bool Equals(
                object obj)
            {
                return obj is Edge other &&
                       Equals(other);
            }


            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;

                    hash = hash * 31 + _x1;
                    hash = hash * 31 + _y1;
                    hash = hash * 31 + _x2;
                    hash = hash * 31 + _y2;

                    return hash;
                }
            }
        }
        
        
        
    }
}