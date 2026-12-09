namespace Advance
{
    /// <summary>
    /// A wall placed by a Builder. Walls belong to neither player, never move and can only be captured by a Miner.
    /// </summary>
    internal class Wall : Piece
    {
        /// <summary>
        /// Creates a new wall.
        /// </summary>
        internal Wall() : base(PieceColor.None)
        {
        }

        /// <inheritdoc/>
        internal override char Symbol => '#';

        /// <inheritdoc/>
        internal override int MaterialValue => 0;

        /// <summary>
        /// Walls cannot move, so this adds no moves.
        /// </summary>
        /// <param name="board">The board the wall is on.</param>
        /// <param name="pos">The position of the wall.</param>
        protected override void AddMoves(Board board, int pos)
        {
        }
    }
}
