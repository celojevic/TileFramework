using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{

    public static class HeuristicResolver
    {
        public static float Calculate(
            HeuristicType type,
            TileCoordinate current,
            TileCoordinate goal)
        {
            switch (type)
            {
                case HeuristicType.Euclidean:
                    return Heuristic.Euclidean(current, goal);

                case HeuristicType.Chebyshev:
                    return Heuristic.Chebyshev(current, goal);

                case HeuristicType.Octile:
                    return Heuristic.Octile(current, goal);

                default:
                    return Heuristic.Manhattan(current, goal);
            }
        }
    }

}