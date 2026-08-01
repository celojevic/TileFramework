namespace TileFramework.Core.Movement
{
    public interface IMovementProgress
    {
        float Progress { get; }

        bool IsMoving { get; }
    }
}