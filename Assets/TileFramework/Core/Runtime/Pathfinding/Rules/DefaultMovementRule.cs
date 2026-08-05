using TileFramework.Core.Grid;

namespace TileFramework.Core.Pathfinding
{
    /// <summary>
    /// Default movement implementation that respects Walkable and Cost.
    /// </summary>
    public sealed class DefaultMovementRule<TNode> :
        IMovementRule<TNode>
        where TNode : IGridNode
    {
        private const float DiagonalCost =
            1.41421356237f;


        public bool CanTraverse(
            TNode from,
            TNode to)
        {
            return to.Walkable;
        }


        public float GetCost(
            TNode from,
            TNode to)
        {
            int dx =
                System.Math.Abs(
                    to.Coordinate.X -
                    from.Coordinate.X);

            int dy =
                System.Math.Abs(
                    to.Coordinate.Y -
                    from.Coordinate.Y);

            float multiplier =
                dx != 0 && dy != 0
                    ? DiagonalCost
                    : 1f;

            return to.Cost * multiplier;
        }
    }
}