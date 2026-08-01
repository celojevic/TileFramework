using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Movement
{
    public sealed class TileMovementController :
        IMovementController
    {
        private readonly IMovementDriver _driver;

        private Path _currentPath;

        private int _currentIndex;


        public MovementState State { get; private set; }
            = MovementState.Idle;


        public TileMovementController(
            IMovementDriver driver)
        {
            _driver = driver;
        }


        public MovementResult Move(
            MovementRequest request)
        {
            State = MovementState.PathRequested;

            return new MovementResult
            {
                Success = false,
                State = State
            };
        }


        public void Tick(float deltaTime)
        {
            _driver.Tick(deltaTime);
        }


        public void Cancel()
        {
            _currentPath = null;

            _currentIndex = 0;

            _driver.Stop();

            State = MovementState.Cancelled;
        }
    }
}