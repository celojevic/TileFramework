namespace TileFramework.Core.Movement
{
    public interface IMovementSimulation :
        ITickable,
        IMovementSnapshotProvider,
        IMovementListenerProvider
    {
        MovementState State { get; }

        MovementResult Move(
            MovementRequest request);

        void Cancel();
    }
}