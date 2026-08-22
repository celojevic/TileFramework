# TileFramework

A modular grid-based movement and pathfinding framework for Unity.

TileFramework separates grid data, pathfinding, movement simulation, runtime occupancy, traversal boundaries, footprints, and Unity presentation so each subsystem can evolve independently.

## Features

- 2D square-grid pathfinding with A*
- Orthogonal and diagonal movement
- Manhattan, Euclidean, Octile, and other heuristic support
- Configurable movement costs
- Walkable/non-walkable tiles
- Runtime occupancy maps for agents and obstacles
- Footprint-aware pathfinding
  - `1x1`
  - `2x2`
  - arbitrary rectangular footprints
- Footprint-aware corner-cutting prevention
- Goal resolution for large agents
  - clicking a tile does not require it to be the agent's anchor
  - the pathfinder finds a valid nearby footprint anchor
- Edge-based traversal restrictions
  - walls and blocked tile boundaries
  - bidirectional physical barriers
- Optional elevation/height maps
  - flat 2D worlds remain unaffected
  - configurable maximum step height
  - elevated world mapping to Unity Y
- Unity-facing movement simulation and presentation
- ScriptableObject-driven Unity configuration
- Extensive automated tests

## Architecture

The framework is divided into a Core layer and a Unity layer.

```text
Core
├── Grid
│   ├── TileCoordinate
│   ├── IGrid
│   ├── IGridNode
│   ├── SquareGrid
│   ├── GridFootprint
│   ├── OccupancyMap
│   ├── TraversalMap
│   └── ElevationMap
│
├── Pathfinding
│   ├── IPathfinder
│   ├── AStarPathfinder
│   ├── IPathService
│   ├── AStarPathService
│   ├── PriorityQueue
│   ├── Heuristics
│   ├── IMovementRule
│   ├── OccupancyMovementRule
│   ├── ElevationMovementRule
│   ├── IFootprintValidator
│   ├── GridFootprintValidator
│   └── GridFootprintGoalResolver
│
└── Movement
    ├── IMovementSimulation
    ├── IMovementController
    ├── IMovementDriver
    ├── MovementRequest
    ├── MovementSnapshot
    └── Movement events

Unity
├── TileWorld
├── TileAgent
├── TileWorldInstaller
├── TileAgentFactory
├── Grid/world mapping
├── Click movement
├── Tile walls
├── Elevation assets
└── Debug gizmos
```

### Core principle

A* is deliberately unaware of Unity, agent presentation, and the physical shape of an agent.

It asks the supplied systems questions such as:

```text
Can this footprint occupy this position?
Can this footprint move between these positions?
Can the destination tile be traversed?
What does this movement cost?
```

This keeps the pathfinder generic.

## Grid coordinates

The current logical world is a 2D tile grid:

```csharp
TileCoordinate coordinate =
    new TileCoordinate(5, 4);
```

The coordinate represents the logical tile position. World-space positioning is handled by `IGridWorldMapper`.

## Grid nodes

A grid node contains tile-level information such as:

- coordinate
- walkability
- traversal cost

Example:

```csharp
GridNode node =
    grid.GetNode(
        new TileCoordinate(2, 3));

node.Walkable = false;
node.Cost = 2f;
```

## Pathfinding

The framework uses A*.

A basic path request looks like:

```csharp
Path path =
    pathService.FindPath(
        start,
        destination);
```

For an agent with a larger footprint:

```csharp
Path path =
    pathService.FindPath(
        start,
        destination,
        GridFootprint.TwoByTwo);
```

The pathfinder operates on the supplied grid and movement rules. It does not need to know whether the caller is a Unity agent, a unit simulation, or a test.

## Movement rules

Movement policy is separate from pathfinding.

`IMovementRule<TNode>` determines:

```csharp
bool CanTraverse(
    TNode from,
    TNode to,
    IOccupancyMap occupancy);

float GetCost(
    TNode from,
    TNode to);
```

This allows movement behavior to be composed.

For example:

```text
DefaultMovementRule
        ↓
OccupancyMovementRule
        ↓
ElevationMovementRule
```

A flat world can use only the default rule.

An elevated world can wrap the same rule with elevation constraints.

## Footprints

An agent is not necessarily `1x1`.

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

A footprint is anchored to a tile coordinate:

```text
2x2 footprint

A A
A A
```

The footprint validator checks the entire occupied area for:

- grid bounds
- walkability
- occupancy
- traversal boundaries
- diagonal movement restrictions

### Corner cutting

Diagonal movement is footprint-aware.

A `1x1` unit cannot cut through:

```text
A X
X B
```

A `2x2` unit is checked across its entire footprint rather than only at its anchor.

This prevents a large unit from visually or logically clipping through corners and walls.

## Goal resolution

For a large agent, the requested destination does not necessarily have to be the footprint anchor.

For example, a `2x2` agent may be asked to move toward a tile adjacent to an obstacle.

The goal resolver considers valid footprint anchors around the requested tile and selects a valid destination.

Conceptually:

```text
clicked tile
    ↓
candidate footprint anchors
    ↓
valid anchor
    ↓
A*
```

This allows large agents to get as close as possible to a clicked destination rather than failing simply because the clicked tile cannot itself be used as the footprint origin.

## Occupancy

`OccupancyMap` tracks dynamic tile occupancy independently of the grid itself.

This allows the same static grid to be reused while agents and runtime obstacles change.

```text
Grid
    static terrain

OccupancyMap
    dynamic occupants
```

A footprint must have all of its tiles available before it can occupy a location.

## Traversal boundaries

`TraversalMap` represents walls or blocked boundaries **between tiles**.

This is deliberately different from an occupied tile.

Example:

```text
Tile A  |  Tile B
        X
      wall
```

A wall blocks traversal across the boundary while leaving both tiles individually walkable.

```csharp
traversal.Block(
    from,
    to);
```

Walls are currently treated as physical boundaries, so blocking an edge prevents traversal in either direction.

Traversal boundaries are checked per footprint tile. A `2x2` agent moving horizontally therefore has multiple tile boundaries to cross, and all relevant boundaries must be open.

## Elevation

Elevation is an optional extension rather than part of the fundamental 2D grid model.

A flat world does not need elevation data.

```csharp
IElevationMap
```

provides:

```csharp
int GetHeight(
    TileCoordinate coordinate);
```

The default height is zero.

An optional `StepElevationMovementRule` can restrict vertical changes, for example:

```text
0 → 0   allowed
0 → 1   allowed
1 → 0   allowed
0 → 2   blocked
```

This allows RuneScape-style terrain where the logical world remains a mostly flat 2D tile graph with variable terrain height.

### Unity elevation

`ElevationMapAsset` stores authoring data as a Unity `ScriptableObject`.

At runtime:

```text
ElevationMapAsset
       ↓
IElevationMap
       ├── pathfinding
       └── world mapper
```

The same elevation data drives both navigation and world-space tile placement.

## Unity world

`TileWorld` owns the runtime world state:

```text
TileWorld
├── Grid
├── Occupancy
├── Traversal
├── Elevation
├── PathService
└── Mapper
```

`TileWorldInstaller` constructs those runtime services and connects them together.

This makes `TileWorld` the owner of the active runtime world rather than having individual Unity components reach directly into pathfinding internals.

## TileAgent

`TileAgent` is the Unity-facing facade for movement.

It exposes:

```csharp
agent.MoveTo(
    destination);
```

using the agent's configured footprint.

An explicit footprint override is also available:

```csharp
agent.MoveTo(
    destination,
    GridFootprint.TwoByTwo);
```

The agent exposes movement state and snapshots through the movement simulation:

```csharp
agent.State
agent.IsMoving
agent.CurrentTile
agent.FromTile
agent.ToTile
agent.Progress
agent.ActivePath
```

## Unity mapping

`IGridWorldMapper` converts between logical tile coordinates and Unity world positions.

```csharp
Vector3 world =
    mapper.TileToWorld(
        coordinate);

TileCoordinate tile =
    mapper.WorldToTile(
        world);
```

`SquareGridWorldMapper` supports the configured Unity plane and optional elevation.

For an XZ world:

```text
logical X → world X
logical Y → world Z
elevation → world Y
```

## Walls

`TileWall` is a Unity-facing representation of one traversal boundary.

A wall registers itself with:

```csharp
TileWorld.Traversal
```

and visually draws at the boundary between the two tiles.

The wall does not contain pathfinding logic. It only authoritatively registers the blocked boundary.

## Input

For manual testing, the Unity project includes click-to-move controllers that:

1. raycast into the world
2. convert the hit point to a tile coordinate
3. ask the `TileAgent` to move there

For elevated XZ terrain, the 3D click controller uses a standard Unity `Physics.Raycast`.

## Debugging and gizmos

The Unity layer includes debug visualization for:

- grid boundaries
- tile coordinates/states
- agent footprints
- traversal walls
- elevated tile positions

This is intended to make navigation problems visible before debugging the pathfinding code itself.

## Testing

The project uses NUnit tests across both Core and Unity layers.

The test suite covers:

### Core

- coordinate construction/equality/operators
- distance calculations
- directions
- grid construction and bounds
- neighbor generation
- movement costs
- heuristics
- priority queue behavior
- A* paths
- occupancy
- footprints
- corner cutting
- goal resolution
- traversal boundaries
- elevation
- movement-rule composition

### Unity

- elevation assets
- runtime elevation maps
- world mapping
- Unity-facing integration

Run the full test suite after changing any of the core navigation abstractions.

## Design goals

The framework is intentionally built around composition.

A basic flat game can remain simple:

```text
SquareGrid
    +
DefaultMovementRule
    +
AStar
```

A more complex game can add:

```text
Occupancy
Traversal walls
Agent footprints
Elevation
Specialized movement rules
```

without forcing those concerns into `AStarPathfinder` itself.

The intended direction is to keep the pathfinder generic while moving game-specific spatial rules into composable services.

## Current limitations

The current system is primarily a 2D logical tile framework with optional elevation.

It is **not** currently a general 3D voxel/pathfinding system.

Elevation represents height over a 2D tile map rather than independent `(X,Y,Z)` voxel coordinates.

The current footprint model is also planar rather than volumetric.

## Development philosophy

The framework favors:

- small abstractions
- explicit ownership
- composition over large multipurpose classes
- deterministic runtime state
- testable Core code
- thin Unity-facing adapters
- avoiding Unity dependencies in Core
- adding features only when the underlying behavior is covered by tests

The Core layer should remain usable independently of Unity wherever possible.