namespace TileFramework.Core.Movement
{
    public enum MovementState
    {
        Idle,
        PathRequested,
        Moving,
        Completed,
        Cancelled,
        Failed
    }
}