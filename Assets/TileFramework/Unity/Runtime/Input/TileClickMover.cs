using UnityEngine;

using TileFramework.Core.Math;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity.Input
{
    public sealed class TileClickMover :
        MonoBehaviour
    {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private TileAgent _agent;

        private IGridWorldMapper _mapper;

        private bool _reportedMissingSetup;


        public void Initialize(
            IGridWorldMapper mapper)
        {
            _mapper = mapper;
        }


        private void Update()
        {
            if (!UnityEngine.Input.GetMouseButtonDown(0))
                return;


            if (!IsReady())
                return;


            Vector3 worldPosition;


            if (!TryGetWorldPosition(
                    out worldPosition))
            {
                return;
            }


            TileCoordinate tile =
                _mapper.WorldToTile(
                    worldPosition);


            _agent.MoveTo(
                tile);
        }


        /// <summary>
        /// Checks the references a click needs, reporting what is
        /// missing once instead of on every frame.
        /// </summary>
        private bool IsReady()
        {
            string missing =
                _mapper == null ? "mapper" :
                _camera == null ? "camera" :
                _agent == null ? "agent" :
                null;

            if (missing == null)
                return true;

            if (!_reportedMissingSetup)
            {
                _reportedMissingSetup = true;

                Debug.LogError(
                    $"TileClickMover has no {missing}.",
                    this);
            }

            return false;
        }


        private bool TryGetWorldPosition(
            out Vector3 position)
        {
            Ray ray =
                _camera.ScreenPointToRay(
                    UnityEngine.Input.mousePosition);


            if (_mapper.Settings.Plane == GridPlane.XY)
            {
                RaycastHit2D hit =
                    Physics2D.Raycast(
                        ray.origin,
                        ray.direction);


                if (hit.collider == null)
                {
                    position = default;
                    return false;
                }


                position = hit.point;
                return true;
            }


            RaycastHit hit3D;


            if (!Physics.Raycast(
                    ray,
                    out hit3D))
            {
                position = default;
                return false;
            }


            position = hit3D.point;
            return true;
        }
    }
}