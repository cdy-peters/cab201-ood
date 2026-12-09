namespace Advance
{
    /// <summary>
    /// Class containing the logic for loading and saving board files.
    /// </summary>
    internal static class FileIO
    {
        /// <summary>
        /// The characters that can appear in a board file, other than line breaks.
        /// </summary>
        private const string ValidCharacters = "ZBMJSDCGzbmjsdcg.#";

        /// <summary>
        /// Loads and validates a board file.
        /// </summary>
        /// <param name="srcFile">The path to the file to load.</param>
        /// <returns>The characters of the board, with the line breaks removed.</returns>
        /// <exception cref="BoardFileException">Thrown if the file cannot be read.</exception>
        /// <exception cref="InvalidBoardException">Thrown if the file does not contain a valid board.</exception>
        internal static string LoadFile(string srcFile)
        {
            string boardStr;
            try
            {
                boardStr = File.ReadAllText(srcFile);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException || e is NotSupportedException)
            {
                throw new BoardFileException($"Unable to read the board file '{srcFile}'. {e.Message}", e);
            }

            boardStr = boardStr.Replace("\r", "").Replace("\n", "");
            ValidateBoard(boardStr);

            return boardStr;
        }

        /// <summary>
        /// Saves a board to a file, creating the file if it does not exist.
        /// </summary>
        /// <param name="destFile">The path to the file to save to.</param>
        /// <param name="boardStr">The board in the board file format.</param>
        /// <exception cref="BoardFileException">Thrown if the file cannot be written.</exception>
        internal static void SaveFile(string destFile, string boardStr)
        {
            try
            {
                File.WriteAllText(destFile, boardStr);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException || e is NotSupportedException)
            {
                throw new BoardFileException($"Unable to write to the output file '{destFile}'. {e.Message}", e);
            }
        }

        /// <summary>
        /// Checks that the characters of a board file make up a valid board.
        /// </summary>
        /// <param name="boardStr">The characters of the board, with the line breaks removed.</param>
        /// <exception cref="InvalidBoardException">Thrown if the board contains an invalid character or the wrong number of squares.</exception>
        private static void ValidateBoard(string boardStr)
        {
            foreach (char c in boardStr)
                if (!ValidCharacters.Contains(c))
                    throw new InvalidBoardException($"The board file contains the invalid character '{c}'.");

            if (boardStr.Length != Board.Size * Board.Size)
                throw new InvalidBoardException(
                    $"The board file contains {boardStr.Length} squares, but a board has {Board.Size * Board.Size}.");
        }
    }
}
