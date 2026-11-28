using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Unity.Mapping;
using UnityEngine;

namespace TileFramework.Unity.Debugging
{
    public sealed class TileGridDebugDrawer :
        MonoBehaviour
    {
        
        [SerializeField]
        private TileWorld _world;

        [SerializeField]
        private bool _drawGridLines = true;

        [SerializeField]
        private bool _drawTileStates;

        [SerializeField]
        private Color _gridLineColor = new(1f, 1f, 1f, 0.5f);

        [SerializeField]
        private Color _walkableColor = new(0f, 1f, 0f, 0.15f);

        [SerializeField]
        private Color _blockedColor = new(1f, 0f, 0f, 0.25f);

        [SerializeField]
        private float _tileStateHeight = 0.01f;

        [SerializeField]
        private GridMapperSettingsAsset _previewMapperSettings;

        [SerializeField]
        private int _previewWidth = 10;

        [SerializeField]
        private int _previewHeight = 10;
        
        [Header("Occupancy")]
        [SerializeField]
        private bool _drawOccupancy;

        [SerializeField]
        private Color _occupiedColor = new(1f, 0.5f, 0f, 0.35f);
        
        
        
        [Header("Footprints")]
        [SerializeField]
        private bool _drawAgentFootprints = true;

        [SerializeField]
        private Color _agentFootprintColor =
            new Color(0f, 0.5f, 1f, 0.2f);

        [SerializeField]
        private float _agentFootprintHeight = 0.02f;

        [SerializeField]
        private TileAgent[] _agents;
        
        
        [Header("Elevation")]
        [SerializeField]
        private bool _drawElevationTerrain = true;

        [SerializeField]
        private float _terrainGizmoHeight = 0.05f;

        [SerializeField]
        private Color _elevationColor = new(1f, 0.9f, 0.3f, 0.8f);
        
        
        private GridMapperSettings _previewSettings;
        private SquareGridWorldMapper _previewMapper;

        private void OnDrawGizmos()
        {
            if (!TryGetDrawContext(out GridDrawContext context))
                return;

            if (_drawGridLines)
                DrawGridLines(context);

            if (_drawTileStates && context.Grid != null)
                DrawTileStates(context);

            if (_drawOccupancy && context.Occupancy != null)
                DrawOccupancy(context);
            
            if (_drawAgentFootprints)
                DrawAgentFootprints(context);
            
            if (_drawElevationTerrain)
            {
                DrawElevationTerrain();
            }
        }
        
        private void DrawElevationTerrain()
        {
            if (_world == null ||
                !_world.Initialized ||
                _world.Mapper == null ||
                _world.Elevation == null)
            {
                return;
            }


            if (_world.Mapper.Settings.Plane !=
                GridPlane.XZ)
            {
                return;
            }


            GridBounds bounds =
                _world.Grid.Bounds;


            Vector2 tileSize = _world.Mapper.Settings.TileSize;
            float elevationStep = _world.Mapper.Settings.ElevationStep;

            Gizmos.color = _elevationColor;


            for (int y = bounds.Min.Y;
                 y < bounds.Max.Y;
                 y++)
            {
                for (int x = bounds.Min.X;
                     x < bounds.Max.X;
                     x++)
                {
                    TileCoordinate coordinate =
                        new TileCoordinate(
                            x,
                            y);


                    int height =
                        _world.Elevation.GetHeight(
                            coordinate);


                    float worldHeight = height * elevationStep;


                    DrawElevationTile(
                        coordinate,
                        worldHeight,
                        tileSize);
                }
            }
        }
        
        private void DrawElevationTile(
            TileCoordinate coordinate,
            float worldHeight,
            Vector2 tileSize)
        {
            Vector3 center = _world.Mapper.GetTileCenter(coordinate);



            Vector3 size =
                new Vector3(
                    tileSize.x,
                    _terrainGizmoHeight,
                    tileSize.y);


            Gizmos.DrawWireCube(
                center,
                size);


            if (worldHeight > 0f)
            {
                // Columns rise from the grid's ground level, which is the
                // mapper origin rather than world zero.
                float groundY =
                    center.y - worldHeight;

                Vector3 basePosition =
                    new Vector3(
                        center.x,
                        groundY,
                        center.z);

                Vector3 columnCenter =
                    new Vector3(
                        center.x,
                        groundY + worldHeight * 0.5f,
                        center.z);


                Vector3 columnSize =
                    new Vector3(
                        tileSize.x * 0.05f,
                        worldHeight,
                        tileSize.y * 0.05f);


                Gizmos.DrawWireCube(
                    columnCenter,
                    columnSize);

                Gizmos.DrawLine(
                    basePosition,
                    center);
            }
        }
        
        private void DrawAgentFootprints(
            GridDrawContext context)
        {
            if (_agents == null)
                return;

            IGridWorldMapper mapper =
                context.Mapper;

            GridMapperSettings settings =
                mapper.Settings;

            Vector3 tileSize =
                GetFootprintGizmoSize(settings);

            Gizmos.color =
                _agentFootprintColor;

            foreach (TileAgent agent in _agents)
            {
                if (agent == null)
                    continue;

                // avoid throws in edit mode
                if (agent.MovementSimulation == null) continue;

                GridFootprint footprint =
                    agent.Footprint;

                TileCoordinate anchor =
                    agent.CurrentTile;

                for (int y = 0; y < footprint.Height; y++)
                {
                    for (int x = 0; x < footprint.Width; x++)
                    {
                        TileCoordinate coordinate =
                            new TileCoordinate(
                                anchor.X + x,
                                anchor.Y + y);

                        if (!context.Bounds.Contains(
                                coordinate))
                        {
                            continue;
                        }

                        Gizmos.DrawCube(
                            mapper.GetTileCenter(coordinate),
                            tileSize);
                    }
                }
            }
        }
        
        private Vector3 GetFootprintGizmoSize(
            GridMapperSettings settings)
        {
            switch (settings.Plane)
            {
                case GridPlane.XY:
                    return new Vector3(
                        settings.TileSize.x,
                        settings.TileSize.y,
                        _agentFootprintHeight);

                default:
                    return new Vector3(
                        settings.TileSize.x,
                        _agentFootprintHeight,
                        settings.TileSize.y);
            }
        }
        
        private void DrawOccupancy(
            GridDrawContext context)
        {
            GridBounds bounds = context.Bounds;
            IGridWorldMapper mapper = context.Mapper;

            Vector3 tileSize =
                GetTileGizmoSize(
                    mapper.Settings);


            Gizmos.color =
                _occupiedColor;

            // Plain loops: enumerating the bounds allocates an iterator
            // on every repaint.
            for (int y = bounds.Min.Y; y < bounds.Max.Y; y++)
            {
                for (int x = bounds.Min.X; x < bounds.Max.X; x++)
                {
                    TileCoordinate coordinate =
                        new TileCoordinate(x, y);

                    if (!context.Occupancy.IsOccupied(coordinate))
                        continue;

                    Gizmos.DrawCube(
                        mapper.GetTileCenter(coordinate),
                        tileSize);
                }
            }
        }

        private bool TryGetDrawContext(out GridDrawContext context)
        {
            if (_world != null && _world.Initialized)
            {
                context = new GridDrawContext(
                    _world.Grid.Bounds,
                    _world.Mapper,
                    _world.Grid,
                    _world.Occupancy);

                return true;
            }

            if (_previewMapperSettings != null)
            {
                context = new GridDrawContext(
                    new GridBounds(
                        _previewWidth,
                        _previewHeight),
                    GetPreviewMapper());

                return true;
            }

            context = default;
            return false;
        }

        /// <summary>
        /// Mapper for the edit-mode preview. It is kept and refreshed
        /// from the settings asset, rather than rebuilt on every repaint.
        /// </summary>
        private IGridWorldMapper GetPreviewMapper()
        {
            if (_previewMapper == null)
            {
                _previewSettings = new GridMapperSettings();
                _previewMapper = new SquareGridWorldMapper(_previewSettings);
            }

            _previewSettings.Origin = _previewMapperSettings.Origin;
            _previewSettings.TileSize = _previewMapperSettings.TileSize;
            _previewSettings.CenterTiles = _previewMapperSettings.CenterTiles;
            _previewSettings.Plane = _previewMapperSettings.Plane;
            _previewSettings.ElevationStep = _previewMapperSettings.ElevationStep;

            return _previewMapper;
        }

        private void DrawGridLines(GridDrawContext context)
        {
            Gizmos.color = _gridLineColor;

            GridBounds bounds = context.Bounds;
            IGridWorldMapper mapper = context.Mapper;

            GridMapperSettings settings = mapper.Settings;

            for (int x = bounds.Min.X; x <= bounds.Max.X; x++)
            {
                Gizmos.DrawLine(
                    GetGroundCorner(settings, x, bounds.Min.Y),
                    GetGroundCorner(settings, x, bounds.Max.Y));
            }

            for (int y = bounds.Min.Y; y <= bounds.Max.Y; y++)
            {
                Gizmos.DrawLine(
                    GetGroundCorner(settings, bounds.Min.X, y),
                    GetGroundCorner(settings, bounds.Max.X, y));
            }
        }

        /// <summary>
        /// Tile corner at ground level. The mapper's corner includes the
        /// tile's elevation, which would give each end of a grid line a
        /// different height and tilt the line.
        /// </summary>
        private static Vector3 GetGroundCorner(
            GridMapperSettings settings,
            int x,
            int y)
        {
            float gridX = x * settings.TileSize.x;
            float gridY = y * settings.TileSize.y;

            return settings.Plane == GridPlane.XY
                ? settings.Origin + new Vector3(gridX, gridY, 0f)
                : settings.Origin + new Vector3(gridX, 0f, gridY);
        }

        private void DrawTileStates(GridDrawContext context)
        {
            GridBounds bounds = context.Bounds;
            IGridWorldMapper mapper = context.Mapper;
            IGrid<GridNode> grid = context.Grid;
            GridMapperSettings settings = mapper.Settings;
            Vector3 tileSize = GetTileGizmoSize(settings);

            for (int y = bounds.Min.Y; y < bounds.Max.Y; y++)
            {
                for (int x = bounds.Min.X; x < bounds.Max.X; x++)
                {
                    TileCoordinate coordinate =
                        new TileCoordinate(x, y);

                    if (!grid.TryGetNode(coordinate, out GridNode node))
                        continue;

                    Gizmos.color =
                        node.Walkable
                            ? _walkableColor
                            : _blockedColor;

                    Gizmos.DrawCube(
                        mapper.GetTileCenter(coordinate),
                        tileSize);
                }
            }
        }

        private Vector3 GetTileGizmoSize(GridMapperSettings settings)
        {
            switch (settings.Plane)
            {
                case GridPlane.XY:
                    return new Vector3(
                        settings.TileSize.x,
                        settings.TileSize.y,
                        _tileStateHeight);

                default:
                    return new Vector3(
                        settings.TileSize.x,
                        _tileStateHeight,
                        settings.TileSize.y);
            }
        }
        
        private readonly struct GridDrawContext
        {
            public GridBounds Bounds { get; }

            public IGridWorldMapper Mapper { get; }

            public IGrid<GridNode> Grid { get; }

            public IOccupancyMap Occupancy { get; }


            public GridDrawContext(
                GridBounds bounds,
                IGridWorldMapper mapper,
                IGrid<GridNode> grid = null,
                IOccupancyMap occupancy = null)
            {
                Bounds = bounds;
                Mapper = mapper;
                Grid = grid;
                Occupancy = occupancy;
            }
        }
    }
}
