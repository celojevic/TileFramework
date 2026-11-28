using System;
using System.Collections.Generic;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Movement
{
    public sealed class TileMovementController :
        IMovementController,
        IMovementPathProvider
    {
        private readonly IMovementDriver _driver;

        private readonly List<IMovementListener> _listeners =
            new List<IMovementListener>();


        private Path _path;

        private int _pathIndex;


        public MovementState State { get; private set; }

        public Path ActivePath => _path;

        public int ActivePathIndex => _pathIndex;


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


        public MovementResult Move(
            MovementRequest request)
        {
            if (request.Path == null ||
                !request.Path.Success ||
                request.Path.Nodes.Count == 0)
            {
                State = MovementState.Failed;

                Notify(
                    MovementEvent.Failed,
                    _driver.CurrentTile);

                return new MovementResult
                {
                    Success = false,
                    State = State
                };
            }


            // A driver that is between two tiles finishes that step first,
            // so a new path has to begin at the tile it is heading to.
            bool midStep =
                !_driver.HasArrived;

            TileCoordinate origin =
                midStep
                    ? _driver.ToTile
                    : _driver.CurrentTile;


            // Validate before touching any state, so a rejected request
            // leaves a move that is already in progress untouched.
            if (origin != request.Path.Nodes[0])
            {
                throw new InvalidOperationException(
                    midStep
                        ? "Path does not begin at the tile the driver is moving to."
                        : "Path does not begin at the driver's current tile.");
            }


            _path = request.Path;
            _pathIndex = 0;

            State = MovementState.Moving;


            Notify(
                MovementEvent.Started,
                _driver.CurrentTile);


            // Mid-step, the step in flight carries the agent to the first
            // node; Tick continues along the new path once it arrives.
            // Restarting the step here would snap the agent backwards.
            if (!midStep)
            {
                // A new request from rest must not inherit progress left
                // over from a previous path's final step.
                _driver.Initialize(
                    _driver.CurrentTile);

                MoveNext();
            }


            return new MovementResult
            {
                Success = true,
                State = State,
                Path = _path
            };
        }


        public void Tick(
            float deltaTime)
        {
            _driver.Tick(deltaTime);

            if (State != MovementState.Moving)
                return;

            ConsumeArrivals();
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


        public MovementSnapshot GetSnapshot()
        {
            return new MovementSnapshot(
                _driver.CurrentTile,
                _driver.FromTile,
                _driver.ToTile,
                _driver.Progress,
                State);
        }
        
        private void ConsumeArrivals()
        {
            while (State == MovementState.Moving &&
                   _driver.HasArrived)
            {
                MoveNext();
            }
        }

        private void MoveNext()
        {
            _pathIndex++;

            if (_pathIndex >= _path.Nodes.Count)
            {
                Complete();
                return;
            }


            TileCoordinate next =
                _path.Nodes[_pathIndex];

            _driver.MoveTo(
                next);

            Notify(
                MovementEvent.TileChanged,
                next);
        }


        private void Complete()
        {
            State = MovementState.Completed;

            Notify(
                MovementEvent.Completed,
                _driver.CurrentTile);
        }


        private void Notify(
            MovementEvent movementEvent,
            TileCoordinate tile)
        {
            for (int i = 0; i < _listeners.Count; i++)
            {
                _listeners[i].OnMovementEvent(
                    movementEvent,
                    tile);
            }
        }
    }
}