namespace TileFramework.Core.Grid
{
    /// <summary>
    /// Implemented by grids that know a lower bound for the cost of
    /// entering any of their tiles.
    /// </summary>
    /// <remarks>
    /// Pathfinding scales its distance estimate by this value. Without
    /// it, tiles cheaper than 1 make the estimate too high and searches
    /// return paths that are not the cheapest.
    /// </remarks>
    public interface ICostBounds
    {
        /// <summary>
        /// A value no tile cost is below. It may be lower than the
        /// cheapest tile, but never higher.
        /// </summary>
        float MinimumCost { get; }
    }
}
