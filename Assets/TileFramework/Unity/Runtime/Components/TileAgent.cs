using System;
using TileFramework.Core.Grid;
using UnityEngine;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity
{

    /// <summary>
    /// Unity-facing facade for the movement framework.
    /// </summary>
    public sealed class TileAgent :
        MonoBehaviour,
        IMovementListener
    {
        [SerializeField]
        private int _footprintWidth = 1;

        [SerializeField]
        private int _footprintHeight = 1;

        /// <summary>
        /// Gets the footprint configured for this agent.
        /// </summary>
        public GridFootprint Footprint => new(_footprintWidth, _footprintHeight);

        public event Action MovementStarted;
        public event Action MovementCompleted;
        public event Action MovementCancelled;
        public event Action MovementFailed;
        public event Action<TileCoordinate> TileChanged;

        private IPathService _pathService;

        public IMovementSimulation MovementSimulation { get; private set; }

        public MovementState State
        {
            get
            {
                return MovementSimulation != null
                    ? MovementSimulation.State
                    : MovementState.Idle;
            }
        }

        public bool IsMoving
        {
            get { return State == MovementState.Moving; }
        }

        public MovementSnapshot Snapshot
        {
            get
            {
                EnsureInitialized();
                return MovementSimulation.GetSnapshot();
            }
        }

        public TileCoordinate CurrentTile
        {
            get { return Snapshot.CurrentTile; }
        }

        public TileCoordinate FromTile
        {
            get { return Snapshot.FromTile; }
        }

        public TileCoordinate ToTile
        {
            get { return Snapshot.ToTile; }
        }

        public float Progress
        {
            get { return Snapshot.Progress; }
        }

        public Path ActivePath
        {
            get
            {
                if (MovementSimulation is IMovementPathProvider provider)
                    return provider.ActivePath;

                return null;
            }
        }

        public int ActivePathIndex
        {
            get
            {
                if (MovementSimulation is IMovementPathProvider provider)
                    return provider.ActivePathIndex;

                return 0;
            }
        }

        public void Initialize(
            IMovementSimulation simulation,
            IPathService pathService)
        {
            MovementSimulation = simulation ?? throw new ArgumentNullException(nameof(simulation));
            _pathService = pathService ?? throw new ArgumentNullException(nameof(pathService));

            if (simulation is IMovementListenerProvider provider)
            {
                provider.AddListener(this);
            }
        }

        public MovementResult MoveTo(
            TileCoordinate destination)
        {
            return MoveTo(
                destination,
                Footprint);
        }


        public MovementResult MoveTo(
            TileCoordinate destination,
            GridFootprint footprint)
        {
            EnsureInitialized();

            if (_pathService == null)
            {
                throw new InvalidOperationException(
                    "TileAgent was initialized without a path service. " +
                    "Use Initialize(simulation, pathService) to enable MoveTo.");
            }

            MovementSnapshot snapshot =
                GetSnapshot();

            // Between two tiles the agent is committed to the tile it is
            // heading to, so the new path starts there. Planning from the
            // tile it is leaving would snap it backwards.
            TileCoordinate start =
                snapshot.Progress < 1f
                    ? snapshot.ToTile
                    : snapshot.CurrentTile;

            Path path =
                _pathService.FindPath(
                    start,
                    destination,
                    footprint);


            if (path == null ||
                !path.Success)
            {
                MovementFailed?.Invoke();

                return new MovementResult
                {
                    Success = false,
                    State = MovementState.Failed,
                    Path = path
                };
            }


            return Move(
                new MovementRequest
                {
                    Path = path
                });
        }

        public void Initialize(IMovementSimulation simulation)
        {
            if (simulation == null)
                throw new ArgumentNullException(nameof(simulation));

            if (MovementSimulation != null)
                throw new InvalidOperationException(
                    "TileAgent has already been initialized.");

            MovementSimulation = simulation;

            // Subscribe to the Core event stream.
            if (simulation is IMovementListenerProvider provider)
            {
                provider.AddListener(this);
            }
        }

        public void Tick(float deltaTime)
        {
            EnsureInitialized();

            MovementSimulation.Tick(deltaTime);
        }

        public MovementResult Move(MovementRequest request)
        {
            EnsureInitialized();

            return MovementSimulation.Move(request);
        }

        public void Cancel()
        {
            EnsureInitialized();

            MovementSimulation.Cancel();
        }

        public MovementSnapshot GetSnapshot()
        {
            EnsureInitialized();

            return MovementSimulation.GetSnapshot();
        }

        public void OnMovementEvent(
            MovementEvent movementEvent,
            TileCoordinate tile)
        {
            switch (movementEvent)
            {
                case MovementEvent.Started:
                    MovementStarted?.Invoke();
                    break;

                case MovementEvent.TileChanged:
                    TileChanged?.Invoke(tile);
                    break;

                case MovementEvent.Completed:
                    MovementCompleted?.Invoke();
                    break;

                case MovementEvent.Cancelled:
                    MovementCancelled?.Invoke();
                    break;

                case MovementEvent.Failed:
                    MovementFailed?.Invoke();
                    break;
            }
        }

        private void EnsureInitialized()
        {
            if (MovementSimulation == null)
            {
                throw new InvalidOperationException(
                    "TileAgent has not been initialized.");
            }
        }

        private void OnDestroy()
        {
            if (MovementSimulation is IMovementListenerProvider provider)
            {
                provider.RemoveListener(this);
            }
        }

        private void OnValidate()
        {
            _footprintWidth = Mathf.Max(1, _footprintWidth);
            _footprintHeight = Mathf.Max(1, _footprintHeight);
        }
    }

}