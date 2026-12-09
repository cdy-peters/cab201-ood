namespace Advance
{
    /// <summary>
    /// The Sentinel, which moves like a Knight in chess and protects friendly pieces on the 4 squares in the cardinal
    /// directions from being captured.
    /// </summary>
    internal class Sentinel : Piece
    {
        /// <summary>
        /// The offsets of the squares the Sentinel can jump to, as (x, y) pairs.
        /// </summary>
        private static readonly (int X, int Y)[] JumpOffsets =
            { (-1, -2), (1, -2), (-2, -1), (2, -1), (-2, 1), (2, 1), (-1, 2), (1, 2) };

        /// <summary>
        /// Creates a new Sentinel.
        /// </summary>
        /// <param name="color">The color of the Sentinel.</param>
        internal Sentinel(PieceColor color) : base(color)
        {
        }

        /// <inheritdoc/>
        internal override char Symbol => 'S';

        /// <inheritdoc/>
        internal override int MaterialValue => 5;

        /// <summary>
        /// Adds the moves and captures on each square the Sentinel can jump to. The board checks the Sentinel's protection when
        /// other pieces capture.
        /// </summary>
        /// <param name="board">The board the Sentinel is on.</param>
        /// <param name="pos">The position of the Sentinel.</param>
        protected override void AddMoves(Board board, int pos)
        {
            foreach ((int offsetX, int offsetY) in JumpOffsets)
            {
                int destPos = Board.Offset(pos, offsetX, offsetY);
                if (destPos != -1)
                    AddMoveOrCapture(board, destPos);
            }
        }
    }
}
