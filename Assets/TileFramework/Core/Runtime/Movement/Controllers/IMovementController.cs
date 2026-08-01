namespace TileFramework.Core.Movement
{
    public interface IMovementController :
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