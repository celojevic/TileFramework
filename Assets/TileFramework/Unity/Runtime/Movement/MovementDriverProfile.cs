using TileFramework.Core.Movement;
using TileFramework.Unity.Installation;
using UnityEngine;

namespace TileFramework.Unity.Movement
{
    public abstract class MovementDriverProfile :
        ScriptableObject
    {
        public abstract IMovementDriver Create(
            TileAgent agent,
            TileWorld world,
            TileAgentSettings settings);
    }
}