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


            if (!TryGetClickedTile(
                    out TileCoordinate tile))
            {
                return;
            }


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
                    $"Tile3DClickMover has no {missing}.",
                    this);
            }

            return false;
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