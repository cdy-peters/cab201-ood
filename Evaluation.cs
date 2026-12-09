namespace Advance
{
    /// <summary>
    /// Class containing the logic for evaluating the score of a board.
    /// </summary>
    internal static class Evaluation
    {
        /// <summary>
        /// Evaluates the score of a piece.
        /// </summary>
        /// <param name="piece">The piece to evaluate</param>
        /// <returns>The score of the piece</returns>
        private static int PieceEvaluation(Piece piece)
        {
            int totalScore = 0;

            totalScore += piece.PieceMaterialValue;

            return totalScore;
        }

        /// <summary>
        /// Evaluates the score of a board as a zero sum result.
        /// </summary>
        /// <param name="board">The board to evaluate</param>
        internal static void BoardEvaluation(Board board)
        {
            board.Score = 0;

            /// Calculate the score of each piece on the board.
            for (int i = 0; i < Board.Size * Board.Size; i++)
            {
                Piece piece = board.Squares[i].Piece;
                if (piece == null || piece.PieceType == PieceType.Wall || piece.PieceType == PieceType.General)
                    continue;

                if (piece.PieceColor == PieceColor.White)
                    board.Score += PieceEvaluation(piece);
                else
                    board.Score -= PieceEvaluation(piece);
            }
        }
    }
}