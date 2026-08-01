namespace TileFramework.Core.Movement
{
    public interface IMovementController : ITickable
    {
        MovementState State { get; }

        MovementResult Move(MovementRequest request);

        void Cancel();
    }
}