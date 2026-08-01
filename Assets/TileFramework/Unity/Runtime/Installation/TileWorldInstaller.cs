using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;
using TileFramework.Core.Movement;

namespace TileFramework.Unity
{
    public sealed class TileWorldInstaller :
        MonoBehaviour
    {
        [SerializeField]
        private int width = 10;

        [SerializeField]
        private int height = 10;


        [SerializeField]
        private TileWorld world;


        private void Awake()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(
                        width,
                        height));


            IMovementRule<GridNode> movementRule =
                new DefaultMovementRule<GridNode>();


            world.Initialize(
                grid,
                movementRule,
                HeuristicType.Manhattan);
        }
    }
}