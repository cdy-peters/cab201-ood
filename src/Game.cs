namespace Advance
{
    /// <summary>
    /// Class that plays one turn of the game. It loads the board, makes a move and saves the resulting board.
    /// </summary>
    internal class Game
    {
        /// <summary>
        /// The game board.
        /// </summary>
        internal Board Board;

        /// <summary>
        /// Creates a new game from a board file.
        /// </summary>
        /// <param name="player">The player to make a move for.</param>
        /// <param name="srcFile">The path to the board file.</param>
        /// <exception cref="BoardFileException">Thrown if the board file cannot be read.</exception>
        /// <exception cref="InvalidBoardException">Thrown if the board file does not contain a valid board.</exception>
        internal Game(PieceColor player, string srcFile)
        {
            string boardStr = FileIO.LoadFile(srcFile);

            Board = new Board(boardStr, player);
            Board.GenerateMoves();
        }

        /// <summary>
        /// Finds and makes the best move, then saves the resulting board.
        /// </summary>
        /// <param name="destFile">The path to save the resulting board to.</param>
        /// <exception cref="NoValidMovesException">Thrown if the player has no valid moves.</exception>
        /// <exception cref="BoardFileException">Thrown if the output file cannot be written.</exception>
        internal void Play(string destFile)
        {
            Move bestMove = Search.ShallowSearchRoot(Board, 3);

            Board.MovePiece(bestMove.SrcPos, bestMove.Dest);

            FileIO.SaveFile(destFile, Board.ToString());
        }

        /// <summary>
        /// Describes the last move made and the resulting board, for debugging.
        /// </summary>
        /// <returns>A string representation of the move made and the resulting board.</returns>
        public override string ToString()
        {
            return $"Moving {Board.LastMove.SrcPos} to {Board.LastMove.Dest.Pos}\n{Board}";
        }
    }
}
