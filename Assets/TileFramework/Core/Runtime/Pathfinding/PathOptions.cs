namespace TileFramework.Core.Pathfinding
{
    /// <summary>
    /// Limits and fallbacks for a single search.
    /// </summary>
    /// <remarks>
    /// Whether diagonal movement and corner cutting are allowed is not an
    /// option here: the grid's neighbor mode and the footprint validator
    /// decide those.
    /// </remarks>
    public sealed class PathOptions
    {
        /// <summary>
        /// Maximum number of nodes that may be expanded before the search
        /// gives up. -1 means unlimited.
        /// </summary>
        /// <remarks>
        /// An unreachable goal otherwise makes the search visit every
        /// tile it can reach before failing.
        /// </remarks>
        public int MaxIterations { get; set; } = -1;

        /// <summary>
        /// Whether a path to the reachable tile nearest the goal should
        /// be returned when the goal itself cannot be reached. Such a
        /// path reports <see cref="Path.IsPartial"/>.
        /// </summary>
        public bool AllowPartialPath { get; set; }
    }
}
