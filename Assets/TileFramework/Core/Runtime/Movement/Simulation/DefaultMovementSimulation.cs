namespace TileFramework.Core.Movement
{
    /// <summary>
    /// Default implementation of a movement simulation.
    /// Wraps a movement controller and exposes the public simulation API.
    /// </summary>
    public sealed class DefaultMovementSimulation :
        IMovementSimulation
    {
        private readonly IMovementController _controller;

        public MovementState State
        {
            get
            {
                return _controller.State;
            }
        }

        public DefaultMovementSimulation(
            IMovementController controller)
        {
            _controller = controller;
        }

        public MovementResult Move(
            MovementRequest request)
        {
            return _controller.Move(request);
        }

        public void Tick(
            float deltaTime)
        {
            _controller.Tick(deltaTime);
        }

        public void Cancel()
        {
            _controller.Cancel();
        }

        public MovementSnapshot GetSnapshot()
        {
            return _controller.GetSnapshot();
        }

        public void AddListener(
            IMovementListener listener)
        {
            _controller.AddListener(listener);
        }

        public void RemoveListener(
            IMovementListener listener)
        {
            _controller.RemoveListener(listener);
        }
    }
}