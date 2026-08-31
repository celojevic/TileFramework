using System.Linq;
using NUnit.Framework;

using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public sealed class PathLinkMapTests
    {
        [Test]
        public void Add_MakesLinkAvailableFromStart()
        {
            PathLinkMap map =
                new PathLinkMap();

            PathLink link =
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(5, 5),
                    2f,
                    false);

            map.Add(link);

            Assert.Contains(
                link,
                map.GetLinks(
                    new TileCoordinate(0, 0)).ToList());
        }


        [Test]
        public void BidirectionalLink_IsAvailableFromBothEnds()
        {
            PathLinkMap map =
                new PathLinkMap();

            PathLink link =
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(5, 5));

            map.Add(link);

            Assert.Contains(
                link,
                map.GetLinks(
                    link.From).ToList());

            Assert.Contains(
                link,
                map.GetLinks(
                    link.To).ToList());
        }


        [Test]
        public void OneWayLink_IsOnlyAvailableFromStart()
        {
            PathLinkMap map =
                new PathLinkMap();

            PathLink link =
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(5, 5),
                    1f,
                    false);

            map.Add(link);

            Assert.Contains(
                link,
                map.GetLinks(
                    link.From).ToList());

            Assert.IsFalse(
                map.GetLinks(
                    link.To).Contains(
                        link));
        }


        [Test]
        public void Remove_RemovesLink()
        {
            PathLinkMap map =
                new PathLinkMap();

            PathLink link =
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(5, 5));

            map.Add(link);
            map.Remove(link);

            Assert.IsFalse(
                map.GetLinks(
                    link.From).Contains(
                        link));

            Assert.IsFalse(
                map.GetLinks(
                    link.To).Contains(
                        link));
        }
        
        [Test]
        public void DisabledLink_RemainsInMap()
        {
            PathLinkMap map =
                new PathLinkMap();

            PathLink link =
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(5, 5),
                    1f,
                    true,
                    false);

            map.Add(link);

            Assert.Contains(
                link,
                map.GetLinks(
                    new TileCoordinate(0, 0)).ToList());
        }
        
        
        
    }
}