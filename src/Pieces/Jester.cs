namespace Advance
{
    /// <summary>
    /// The Jester, which cannot capture. It moves to the 8 adjoining squares, and can swap places with an adjoining friendly
    /// piece or convert an adjoining enemy piece to its side.
    /// </summary>
    internal class Jester : Piece
    {
        /// <summary>
        /// Creates a new Jester.
        /// </summary>
        /// <param name="color">The color of the Jester.</param>
        internal Jester(PieceColor color) : base(color)
        {
        }

        /// <inheritdoc/>
        internal override char Symbol => 'J';

        /// <inheritdoc/>
        internal override int MaterialValue => 3;

        /// <summary>
        /// Adds the moves to empty adjoining squares, the swaps with adjoining friendly pieces other than Jesters, and the
        /// conversions of adjoining enemy pieces other than the General. Sentinels do not protect against conversion.
        /// </summary>
        /// <param name="board">The board the Jester is on.</param>
        /// <param name="pos">The position of the Jester.</param>
        protected override void AddMoves(Board board, int pos)
        {
            foreach ((int offsetX, int offsetY) in AdjacentOffsets)
            {
                int destPos = Board.Offset(pos, offsetX, offsetY);
                if (destPos == -1)
                    continue;

                Piece? target = board.Squares[destPos];
                if (target == null ||
                    (IsFriendly(target) && target is not Jester) ||
                    (IsEnemy(target) && target is not General))
                    ValidMoves.Add(new MoveDest(destPos));
            }
        }

        /// <summary>
        /// Swaps places with a friendly piece or converts an enemy piece without moving, otherwise moves the Jester.
        /// </summary>
        /// <param name="board">The board to make the move on.</param>
        /// <param name="srcPos">The position of the Jester.</param>
        /// <param name="dest">The destination of the move.</param>
        internal override void ApplyMove(Board board, int srcPos, MoveDest dest)
        {
            Piece? target = board.Squares[dest.Pos];

            if (IsFriendly(target))
            {
                board.Squares[srcPos] = target;
                board.Squares[dest.Pos] = this;
            }
            else if (IsEnemy(target))
                target!.Color = Color;
            else
                base.ApplyMove(board, srcPos, dest);
        }
    }
}
