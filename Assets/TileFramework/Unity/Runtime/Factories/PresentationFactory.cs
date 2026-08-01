using UnityEngine;
using TileFramework.Unity.Mapping;
using TileFramework.Unity.Presentation;

namespace TileFramework.Unity.Factories
{
    public sealed class PresentationFactory
    {
        public IMovementPresenter Create(
            Transform target,
            IGridWorldMapper mapper)
        {
            IMovementInterpolator interpolator =
                new LinearMovementInterpolator(
                    mapper);


            return new TransformMovementPresenter(
                target,
                interpolator);
        }
    }
}