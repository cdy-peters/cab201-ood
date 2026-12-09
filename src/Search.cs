namespace Advance
{
    /// <summary>
    /// Searches the board for the best move for the player to move.
    /// </summary>
    internal static class Search
    {
        /// <summary>
        /// Score for a predicted win. Larger than any possible material advantage.
        /// </summary>
        private const int WinScore = 100000;

        /// <summary>
        /// A move and its score.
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
            /// The score of the move.
            /// </summary>
            internal int Score;
        }

        /// <summary>
        /// A list of boards.
        /// </summary>
        private struct ResultBoards
        {
            /// <summary>
            /// The list of boards.
            /// </summary>
            internal List<Board> Boards;
        }

        /// <summary>
        /// Compares two moves so that a sort orders them from the highest score to the lowest.
        /// </summary>
        /// <param name="s2">The first move to compare.</param>
        /// <param name="s1">The second move to compare.</param>
        /// <returns>A negative number if the first move has the higher score, a positive number if the second does, otherwise 0.</returns>
        private static int Sort(Position s2, Position s1)
        {
            return (s1.Score).CompareTo(s2.Score);
        }

        /// <summary>
        /// Converts a board score to the point of view of one player. The search negates scores between turns, so it needs
        /// each score from the point of view of the player to move.
        /// </summary>
        /// <param name="score">The score of the board, which is positive when white is ahead.</param>
        /// <param name="color">The color of the player to make the score relative to.</param>
        /// <returns>The score from the point of view of the player, so a higher score is better for that player.</returns>
        private static int SideToMove(int score, PieceColor color)
        {
            return color == PieceColor.Black ? -score : score;
        }

        /// <summary>
        /// Plays each valid move and scores the resulting board. A deep search breaks ties between the best moves.
        /// </summary>
        /// <param name="board">The board to search.</param>
        /// <param name="depth">The depth of the deep search.</param>
        /// <returns>The best move.</returns>
        /// <exception cref="NoValidMovesException">Thrown if the player to move has no legal moves.</exception>
        internal static Move ShallowSearchRoot(Board board, int depth)
        {
            int alpha = -100000000;
            const int beta = 100000000;

            List<Move> bestMoves = new List<Move>(30);
            ResultBoards resBoards = PlayValidMoves(board);

            if (resBoards.Boards.Count == 0)
                throw new NoValidMovesException($"There are no valid moves for {board.Player.ToString().ToLower()}.");

            // Play the only move without searching.
            if (resBoards.Boards.Count == 1)
                return resBoards.Boards[0].LastMove;

            alpha = -100000000;

            foreach (Board resBoard in resBoards.Boards)
            {
                // If the move leaves the opponent without a valid move, the opponent has lost.
                if (!HasValidMove(resBoard))
                    return resBoard.LastMove;

                int value = -Quiesce(resBoard, -beta, -alpha);
                if (value >= 10000) // The move wins the game.
                    return resBoard.LastMove;

                resBoard.Score = value;

                // A higher score replaces the best moves found so far.
                if (value > alpha || alpha == -100000000)
                {
                    alpha = value;
                    bestMoves.Clear();
                    bestMoves.Add(resBoard.LastMove);
                }
                // A tied score joins the best moves.
                else if (value == alpha)
                    bestMoves.Add(resBoard.LastMove);
            }

            if (bestMoves.Count == 1)
                return bestMoves[0];

            return DeepSearchRoot(board, bestMoves, depth);
        }

        /// <summary>
        /// Plays each of the tied best moves and searches the resulting board to the given depth.
        /// </summary>
        /// <param name="board">The board to search.</param>
        /// <param name="bestMoves">The best moves to play.</param>
        /// <param name="depth">The depth of the search.</param>
        /// <returns>The best move.</returns>
        private static Move DeepSearchRoot(Board board, List<Move> bestMoves, int depth)
        {
            int alpha = -100000000;
            const int beta = 100000000;

            Move bestMove = new Move();
            ResultBoards resBoards = PlayBestMoves(board, bestMoves);

            alpha = -100000000;
            depth--;

            foreach (Board resBoard in resBoards.Boards)
            {
                int value = -AlphaBeta(resBoard, depth, -beta, -alpha);
                if (value >= 10000) // The move wins the game.
                    return resBoard.LastMove;

                resBoard.Score = value;

                if (value > alpha || alpha == -100000000)
                {
                    alpha = value;
                    bestMove = resBoard.LastMove;
                }
            }

            return bestMove;
        }

        /// <summary>
        /// Plays each valid move on its own copy of the board and scores each copy.
        /// </summary>
        /// <param name="board">The board to play the valid moves on.</param>
        /// <returns>A list of boards, each with one valid move played.</returns>
        private static ResultBoards PlayValidMoves(Board board)
        {
            ResultBoards resBoards = new ResultBoards
            {
                Boards = new List<Board>(30)
            };

            for (int i = 0; i < Board.Size * Board.Size; i++)
            {
                Piece? piece = board.Squares[i];
                if (piece == null || piece.Color != board.Player)
                    continue;

                foreach (MoveDest moveDest in piece.ValidMoves)
                {
                    Board newBoard = board.CopyBoard();
                    newBoard.MovePiece(i, moveDest);
                    newBoard.GenerateMoves();

                    // Skip moves that leave the moving player's General in danger.
                    if (newBoard.IsInDanger(board.Player))
                        continue;

                    Evaluation.BoardEvaluation(newBoard);
                    newBoard.Score = SideToMove(newBoard.Score, newBoard.Player);
                    resBoards.Boards.Add(newBoard);
                }
            }

            return resBoards;
        }

        /// <summary>
        /// Plays each best move on its own copy of the board and scores each copy.
        /// </summary>
        /// <param name="board">The board to play the best moves on.</param>
        /// <param name="bestMoves">The best moves to play.</param>
        /// <returns>A list of boards, each with one best move played.</returns>
        private static ResultBoards PlayBestMoves(Board board, List<Move> bestMoves)
        {
            ResultBoards resBoards = new ResultBoards
            {
                Boards = new List<Board>(30)
            };

            foreach (Move bestMove in bestMoves)
            {
                Board newBoard = board.CopyBoard();
                newBoard.MovePiece(bestMove.SrcPos, bestMove.Dest);
                newBoard.GenerateMoves();

                // Skip moves that leave the moving player's General in danger.
                if (newBoard.IsInDanger(board.Player))
                    continue;

                Evaluation.BoardEvaluation(newBoard);
                newBoard.Score = SideToMove(newBoard.Score, newBoard.Player);
                resBoards.Boards.Add(newBoard);
            }

            return resBoards;
        }

        /// <summary>
        /// Searches the tree of moves to the given depth with alpha-beta pruning.
        /// </summary>
        /// <param name="board">The board to search.</param>
        /// <param name="depth">The depth of the search.</param>
        /// <param name="alpha">The lowest score the player to move is already guaranteed.</param>
        /// <param name="beta">The highest score the opponent will allow.</param>
        /// <returns>The score of the board for the player to move.</returns>
        private static int AlphaBeta(Board board, int depth, int alpha, int beta)
        {
            if (depth == 0)
                return Quiesce(board, alpha, beta);

            // The opponent is predicted to reply with one of the moves that maximises its material advantage.
            if (depth > 1)
            {
                ResultBoards resBoards = PlayValidMoves(board);
                if (resBoards.Boards.Count == 0)
                    return -WinScore;

                // The board scores are relative to the player, so the opponent's best replies have the lowest score.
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

                // The opponent wins if any reply leaves the player without a valid move.
                if (resBoards.Boards.Any(b => !HasValidMove(b)))
                    return WinScore;

                return alpha;
            }

            // Search likely captures first so that beta cutoffs happen sooner.
            List<Position> positions = EvaluateMoves(board);
            positions.Sort(Sort);

            bool hasValidMove = false;

            foreach (Position move in positions)
            {
                Board newBoard = board.CopyBoard();
                newBoard.MovePiece(move.SrcPos, move.Dest);
                newBoard.GenerateMoves();

                // Skip moves that leave the moving player's General in danger.
                if (newBoard.IsInDanger(board.Player))
                    continue;

                hasValidMove = true;

                int value = -AlphaBeta(newBoard, depth - 1, -beta, -alpha);

                // The opponent will avoid this position, so skip the remaining moves.
                if (value >= beta)
                    return beta; // beta-cutoff

                if (value > alpha)
                    alpha = value;
            }

            // The player has lost if they have no valid move.
            if (!hasValidMove)
                return -WinScore;

            return alpha;
        }

        /// <summary>
        /// Lists the moves of the player to move. Each move scores the material value of the piece on its destination, so
        /// the search can try likely captures first.
        /// </summary>
        /// <param name="board">The board to evaluate.</param>
        /// <returns>A list of the moves and their scores.</returns>
        private static List<Position> EvaluateMoves(Board board)
        {
            List<Position> positions = new List<Position>();

            for (int i = 0; i < Board.Size * Board.Size; i++)
            {
                Piece? piece = board.Squares[i];
                if (piece == null || piece.Color != board.Player)
                    continue;

                foreach (MoveDest moveDest in piece.ValidMoves)
                {
                    Position move = new Position();
                    move.SrcPos = i;
                    move.Dest = moveDest;

                    move.Score += board.Squares[moveDest.Pos]?.MaterialValue ?? 0;

                    positions.Add(move);
                }
            }

            return positions;
        }

        /// <summary>
        /// Checks whether the last move won the game. If not, scores the board without searching further.
        /// </summary>
        /// <param name="board">The current board state.</param>
        /// <param name="alpha">The alpha value for alpha-beta pruning.</param>
        /// <param name="beta">The beta value for alpha-beta pruning.</param>
        /// <returns>A loss score if the player to move has lost, otherwise the score of the board.</returns>
        private static int Quiesce(Board board, int alpha, int beta)
        {
            // If the last move put the General in danger, check whether the player to move is left without a valid move.
            if ((board.IsInDanger(PieceColor.White) || board.IsInDanger(PieceColor.Black)) && !HasValidMove(board))
                return -WinScore;

            Evaluation.BoardEvaluation(board);
            return SideToMove(board.Score, board.Player);
        }

        /// <summary>
        /// Checks whether the player to move has a valid move, and stops at the first one found.
        /// </summary>
        /// <param name="board">The board to check.</param>
        /// <returns>True if the player to move has a valid move, false otherwise.</returns>
        private static bool HasValidMove(Board board)
        {
            for (int i = 0; i < Board.Size * Board.Size; i++)
            {
                Piece? piece = board.Squares[i];
                if (piece == null || piece.Color != board.Player)
                    continue;

                foreach (MoveDest moveDest in piece.ValidMoves)
                {
                    Board newBoard = board.CopyBoard();
                    newBoard.MovePiece(i, moveDest);
                    newBoard.GenerateMoves();

                    // Skip moves that leave the moving player's General in danger.
                    if (newBoard.IsInDanger(board.Player))
                        continue;

                    return true;
                }
            }

            return false;
        }
    }
}
