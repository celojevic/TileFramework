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

        // Dimensions _heights is currently laid out for. They lag behind
        // _width/_height while a resize is pending, which is what lets
        // the resize keep every height on its own tile.
        [SerializeField, HideInInspector]
        private int _storedWidth;

        [SerializeField, HideInInspector]
        private int _storedHeight;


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


        /// <summary>
        /// Changes the map size, keeping the height of every tile that
        /// exists in both the old and the new size.
        /// </summary>
        public void Resize(
            int width,
            int height)
        {
            if (width < 1)
                throw new System.ArgumentOutOfRangeException(nameof(width));

            if (height < 1)
                throw new System.ArgumentOutOfRangeException(nameof(height));

            EnsureHeightArray();

            _width = width;
            _height = height;

            EnsureHeightArray();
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

            // Assets saved before the layout was tracked: a matching
            // length means the array already fits the current size.
            if (_storedWidth <= 0 || _storedHeight <= 0)
            {
                if (_heights != null &&
                    _heights.Length == requiredLength)
                {
                    _storedWidth = _width;
                    _storedHeight = _height;
                    return;
                }
            }

            if (_heights != null &&
                _heights.Length == requiredLength &&
                _storedWidth == _width &&
                _storedHeight == _height)
            {
                return;
            }

            int[] resized =
                new int[requiredLength];

            // Heights are stored row by row, so a width change shifts
            // every row. Copy tile by tile instead of copying the array.
            if (_heights != null &&
                _storedWidth > 0 &&
                _storedHeight > 0 &&
                _heights.Length == _storedWidth * _storedHeight)
            {
                int copyWidth =
                    System.Math.Min(_storedWidth, _width);

                int copyHeight =
                    System.Math.Min(_storedHeight, _height);

                for (int y = 0; y < copyHeight; y++)
                {
                    System.Array.Copy(
                        _heights,
                        y * _storedWidth,
                        resized,
                        y * _width,
                        copyWidth);
                }
            }

            _heights = resized;
            _storedWidth = _width;
            _storedHeight = _height;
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