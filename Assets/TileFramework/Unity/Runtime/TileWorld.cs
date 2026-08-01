using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Movement;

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
            IPathService pathService)
        {
            Grid = grid;
            PathService = pathService;
        }
    }
}