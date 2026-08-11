using UnityEngine;

using TileFramework.Core.Math;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity.Input
{
    public sealed class Tile3DClickMover :
        MonoBehaviour
    {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private TileAgent _agent;

        [SerializeField]
        private LayerMask _clickMask = ~0;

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
                Debug.LogError(
                    "Tile3DClickMover has no mapper.");

                return;
            }


            if (_camera == null)
            {
                Debug.LogError(
                    "Tile3DClickMover has no camera.");

                return;
            }


            if (_agent == null)
            {
                Debug.LogError(
                    "Tile3DClickMover has no agent.");

                return;
            }


            if (!UnityEngine.Input.GetMouseButtonDown(0))
                return;


            if (!TryGetClickedTile(
                    out TileCoordinate tile))
            {
                return;
            }


            _agent.MoveTo(
                tile);
        }


        private bool TryGetClickedTile(
            out TileCoordinate tile)
        {
            Ray ray =
                _camera.ScreenPointToRay(
                    UnityEngine.Input.mousePosition);


            if (!Physics.Raycast(
                    ray,
                    out RaycastHit hit,
                    Mathf.Infinity,
                    _clickMask))
            {
                tile = default;
                return false;
            }


            tile =
                _mapper.WorldToTile(
                    hit.point);

            return true;
        }
    }
}