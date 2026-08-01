using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Movement
{
    public sealed class MovementRequest
    {
        public Path Path { get; set; }

        public MovementSettings Settings { get; set; }

        public MovementRequest()
        {
            Settings = new MovementSettings();
        }
    }
}