using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Unity
{
    public sealed class TileWorldInstaller :
        MonoBehaviour
    {
        [SerializeField]
        private TileWorld world;


        [SerializeField]
        private int width = 10;


        [SerializeField]
        private int height = 10;


        [SerializeField]
        private HeuristicType heuristic =
            HeuristicType.Manhattan;


        private void Awake()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(
                        width,
                        height));


            DefaultMovementRule<GridNode> movementRule =
                new DefaultMovementRule<GridNode>();


            AStarPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();


            AStarPathService<GridNode> pathService =
                new AStarPathService<GridNode>(
                    grid,
                    pathfinder,
                    heuristic,
                    movementRule);


            world.Initialize(
                grid,
                pathService);
        }
    }
}