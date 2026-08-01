namespace TileFramework.Core.Movement
{
    public interface IMovementController :
        ITickable,
        IMovementSnapshotProvider
    {
        MovementState State { get; }

        void AddListener(
            IMovementListener listener);

        void RemoveListener(
            IMovementListener listener);

        MovementResult Move(
            MovementRequest request);

        void Cancel();
    }
}