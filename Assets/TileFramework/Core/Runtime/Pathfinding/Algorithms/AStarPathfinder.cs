using System.Collections.Generic;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class AStarPathfinder<TNode> : IPathfinder<TNode>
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
                        request.Footprint))
                {
                    return FailedPath();
                }


                if (!request.FootprintValidator.CanOccupy(
                        grid,
                        request.Occupancy,
                        request.Goal,
                        request.Footprint))
                {
                    return FailedPath();
                }
            }
            
            if (request.Occupancy != null)
            {
                if (request.Occupancy.IsOccupied(request.Start) ||
                    request.Occupancy.IsOccupied(request.Goal))
                {
                    return FailedPath();
                }
            }

            PriorityQueue<PathNode> open = new PriorityQueue<PathNode>();
            Dictionary<TileCoordinate, PathNode> nodes = new Dictionary<TileCoordinate, PathNode>();

            PathNode startNode = GetNode(nodes, request.Start);

            startNode.G = 0f;
            startNode.H = HeuristicResolver.Calculate(
                request.Heuristic,
                request.Start,
                request.Goal);

            open.Enqueue(startNode, startNode.F);

            while (open.Count > 0)
            {
                PathNode current = open.Dequeue();

                if (current.Coordinate == request.Goal)
                {
                    return BuildPath(current);
                }

                current.Closed = true;

                TNode currentGridNode = grid.GetNode(current.Coordinate);

                IReadOnlyList<TNode> neighbors = grid.GetNeighbors(current.Coordinate);
               
                
                foreach (TNode neighbor in neighbors)
                {
                    
                    if (request.FootprintValidator != null &&
                        !request.FootprintValidator.CanOccupy(
                            grid,
                            request.Occupancy,
                            neighbor.Coordinate,
                            request.Footprint))
                    {
                        continue;
                    }
                    
                    if (request.Occupancy != null &&
                        request.Occupancy.IsOccupied(
                            neighbor.Coordinate))
                    {
                        continue;
                    }
                    
                    if (!request.MovementRule.CanTraverse(
                            currentGridNode,
                            neighbor,
                            request.Occupancy))
                    {
                        continue;
                    }


                    if (!request.MovementRule.CanMoveDiagonal(
                            grid,
                            request.Occupancy,
                            currentGridNode,
                            neighbor))
                    {
                        continue;
                    }

                    PathNode neighborNode = GetNode(
                        nodes,
                        neighbor.Coordinate);

                    if (neighborNode.Closed)
                        continue;

                    float newCost =
                        current.G +
                        request.MovementRule.GetCost(currentGridNode, neighbor);
                    
                    if (newCost >= neighborNode.G)
                        continue;

                    neighborNode.Parent = current;
                    neighborNode.G = newCost;
                    neighborNode.H = HeuristicResolver.Calculate(
                        request.Heuristic,
                        neighbor.Coordinate,
                        request.Goal
                    );
                    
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
            }

            return FailedPath();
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