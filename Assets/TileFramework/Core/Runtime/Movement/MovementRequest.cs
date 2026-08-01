using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public sealed class MovementRequest
    {
        public TileCoordinate Destination { get; set; }

        public MovementSettings Settings { get; set; }

        public MovementRequest()
        {
            Settings = new MovementSettings();
        }
    }
}