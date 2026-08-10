namespace TileFramework.Core.Grid
{
    public readonly struct GridFootprint
    {
        public int Width { get; }

        public int Height { get; }


        public GridFootprint(
            int width,
            int height)
        {
            if (width <= 0)
                throw new System.ArgumentOutOfRangeException(
                    nameof(width));

            if (height <= 0)
                throw new System.ArgumentOutOfRangeException(
                    nameof(height));


            Width = width;
            Height = height;
        }


        public static GridFootprint OneByOne =>
            new GridFootprint(1, 1);


        public static GridFootprint TwoByTwo =>
            new GridFootprint(2, 2);
    }
}