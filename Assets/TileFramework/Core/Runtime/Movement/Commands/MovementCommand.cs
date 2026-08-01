using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public sealed class MoveToCommand
    {
        public TileCoordinate Destination
        {
            get;
        }


        public MoveToCommand(
            TileCoordinate destination)
        {
            Destination = destination;
        }
    }
}