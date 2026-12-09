namespace Advance
{
    /// <summary>
    /// Class containing the logic for evaluating the score of a board.
    /// </summary>
    internal static class Evaluation
    {
        /// <summary>
        /// Evaluates the score of a board as a zero sum result.
        /// </summary>
        /// <param name="board">The board to evaluate</param>
        internal static void BoardEvaluation(Board board)
        {
            board.Score = 0;

            /// Calculate the score of each piece on the board.
            foreach (Piece? piece in board.Squares)
            {
                if (piece?.Color == PieceColor.White)
                    board.Score += piece.MaterialValue;
                else if (piece?.Color == PieceColor.Black)
                    board.Score -= piece.MaterialValue;
            }
        }
    }
}