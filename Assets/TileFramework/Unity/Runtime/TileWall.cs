using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;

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

            if (_registeredTraversal == _world.Traversal)
                return;

            Unregister();

            _world.Traversal.Block(
                From,
                To);

            _registeredTraversal = _world.Traversal;
        }


        private void Unregister()
        {
            // Only remove a block this wall added itself.
            if (_registeredTraversal == null)
                return;

            _registeredTraversal.Unblock(
                From,
                To);

            _registeredTraversal = null;
        }


        private void OnValidate()
        {
            if (_world == null)
                return;

            if (From == To)
                return;

            int dx =
                Mathf.Abs(
                    _to.x - _from.x);

            int dy =
                Mathf.Abs(
                    _to.y - _from.y);

            if (dx > 1 || dy > 1)
            {
                Debug.LogWarning(
                    "TileWall endpoints must be adjacent.",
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

            Vector3 direction =
                to - from;

            float length =
                direction.magnitude;

            if (length <= 0f)
                return;

            Vector3 size;

            if (Mathf.Abs(direction.x) >
                Mathf.Abs(direction.z))
            {
                size =
                    new Vector3(
                        length,
                        _wallHeight,
                        _wallThickness);
            }
            else
            {
                size =
                    new Vector3(
                        _wallThickness,
                        _wallHeight,
                        length);
            }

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