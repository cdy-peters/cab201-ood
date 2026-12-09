namespace Advance
{
    /// <summary>
    /// Enumeration of the possible colors of a piece.
    /// </summary>
    internal enum PieceColor
    {
        None,
        White,
        Black
    }

    /// <summary>
    /// Structure representing the destination of a move.
    /// </summary>
    internal struct MoveDest
    {
        /// <summary>
        /// The position of the move destination.
        /// </summary>
        internal int Pos;

        /// <summary>
        /// Indicates whether the move builds a wall on the destination rather than moving to it.
        /// </summary>
        internal bool IsWall;

        /// <summary>
        /// Creates a new move destination.
        /// </summary>
        /// <param name="destPos">The position of the move destination.</param>
        /// <param name="isWall">Whether the move builds a wall on the destination.</param>
        internal MoveDest(int destPos, bool isWall = false)
        {
            Pos = destPos;
            IsWall = isWall;
        }
    }

    /// <summary>
    /// Structure representing a move made on the board.
    /// </summary>
    internal struct Move
    {
        /// <summary>
        /// The position of the piece making the move.
        /// </summary>
        internal int SrcPos;

        /// <summary>
        /// The destination of the move.
        /// </summary>
        internal MoveDest Dest;

        /// <summary>
        /// Creates a new move.
        /// </summary>
        /// <param name="srcPos">The position of the piece making the move.</param>
        /// <param name="dest">The destination of the move.</param>
        internal Move(int srcPos, MoveDest dest)
        {
            SrcPos = srcPos;
            Dest = dest;
        }
    }

    /// <summary>
    /// Base class for every piece on the board. Each type of piece derives from this class and defines how it moves, while
    /// the rules shared by all pieces, such as capturing and Sentinel protection, are handled here.
    /// </summary>
    internal abstract class Piece
    {
        /// <summary>
        /// The offsets of the 8 adjoining squares, as (x, y) pairs.
        /// </summary>
        protected static readonly (int X, int Y)[] AdjacentOffsets =
            { (-1, -1), (0, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (0, 1), (1, 1) };

        /// <summary>
        /// The color of the piece. This can change when the piece is converted by a Jester.
        /// </summary>
        internal PieceColor Color;

        /// <summary>
        /// The moves the piece can make on the board it was last generated for. These may still leave the General in danger.
        /// </summary>
        internal List<MoveDest> ValidMoves = new List<MoveDest>();

        /// <summary>
        /// Creates a new piece.
        /// </summary>
        /// <param name="color">The color of the piece.</param>
        protected Piece(PieceColor color)
        {
            Color = color;
        }

        /// <summary>
        /// The character representing the piece in a board file, in upper case.
        /// </summary>
        internal abstract char Symbol { get; }

        /// <summary>
        /// The material value of the piece, used to calculate the material advantage.
        /// </summary>
        internal abstract int MaterialValue { get; }

        /// <summary>
        /// Creates a piece from its character in a board file. Upper case characters are white pieces and lower case
        /// characters are black pieces.
        /// </summary>
        /// <param name="symbol">The character representing the piece.</param>
        /// <returns>The piece, or null if the character is an empty square.</returns>
        /// <exception cref="InvalidBoardException">Thrown if the character is not a valid piece.</exception>
        internal static Piece? FromSymbol(char symbol)
        {
            if (symbol == '.')
                return null;

            PieceColor color = char.IsUpper(symbol) ? PieceColor.White : PieceColor.Black;
            return char.ToUpper(symbol) switch
            {
                '#' => new Wall(),
                'Z' => new Zombie(color),
                'B' => new Builder(color),
                'J' => new Jester(color),
                'M' => new Miner(color),
                'S' => new Sentinel(color),
                'C' => new Catapult(color),
                'D' => new Dragon(color),
                'G' => new General(color),
                _ => throw new InvalidBoardException($"'{symbol}' is not a valid piece.")
            };
        }

        /// <summary>
        /// Gets the character representing the piece in a board file.
        /// </summary>
        /// <returns>The piece's symbol, in lower case for black pieces.</returns>
        internal char ToChar()
        {
            return Color == PieceColor.Black ? char.ToLower(Symbol) : Symbol;
        }

        /// <summary>
        /// Creates a copy of the piece, so a board can be copied without affecting the original.
        /// </summary>
        /// <returns>A copy of the piece.</returns>
        internal Piece Clone()
        {
            return (Piece)MemberwiseClone();
        }

        /// <summary>
        /// Generates the valid moves of the piece, replacing any moves generated previously.
        /// </summary>
        /// <param name="board">The board the piece is on.</param>
        /// <param name="pos">The position of the piece.</param>
        internal void GenerateMoves(Board board, int pos)
        {
            ValidMoves = new List<MoveDest>();
            AddMoves(board, pos);
        }

        /// <summary>
        /// Adds each move the piece can make to its valid moves.
        /// </summary>
        /// <param name="board">The board the piece is on.</param>
        /// <param name="pos">The position of the piece.</param>
        protected abstract void AddMoves(Board board, int pos);

        /// <summary>
        /// Updates the board to make one of the piece's moves. By default the piece moves to the destination, capturing any
        /// piece on it.
        /// </summary>
        /// <param name="board">The board to make the move on.</param>
        /// <param name="srcPos">The position of the piece.</param>
        /// <param name="dest">The destination of the move.</param>
        internal virtual void ApplyMove(Board board, int srcPos, MoveDest dest)
        {
            board.Squares[srcPos] = null;
            board.Squares[dest.Pos] = this;
        }

        /// <summary>
        /// Checks if the piece is able to capture another piece, ignoring Sentinel protection. By default only enemy pieces
        /// can be captured.
        /// </summary>
        /// <param name="target">The piece to capture.</param>
        /// <returns>True if the piece can capture the target, false otherwise.</returns>
        protected virtual bool CanCapture(Piece target)
        {
            return IsEnemy(target);
        }

        /// <summary>
        /// Checks if another piece belongs to the same player as this piece.
        /// </summary>
        /// <param name="other">The other piece.</param>
        /// <returns>True if the other piece belongs to the same player, false otherwise.</returns>
        protected bool IsFriendly(Piece? other)
        {
            return other != null && other.Color != PieceColor.None && other.Color == Color;
        }

        /// <summary>
        /// Checks if another piece belongs to the opponent. Walls belong to neither player.
        /// </summary>
        /// <param name="other">The other piece.</param>
        /// <returns>True if the other piece belongs to the opponent, false otherwise.</returns>
        protected bool IsEnemy(Piece? other)
        {
            return other != null && other.Color != PieceColor.None && other.Color != Color;
        }

        /// <summary>
        /// Adds a move to the destination if it is empty.
        /// </summary>
        /// <param name="board">The board the piece is on.</param>
        /// <param name="destPos">The position of the destination.</param>
        protected void AddMoveIfEmpty(Board board, int destPos)
        {
            if (board.Squares[destPos] == null)
                ValidMoves.Add(new MoveDest(destPos));
        }

        /// <summary>
        /// Adds a capture of the piece on the destination, if the piece can be captured and is not protected by a Sentinel.
        /// Adding a capture of a General also records that the General is in danger.
        /// </summary>
        /// <param name="board">The board the piece is on.</param>
        /// <param name="destPos">The position of the destination.</param>
        protected void AddCapture(Board board, int destPos)
        {
            Piece? target = board.Squares[destPos];
            if (target == null || !CanCapture(target) || board.IsProtected(destPos, Color))
                return;

            if (target is General)
                board.SetInDanger(target.Color);

            ValidMoves.Add(new MoveDest(destPos));
        }

        /// <summary>
        /// Adds a move to the destination if it is empty, otherwise a capture of the piece on it.
        /// </summary>
        /// <param name="board">The board the piece is on.</param>
        /// <param name="destPos">The position of the destination.</param>
        protected void AddMoveOrCapture(Board board, int destPos)
        {
            if (board.Squares[destPos] == null)
                ValidMoves.Add(new MoveDest(destPos));
            else
                AddCapture(board, destPos);
        }

        /// <summary>
        /// Adds the moves along a straight line from the piece, stopping at the first occupied square.
        /// </summary>
        /// <param name="board">The board the piece is on.</param>
        /// <param name="pos">The position of the piece.</param>
        /// <param name="offsetX">The horizontal step of the line.</param>
        /// <param name="offsetY">The vertical step of the line.</param>
        /// <param name="captureAdjacent">Whether the piece can capture on the adjoining square.</param>
        protected void AddLineMoves(Board board, int pos, int offsetX, int offsetY, bool captureAdjacent)
        {
            int destPos = Board.Offset(pos, offsetX, offsetY);
            bool adjacent = true;

            while (destPos != -1)
            {
                if (adjacent && !captureAdjacent)
                    AddMoveIfEmpty(board, destPos);
                else
                    AddMoveOrCapture(board, destPos);

                // The line is blocked by any piece or wall
                if (board.Squares[destPos] != null)
                    break;

                destPos = Board.Offset(destPos, offsetX, offsetY);
                adjacent = false;
            }
        }
    }
}
