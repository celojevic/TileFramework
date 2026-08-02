using System;
using UnityEngine;
using TileFramework.Unity.Mapping;
using TileFramework.Unity.Presentation;

namespace TileFramework.Unity.Factories
{
    public sealed class PresentationFactory
    {
        public IMovementPresenter Create(
            Transform target,
            IGridWorldMapper mapper,
            MovementInterpolatorProfile profile)
        {
            if (profile == null)
                throw new InvalidOperationException(
                    "No MovementInterpolatorProfile assigned.");

            IMovementInterpolator interpolator =
                profile.Create(mapper);

            return new TransformMovementPresenter(
                target,
                interpolator);
        }
    }
}