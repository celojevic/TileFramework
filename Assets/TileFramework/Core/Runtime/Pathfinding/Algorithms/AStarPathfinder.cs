using System.Collections.Generic;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class AStarPathfinder<TNode> : 
        IPathfinder<TNode>
        where TNode : IGridNode
    {
        
        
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
            startNode.H =
                request.PathLinks != null
                    ? 0f
                    : heuristicScale *
                      HeuristicResolver.Calculate(
                          request.Heuristic,
                          start,
                          goal);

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
                        request.PathLinks != null
                            ? 0f
                            : heuristicScale *
                              HeuristicResolver.Calculate(
                                  request.Heuristic,
                                  neighbor.Coordinate,
                                  goal);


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

                        linkNode.H = 0f;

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