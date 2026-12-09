using System.Text;

namespace Advance
{
    /// <summary>
    /// Class representing the board, the pieces on it and the player to move.
    /// </summary>
    internal class Board
    {
        /// <summary>
        /// The size of the board.
        /// </summary>
        internal const int Size = 9;

        /// <summary>
        /// The offsets of the 4 squares in the cardinal directions, as (x, y) pairs.
        /// </summary>
        private static readonly (int X, int Y)[] CardinalOffsets = { (0, -1), (-1, 0), (1, 0), (0, 1) };

        /// <summary>
        /// The player to move.
        /// </summary>
        internal PieceColor Player;

        /// <summary>
        /// The score of the board, used by the search.
        /// </summary>
        internal int Score = 0;

        /// <summary>
        /// The last move made on the board.
        /// </summary>
        internal Move LastMove;

        /// <summary>
        /// The pieces on the board, indexed by position from the top left. Empty squares are null.
        /// </summary>
        internal Piece?[] Squares = new Piece?[Size * Size];

        /// <summary>
        /// Whether a black piece is able to capture the white General.
        /// </summary>
        private bool whiteInDanger = false;

        /// <summary>
        /// Whether a white piece is able to capture the black General.
        /// </summary>
        private bool blackInDanger = false;

        /// <summary>
        /// Creates an empty board.
        /// </summary>
        /// <param name="player">The player to move.</param>
        private Board(PieceColor player)
        {
            Player = player;
        }

        /// <summary>
        /// Creates a board from the contents of a board file, with each line joined together.
        /// </summary>
        /// <param name="boardStr">The characters of the board, from the top left.</param>
        /// <param name="player">The player to move.</param>
        internal Board(string boardStr, PieceColor player) : this(player)
        {
            for (int i = 0; i < Size * Size; i++)
                Squares[i] = Piece.FromSymbol(boardStr[i]);
        }

        /// <summary>
        /// Gets the position offset from another position.
        /// </summary>
        /// <param name="pos">The starting position.</param>
        /// <param name="offsetX">The number of squares to the right.</param>
        /// <param name="offsetY">The number of squares down.</param>
        /// <returns>The offset position, or -1 if it is off the board.</returns>
        internal static int Offset(int pos, int offsetX, int offsetY)
        {
            int row = pos / Size + offsetY;
            int col = pos % Size + offsetX;

            if (row < 0 || row >= Size || col < 0 || col >= Size)
                return -1;

            return row * Size + col;
        }

        /// <summary>
        /// Creates a copy of the board. This is useful when you want to change the state of the board without affecting the original.
        /// </summary>
        /// <returns>A copy of the board.</returns>
        internal Board CopyBoard()
        {
            Board newBoard = new Board(Player);

            for (int i = 0; i < Size * Size; i++)
                newBoard.Squares[i] = Squares[i]?.Clone();

            return newBoard;
        }

        /// <summary>
        /// Generates the valid moves of every piece on the board.
        /// </summary>
        internal void GenerateMoves()
        {
            for (int i = 0; i < Size * Size; i++)
                Squares[i]?.GenerateMoves(this, i);
        }

        /// <summary>
        /// Makes a move and passes the turn to the other player.
        /// </summary>
        /// <param name="srcPos">The position of the piece making the move.</param>
        /// <param name="dest">The destination of the move.</param>
        internal void MovePiece(int srcPos, MoveDest dest)
        {
            LastMove = new Move(srcPos, dest);
            Player = Player == PieceColor.White ? PieceColor.Black : PieceColor.White;

            Squares[srcPos]!.ApplyMove(this, srcPos, dest);
        }

        /// <summary>
        /// Checks if a position is protected from an attacking player by a Sentinel on an adjoining square in a cardinal direction.
        /// </summary>
        /// <param name="pos">The position to check.</param>
        /// <param name="attacker">The color of the attacking player.</param>
        /// <returns>True if one of the defending player's Sentinels protects the position, false otherwise.</returns>
        internal bool IsProtected(int pos, PieceColor attacker)
        {
            foreach ((int offsetX, int offsetY) in CardinalOffsets)
            {
                int neighbourPos = Offset(pos, offsetX, offsetY);
                if (neighbourPos != -1 && Squares[neighbourPos] is Sentinel sentinel && sentinel.Color != attacker)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Records that a General is in danger of being captured.
        /// </summary>
        /// <param name="color">The color of the General.</param>
        internal void SetInDanger(PieceColor color)
        {
            if (color == PieceColor.White)
                whiteInDanger = true;
            else
                blackInDanger = true;
        }

        /// <summary>
        /// Checks if a player's General is in danger of being captured. Moves must be generated first.
        /// </summary>
        /// <param name="color">The color of the player.</param>
        /// <returns>True if the player's General is in danger, false otherwise.</returns>
        internal bool IsInDanger(PieceColor color)
        {
            return color == PieceColor.White ? whiteInDanger : blackInDanger;
        }

        /// <summary>
        /// Converts the board to the board file format.
        /// </summary>
        /// <returns>The board as 9 lines of 9 characters.</returns>
        public override string ToString()
        {
            StringBuilder boardStr = new StringBuilder();

            for (int i = 0; i < Size * Size; i++)
            {
                boardStr.Append(Squares[i]?.ToChar() ?? '.');

                if (i % Size == Size - 1)
                    boardStr.Append('\n');
            }

            return boardStr.ToString();
        }
    }
}
