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

            List<TNode> neighbors = new List<TNode>(8);
            PriorityQueue<PathNode> open = new PriorityQueue<PathNode>();
            Dictionary<TileCoordinate, PathNode> nodes = new Dictionary<TileCoordinate, PathNode>();

            // Search in the grid's own coordinates, so a request made on
            // a different layer (Z) still reaches its goal.
            TileCoordinate start =
                grid.GetNode(request.Start).Coordinate;

            TileCoordinate goal =
                grid.GetNode(request.Goal).Coordinate;

            PathNode startNode = GetNode(nodes, start);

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

            while (open.Count > 0)
            {
                PathNode current = open.Dequeue();

                if (current.Coordinate == goal)
                {
                    return BuildPath(current);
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
                        GetNode(
                            nodes,
                            neighbor.Coordinate);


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
                            GetNode(
                                nodes,
                                destination);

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

        private static PathNode GetNode(
            Dictionary<TileCoordinate, PathNode> nodes,
            TileCoordinate coordinate)
        {
            PathNode node;

            if (!nodes.TryGetValue(coordinate, out node))
            {
                node = new PathNode(coordinate);
                nodes.Add(coordinate, node);
            }

            return node;
        }

        private static Path BuildPath(PathNode endNode)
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
                endNode.G);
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