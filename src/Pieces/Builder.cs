namespace Advance
{
    /// <summary>
    /// The Builder, which moves and captures on the 8 adjoining squares, and can build a wall on an empty adjoining square.
    /// </summary>
    internal class Builder : Piece
    {
        /// <summary>
        /// Creates a new Builder.
        /// </summary>
        /// <param name="color">The color of the Builder.</param>
        internal Builder(PieceColor color) : base(color)
        {
        }

        /// <inheritdoc/>
        internal override char Symbol => 'B';

        /// <inheritdoc/>
        internal override int MaterialValue => 2;

        /// <summary>
        /// Adds the moves and captures on the adjoining squares, and a wall on each empty adjoining square.
        /// </summary>
        /// <param name="board">The board the Builder is on.</param>
        /// <param name="pos">The position of the Builder.</param>
        protected override void AddMoves(Board board, int pos)
        {
            foreach ((int offsetX, int offsetY) in AdjacentOffsets)
            {
                int destPos = Board.Offset(pos, offsetX, offsetY);
                if (destPos == -1)
                    continue;

                if (board.Squares[destPos] == null)
                {
                    ValidMoves.Add(new MoveDest(destPos));
                    ValidMoves.Add(new MoveDest(destPos, true));
                }
                else
                    AddCapture(board, destPos);
            }
        }

        /// <summary>
        /// Builds a wall without moving if the move is a wall, otherwise moves the Builder.
        /// </summary>
        /// <param name="board">The board to make the move on.</param>
        /// <param name="srcPos">The position of the Builder.</param>
        /// <param name="dest">The destination of the move.</param>
        internal override void ApplyMove(Board board, int srcPos, MoveDest dest)
        {
            if (dest.IsWall)
                board.Squares[dest.Pos] = new Wall();
            else
                base.ApplyMove(board, srcPos, dest);
        }
    }
}
