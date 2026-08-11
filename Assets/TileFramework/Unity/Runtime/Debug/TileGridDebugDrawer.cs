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
        private float _elevationStep = 1f;

        [SerializeField]
        private float _terrainGizmoHeight = 0.05f;
        
        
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


            Vector2 tileSize =
                _world.Mapper.Settings.TileSize;


            for (int y = bounds.Min.Y;
                 y <= bounds.Max.Y;
                 y++)
            {
                for (int x = bounds.Min.X;
                     x <= bounds.Max.X;
                     x++)
                {
                    TileCoordinate coordinate =
                        new TileCoordinate(
                            x,
                            y);


                    int height =
                        _world.Elevation.GetHeight(
                            coordinate);


                    float worldHeight =
                        height * _elevationStep;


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
                Vector3 basePosition =
                    new Vector3(
                        center.x,
                        0f,
                        center.z);

                Vector3 columnCenter =
                    new Vector3(
                        center.x,
                        worldHeight * 0.5f,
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


            foreach (TileCoordinate coordinate in bounds.Enumerate())
            {
                if (!context.Occupancy.IsOccupied(coordinate))
                    continue;


                Gizmos.color =
                    _occupiedColor;


                Gizmos.DrawCube(
                    mapper.GetTileCenter(coordinate),
                    tileSize);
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
                    new SquareGridWorldMapper(
                        _previewMapperSettings.CreateRuntime()));

                return true;
            }

            context = default;
            return false;
        }

        private void DrawGridLines(GridDrawContext context)
        {
            Gizmos.color = _gridLineColor;

            GridBounds bounds = context.Bounds;
            IGridWorldMapper mapper = context.Mapper;

            for (int x = bounds.Min.X; x <= bounds.Max.X; x++)
            {
                Vector3 start =
                    mapper.GetTileCorner(
                        new TileCoordinate(
                            x,
                            bounds.Min.Y));

                Vector3 end =
                    mapper.GetTileCorner(
                        new TileCoordinate(
                            x,
                            bounds.Max.Y));

                Gizmos.DrawLine(start, end);
            }

            for (int y = bounds.Min.Y; y <= bounds.Max.Y; y++)
            {
                Vector3 start =
                    mapper.GetTileCorner(
                        new TileCoordinate(
                            bounds.Min.X,
                            y));

                Vector3 end =
                    mapper.GetTileCorner(
                        new TileCoordinate(
                            bounds.Max.X,
                            y));

                Gizmos.DrawLine(start, end);
            }
        }

        private void DrawTileStates(GridDrawContext context)
        {
            GridBounds bounds = context.Bounds;
            IGridWorldMapper mapper = context.Mapper;
            IGrid<GridNode> grid = context.Grid;
            GridMapperSettings settings = mapper.Settings;
            Vector3 tileSize = GetTileGizmoSize(settings);

            foreach (TileCoordinate coordinate in bounds.Enumerate())
            {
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
