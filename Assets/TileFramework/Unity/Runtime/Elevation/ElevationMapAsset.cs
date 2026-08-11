using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Unity.Mapping
{
    [CreateAssetMenu(
        fileName = "ElevationMap",
        menuName = "TileFramework/Elevation Map")]
    public sealed class ElevationMapAsset :
        ScriptableObject
    {
        [SerializeField]
        private int _width = 10;

        [SerializeField]
        private int _height = 10;

        [SerializeField]
        private int[] _heights;


        public int Width =>
            _width;

        public int Height =>
            _height;


        public int GetHeight(
            int x,
            int y)
        {
            if (x < 0 ||
                x >= _width ||
                y < 0 ||
                y >= _height)
            {
                return 0;
            }

            EnsureHeightArray();

            return _heights[
                y * _width + x];
        }


        public void SetHeight(
            int x,
            int y,
            int height)
        {
            if (x < 0 ||
                x >= _width ||
                y < 0 ||
                y >= _height)
            {
                throw new System.ArgumentOutOfRangeException();
            }

            EnsureHeightArray();

            _heights[
                y * _width + x] = height;
        }


        public IElevationMap CreateRuntime()
        {
            EnsureHeightArray();

            return new RuntimeElevationMap(
                _width,
                _height,
                _heights);
        }


        private void EnsureHeightArray()
        {
            int requiredLength =
                _width * _height;

            if (_heights == null ||
                _heights.Length != requiredLength)
            {
                int[] resized =
                    new int[requiredLength];

                if (_heights != null)
                {
                    System.Array.Copy(
                        _heights,
                        resized,
                        System.Math.Min(
                            _heights.Length,
                            resized.Length));
                }

                _heights = resized;
            }
        }
        
        
        private void OnValidate()
        {
            _width = Mathf.Max(1, _width);
            _height = Mathf.Max(1, _height);

            EnsureHeightArray();
        }


        private sealed class RuntimeElevationMap :
            IElevationMap
        {
            private readonly int _width;
            private readonly int _height;
            private readonly int[] _heights;


            public RuntimeElevationMap(
                int width,
                int height,
                int[] heights)
            {
                _width = width;
                _height = height;

                _heights =
                    heights != null
                        ? (int[])heights.Clone()
                        : new int[width * height];
            }


            public int GetHeight(
                TileCoordinate coordinate)
            {
                if (coordinate.X < 0 ||
                    coordinate.X >= _width ||
                    coordinate.Y < 0 ||
                    coordinate.Y >= _height)
                {
                    return 0;
                }

                return _heights[
                    coordinate.Y * _width +
                    coordinate.X];
            }
        }
    }
}