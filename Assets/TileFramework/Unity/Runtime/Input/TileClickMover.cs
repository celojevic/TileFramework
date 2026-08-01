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


        public void Initialize(
            IGridWorldMapper mapper)
        {
            _mapper = mapper;
        }


        private void Update()
        {
            if (_mapper == null)
            {
                Debug.LogError("TileClickMover has no mapper");
                return;
            }


            if (!UnityEngine.Input.GetMouseButtonDown(0))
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