# TileFramework

A modular grid-based movement and pathfinding framework for Unity.

TileFramework separates grid data, pathfinding, movement, occupancy, traversal boundaries, footprints, elevation, and Unity presentation so each subsystem can evolve independently.

## Features

* A* pathfinding on 2D square grids
* Orthogonal and diagonal movement
* Manhattan, Euclidean, Chebyshev, and Octile heuristics
* Configurable movement costs
* Walkable and non-walkable tiles
* Runtime occupancy
* Arbitrary rectangular agent footprints
* Footprint-aware diagonal movement and corner-cutting prevention
* Large-agent goal resolution
* Traversal boundaries for walls and blocked tile edges
* Path links for non-standard graph connections
* Optional tile elevation / height maps
* Composable movement rules
* Unity world mapping and click-to-move
* Unity gizmos and debugging tools
* ScriptableObject configuration
* Extensive automated test coverage

## Architecture

TileFramework has a Unity-independent Core layer and a Unity integration layer.

```text
Core
├── Grid
│   ├── TileCoordinate
│   ├── IGrid / IGridNode
│   ├── SquareGrid
│   ├── GridFootprint
│   ├── OccupancyMap
│   ├── TraversalMap
│   └── ElevationMap
│
├── Pathfinding
│   ├── IPathfinder / AStarPathfinder
│   ├── IPathService / AStarPathService
│   ├── Path / PathRequest
│   ├── Heuristics
│   ├── PriorityQueue
│   ├── IMovementRule
│   ├── IFootprintValidator
│   ├── GridFootprintGoalResolver
│   ├── IPathLink / PathLink
│   └── IPathLinkMap / PathLinkMap
│
└── Movement
    ├── IMovementSimulation
    ├── IMovementController
    ├── IMovementDriver
    ├── MovementRequest
    └── MovementSnapshot

Unity
├── TileWorld
├── TileAgent
├── TileWorldInstaller
├── TileAgentFactory
├── Grid/world mapping
├── Click-to-move
├── TileWall
├── TilePathLink
├── Elevation assets
└── Debug gizmos
```

## Core design

A* operates on abstractions rather than Unity-specific objects.

Movement decisions are delegated to composable systems:

```text
AStar
  ↓
MovementRule
  ├── terrain / cost
  ├── occupancy
  └── elevation

FootprintValidator
  ├── footprint bounds
  ├── occupancy
  ├── traversal boundaries
  └── diagonal movement

PathLinkMap
  └── non-standard graph edges
```

This keeps the pathfinder generic while allowing different game rules to be layered on top.

## Grid coordinates

The logical world uses 2D tile coordinates:

```csharp
TileCoordinate coordinate =
    new TileCoordinate(5, 4);
```

`TileCoordinate` also supports a Z component for coordinate operations, while the current grid model remains 2D.

World-space positioning is handled by `IGridWorldMapper`.

## Pathfinding

Basic pathfinding:

```csharp
Path path =
    pathService.FindPath(
        start,
        destination);
```

With a larger agent:

```csharp
Path path =
    pathService.FindPath(
        start,
        destination,
        GridFootprint.TwoByTwo);
```

For larger footprints, the requested destination is a desired occupied tile rather than necessarily the final anchor. The goal resolver finds a valid nearby anchor when required.

## Footprints

Footprints represent the rectangular area occupied by an agent.

```csharp
GridFootprint.OneByOne
GridFootprint.TwoByTwo
```

or:

```csharp
new GridFootprint(
    width,
    height);
```

Validation covers:

* bounds
* walkability
* occupancy
* traversal boundaries
* diagonal movement
* corner cutting

Footprint validation is incremental for movement, checking the parts of the footprint affected by each transition rather than rescanning the entire footprint.

## Occupancy

`OccupancyMap` represents dynamic tile occupancy independently of the static grid.

```text
Grid
  static terrain

OccupancyMap
  dynamic occupancy
```

This allows agents and runtime obstacles to affect navigation without modifying the underlying grid.

## Traversal boundaries

`TraversalMap` represents physical barriers **between** tiles.

```text
Tile A  |  Tile B
        X
      wall
```

```csharp
traversal.Block(
    from,
    to);
```

Blocked boundaries are bidirectional, so a physical wall prevents movement in either direction.

Traversal is evaluated across the complete footprint, meaning a large agent cannot partially cross a wall.

## Path links

Path links represent graph connections that are not ordinary adjacent grid movement.

Examples include:

```text
teleports
ladders
jumps
bridges
portals
special transitions
```

```csharp
links.Add(
    new PathLink(
        from,
        to,
        cost: 1f));
```

Links can be bidirectional or one-way.

```text
A ─────────→ B
```

A link has its own traversal state and cost and does not require the endpoints to be adjacent.

Path links are separate from `TraversalMap`, which represents blocked boundaries on the regular grid.

## Elevation

Elevation is optional and does not complicate flat worlds.

```csharp
IElevationMap
```

provides a height for each logical tile.

A `StepElevationMovementRule` can restrict changes in height:

```text
0 → 0   allowed
0 → 1   allowed
1 → 0   allowed
0 → 2   blocked
```

This supports mostly-flat worlds with variable terrain height rather than requiring a voxel-style 3D grid.

### Unity elevation

`ElevationMapAsset` stores authored terrain heights and creates an `IElevationMap` at runtime.

The same runtime elevation data can be used by:

```text
Pathfinding
+
World mapping
```

For an XZ Unity world:

```text
logical X → world X
logical Y → world Z
elevation → world Y
```

## Unity integration

`TileWorld` owns runtime world state:

```text
TileWorld
├── Grid
├── Occupancy
├── Traversal
├── Elevation
├── PathLinks
├── PathService
└── Mapper
```

`TileWorldInstaller` constructs and connects these systems.

`TileAgent` is the Unity-facing movement facade:

```csharp
agent.MoveTo(
    destination);
```

## Mapping

`IGridWorldMapper` converts between logical tiles and Unity positions:

```csharp
Vector3 world =
    mapper.TileToWorld(
        coordinate);

TileCoordinate tile =
    mapper.WorldToTile(
        world);
```

`SquareGridWorldMapper` supports different Unity planes and optional elevation.

## Unity walls and links

`TileWall` registers blocked boundaries with:

```csharp
TileWorld.Traversal
```

`TilePathLink` registers non-standard connections with:

```csharp
TileWorld.PathLinks
```

Both provide scene gizmos for debugging and authoring.

## Testing

Core and Unity behavior is covered with NUnit tests.

Coverage includes:

* coordinates and distances
* directions
* grid construction and bounds
* neighbors
* heuristics
* priority queues
* A*
* occupancy
* footprints
* diagonal movement
* traversal boundaries
* goal resolution
* elevation
* movement-rule composition
* path links
* Unity elevation assets
* world mapping

Run the complete test suite after changes to core navigation behavior.

## Current scope

TileFramework is primarily a **2D logical tile framework with optional elevation**.

Elevation represents terrain height over a 2D grid. It is not currently a general voxel or fully volumetric navigation system.

Agent footprints are planar rectangular footprints.

## Design goals

* Keep Core independent of Unity
* Favor composition over monolithic systems
* Keep runtime world state explicitly owned
* Keep movement policy separate from pathfinding
* Keep static terrain separate from dynamic occupancy
* Keep walls separate from graph links
* Make optional features truly optional
* Cover behavior with automated tests before adding higher-level systems
