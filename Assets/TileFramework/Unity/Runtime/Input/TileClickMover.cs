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
                return;


            if (!UnityEngine.Input.GetMouseButtonDown(0))
                return;


            Ray ray =
                _camera.ScreenPointToRay(
                    UnityEngine.Input.mousePosition);


            RaycastHit hit;


            if (!Physics.Raycast(
                    ray,
                    out hit))
            {
                return;
            }


            TileCoordinate tile =
                _mapper.WorldToTile(
                    hit.point);


            _agent.MoveTo(
                tile);
        }
    }
}