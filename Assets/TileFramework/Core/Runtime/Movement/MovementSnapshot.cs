using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public struct MovementSnapshot
    {
        public TileCoordinate CurrentTile { get; }

        public TileCoordinate FromTile { get; }

        public TileCoordinate ToTile { get; }

        public float Progress { get; }


        public MovementState State { get; }


        public MovementSnapshot(
            TileCoordinate currentTile,
            TileCoordinate fromTile,
            TileCoordinate toTile,
            float progress,
            MovementState state)
        {
            CurrentTile = currentTile;
            FromTile = fromTile;
            ToTile = toTile;
            Progress = progress;
            State = state;
        }
    }
}