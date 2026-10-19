using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public sealed class TileInterpolationDriver :
        IMovementDriver
    {
        private readonly float _speed;

        // Progress past the end of the last step, applied to the next
        // step so time spent beyond a tile boundary is not lost.
        private float _carry;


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

            _carry = 0f;
        }



        public void MoveTo(
            TileCoordinate destination)
        {
            FromTile = CurrentTile;

            ToTile = destination;

            Progress = _carry;

            _carry = 0f;

            CompleteIfArrived();
        }



        public void Tick(float deltaTime)
        {
            if (!IsMoving)
            {
                _carry = 0f;
                return;
            }


            Progress +=
                deltaTime * _speed;


            CompleteIfArrived();
        }



        private void CompleteIfArrived()
        {
            if (Progress < 1f)
                return;

            _carry = Progress - 1f;

            Progress = 1f;

            CurrentTile = ToTile;
        }



        public void Stop()
        {
            Progress = 1f;

            _carry = 0f;

            CurrentTile = ToTile;
        }
    }
}