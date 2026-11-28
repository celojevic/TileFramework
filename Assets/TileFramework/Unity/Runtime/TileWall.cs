using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity
{
    public sealed class TileWall :
        MonoBehaviour
    {
        [SerializeField]
        private TileWorld _world;

        [SerializeField]
        private Vector2Int _from;

        [SerializeField]
        private Vector2Int _to;

        [SerializeField]
        private bool _blocked = true;

        [SerializeField]
        private Color _wallColor =
            new Color(1f, 0.2f, 0.1f, 1f);

        [SerializeField]
        private float _wallThickness = 0.08f;

        [SerializeField]
        private float _wallHeight = 0.05f;

        private ITraversalMap _registeredTraversal;

        // The edge that was actually blocked, so it is the one unblocked
        // even if the endpoints are edited while the wall is registered.
        private TileCoordinate _registeredFrom;
        private TileCoordinate _registeredTo;


        private TileCoordinate From =>
            new TileCoordinate(
                _from.x,
                _from.y);

        private TileCoordinate To =>
            new TileCoordinate(
                _to.x,
                _to.y);

        private void OnEnable()
        {
            if (_world == null)
                return;

            _world.InitializedEvent += OnWorldInitialized;

            if (_world.Initialized)
            {
                Register();
            }
        }


        private void OnDisable()
        {
            if (_world == null)
                return;

            _world.InitializedEvent -= OnWorldInitialized;

            Unregister();
        }


        private void OnWorldInitialized()
        {
            Register();
        }


        private void Register()
        {
            if (!_blocked)
                return;

            if (_world == null ||
                !_world.Initialized ||
                _world.Traversal == null)
            {
                return;
            }

            if (_registeredTraversal == _world.Traversal &&
                _registeredFrom == From &&
                _registeredTo == To)
            {
                return;
            }

            Unregister();

            if (!HasValidEndpoints())
            {
                Debug.LogWarning(
                    "TileWall endpoints must be two different, adjacent tiles; the wall is ignored.",
                    this);

                return;
            }

            _world.Traversal.Block(
                From,
                To);

            _registeredTraversal = _world.Traversal;
            _registeredFrom = From;
            _registeredTo = To;
        }


        private bool HasValidEndpoints()
        {
            int dx =
                Mathf.Abs(
                    _to.x - _from.x);

            int dy =
                Mathf.Abs(
                    _to.y - _from.y);

            return dx <= 1 &&
                   dy <= 1 &&
                   (dx != 0 || dy != 0);
        }


        private void Unregister()
        {
            // Only remove a block this wall added itself.
            if (_registeredTraversal == null)
                return;

            _registeredTraversal.Unblock(
                _registeredFrom,
                _registeredTo);

            _registeredTraversal = null;
        }


        private void OnValidate()
        {
            if (_world == null)
                return;

            // Apply inspector edits (the Blocked toggle, moved endpoints)
            // to a wall that is already live.
            if (Application.isPlaying &&
                isActiveAndEnabled)
            {
                if (_blocked)
                    Register();
                else
                    Unregister();

                return;
            }

            if (!HasValidEndpoints())
            {
                Debug.LogWarning(
                    "TileWall endpoints must be two different, adjacent tiles.",
                    this);
            }
        }


        private void OnDrawGizmos()
        {
            if (_world == null ||
                _world.Mapper == null)
            {
                return;
            }

            DrawWall();
        }


        private void DrawWall()
        {
            Vector3 from =
                _world.Mapper.TileToWorld(
                    From);

            Vector3 to =
                _world.Mapper.TileToWorld(
                    To);

            Vector3 midpoint =
                (from + to) * 0.5f;

            int dx =
                Mathf.Abs(_to.x - _from.x);

            int dy =
                Mathf.Abs(_to.y - _from.y);

            if (dx == 0 && dy == 0)
                return;

            Vector2 tileSize =
                _world.Mapper.Settings.TileSize;

            // The wall lies on the edge the two tiles share, so it runs
            // across the line between their centres, not along it.
            float sizeAlongGridX;
            float sizeAlongGridY;

            if (dx != 0 && dy == 0)
            {
                sizeAlongGridX = _wallThickness;
                sizeAlongGridY = tileSize.y;
            }
            else if (dx == 0)
            {
                sizeAlongGridX = tileSize.x;
                sizeAlongGridY = _wallThickness;
            }
            else
            {
                // Diagonal: mark the corner the two tiles touch at.
                sizeAlongGridX = _wallThickness * 2f;
                sizeAlongGridY = _wallThickness * 2f;
            }

            // Grid Y maps to world Y on the XY plane (height along Z),
            // and to world Z otherwise (height along Y).
            Vector3 size =
                _world.Mapper.Settings.Plane == GridPlane.XY
                    ? new Vector3(sizeAlongGridX, sizeAlongGridY, _wallHeight)
                    : new Vector3(sizeAlongGridX, _wallHeight, sizeAlongGridY);

            Gizmos.color =
                _blocked
                    ? _wallColor
                    : Color.gray;

            Gizmos.DrawCube(
                midpoint,
                size);
        }
    }
}