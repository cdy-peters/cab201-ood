namespace Advance
{
    /// <summary>
    /// The General, which moves and captures on the 8 adjoining squares. A player must never leave their General in danger,
    /// so the General is never captured.
    /// </summary>
    internal class General : Piece
    {
        /// <summary>
        /// Creates a new General.
        /// </summary>
        /// <param name="color">The color of the General.</param>
        internal General(PieceColor color) : base(color)
        {
        }

        /// <inheritdoc/>
        internal override char Symbol => 'G';

        /// <summary>
        /// The General has no material value, as it is never captured.
        /// </summary>
        internal override int MaterialValue => 0;

        /// <summary>
        /// Adds the moves and captures on the adjoining squares. The search later removes the moves that leave the General
        /// in danger.
        /// </summary>
        /// <param name="board">The board the General is on.</param>
        /// <param name="pos">The position of the General.</param>
        protected override void AddMoves(Board board, int pos)
        {
            foreach ((int offsetX, int offsetY) in AdjacentOffsets)
            {
                int destPos = Board.Offset(pos, offsetX, offsetY);
                if (destPos != -1)
                    AddMoveOrCapture(board, destPos);
            }
        }
    }
}
