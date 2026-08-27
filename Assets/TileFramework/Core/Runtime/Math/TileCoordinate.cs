using System;

namespace TileFramework.Core.Math
{

    public readonly struct TileCoordinate : IEquatable<TileCoordinate>, IComparable<TileCoordinate>
    {

        public readonly int X;
        public readonly int Y;
        public readonly int Z;

        public TileCoordinate(int x, int y)
        {
            X = x;
            Y = y;
            Z = 0;
        }
        
        public TileCoordinate(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        
        public static TileCoordinate Zero => new TileCoordinate(0, 0);
        public static TileCoordinate One => new TileCoordinate(1, 1);
        public static TileCoordinate Up => new TileCoordinate(0, 1);
        public static TileCoordinate Down => new TileCoordinate(0, -1);
        public static TileCoordinate Left => new TileCoordinate(-1, 0);
        public static TileCoordinate Right => new TileCoordinate(1, 0);
        
        public static TileCoordinate operator +(TileCoordinate left, TileCoordinate right)
        {
            return new TileCoordinate(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
        }
        
        public static TileCoordinate operator -(TileCoordinate left, TileCoordinate right)
        {
            return new TileCoordinate(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
        }
        
        public static TileCoordinate operator *(TileCoordinate left, TileCoordinate right)
        {
            return new TileCoordinate(left.X * right.X, left.Y * right.Y, left.Z * right.Z);
        }
        
        public static TileCoordinate operator *(TileCoordinate left, int right)
        {
            return new TileCoordinate(left.X * right, left.Y * right, left.Z * right);
        }
        
        public static bool operator ==(TileCoordinate left, TileCoordinate right)
        {
            return left.X == right.X 
                   && left.Y == right.Y 
                   && left.Z == right.Z;
        }

        public static bool operator !=(TileCoordinate left, TileCoordinate right)
        {
            return !(left == right);
        }

        public bool Equals(TileCoordinate other)
        {
            return X == other.X 
                && Y == other.Y 
                && Z == other.Z;
        }

        public override bool Equals(object obj)
        {
            return obj is TileCoordinate other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = X;

                hash = (hash * 397) ^ Y;
                hash = (hash * 397) ^ Z;

                return hash;
            }
        }
        
        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }

        public int CompareTo(TileCoordinate other)
        {
            var xComparison = X.CompareTo(other.X);
            if (xComparison != 0) return xComparison;
            
            var yComparison = Y.CompareTo(other.Y);
            if (yComparison != 0) return yComparison;
            
            return Z.CompareTo(other.Z);
        }
        
        public double Distance(TileCoordinate other)
        {
            return System.Math.Sqrt(SqrDistance(other));
        }
        
        public int SqrDistance(TileCoordinate other)
        {
            int dx = other.X - X;
            int dy = other.Y - Y;
            int dz = other.Z - Z;

            return dx * dx + dy * dy + dz * dz;
        }
        
        public int ManhattanDistance(TileCoordinate other)
        {
            return System.Math.Abs(other.X - X)
                   + System.Math.Abs(other.Y - Y)
                   + System.Math.Abs(other.Z - Z);
        }
        public TileCoordinate Offset(int x, int y)
        {
            return new(X + x, 
                Y + y, 
                Z);
        }
        public TileCoordinate Offset(TileCoordinate offset)
        {
            return this + offset;
        }
        
        public TileCoordinate WithLayer(int layer)
        {
            return new(X, Y, layer);
        }
        
        public TileCoordinate Move(Direction direction)
        {
            return this + direction.ToOffset();
        }

        public bool IsAdjacent(TileCoordinate other)
        {
            return ManhattanDistance(other) == 1;
        }

        public bool IsDiagonalTo(TileCoordinate other)
        {
            return System.Math.Abs(other.X - X) == 1 &&
                   System.Math.Abs(other.Y - Y) == 1 &&
                   Z == other.Z;
        }

        public TileCoordinate Clamp(GridBounds bounds)
        {
            return bounds.Clamp(this);
        }
        
    }

}