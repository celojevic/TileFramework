using TileFramework.Core.Commands;
using TileFramework.Core.Math;
using TileFramework.Unity;

namespace TileFramework.Unity.Commands
{
    public sealed class MovementCommandExecutor :
        ICommandExecutor
    {
        private readonly TileAgent _agent;


        public MovementCommandExecutor(
            TileAgent agent)
        {
            _agent = agent;
        }


        public void Execute(
            IAgentCommand command)
        {
            MoveCommand move =
                command as MoveCommand;


            if (move == null)
                return;


            _agent.MoveTo(
                move.Destination);
        }
    }
}