using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Unity
{
    public sealed class TileWorld :
        MonoBehaviour
    {
        public IGrid<GridNode> Grid
        {
            get;
            private set;
        }


        public IPathService PathService
        {
            get;
            private set;
        }


        public void Initialize(
            IGrid<GridNode> grid,
            IMovementRule<GridNode> movementRule,
            HeuristicType heuristic)
        {
            Grid = grid;


            IPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();


            PathService =
                new AStarPathService<GridNode>(
                    grid,
                    pathfinder,
                    heuristic,
                    movementRule);
        }
    }
}