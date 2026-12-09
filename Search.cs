namespace Advance
{
    /// <summary>
    /// Class containing the logic for searching the board for the best move.
    /// </summary>
    internal static class Search
    {
        /// <summary>
        /// Score for a predicted win. Larger than any possible material advantage.
        /// </summary>
        private const int WinScore = 100000;

        /// <summary>
        /// Structure representing a move and it's score.
        /// </summary>
        private struct Position
        {
            /// <summary>
            /// The source position of the move.
            /// </summary>
            internal int SrcPos;

            /// <summary>
            /// The destination of the move.
            /// </summary>
            internal MoveDest Dest;

            /// <summary>
            /// The score associated with the move.
            /// </summary>
            internal int Score;
        }

        /// <summary>
        /// Structure representing a list of boards.
        /// </summary>
        private struct ResultBoards
        {
            /// <summary>
            /// The list of boards.
            /// </summary>
            internal List<Board> Boards;
        }

        /// <summary>
        /// Comparison function for sorting the moves by the score.
        /// </summary>
        private static int Sort(Position s2, Position s1)
        {
            return (s1.Score).CompareTo(s2.Score);
        }

        /// <summary>
        /// Returns the score relative to the side moving. This is necessary for a zero sum evaluation.
        /// </summary>
        /// <param name="score">The score of the piece</param>
        /// <param name="color">The color of the piece</param>
        /// <returns>The score relative to the side moving. Positive for a white piece, negative for a black piece.</returns>
        private static int SideToMove(int score, PieceColor color)
        {
            return color == PieceColor.Black ? -score : score;
        }

        /// <summary>
        /// The root for a shallow search of the board. Each valid move is played and the resulting board is evaluated.
        /// </summary>
        /// <param name="board">The board to search.</param>
        /// <param name="depth">The depth of the search for the deep search.</param>
        /// <returns>The best move or null if there are no valid moves.</returns>
        internal static MovingPiece ShallowSearchRoot(Board board, int depth)
        {
            int alpha = -100000000;
            const int beta = 100000000;

            List<MovingPiece> bestMoves = new List<MovingPiece>(30);
            ResultBoards resBoards = PlayValidMoves(board); /// Get a list of boards, each with a valid move played.

            if (resBoards.Boards.Count == 0)
                throw new Exception("No valid moves found.");

            /// Returns the last move if there is only one move.
            if (resBoards.Boards.Count == 1)
                return resBoards.Boards[0].LastMove;

            // Search moves
            alpha = -100000000;

            /// Iterate through each board and evaluate it.
            foreach (Board resBoard in resBoards.Boards)
            {
                /// If the move leaves the opponent without a valid move, the opponent has lost.
                if (!HasValidMove(resBoard))
                    return resBoard.LastMove;

                int value = -Quiesce(resBoard, -beta, -alpha);
                if (value >= 10000) /// If the resulting board is a checkmate.
                    return resBoard.LastMove;

                resBoard.Score = value;

                /// If the move is better than the previous move.
                if (value > alpha || alpha == -100000000)
                {
                    alpha = value;
                    bestMoves.Clear();
                    bestMoves.Add(resBoard.LastMove);
                }
                /// If the move is equal to the previous move.
                else if (value == alpha)
                    bestMoves.Add(resBoard.LastMove);
            }

            /// Returns the best move if there is only one move.
            if (bestMoves.Count == 1)
                return bestMoves[0];

            /// Deeper search if there are multiple moves.
            return DeepSearchRoot(board, bestMoves, depth);
        }

        /// <summary>
        /// The root for a deep search of the board. Each of the equally best moves is played and the resulting board is evaluated.
        /// </summary>
        /// <param name="board">The board to search.</param>
        /// <param name="bestMoves">The best moves to play.</param>
        /// <param name="depth">The depth of the search.</param>
        /// <returns>The best move or null if there are no valid moves.</returns>
        private static MovingPiece DeepSearchRoot(Board board, List<MovingPiece> bestMoves, int depth)
        {
            int alpha = -100000000;
            const int beta = 100000000;

            MovingPiece bestMove = new MovingPiece();
            ResultBoards resBoards = PlayBestMoves(board, bestMoves); /// Get a list of boards, each with a best move played.

            alpha = -100000000;
            depth--;

            foreach (Board resBoard in resBoards.Boards)
            {
                int value = -AlphaBeta(resBoard, depth, -beta, -alpha);
                if (value >= 10000) /// If the resulting board is a checkmate.
                    return resBoard.LastMove;

                resBoard.Score = value;

                /// If the move is better than the previous move.
                if (value > alpha || alpha == -100000000)
                {
                    alpha = value;
                    bestMove = resBoard.LastMove;
                }
            }

            return bestMove;
        }

        /// <summary>
        /// Plays all the valid moves on the board and returns a list of boards with the valid moves played.
        /// </summary>
        /// <param name="board">The board to play the valid moves on.</param>
        /// <returns>A list of boards each with a valid move played.</returns>
        private static ResultBoards PlayValidMoves(Board board)
        {
            ResultBoards resBoards = new ResultBoards
            {
                Boards = new List<Board>(30)
            };

            /// Iterate through each piece of the moving player.
            for (int i = 0; i < Board.Size * Board.Size; i++)
            {
                Square square = board.Squares[i];
                if (square.Piece == null || square.Piece.PieceType == PieceType.Wall)
                    continue;
                if (square.Piece.PieceColor != board.Player)
                    continue;

                foreach (MoveDest moveDest in square.Piece.ValidMoves)
                {
                    /// Create a new board and make a move.
                    Board newBoard = board.CopyBoard();
                    Board.MovePiece(newBoard, i, moveDest);
                    Moves.GetValidMoves(newBoard);

                    /// Check if a move puts the moving player in check.
                    if (newBoard.WhiteCheck && board.Player == PieceColor.White)
                        continue;
                    if (newBoard.BlackCheck && board.Player == PieceColor.Black)
                        continue;

                    /// Evaluate the board.
                    Evaluation.BoardEvaluation(newBoard);
                    newBoard.Score = SideToMove(newBoard.Score, newBoard.Player);
                    resBoards.Boards.Add(newBoard);
                }
            }

            return resBoards;
        }

        /// <summary>
        /// Plays all the best moves on the board and returns a list of boards with the best moves played.
        /// </summary>
        /// <param name="board">The board to play the best moves on.</param>
        /// <param name="bestMoves">The best moves to play.</param>
        /// <returns>A list of boards each with a best move played.</returns>
        private static ResultBoards PlayBestMoves(Board board, List<MovingPiece> bestMoves)
        {
            ResultBoards resBoards = new ResultBoards
            {
                Boards = new List<Board>(30)
            };

            /// Iterate through each best move.
            foreach (MovingPiece bestMove in bestMoves)
            {
                /// Create a new board and make a move.
                Board newBoard = board.CopyBoard();
                Board.MovePiece(newBoard, bestMove.SrcPos, bestMove.Dest);
                Moves.GetValidMoves(newBoard);

                /// Check if a move puts the moving player in check.
                if (newBoard.WhiteCheck && board.Player == PieceColor.White)
                    continue;
                if (newBoard.BlackCheck && board.Player == PieceColor.Black)
                    continue;

                /// Evaluate the board.
                Evaluation.BoardEvaluation(newBoard);
                newBoard.Score = SideToMove(newBoard.Score, newBoard.Player);
                resBoards.Boards.Add(newBoard);
            }

            return resBoards;
        }

        /// <summary>
        /// The alpha-beta pruning algorithm. This is a recursive algorithm that searches the board for the best move by iterating through the tree of moves.
        /// </summary>
        /// <param name="board">The board to search.</param>
        /// <param name="depth">The depth of the search.</param>
        /// <param name="alpha">The alpha value.</param>
        /// <param name="beta">The beta value.</param>
        /// <returns>The score of the board.</returns>
        private static int AlphaBeta(Board board, int depth, int alpha, int beta)
        {
            if (depth == 0)
                return Quiesce(board, alpha, beta);

            /// The opponent is predicted to reply with one of the moves that maximises its material advantage.
            if (depth > 1)
            {
                ResultBoards resBoards = PlayValidMoves(board);
                if (resBoards.Boards.Count == 0)
                    return -WinScore;

                /// The board scores are relative to the player, so the opponent's best replies have the lowest score.
                int bestScore = resBoards.Boards.Min(b => b.Score);
                foreach (Board newBoard in resBoards.Boards)
                {
                    if (newBoard.Score != bestScore)
                        continue;

                    int value = -AlphaBeta(newBoard, depth - 1, -beta, -alpha);
                    if (value >= beta)
                        return beta; // beta-cutoff
                    if (value > alpha)
                        alpha = value;
                }

                /// The opponent wins if any reply leaves the player without a valid move.
                if (resBoards.Boards.Any(b => !HasValidMove(b)))
                    return WinScore;

                return alpha;
            }

            // Evaluate the moves on the board, sorting them by the score.
            List<Position> positions = EvaluateMoves(board);
            positions.Sort(Sort);

            bool hasValidMove = false;

            /// Iterate through each move.
            foreach (Position move in positions)
            {
                /// Create a new board and make a move.
                Board newBoard = board.CopyBoard();
                Board.MovePiece(newBoard, move.SrcPos, move.Dest);
                Moves.GetValidMoves(newBoard);

                /// Check if a move puts the moving player in check.
                if (newBoard.WhiteCheck && board.Player == PieceColor.White)
                    continue;
                if (newBoard.BlackCheck && board.Player == PieceColor.Black)
                    continue;

                hasValidMove = true;

                /// Recursively call the algorithm to have the next player make a move.
                int value = -AlphaBeta(newBoard, depth - 1, -beta, -alpha);

                /// If the move is worse than the previous move, don't consider it.
                if (value >= beta)
                    return beta; // beta-cutoff

                /// If the move is better than the previous move, update the alpha value.
                if (value > alpha)
                    alpha = value;
            }

            /// The player has lost if they have no valid move.
            if (!hasValidMove)
                return -WinScore;

            return alpha;
        }

        /// <summary>
        /// Evaluates the moves on the board and returns a list of moves sorted by the score.
        /// </summary>
        /// <param name="board">The board to evaluate.</param>
        /// <returns>A list of moves sorted by the score.</returns>
        private static List<Position> EvaluateMoves(Board board)
        {
            List<Position> positions = new List<Position>();

            /// Iterate through each piece of the moving player.
            for (int i = 0; i < Board.Size * Board.Size; i++)
            {
                Piece piece = board.Squares[i].Piece;
                if (piece == null || piece.PieceType == PieceType.Wall)
                    continue;
                if (piece.PieceColor != board.Player)
                    continue;

                /// Iterate through each valid move of the piece.
                foreach (MoveDest moveDest in piece.ValidMoves)
                {
                    Position move = new Position();
                    move.SrcPos = i;
                    move.Dest = moveDest;

                    Piece destPiece = board.Squares[moveDest.Pos].Piece;
                    if (destPiece != null && destPiece.PieceType != PieceType.Wall)
                        move.Score += destPiece.PieceMaterialValue;

                    positions.Add(move);
                }
            }

            return positions;
        }

        /// <summary>
        /// Checks if the last move was a winning move, otherwise evaluates the board position directly.
        /// </summary>
        /// <param name="board">The current board state.</param>
        /// <param name="alpha">The alpha value for alpha-beta pruning.</param>
        /// <param name="beta">The beta value for alpha-beta pruning.</param>
        /// <returns>A loss score if the player to move has lost, otherwise the score of the board.</returns>
        private static int Quiesce(Board board, int alpha, int beta)
        {
            /// If the last move put the General in danger, check whether the player to move is left without a valid move.
            if ((board.WhiteCheck || board.BlackCheck) && !HasValidMove(board))
                return -WinScore;

            /// Return the score of the board.
            Evaluation.BoardEvaluation(board);
            return SideToMove(board.Score, board.Player);
        }

        /// <summary>
        /// Checks if the player to move has a valid move, stopping at the first one found.
        /// </summary>
        /// <param name="board">The board to check.</param>
        /// <returns>True if the player to move has a valid move, false otherwise.</returns>
        private static bool HasValidMove(Board board)
        {
            /// Iterate through each piece of the moving player.
            for (int i = 0; i < Board.Size * Board.Size; i++)
            {
                Square square = board.Squares[i];
                if (square.Piece == null || square.Piece.PieceType == PieceType.Wall)
                    continue;
                if (square.Piece.PieceColor != board.Player)
                    continue;

                foreach (MoveDest moveDest in square.Piece.ValidMoves)
                {
                    /// Create a new board and make a move.
                    Board newBoard = board.CopyBoard();
                    Board.MovePiece(newBoard, i, moveDest);
                    Moves.GetValidMoves(newBoard);

                    /// Check if a move puts the moving player in check.
                    if (newBoard.WhiteCheck && board.Player == PieceColor.White)
                        continue;
                    if (newBoard.BlackCheck && board.Player == PieceColor.Black)
                        continue;

                    return true;
                }
            }

            return false;
        }
    }
}