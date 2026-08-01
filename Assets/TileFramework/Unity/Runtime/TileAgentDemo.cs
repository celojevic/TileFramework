using System.Collections.Generic;
using UnityEngine;

using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Unity.Testing
{
    public sealed class TileAgentDemo :
        MonoBehaviour
    {
        [SerializeField]
        private TileAgent agent;


        private void Start()
        {
            agent.Move(
                new MovementRequest
                {
                    Path =
                        new Path(
                            new List<TileCoordinate>
                            {
                                new TileCoordinate(0,0),
                                new TileCoordinate(1,0),
                                new TileCoordinate(2,0)
                            },
                            true,
                            1)
                });
        }
    }
}