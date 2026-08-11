using System;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class StepElevationMovementRule :
        IElevationMovementRule
    {
        private readonly int _maxStep;


        public StepElevationMovementRule(
            int maxStep = 1)
        {
            if (maxStep < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxStep));
            }

            _maxStep = maxStep;
        }


        public bool CanTraverse(
            IElevationMap elevation,
            TileCoordinate from,
            TileCoordinate to)
        {
            int fromHeight =
                elevation.GetHeight(from);

            int toHeight =
                elevation.GetHeight(to);

            return System.Math.Abs(
                       toHeight - fromHeight)
                   <= _maxStep;
        }
    }
}