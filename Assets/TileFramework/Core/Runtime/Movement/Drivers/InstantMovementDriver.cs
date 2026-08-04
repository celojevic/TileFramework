using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public sealed class InstantMovementDriver :
        IMovementDriver
    {
        public TileCoordinate CurrentTile { get; private set; }

        public TileCoordinate FromTile { get; private set; }

        public TileCoordinate ToTile { get; private set; }


        public float Progress { get; private set; }


        public bool IsMoving => false;


        public bool HasArrived => true;



        public void Initialize(TileCoordinate start)
        {
            CurrentTile = start;
            FromTile = start;
            ToTile = start;
            Progress = 1f;
        }



        public void MoveTo(TileCoordinate destination)
        {
            FromTile = CurrentTile;
            ToTile = destination;

            CurrentTile = destination;

            Progress = 1f;
        }



        public void Stop()
        {
            Progress = 1f;
        }



        public void Tick(float deltaTime)
        {

        }
    }
}