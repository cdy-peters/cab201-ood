namespace Advance
{
    /// <summary>
    /// Base class for the errors the program reports to the user before exiting, such as invalid arguments or board files.
    /// </summary>
    internal abstract class AdvanceException : Exception
    {
        /// <summary>
        /// Creates a new exception.
        /// </summary>
        /// <param name="message">The message to show the user.</param>
        /// <param name="innerException">The exception that caused this one, if any.</param>
        protected AdvanceException(string message, Exception? innerException = null) : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// Thrown when the command line arguments are missing or invalid.
    /// </summary>
    internal class InvalidArgumentsException : AdvanceException
    {
        /// <summary>
        /// Creates a new exception.
        /// </summary>
        /// <param name="message">The message to show the user.</param>
        internal InvalidArgumentsException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Thrown when the board file cannot be read or the output file cannot be written.
    /// </summary>
    internal class BoardFileException : AdvanceException
    {
        /// <summary>
        /// Creates a new exception.
        /// </summary>
        /// <param name="message">The message to show the user.</param>
        /// <param name="innerException">The exception thrown when accessing the file.</param>
        internal BoardFileException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// Thrown when the contents of the board file are not a valid board.
    /// </summary>
    internal class InvalidBoardException : AdvanceException
    {
        /// <summary>
        /// Creates a new exception.
        /// </summary>
        /// <param name="message">The message to show the user.</param>
        internal InvalidBoardException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Thrown when the player to move has no valid moves.
    /// </summary>
    internal class NoValidMovesException : AdvanceException
    {
        /// <summary>
        /// Creates a new exception.
        /// </summary>
        /// <param name="message">The message to show the user.</param>
        internal NoValidMovesException(string message) : base(message)
        {
        }
    }
}
