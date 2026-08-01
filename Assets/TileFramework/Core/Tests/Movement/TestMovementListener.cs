using System.Collections.Generic;
using TileFramework.Core.Math;

namespace TileFramework.Tests.Movement
{
    public class TestMovementListener :
        TileFramework.Core.Movement.IMovementListener
    {
        public List<TileFramework.Core.Movement.MovementEvent> Events =
            new List<TileFramework.Core.Movement.MovementEvent>();

        public void OnMovementEvent(
            TileFramework.Core.Movement.MovementEvent movementEvent,
            TileCoordinate tile)
        {
            Events.Add(movementEvent);
        }
    }
}