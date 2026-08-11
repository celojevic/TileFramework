using System;
using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Movement;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity
{
    public sealed partial class TileWorld :
        MonoBehaviour
    {
        public event Action InitializedEvent;
        
        public IGrid<GridNode> Grid
        {
            get;
            private set;
        }

        public IOccupancyMap Occupancy
        {
            get;
            private set;
        }

        public ITraversalMap Traversal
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
            IGridWorldMapper mapper,
            IOccupancyMap occupancy)
        {
            Initialize(
                grid,
                pathService,
                mapper,
                occupancy,
                new TraversalMap());
        }
        
        public void Initialize(
            IGrid<GridNode> grid,
            IPathService pathService,
            IGridWorldMapper mapper,
            IOccupancyMap occupancy,
            ITraversalMap traversal)
        {
            Grid = grid;
            PathService = pathService;
            Mapper = mapper;
            Occupancy = occupancy;
            Traversal = traversal;

            Initialized = true;
            
            InitializedEvent?.Invoke();
        }
    }
}