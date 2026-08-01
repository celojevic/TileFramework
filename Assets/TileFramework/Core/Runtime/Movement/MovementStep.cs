using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public sealed class MovementStep
    {
        public TileCoordinate From { get; }

        public TileCoordinate To { get; }

        public MovementStep(
            TileCoordinate from,
            TileCoordinate to)
        {
            From = from;
            To = to;
        }
    }
}