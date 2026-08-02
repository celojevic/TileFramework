using DG.Tweening;
using UnityEngine;

using TileFramework.Core.Movement;
using TileFramework.Unity.Installation;
using TileFramework.Unity.Movement;

namespace TileFramework.Unity.DOTween
{
    [CreateAssetMenu(
        menuName = "TileFramework/Movement/DOTween Driver")]
    public sealed class DOTweenMovementDriverProfile :
        MovementDriverProfile
    {
        
        [SerializeField]
        private Ease _ease = Ease.Linear;


        public Ease Ease =>
            _ease;
        
        public override IMovementDriver Create(
            TileAgent agent,
            TileWorld world,
            TileAgentSettings settings)
        {
            return new DOTweenMovementDriver(
                agent.transform,
                world.Mapper,
                settings.TilesPerSecond,
                _ease);
        }
    }
}