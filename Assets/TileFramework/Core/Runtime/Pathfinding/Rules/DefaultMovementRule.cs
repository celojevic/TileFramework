using TileFramework.Core.Grid;

namespace TileFramework.Core.Pathfinding
{
    /// <summary>
    /// Default movement implementation that respects Walkable and Cost.
    /// </summary>
    public sealed class DefaultMovementRule<TNode> : IMovementRule<TNode>
        where TNode : IGridNode
    {
        public bool CanTraverse(TNode from, TNode to)
        {
            return to.Walkable;
        }

        public float GetCost(TNode from, TNode to)
        {
            return to.Cost;
        }
    }
}