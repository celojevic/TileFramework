using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Movement
{
    public sealed class MovementResult
    {
        public bool Success { get; set; }

        public MovementState State { get; set; }

        public Path Path { get; set; }
    }
}