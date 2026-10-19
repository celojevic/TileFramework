using System;
using System.Collections.Generic;

namespace TileFramework.Core.Math
{
    /// <summary>
    /// Represents an axis-aligned region of grid coordinates.
    /// Minimum is inclusive, Maximum is exclusive.
    /// </summary>
    public readonly struct GridBounds :
        IEquatable<GridBounds>
    {
        /// <summary>
        /// Inclusive minimum coordinate.
        /// </summary>
        public TileCoordinate Min { get; }

        /// <summary>
        /// Exclusive maximum coordinate.
        /// </summary>
        public TileCoordinate Max { get; }

        /// <summary>
        /// Width of the bounds.
        /// </summary>
        public int Width => Max.X - Min.X;

        /// <summary>
        /// Height of the bounds.
        /// </summary>
        public int Height => Max.Y - Min.Y;

        /// <summary>
        /// Number of layers.
        /// </summary>
        public int Depth => Max.Z - Min.Z;

        /// <summary>
        /// Total number of tiles contained in the bounds.
        /// </summary>
        public int Size => Width * Height * System.Math.Max(Depth, 1);

        private int LayerEnd => Depth > 0 ? Max.Z : Min.Z + 1;

        public GridBounds(TileCoordinate min, TileCoordinate max)
        {
            if (max.X < min.X)
                throw new ArgumentException("Max.X must be >= Min.X");

            if (max.Y < min.Y)
                throw new ArgumentException("Max.Y must be >= Min.Y");

            if (max.Z < min.Z)
                throw new ArgumentException("Max.Layer must be >= Min.Layer");

            Min = min;
            Max = max;
        }

        public GridBounds(int width, int height)
            : this(
                TileCoordinate.Zero,
                new TileCoordinate(width, height, 1))
        {
            if (width <= 0)
            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(width));
            }

            if (height <= 0)
            {
                throw new System.ArgumentOutOfRangeException(
                    nameof(height));
            }
        }

        public GridBounds(int width, int height, int depth)
            : this(
                TileCoordinate.Zero,
                new TileCoordinate(width, height, depth))
        {
        }

        /// <summary>
        /// Returns true if the coordinate is inside the bounds.
        /// </summary>
        public bool Contains(TileCoordinate coordinate)
        {
            return
                coordinate.X >= Min.X && coordinate.X < Max.X &&
                coordinate.Y >= Min.Y && coordinate.Y < Max.Y;
        }

        /// <summary>
        /// Clamps a coordinate into the bounds.
        /// </summary>
        public TileCoordinate Clamp(TileCoordinate coordinate)
        {
            int x = System.Math.Clamp(coordinate.X, Min.X, Max.X - 1);
            int y = System.Math.Clamp(coordinate.Y, Min.Y, Max.Y - 1);
            int z = System.Math.Clamp(coordinate.Z, Min.Z, Max.Z - 1);

            return new TileCoordinate(x, y, z);
        }

        /// <summary>
        /// Returns a new bounds expanded equally in all directions.
        /// </summary>
        public GridBounds Expand(int amount)
        {
            return new GridBounds(
                new TileCoordinate(
                    Min.X - amount,
                    Min.Y - amount,
                    Min.Z),

                new TileCoordinate(
                    Max.X + amount,
                    Max.Y + amount,
                    Max.Z)
            );
        }

        /// <summary>
        /// Returns a new bounds shrunk equally in all directions.
        /// </summary>
        public GridBounds Shrink(int amount)
        {
            return Expand(-amount);
        }

        /// <summary>
        /// Returns true if the bounds overlap.
        /// </summary>
        public bool Intersects(GridBounds other)
        {
            // Zero-depth bounds are treated as a single layer,
            // consistent with Size and Enumerate.
            return
                Min.X < other.Max.X &&
                Max.X > other.Min.X &&
                Min.Y < other.Max.Y &&
                Max.Y > other.Min.Y &&
                Min.Z < other.LayerEnd &&
                LayerEnd > other.Min.Z;
        }

        /// <summary>
        /// Returns the overlapping region. Disjoint bounds produce an
        /// empty region (zero width or height) located at the would-be
        /// overlap minimum.
        /// </summary>
        public GridBounds Intersection(GridBounds other)
        {
            var min = new TileCoordinate(
                System.Math.Max(Min.X, other.Min.X),
                System.Math.Max(Min.Y, other.Min.Y),
                System.Math.Max(Min.Z, other.Min.Z)
            );

            var max = new TileCoordinate(
                System.Math.Min(Max.X, other.Max.X),
                System.Math.Min(Max.Y, other.Max.Y),
                System.Math.Min(Max.Z, other.Max.Z)
            );

            max = new TileCoordinate(
                System.Math.Max(min.X, max.X),
                System.Math.Max(min.Y, max.Y),
                System.Math.Max(min.Z, max.Z));

            return new GridBounds(min, max);
        }

        /// <summary>
        /// Returns the smallest bounds containing both bounds.
        /// </summary>
        public GridBounds Union(GridBounds other)
        {
            var min = new TileCoordinate(
                System.Math.Min(Min.X, other.Min.X),
                System.Math.Min(Min.Y, other.Min.Y),
                System.Math.Min(Min.Z, other.Min.Z)
            );

            var max = new TileCoordinate(
                System.Math.Max(Max.X, other.Max.X),
                System.Math.Max(Max.Y, other.Max.Y),
                System.Math.Max(Max.Z, other.Max.Z)
            );

            return new GridBounds(min, max);
        }

        /// <summary>
        /// Lists every coordinate in the bounds.
        /// </summary>
        public IEnumerable<TileCoordinate> Enumerate()
        {
            for (int z = Min.Z; z < LayerEnd; z++)
            {
                for (int y = Min.Y; y < Max.Y; y++)
                {
                    for (int x = Min.X; x < Max.X; x++)
                    {
                        yield return new TileCoordinate(x, y, z);
                    }
                }
            }
        }

        public bool Equals(GridBounds other)
        {
            return Min.Equals(other.Min) &&
                   Max.Equals(other.Max);
        }

        public override bool Equals(object obj)
        {
            return obj is GridBounds other &&
                   Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Min, Max);
        }

        public static bool operator ==(GridBounds left, GridBounds right)
            => left.Equals(right);

        public static bool operator !=(GridBounds left, GridBounds right)
            => !left.Equals(right);

        public override string ToString()
        {
            return $"Min:{Min} Max:{Max} ({Width}x{Height}x{System.Math.Max(Depth,1)})";
        }
    }
}