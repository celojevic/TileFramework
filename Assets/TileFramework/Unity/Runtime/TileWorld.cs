using System;
using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity
{
    public sealed partial class TileWorld :
        MonoBehaviour
    {
        public event Action InitializedEvent;
        
        public IElevationMap Elevation
        {
            get;
            private set;
        }
        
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
        
        public IPathLinkMap PathLinks
        {
            get;
            private set;
        }
        
        public void Initialize(
            IGrid<GridNode> grid,
            IPathService pathService,
            IGridWorldMapper mapper,
            IOccupancyMap occupancy,
            ITraversalMap traversal)
        {
            Initialize(
                grid,
                pathService,
                mapper,
                occupancy,
                traversal,
                elevation: null,
                pathLinks: null);
        }
        
        public void Initialize(
            IGrid<GridNode> grid,
            IPathService pathService,
            IGridWorldMapper mapper,
            IOccupancyMap occupancy,
            ITraversalMap traversal,
            IElevationMap elevation,
            IPathLinkMap pathLinks)
        {
            Grid = grid;
            PathService = pathService;
            Mapper = mapper;
            Occupancy = occupancy;
            Traversal = traversal;
            Elevation = elevation;
            PathLinks = pathLinks;

            Initialized = true;
            
            InitializedEvent?.Invoke();
        }
    }
}