namespace TileFramework.Core.Movement
{
    public interface IMovementController : ITickable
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