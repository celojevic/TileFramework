namespace TileFramework.Core.Commands
{
    public interface ICommandExecutor
    {
        void Execute(
            IAgentCommand command);
    }
}