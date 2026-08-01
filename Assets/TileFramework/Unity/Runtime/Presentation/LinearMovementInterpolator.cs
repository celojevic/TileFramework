using UnityEngine;
using TileFramework.Core.Movement;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity.Presentation
{
    public sealed class LinearMovementInterpolator :
        IMovementInterpolator
    {
        private readonly IGridWorldMapper mapper;


        public LinearMovementInterpolator(
            IGridWorldMapper mapper)
        {
            this.mapper = mapper;
        }


        public Vector3 Evaluate(
            MovementSnapshot snapshot)
        {
            Vector3 from =
                mapper.TileToWorld(
                    snapshot.FromTile);


            Vector3 to =
                mapper.TileToWorld(
                    snapshot.ToTile);


            return Vector3.Lerp(
                from,
                to,
                snapshot.Progress);
        }
    }
}