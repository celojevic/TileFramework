using System.Collections.Generic;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Movement
{
    public sealed class TileMovementController :
        IMovementController
    {
        private readonly List<IMovementListener> _listeners = new();
        
        private readonly IMovementDriver _driver;

        private Path _path;

        private int _pathIndex;


        public MovementState State { get; private set; }


        public TileMovementController(
            IMovementDriver driver)
        {
            _driver = driver;
            State = MovementState.Idle;
        }

        public void AddListener(
            IMovementListener listener)
        {
            if (!_listeners.Contains(listener))
            {
                _listeners.Add(listener);
            }
        }


        public void RemoveListener(
            IMovementListener listener)
        {
            _listeners.Remove(listener);
        }


        private void Notify(
            MovementEvent movementEvent,
            TileCoordinate tile)
        {
            foreach (var listener in _listeners)
            {
                listener.OnMovementEvent(
                    movementEvent,
                    tile);
            }
        }
        
        public MovementResult Move(MovementRequest request)
        {
            if (request.Path == null ||
                !request.Path.Success)
            {
                State = MovementState.Failed;

                return new MovementResult
                {
                    Success = false,
                    State = State
                };
            }


            _path = request.Path;

            _pathIndex = 0;


            _driver.Begin(
                _path.Nodes[0]);


            State = MovementState.Moving;
            Notify(MovementEvent.Started, _path.Nodes[0]);

            MoveNext();


            while (_driver.HasArrived &&
                   State == MovementState.Moving)
            {
                MoveNext();
            }


            return new MovementResult
            {
                Success = true,
                State = State,
                Path = _path
            };
        }


        public void Tick(float deltaTime)
        {
            _driver.Tick(deltaTime);

            if (State != MovementState.Moving)
                return;


            while (_driver.HasArrived &&
                   State == MovementState.Moving)
            {
                MoveNext();
            }
        }



        private void MoveNext()
        {
            _pathIndex++;


            if (_pathIndex >= _path.Nodes.Count)
            {
                State = MovementState.Completed;

                Notify(
                    MovementEvent.Completed,
                    _driver.CurrentTile);

                return;
            }

            TileCoordinate nextTile =
                _path.Nodes[_pathIndex];


            _driver.MoveTo(nextTile);


            Notify(
                MovementEvent.TileChanged,
                nextTile);
        }



        public void Cancel()
        {
            _path = null;

            _pathIndex = 0;

            _driver.Stop();

            State = MovementState.Cancelled;
            Notify(
                MovementEvent.Cancelled,
                _driver.CurrentTile);
        }
    }
}