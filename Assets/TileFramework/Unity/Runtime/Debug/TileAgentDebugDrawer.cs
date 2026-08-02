using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;
using TileFramework.Unity.Mapping;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TileFramework.Unity.Debugging
{
    [RequireComponent(typeof(TileAgent))]
    public sealed class TileAgentDebugDrawer :
        MonoBehaviour
    {
        [SerializeField]
        private TileWorld _world;

        [SerializeField]
        private TileAgent _agent;

        [SerializeField]
        private bool _drawPath = true;

        [SerializeField]
        private bool _drawPathNodes = true;

        [SerializeField]
        private bool _drawCurrentSegment = true;

        [SerializeField]
        private bool _drawDestination = true;

        [SerializeField]
        private bool _drawCurrentTile = true;

        [SerializeField]
        private bool _drawLabels;

        [SerializeField]
        private Color _traversedPathColor = new(0.4f, 0.8f, 1f, 0.9f);

        [SerializeField]
        private Color _remainingPathColor = new(0.2f, 1f, 0.4f, 0.9f);

        [SerializeField]
        private Color _currentSegmentColor = new(1f, 0.85f, 0.2f, 1f);

        [SerializeField]
        private Color _destinationColor = new(1f, 0.35f, 0.2f, 1f);

        [SerializeField]
        private Color _currentTileColor = new(0.3f, 0.6f, 1f, 1f);

        [SerializeField]
        private float _pathHeight = 0.1f;

        [SerializeField]
        private float _lineWidth = 4f;

        [SerializeField]
        private float _pathNodeRadius = 0.08f;

        [SerializeField]
        private float _destinationRadius = 0.2f;

        [SerializeField]
        private float _currentTileRadius = 0.15f;

        private void Reset()
        {
            _agent = GetComponent<TileAgent>();
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying)
                return;

            if (_agent == null)
                _agent = GetComponent<TileAgent>();

            if (_world == null ||
                !_world.Initialized ||
                _agent == null ||
                _agent.MovementSimulation == null)
            {
                return;
            }

            MovementSnapshot snapshot = _agent.GetSnapshot();
            IGridWorldMapper mapper = _world.Mapper;
            Path path = _agent.ActivePath;

            if (_drawCurrentTile)
                DrawCurrentTile(snapshot, mapper);

            if (path == null ||
                !path.Success ||
                path.Nodes.Count == 0)
            {
                return;
            }

            if (_drawPath)
                DrawPath(path, _agent.ActivePathIndex, mapper);

            if (_drawCurrentSegment &&
                snapshot.State == MovementState.Moving)
            {
                DrawCurrentSegment(snapshot, mapper);
            }

            if (_drawDestination)
                DrawDestination(path.End, mapper);

            if (_drawLabels)
                DrawLabels(snapshot, path, mapper);
        }

        private void DrawPath(
            Path path,
            int pathIndex,
            IGridWorldMapper mapper)
        {
            if (_drawPathNodes)
            {
                for (int i = 0; i < path.Nodes.Count; i++)
                {
                    Vector3 center =
                        TileCenter(
                            path.Nodes[i],
                            mapper);

                    Gizmos.color =
                        i <= pathIndex - 1
                            ? _traversedPathColor
                            : _remainingPathColor;

                    Gizmos.DrawWireSphere(
                        center,
                        _pathNodeRadius);
                }
            }

            for (int i = 0; i < path.Nodes.Count - 1; i++)
            {
                Vector3 start =
                    TileCenter(
                        path.Nodes[i],
                        mapper);

                Vector3 end =
                    TileCenter(
                        path.Nodes[i + 1],
                        mapper);

                Color color =
                    i < pathIndex - 1
                        ? _traversedPathColor
                        : _remainingPathColor;

                DrawLine(start, end, color);
            }
        }

        private void DrawCurrentSegment(
            MovementSnapshot snapshot,
            IGridWorldMapper mapper)
        {
            Vector3 from =
                TileCenter(
                    snapshot.FromTile,
                    mapper);

            Vector3 to =
                TileCenter(
                    snapshot.ToTile,
                    mapper);

            Vector3 position =
                Vector3.Lerp(
                    from,
                    to,
                    snapshot.Progress);

            DrawLine(from, position, _currentSegmentColor);
            Gizmos.color = _currentSegmentColor;
            Gizmos.DrawWireSphere(
                position,
                _currentTileRadius * 0.75f);
        }

        private void DrawDestination(
            TileCoordinate destination,
            IGridWorldMapper mapper)
        {
            Vector3 position =
                TileCenter(
                    destination,
                    mapper);

            Gizmos.color = _destinationColor;
            Gizmos.DrawWireSphere(
                position,
                _destinationRadius);
        }

        private void DrawCurrentTile(
            MovementSnapshot snapshot,
            IGridWorldMapper mapper)
        {
            Vector3 position =
                TileCenter(
                    snapshot.CurrentTile,
                    mapper);

            Gizmos.color = _currentTileColor;
            Gizmos.DrawWireSphere(
                position,
                _currentTileRadius);
        }

        private void DrawLabels(
            MovementSnapshot snapshot,
            Path path,
            IGridWorldMapper mapper)
        {
#if UNITY_EDITOR
            Vector3 currentPosition =
                TileCenter(
                    snapshot.CurrentTile,
                    mapper,
                    _pathHeight + 0.25f);

            Vector3 destinationPosition =
                TileCenter(
                    path.End,
                    mapper,
                    _pathHeight + 0.25f);

            Handles.Label(
                currentPosition,
                $"Tile {snapshot.CurrentTile}\n{snapshot.State}");

            Handles.Label(
                destinationPosition,
                $"Destination {path.End}");
#endif
        }

        private Vector3 TileCenter(
            TileCoordinate coordinate,
            IGridWorldMapper mapper,
            float heightOffset = -1f)
        {
            Vector3 center = mapper.GetTileCenter(coordinate);

            float height =
                heightOffset >= 0f
                    ? heightOffset
                    : _pathHeight;

            switch (mapper.Settings.Plane)
            {
                case GridPlane.XY:
                    return center + new Vector3(0f, 0f, height);

                default:
                    return center + new Vector3(0f, height, 0f);
            }
        }

        private void DrawLine(
            Vector3 start,
            Vector3 end,
            Color color)
        {
#if UNITY_EDITOR
            Handles.color = color;
            Handles.DrawAAPolyLine(
                _lineWidth,
                start,
                end);
#else
            Gizmos.color = color;
            Gizmos.DrawLine(start, end);
#endif
        }
    }
}
