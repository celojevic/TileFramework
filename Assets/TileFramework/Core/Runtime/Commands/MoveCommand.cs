using TileFramework.Core.Math;

namespace TileFramework.Core.Commands
{
    public sealed class MoveCommand :
        IAgentCommand
    {
        public TileCoordinate Destination
        {
            get;
        }


        public MoveCommand(
            TileCoordinate destination)
        {
            Destination = destination;
        }
    }
}