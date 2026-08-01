using System;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    /// <summary>
    /// Common heuristics for graph search algorithms.
    /// </summary>
    public static class Heuristic
    {
        /// <summary>
        /// Manhattan distance (4-direction movement).
        /// </summary>
        public static float Manhattan(TileCoordinate a, TileCoordinate b)
        {
            return System.Math.Abs(a.X - b.X) +
                   System.Math.Abs(a.Y - b.Y);
        }

        /// <summary>
        /// Euclidean distance.
        /// </summary>
        public static float Euclidean(TileCoordinate a, TileCoordinate b)
        {
            int dx = a.X - b.X;
            int dy = a.Y - b.Y;

            return MathF.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// Chebyshev distance (8-direction movement with equal costs).
        /// </summary>
        public static float Chebyshev(TileCoordinate a, TileCoordinate b)
        {
            int dx = System.Math.Abs(a.X - b.X);
            int dy = System.Math.Abs(a.Y - b.Y);

            return System.Math.Max(dx, dy);
        }

        /// <summary>
        /// Diagonal distance (alias for Chebyshev).
        /// </summary>
        public static float Diagonal(TileCoordinate a, TileCoordinate b)
        {
            return Chebyshev(a, b);
        }

        /// <summary>
        /// Octile distance (8-direction movement where diagonals cost sqrt(2)).
        /// </summary>
        public static float Octile(TileCoordinate a, TileCoordinate b)
        {
            int dx = System.Math.Abs(a.X - b.X);
            int dy = System.Math.Abs(a.Y - b.Y);

            int min = System.Math.Min(dx, dy);
            int max = System.Math.Max(dx, dy);

            const float diagonalCost = 1.41421356237f;

            return diagonalCost * min + (max - min);
        }
    }

    /// <summary>
    /// Delegate used for custom heuristic functions.
    /// </summary>
    public delegate float HeuristicDelegate(
        TileCoordinate current,
        TileCoordinate goal);
}