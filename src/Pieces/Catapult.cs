namespace Advance
{
    /// <summary>
    /// The Catapult, which moves 1 square in the cardinal directions without capturing, and captures from a distance without
    /// moving.
    /// </summary>
    internal class Catapult : Piece
    {
        /// <summary>
        /// The offsets of the squares the Catapult can move to, as (x, y) pairs.
        /// </summary>
        private static readonly (int X, int Y)[] MoveOffsets = { (0, -1), (-1, 0), (1, 0), (0, 1) };

        /// <summary>
        /// The offsets of the squares the Catapult can capture on, 3 squares away in a cardinal direction or 2 squares away
        /// in two perpendicular cardinal directions.
        /// </summary>
        private static readonly (int X, int Y)[] ShotOffsets =
            { (0, -3), (-3, 0), (3, 0), (0, 3), (-2, -2), (2, -2), (-2, 2), (2, 2) };

        /// <summary>
        /// Creates a new Catapult.
        /// </summary>
        /// <param name="color">The color of the Catapult.</param>
        internal Catapult(PieceColor color) : base(color)
        {
        }

        /// <inheritdoc/>
        internal override char Symbol => 'C';

        /// <inheritdoc/>
        internal override int MaterialValue => 6;

        /// <summary>
        /// Adds the moves to the empty adjoining squares in the cardinal directions, then the captures on each square the
        /// Catapult can capture on. The capture ignores any pieces in between.
        /// </summary>
        /// <param name="board">The board the Catapult is on.</param>
        /// <param name="pos">The position of the Catapult.</param>
        protected override void AddMoves(Board board, int pos)
        {
            foreach ((int offsetX, int offsetY) in MoveOffsets)
            {
                int destPos = Board.Offset(pos, offsetX, offsetY);
                if (destPos != -1)
                    AddMoveIfEmpty(board, destPos);
            }

            foreach ((int offsetX, int offsetY) in ShotOffsets)
            {
                int destPos = Board.Offset(pos, offsetX, offsetY);
                if (destPos != -1)
                    AddCapture(board, destPos);
            }
        }

        /// <summary>
        /// Removes the target without moving if the destination is occupied, otherwise moves the Catapult. The Catapult
        /// only moves to empty squares, so a move to an occupied square is always a capture.
        /// </summary>
        /// <param name="board">The board to make the move on.</param>
        /// <param name="srcPos">The position of the Catapult.</param>
        /// <param name="dest">The destination of the move.</param>
        internal override void ApplyMove(Board board, int srcPos, MoveDest dest)
        {
            if (board.Squares[dest.Pos] != null)
                board.Squares[dest.Pos] = null;
            else
                base.ApplyMove(board, srcPos, dest);
        }
    }
}
