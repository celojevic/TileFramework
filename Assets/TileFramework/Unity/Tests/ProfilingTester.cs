using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using UnityEngine;

namespace TileFramework.Unity.Tests
{

    public class ProfilingTester : MonoBehaviour
    {
        [SerializeField] private TileWorld _world;
        [SerializeField] private int _iterations = 10;
        [SerializeField] private Vector2Int _footprint = Vector2Int.one;
        
        private void Update()
        {
            if (!UnityEngine.Input.GetKeyDown(KeyCode.P))
                return;

            for (int i = 0; i < _iterations; i++)
            {
                _world.PathService.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(98, 98),
                    new GridFootprint(_footprint.x,_footprint.y));
            }
            
            Debug.Log($"Done");
        }
    }

}