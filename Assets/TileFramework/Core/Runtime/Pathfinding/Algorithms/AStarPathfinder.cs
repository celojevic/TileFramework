using System.Collections.Generic;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class AStarPathfinder<TNode> : 
        IPathfinder<TNode>
        where TNode : IGridNode
    {
        // Past this many one-way hops the per-node cost of considering
        // every link outweighs what the estimate saves, so the search
        // falls back to no estimate (Dijkstra).
        private const int MaxHeuristicLinks = 32;

        private readonly List<TileCoordinate> _linkEntries = new List<TileCoordinate>();
        private readonly List<TileCoordinate> _linkExits = new List<TileCoordinate>();
        private readonly List<float> _linkCosts = new List<float>();

        // Cheapest possible cost from each link's exit to the goal.
        private readonly List<float> _linkRemaining = new List<float>();

        // Grids up to this many tiles keep one reusable node per tile
        // in a flat array. Larger grids fall back to a dictionary so an
        // occasional search does not pin a huge array in memory.
        private const int MaxDenseTiles = 1 << 20;

        private readonly List<TNode> _neighbors = new List<TNode>(8);
        private readonly PriorityQueue<PathNode> _open = new PriorityQueue<PathNode>();

        private readonly Dictionary<TileCoordinate, PathNode> _sparseNodes =
            new Dictionary<TileCoordinate, PathNode>();

        private PathNode[] _nodes;
        private int[] _stamps;
        private int _searchId;
        private bool _dense;
        private int _minX;
        private int _minY;
        private int _width;

        private HeuristicType _heuristic;
        private float _heuristicScale;
        private TileCoordinate _heuristicGoal;
        private bool _heuristicEnabled;

        /// <remarks>
        /// A pathfinder keeps working state between calls, so use one
        /// instance per thread.
        /// </remarks>
        public Path FindPath(PathRequest<TNode> request)
        {
            IGrid<TNode> grid = request.Grid;

            if (!grid.Contains(request.Start) ||
                !grid.Contains(request.Goal))
            {
                return FailedPath();
            }
            
            if (request.FootprintValidator != null)
            {
                if (!request.FootprintValidator.CanOccupy(
                        grid,
                        request.Occupancy,
                        request.Start,
                        request.Footprint,
                        request.TraversalMap))
                {
                    return FailedPath();
                }


                if (!request.FootprintValidator.CanOccupy(
                        grid,
                        request.Occupancy,
                        request.Goal,
                        request.Footprint,
                        request.TraversalMap))
                {
                    return FailedPath();
                }
            }

            List<TNode> neighbors = _neighbors;
            PriorityQueue<PathNode> open = _open;

            open.Clear();

            BeginSearch(grid.Bounds);

            // Search in the grid's own coordinates, so a request made on
            // a different layer (Z) still reaches its goal.
            TileCoordinate start =
                grid.GetNode(request.Start).Coordinate;

            TileCoordinate goal =
                grid.GetNode(request.Goal).Coordinate;

            PathNode startNode = GetNode(start);

            float heuristicScale =
                System.Math.Max(
                    0f,
                    request.HeuristicScale);

            startNode.G = 0f;
            PrepareHeuristic(
                request,
                goal,
                heuristicScale);

            startNode.H = Estimate(start);

            open.Enqueue(startNode, startNode.F);

            int maxIterations =
                request.Options?.MaxIterations ?? -1;

            bool allowPartial =
                request.Options?.AllowPartialPath ?? false;

            int iterations = 0;

            // Expanded node nearest the goal, for a partial path.
            PathNode nearest = null;
            float nearestDistance = float.PositiveInfinity;

            while (open.Count > 0)
            {
                PathNode current = open.Dequeue();

                if (current.Coordinate == goal)
                {
                    return BuildPath(current, false);
                }

                if (maxIterations >= 0 &&
                    iterations >= maxIterations)
                {
                    break;
                }

                iterations++;

                if (allowPartial)
                {
                    float distance =
                        HeuristicResolver.Calculate(
                            request.Heuristic,
                            current.Coordinate,
                            goal);

                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearest = current;
                    }
                }

                current.Closed = true;

                TNode currentGridNode = grid.GetNode(current.Coordinate);

                grid.GetNeighbors(
                    currentGridNode,
                    neighbors);

                for (int n = 0; n < neighbors.Count; n++)
                {
                    TNode neighbor = neighbors[n];

                    if (request.FootprintValidator != null &&
                        !request.FootprintValidator.CanMove(
                            grid,
                            request.Occupancy,
                            request.TraversalMap,
                            current.Coordinate,
                            neighbor.Coordinate,
                            request.Footprint))
                    {
                        continue;
                    }


                    if (!CanTraverse(
                            request,
                            currentGridNode,
                            neighbor))
                    {
                        continue;
                    }


                    PathNode neighborNode =
                        GetNode(neighbor.Coordinate);


                    if (neighborNode.Closed)
                        continue;


                    float newCost =
                        current.G +
                        request.MovementRule.GetCost(
                            currentGridNode,
                            neighbor);


                    if (newCost >= neighborNode.G)
                        continue;


                    neighborNode.Parent = current;
                    neighborNode.G = newCost;
                    neighborNode.H =
                        Estimate(neighbor.Coordinate);


                    if (open.Contains(neighborNode))
                    {
                        open.TryUpdatePriority(
                            neighborNode,
                            neighborNode.F);
                    }
                    else
                    {
                        open.Enqueue(
                            neighborNode,
                            neighborNode.F);
                    }
                }
                
                
                if (request.PathLinks != null)
                {
                    IReadOnlyList<IPathLink> links =
                        request.PathLinks.GetLinks(
                            current.Coordinate);

                    for (int i = 0;
                         i < links.Count;
                         i++)
                    {
                        IPathLink link =
                            links[i];

                        if (!link.CanTraverse)
                            continue;

                        TileCoordinate destination;

                        if (link.From ==
                            current.Coordinate)
                        {
                            destination =
                                link.To;
                        }
                        else
                        {
                            destination =
                                link.From;
                        }

                        if (!grid.TryGetNode(
                                destination,
                                out TNode linkedNode))
                        {
                            continue;
                        }

                        destination =
                            linkedNode.Coordinate;

                        if (request.FootprintValidator != null)
                        {
                            if (!request.FootprintValidator.CanOccupy(
                                    grid,
                                    request.Occupancy,
                                    destination,
                                    request.Footprint,
                                    request.TraversalMap))
                            {
                                continue;
                            }
                        }
                        else if (!linkedNode.Walkable ||
                                 (request.Occupancy != null &&
                                  request.Occupancy.IsOccupied(destination)))
                        {
                            continue;
                        }

                        PathNode linkNode =
                            GetNode(destination);

                        if (linkNode.Closed)
                            continue;

                        float newCost =
                            current.G +
                            link.Cost;

                        if (newCost >= linkNode.G)
                            continue;

                        linkNode.Parent = current;

                        linkNode.G = newCost;

                        linkNode.H = Estimate(destination);

                        if (open.Contains(linkNode))
                        {
                            open.TryUpdatePriority(
                                linkNode,
                                linkNode.F);
                        }
                        else
                        {
                            open.Enqueue(
                                linkNode,
                                linkNode.F);
                        }
                    }
                }
            }

            if (nearest != null &&
                nearest != startNode)
            {
                return BuildPath(nearest, true);
            }

            return FailedPath();
        }

        /// <summary>
        /// Applies the movement rule to every tile of the footprint, not
        /// just the anchor, so rules such as elevation cannot be bypassed
        /// by the part of a large agent that is not on the anchor tile.
        /// </summary>
        private static bool CanTraverse(
            PathRequest<TNode> request,
            TNode from,
            TNode to)
        {
            GridFootprint footprint =
                request.Footprint;

            if (footprint.Width <= 1 &&
                footprint.Height <= 1)
            {
                return request.MovementRule.CanTraverse(
                    from,
                    to,
                    request.Occupancy);
            }

            for (int y = 0; y < footprint.Height; y++)
            {
                for (int x = 0; x < footprint.Width; x++)
                {
                    if (!request.Grid.TryGetNode(
                            from.Coordinate.Offset(x, y),
                            out TNode fromTile) ||
                        !request.Grid.TryGetNode(
                            to.Coordinate.Offset(x, y),
                            out TNode toTile))
                    {
                        return false;
                    }

                    if (!request.MovementRule.CanTraverse(
                            fromTile,
                            toTile,
                            request.Occupancy))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Sets up the distance estimate for one search.
        /// </summary>
        /// <remarks>
        /// A link can beat the straight-line distance, so the plain
        /// heuristic is too high as soon as links exist. Rather than
        /// dropping the estimate, each link is treated as a shortcut:
        /// the estimate becomes the cheapest of going straight to the
        /// goal or going to any link, crossing it, and continuing from
        /// its far end (possibly through further links).
        /// </remarks>
        private void PrepareHeuristic(
            PathRequest<TNode> request,
            TileCoordinate goal,
            float scale)
        {
            _heuristic = request.Heuristic;
            _heuristicScale = scale;
            _heuristicGoal = goal;
            _heuristicEnabled = true;

            _linkEntries.Clear();
            _linkExits.Clear();
            _linkCosts.Clear();
            _linkRemaining.Clear();

            if (request.PathLinks == null)
                return;

            IReadOnlyList<IPathLink> links =
                request.PathLinks.AllLinks;

            for (int i = 0; i < links.Count; i++)
            {
                IPathLink link = links[i];

                if (!link.CanTraverse)
                    continue;

                AddHop(link.From, link.To, link.Cost);

                if (link.IsBidirectional)
                    AddHop(link.To, link.From, link.Cost);
            }

            if (_linkEntries.Count > MaxHeuristicLinks)
            {
                _heuristicEnabled = false;
                _linkEntries.Clear();
                return;
            }

            // Relax until stable: the best continuation from one link's
            // exit may itself run through another link.
            bool changed = true;

            for (int pass = 0;
                 changed && pass < _linkEntries.Count;
                 pass++)
            {
                changed = false;

                for (int i = 0; i < _linkEntries.Count; i++)
                {
                    for (int j = 0; j < _linkEntries.Count; j++)
                    {
                        float through =
                            Distance(_linkExits[i], _linkEntries[j]) +
                            _linkCosts[j] +
                            _linkRemaining[j];

                        if (through < _linkRemaining[i])
                        {
                            _linkRemaining[i] = through;
                            changed = true;
                        }
                    }
                }
            }
        }

        private void AddHop(
            TileCoordinate entry,
            TileCoordinate exit,
            float cost)
        {
            _linkEntries.Add(entry);
            _linkExits.Add(exit);
            _linkCosts.Add(cost);
            _linkRemaining.Add(Distance(exit, _heuristicGoal));
        }

        private float Distance(
            TileCoordinate from,
            TileCoordinate to)
        {
            return _heuristicScale *
                   HeuristicResolver.Calculate(
                       _heuristic,
                       from,
                       to);
        }

        private float Estimate(
            TileCoordinate from)
        {
            if (!_heuristicEnabled)
                return 0f;

            float best =
                Distance(from, _heuristicGoal);

            for (int i = 0; i < _linkEntries.Count; i++)
            {
                float through =
                    Distance(from, _linkEntries[i]) +
                    _linkCosts[i] +
                    _linkRemaining[i];

                if (through < best)
                    best = through;
            }

            return best;
        }

        /// <summary>
        /// Points the node storage at this search's grid and invalidates
        /// everything the previous search left behind.
        /// </summary>
        private void BeginSearch(
            GridBounds bounds)
        {
            long tileCount =
                (long)bounds.Width * bounds.Height;

            _dense =
                tileCount > 0 &&
                tileCount <= MaxDenseTiles;

            if (!_dense)
            {
                _sparseNodes.Clear();
                return;
            }

            if (_nodes == null ||
                _nodes.Length != tileCount ||
                _minX != bounds.Min.X ||
                _minY != bounds.Min.Y ||
                _width != bounds.Width)
            {
                _nodes = new PathNode[tileCount];
                _stamps = new int[tileCount];
                _searchId = 0;

                _minX = bounds.Min.X;
                _minY = bounds.Min.Y;
                _width = bounds.Width;
            }

            // A node belongs to this search only if its stamp matches,
            // so nothing has to be cleared between searches.
            _searchId++;

            if (_searchId == int.MaxValue)
            {
                System.Array.Clear(_stamps, 0, _stamps.Length);
                _searchId = 1;
            }
        }

        private PathNode GetNode(
            TileCoordinate coordinate)
        {
            if (!_dense)
            {
                if (!_sparseNodes.TryGetValue(coordinate, out PathNode sparse))
                {
                    sparse = new PathNode(coordinate);
                    _sparseNodes.Add(coordinate, sparse);
                }

                return sparse;
            }

            int index =
                (coordinate.Y - _minY) * _width +
                (coordinate.X - _minX);

            PathNode node = _nodes[index];

            if (node == null)
            {
                node = new PathNode(coordinate);
                _nodes[index] = node;
                _stamps[index] = _searchId;
            }
            else if (_stamps[index] != _searchId)
            {
                node.Reset();
                _stamps[index] = _searchId;
            }

            return node;
        }

        private static Path BuildPath(
            PathNode endNode,
            bool isPartial)
        {
            List<TileCoordinate> result = new List<TileCoordinate>();

            PathNode current = endNode;

            while (current != null)
            {
                result.Add(current.Coordinate);
                current = current.Parent;
            }

            result.Reverse();

            return new Path(
                result,
                true,
                endNode.G,
                isPartial);
        }

        private static Path FailedPath()
        {
            return new Path(
                new List<TileCoordinate>(),
                false,
                0f);
        }
    }
}