using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Movement;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity
{
    public sealed class TileWorld :
        MonoBehaviour
    {
        public IGrid<GridNode> Grid
        {
            get;
            private set;
        }
        public bool Initialized { get; private set; }

        public IPathService PathService
        {
            get;
            private set;
        }
        
        public IGridWorldMapper Mapper
        {
            get;
            private set;
        }

        public void Initialize(
            IGrid<GridNode> grid,
            IPathService pathService,
            IGridWorldMapper mapper)
        {
            Grid = grid;
            PathService = pathService;
            Mapper = mapper;
            Initialized = true;
            Debug.Log(
                "World mapper: " + Mapper);
        }
        
    }
}