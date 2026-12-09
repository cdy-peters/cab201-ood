namespace Advance
{
    /// <summary>
    /// The Dragon, which moves any number of squares in the 8 directions, but cannot capture an adjoining piece.
    /// </summary>
    internal class Dragon : Piece
    {
        /// <summary>
        /// The directions the Dragon moves in, as (x, y) steps.
        /// </summary>
        private static readonly (int X, int Y)[] Directions =
            { (0, -1), (0, 1), (-1, 0), (1, 0), (-1, -1), (1, -1), (-1, 1), (1, 1) };

        /// <summary>
        /// Creates a new Dragon.
        /// </summary>
        /// <param name="color">The color of the Dragon.</param>
        internal Dragon(PieceColor color) : base(color)
        {
        }

        /// <inheritdoc/>
        internal override char Symbol => 'D';

        /// <inheritdoc/>
        internal override int MaterialValue => 7;

        /// <summary>
        /// Adds the moves along each direction, with captures on every square except the adjoining one.
        /// </summary>
        /// <param name="board">The board the Dragon is on.</param>
        /// <param name="pos">The position of the Dragon.</param>
        protected override void AddMoves(Board board, int pos)
        {
            foreach ((int offsetX, int offsetY) in Directions)
                AddLineMoves(board, pos, offsetX, offsetY, false);
        }
    }
}
