namespace TileFramework.Core.Movement
{
    public sealed class MovementSettings
    {
        public float TilesPerSecond { get; set; } = 4f;

        public bool FaceMovementDirection { get; set; } = true;

        public bool StopAtDestination { get; set; } = true;
    }
}