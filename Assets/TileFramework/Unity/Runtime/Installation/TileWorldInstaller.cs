using UnityEngine;
using UnityEngine.Serialization;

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
        [FormerlySerializedAs("world")]
        private TileWorld _world;
        
        [SerializeField]
        private ElevationMapAsset _elevationMap;

        [SerializeField]
        [FormerlySerializedAs("width")]
        private int _width = 10;

        [SerializeField]
        [FormerlySerializedAs("height")]
        private int _height = 10;

        [SerializeField] private TileClickMover _clickMover;
        [SerializeField] private Tile3DClickMover _clickMover3D;

        [SerializeField]
        private GridMapperSettingsAsset _mapperSettings;

        [SerializeField]
        private NeighborMode _neighborMode =
            NeighborMode.Orthogonal;

        [SerializeField]
        [FormerlySerializedAs("heuristic")]
        private HeuristicType _heuristic =
            HeuristicType.Manhattan;

        [SerializeField]
        [Tooltip("Most tiles a single path search may examine before giving up. -1 means no limit. A limit keeps clicks on unreachable tiles cheap on large maps.")]
        private int _maxSearchIterations = -1;

        [SerializeField]
        [Tooltip("When the destination cannot be reached, walk to the reachable tile nearest to it instead of not moving.")]
        private bool _allowPartialPaths;


        private void Awake()
        {
            HeuristicType resolvedHeuristic =
                ResolveHeuristic();


            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(
                        _width,
                        _height),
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
                    pathLinks)
                {
                    Options = new PathOptions
                    {
                        MaxIterations = _maxSearchIterations,
                        AllowPartialPath = _allowPartialPaths
                    }
                };


            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(
                    _mapperSettings.CreateRuntime(),
                    elevation);


            _world.Initialize(
                grid,
                pathService,
                mapper,
                occupancy,
                traversal,
                elevation,
                pathLinks);


            if (_clickMover)
                _clickMover.Initialize(_world.Mapper);
            if (_clickMover3D)
                _clickMover3D.Initialize(_world.Mapper);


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
                _heuristic == HeuristicType.Manhattan)
            {
                Debug.LogWarning(
                    "Manhattan heuristic is not admissible for eight-way movement; using Octile instead.",
                    this);

                return HeuristicType.Octile;
            }

            return _heuristic;
        }
        
        
    }
    
}
