using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;
using TileFramework.Unity.Input;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity
{
    public sealed class TileWorldInstaller :
        MonoBehaviour
    {
        public NeighborMode NeighborMode =>
            _neighborMode;


        [SerializeField]
        private TileWorld world;
        
        [SerializeField]
        private ElevationMapAsset _elevationMap;

        [SerializeField]
        private int width = 10;

        [SerializeField]
        private int height = 10;

        [SerializeField] private TileClickMover _clickMover;
        [SerializeField] private Tile3DClickMover _clickMover3D;

        [SerializeField]
        private GridMapperSettingsAsset _mapperSettings;

        [SerializeField]
        private NeighborMode _neighborMode =
            NeighborMode.Orthogonal;

        [SerializeField]
        private HeuristicType heuristic =
            HeuristicType.Manhattan;


        private void Awake()
        {
            HeuristicType resolvedHeuristic =
                ResolveHeuristic();


            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(
                        width,
                        height),
                    _neighborMode);


            IMovementRule<GridNode> movementRule =
                new DefaultMovementRule<GridNode>();


            IElevationMap elevation = null;

            if (_elevationMap != null)
            {
                elevation = _elevationMap.CreateRuntime();

                movementRule =
                    new ElevationMovementRule<GridNode>(
                        movementRule,
                        elevation,
                        new StepElevationMovementRule()
                    );
            }


            AStarPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();


            IOccupancyMap occupancy =
                new OccupancyMap();

            ITraversalMap traversal =
                new TraversalMap();
            
            IPathLinkMap pathLinks =
                new PathLinkMap();

            AStarPathService<GridNode> pathService =
                new AStarPathService<GridNode>(
                    grid,
                    pathfinder,
                    resolvedHeuristic,
                    movementRule,
                    occupancy,
                    new GridFootprintValidator<GridNode>(),
                    traversal,
                    pathLinks);


            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(
                    _mapperSettings.CreateRuntime(),
                    elevation);


            world.Initialize(
                grid,
                pathService,
                mapper,
                occupancy,
                traversal,
                elevation,
                pathLinks);


            if (_clickMover)
                _clickMover.Initialize(world.Mapper);
            if (_clickMover3D)
                _clickMover3D.Initialize(world.Mapper);


            Debug.Log(
                elevation != null
                    ? "Installed elevated tile world"
                    : "Installed flat tile world");
        }


        /// <summary>
        /// Manhattan distance overestimates diagonal moves, so it makes
        /// A* return non-shortest paths on eight-way grids. Octile is the
        /// matching admissible heuristic for the default diagonal cost.
        /// </summary>
        private HeuristicType ResolveHeuristic()
        {
            if (_neighborMode == NeighborMode.EightWay &&
                heuristic == HeuristicType.Manhattan)
            {
                Debug.LogWarning(
                    "Manhattan heuristic is not admissible for eight-way movement; using Octile instead.",
                    this);

                return HeuristicType.Octile;
            }

            return heuristic;
        }
        
        
    }
    
}
