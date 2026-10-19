using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public sealed class TileInterpolationDriver :
        IMovementDriver
    {
        private readonly float _speed;


        public TileCoordinate CurrentTile { get; private set; }

        public TileCoordinate FromTile { get; private set; }

        public TileCoordinate ToTile { get; private set; }


        public float Progress { get; private set; }


        public bool IsMoving =>
            Progress < 1f;


        public bool HasArrived =>
            Progress >= 1f;



        public TileInterpolationDriver(
            float tilesPerSecond)
        {
            _speed = tilesPerSecond;

            Progress = 1f;
        }



        public void Initialize(
            TileCoordinate start)
        {
            CurrentTile = start;

            FromTile = start;

            ToTile = start;

            Progress = 1f;
        }



        public void MoveTo(
            TileCoordinate destination)
        {
            FromTile = CurrentTile;

            ToTile = destination;

            Progress = 0f;
        }



        public void Tick(float deltaTime)
        {
            if (!IsMoving)
                return;


            Progress +=
                deltaTime * _speed;


            if (Progress >= 1f)
            {
                Progress = 1f;

                CurrentTile = ToTile;
            }
        }



        public void Stop()
        {
            Progress = 1f;

            CurrentTile = ToTile;
        }
    }
}