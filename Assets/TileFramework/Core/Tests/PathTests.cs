using System;
using System.Collections.Generic;
using NUnit.Framework;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public class PathTests
    {
        [Test]
        public void Constructor_StoresNodes()
        {
            var nodes = new List<TileCoordinate>
            {
                new(0,0),
                new(1,0),
                new(2,0)
            };

            var path =
                new Path(nodes, true, 2);

            Assert.AreEqual(3, path.Length);
        }


        [Test]
        public void Start_ReturnsFirstNode()
        {
            var path =
                new Path(
                    new[]
                    {
                        new TileCoordinate(1,1),
                        new TileCoordinate(2,1)
                    },
                    true,
                    1);

            Assert.AreEqual(
                new TileCoordinate(1,1),
                path.Start);
        }


        [Test]
        public void End_ReturnsLastNode()
        {
            var path =
                new Path(
                    new[]
                    {
                        new TileCoordinate(1,1),
                        new TileCoordinate(2,1)
                    },
                    true,
                    1);

            Assert.AreEqual(
                new TileCoordinate(2,1),
                path.End);
        }


        [Test]
        public void EmptyPath_StartThrows()
        {
            var path =
                new Path(
                    Array.Empty<TileCoordinate>(),
                    false,
                    0);

            Assert.Throws<InvalidOperationException>(() =>
            {
                var value = path.Start;
            });
        }
    }
}