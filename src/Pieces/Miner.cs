namespace Advance
{
    /// <summary>
    /// The Miner, which moves any number of squares in the 4 cardinal directions, and is the only piece that can capture
    /// walls.
    /// </summary>
    internal class Miner : Piece
    {
        /// <summary>
        /// The directions the Miner moves in, as (x, y) steps.
        /// </summary>
        private static readonly (int X, int Y)[] Directions = { (0, -1), (0, 1), (-1, 0), (1, 0) };

        /// <summary>
        /// Creates a new Miner.
        /// </summary>
        /// <param name="color">The color of the Miner.</param>
        internal Miner(PieceColor color) : base(color)
        {
        }

        /// <inheritdoc/>
        internal override char Symbol => 'M';

        /// <inheritdoc/>
        internal override int MaterialValue => 4;

        /// <summary>
        /// Adds the moves and captures along each cardinal direction.
        /// </summary>
        /// <param name="board">The board the Miner is on.</param>
        /// <param name="pos">The position of the Miner.</param>
        protected override void AddMoves(Board board, int pos)
        {
            foreach ((int offsetX, int offsetY) in Directions)
                AddLineMoves(board, pos, offsetX, offsetY, true);
        }

        /// <summary>
        /// Checks if the Miner can capture a piece. Unlike other pieces, the Miner can also capture walls.
        /// </summary>
        /// <param name="target">The piece to capture.</param>
        /// <returns>True if the target is an enemy piece or a wall, false otherwise.</returns>
        protected override bool CanCapture(Piece target)
        {
            return target.Color != Color;
        }
    }
}
