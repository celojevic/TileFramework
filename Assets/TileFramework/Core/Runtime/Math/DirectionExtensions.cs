using System;

namespace TileFramework.Core.Math
{

    public static class DirectionExtensions
    {
        public static TileCoordinate ToOffset(this Direction direction)
        {
            switch (direction)
            {
                case Direction.North:
                    return new TileCoordinate(0, 1);
                case Direction.South:
                    return new TileCoordinate(0, -1);
                case Direction.East:
                    return new TileCoordinate(1, 0);
                case Direction.West:
                    return new TileCoordinate(-1, 0);
                case Direction.NorthEast:
                    return new TileCoordinate(1, 1);
                case Direction.NorthWest:
                    return new TileCoordinate(-1, 1);
                case Direction.SouthEast:
                    return new TileCoordinate(1, -1);
                case Direction.SouthWest:
                    return new TileCoordinate(-1, -1);
                default:
                    throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
            }
        }

        public static bool IsCardinal(this Direction direction)
        {
            return direction is Direction.North or Direction.South or Direction.East or Direction.West;
        }
        
        
        public static bool IsDiagonal(this Direction direction)
        {
            return direction is Direction.NorthEast or Direction.NorthWest or Direction.SouthEast or Direction.SouthWest;
        }

        public static Direction Opposite(this Direction direction)
        {
            switch (direction)
            {
                case Direction.North:
                    return Direction.South;
                case Direction.South:
                    return Direction.North;
                case Direction.East:
                    return Direction.West;
                case Direction.West:
                    return Direction.East;
                case Direction.NorthEast:
                    return Direction.SouthWest;
                case Direction.NorthWest:
                    return Direction.SouthEast;
                case Direction.SouthEast:
                    return Direction.NorthWest;
                case Direction.SouthWest:
                    return Direction.NorthEast;
                default:
                    throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
            }
        }
    }

}