namespace Advance
{
    /// <summary>
    /// The Zombie, which moves and captures on the 3 squares in front of it, and can leap to capture a piece 2 squares away.
    /// </summary>
    internal class Zombie : Piece
    {
        /// <summary>
        /// Creates a new Zombie.
        /// </summary>
        /// <param name="color">The color of the Zombie.</param>
        internal Zombie(PieceColor color) : base(color)
        {
        }

        /// <inheritdoc/>
        internal override char Symbol => 'Z';

        /// <inheritdoc/>
        internal override int MaterialValue => 1;

        /// <summary>
        /// Adds the moves to the 3 squares in front of the Zombie, along with a leaping capture in each of those directions
        /// if the square being leapt over is empty. White Zombies move up the board and black Zombies move down.
        /// </summary>
        /// <param name="board">The board the Zombie is on.</param>
        /// <param name="pos">The position of the Zombie.</param>
        protected override void AddMoves(Board board, int pos)
        {
            int forward = Color == PieceColor.White ? -1 : 1;

            for (int offsetX = -1; offsetX <= 1; offsetX++)
            {
                int destPos = Board.Offset(pos, offsetX, forward);
                if (destPos == -1)
                    continue;

                AddMoveOrCapture(board, destPos);

                // A Zombie can only leap over an empty square
                if (board.Squares[destPos] != null)
                    continue;

                int leapPos = Board.Offset(pos, offsetX * 2, forward * 2);
                if (leapPos != -1)
                    AddCapture(board, leapPos);
            }
        }
    }
}
