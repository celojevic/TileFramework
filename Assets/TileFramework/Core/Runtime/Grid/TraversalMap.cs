using System;
using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public sealed class TraversalMap :
        ITraversalMap
    {
        public int Count =>
            _blockedEdges.Count;
        
        private readonly HashSet<Edge> _blockedEdges =
            new HashSet<Edge>();


        public bool CanTraverse(
            TileCoordinate from,
            TileCoordinate to)
        {
            if (from == to)
                return true;

            return !_blockedEdges.Contains(
                new Edge(from, to));
        }


        public void Block(
            TileCoordinate from,
            TileCoordinate to)
        {
            ValidateAdjacent(
                from,
                to);

            _blockedEdges.Add(
                new Edge(from, to));
        }


        public void Unblock(
            TileCoordinate from,
            TileCoordinate to)
        {
            ValidateAdjacent(
                from,
                to);

            _blockedEdges.Remove(
                new Edge(from, to));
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
            private readonly TileCoordinate _a;
            private readonly TileCoordinate _b;

            public Edge(
                TileCoordinate from,
                TileCoordinate to)
            {
                if (Compare(from, to) <= 0)
                {
                    _a = from;
                    _b = to;
                }
                else
                {
                    _a = to;
                    _b = from;
                }
            }

            public bool Equals(
                Edge other)
            {
                return _a == other._a &&
                       _b == other._b;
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
                    return (_a.GetHashCode() * 397) ^
                           _b.GetHashCode();
                }
            }

            private static int Compare(
                TileCoordinate a,
                TileCoordinate b)
            {
                int x =
                    a.X.CompareTo(b.X);

                if (x != 0)
                    return x;

                return a.Y.CompareTo(b.Y);
            }
        }
        
        
        
    }
}