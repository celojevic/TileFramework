namespace TileFramework.Core.Grid
{
    
    /// <summary>
    /// Describes the rectangular footprint occupied by an entity
    /// on a tile grid.
    /// </summary>
    /// <remarks>
    /// The footprint anchor represents the tile at the minimum X/Y
    /// corner of the occupied rectangle.
    /// </remarks>
    public readonly struct GridFootprint
    {
        // default(GridFootprint) skips the constructor and leaves these
        // at zero. Reading that as one-by-one keeps an unset footprint
        // from occupying no tiles at all, which every check would pass.
        private readonly int _width;
        private readonly int _height;

        /// <summary>
        /// Gets the footprint width in tiles.
        /// </summary>
        public int Width => _width > 0 ? _width : 1;

        /// <summary>
        /// Gets the footprint height in tiles.
        /// </summary>
        public int Height => _height > 0 ? _height : 1;


        /// <summary>
        /// Creates a footprint with the specified dimensions.
        /// </summary>
        /// <param name="width">
        /// Width in tiles. Must be greater than zero.
        /// </param>
        /// <param name="height">
        /// Height in tiles. Must be greater than zero.
        /// </param>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Thrown when either dimension is less than one.
        /// </exception>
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


            _width = width;
            _height = height;
        }


        /// <summary>
        /// Gets a one-by-one footprint.
        /// </summary>
        public static GridFootprint OneByOne =>
            new GridFootprint(1, 1);


        /// <summary>
        /// Gets a two-by-two footprint.
        /// </summary>
        public static GridFootprint TwoByTwo =>
            new GridFootprint(2, 2);
        
        public override bool Equals(object obj)
        {
            return obj is GridFootprint other &&
                   Width == other.Width &&
                   Height == other.Height;
        }


        public override int GetHashCode()
        {
            unchecked
            {
                return (Width * 397) ^ Height;
            }
        }


        public static bool operator ==(
            GridFootprint left,
            GridFootprint right)
        {
            return left.Width == right.Width &&
                   left.Height == right.Height;
        }


        public static bool operator !=(
            GridFootprint left,
            GridFootprint right)
        {
            return !(left == right);
        }
    }
}