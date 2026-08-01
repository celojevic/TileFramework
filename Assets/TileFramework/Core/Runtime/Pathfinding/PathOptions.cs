namespace TileFramework.Core.Pathfinding
{
    public sealed class PathOptions
    {
        /// <summary>
        /// Maximum number of nodes that may be searched.
        /// -1 means unlimited.
        /// </summary>
        public int MaxIterations { get;  } = -1;

        /// <summary>
        /// Whether a partial path should be returned if the goal is unreachable.
        /// </summary>
        public bool AllowPartialPath { get;  }

        /// <summary>
        /// Whether diagonal movement is allowed.
        /// </summary>
        public bool AllowDiagonalMovement { get;  }

        /// <summary>
        /// Whether diagonal corner cutting is allowed.
        /// </summary>
        public bool AllowCornerCutting { get;  }
    }
}