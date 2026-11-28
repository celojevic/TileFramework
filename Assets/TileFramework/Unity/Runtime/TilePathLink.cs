using UnityEngine;

using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Unity
{
    public sealed class TilePathLink :
        MonoBehaviour
    {
        [SerializeField]
        private TileWorld _world;

        [SerializeField]
        private Vector2Int _from;

        [SerializeField]
        private Vector2Int _to;

        [SerializeField]
        private float _cost = 1f;

        [SerializeField]
        private bool _bidirectional = true;

        [SerializeField]
        private bool _canTraverse = true;

        [SerializeField]
        private Color _linkColor =
            new Color(0.2f, 0.8f, 1f, 1f);

        private PathLink _runtimeLink;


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

            _world.InitializedEvent +=
                OnWorldInitialized;

            if (_world.Initialized)
            {
                Register();
            }
        }


        private void OnDisable()
        {
            if (_world == null)
                return;

            _world.InitializedEvent -=
                OnWorldInitialized;

            Unregister();
        }


        private void OnWorldInitialized()
        {
            Register();
        }


        private void Register()
        {
            if (_world.PathLinks == null)
                return;

            if (_runtimeLink != null)
                return;

            _runtimeLink =
                new PathLink(
                    From,
                    To,
                    _cost,
                    _bidirectional,
                    _canTraverse);

            _world.PathLinks.Add(
                _runtimeLink);
        }


        private void Unregister()
        {
            if (_runtimeLink == null)
                return;

            if (_world != null &&
                _world.PathLinks != null)
            {
                _world.PathLinks.Remove(
                    _runtimeLink);
            }

            _runtimeLink = null;
        }


        private void OnDrawGizmos()
        {
            if (_world == null ||
                _world.Mapper == null)
            {
                return;
            }

            Vector3 from =
                _world.Mapper.GetTileCenter(
                    From);

            Vector3 to =
                _world.Mapper.GetTileCenter(
                    To);

            Gizmos.color =
                _canTraverse
                    ? _linkColor
                    : Color.gray;

            Gizmos.DrawLine(
                from,
                to);

            Gizmos.DrawSphere(
                from,
                0.1f);

            Gizmos.DrawSphere(
                to,
                0.1f);
            
            if (!_bidirectional)
            {
                DrawArrow(
                    from,
                    to);
            }
        }
        private void DrawArrow(
            Vector3 from,
            Vector3 to)
        {
            Vector3 direction =
                (to - from).normalized;

            Vector3 midpoint =
                Vector3.Lerp(
                    from,
                    to,
                    0.75f);

            // Rotate within the grid plane, so the arrow head stays flat
            // on XY grids as well as XZ ones.
            Vector3 planeNormal =
                _world.Mapper.Settings.Plane == Mapping.GridPlane.XY
                    ? Vector3.forward
                    : Vector3.up;

            Vector3 right =
                Quaternion.AngleAxis(
                    150f,
                    planeNormal) *
                direction;

            Vector3 left =
                Quaternion.AngleAxis(
                    -150f,
                    planeNormal) *
                direction;

            Gizmos.DrawLine(
                midpoint,
                midpoint + right * 0.4f);

            Gizmos.DrawLine(
                midpoint,
                midpoint + left * 0.4f);
        }
        
    }
}